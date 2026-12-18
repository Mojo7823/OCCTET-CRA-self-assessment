using exp.Infrastructure.Repositories.Organisations;
using exp.Models.Helpers;
using exp.Models.ViewModels;
using exp.Services.Languages;
using exp.Services.OrganisationSurveys;
using exp.Services.Squidex;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace exp.Services.AiAssistant
{
    /// <summary>
    /// Streams answers from an external SSE-based AI endpoint and surfaces them as
    /// <see cref="AssistantStreamChunk"/> items. All HTTP/SSE logic lives here so the
    /// SignalR hub can stay a thin authorized proxy.
    /// </summary>
    public class AiAssistantService : IAiAssistantService
    {
        private readonly HttpClient _httpClient;
        private readonly VaultSettings _vaultSettings;
        private readonly IOrganizationRepository _organizationRepository;
        private readonly ILanguageService _languageService;
        private readonly ISquidexService _squidexService;
        private readonly IOrganisationSurveyService _organisationSurveyService;

        // Tells the model to return whitelisted, fence-free HTML (rendered client-side).


        public AiAssistantService(
            HttpClient httpClient,
            VaultSettings vaultSettings,
            IOrganizationRepository organizationRepository,
            ILanguageService languageService,
            ISquidexService squidexService,
            IOrganisationSurveyService organisationSurveyService)
        {
            _httpClient = httpClient;
            _vaultSettings = vaultSettings;
            _organizationRepository = organizationRepository;
            _languageService = languageService;
            _squidexService = squidexService;
            _organisationSurveyService = organisationSurveyService;
        }

        public async IAsyncEnumerable<AssistantStreamChunk> StreamAsync(
            string question,
            int organisationId,
            [EnumeratorCancellation] CancellationToken ct)
        {
            var companyDetails = _organizationRepository.GetAllOrganizations()
                .FirstOrDefault(x => x.Id == organisationId);
            if (companyDetails == null)
            {
                throw new ForbiddenException("Organization not found");
            }

            var oxiPrompt = await _squidexService.GetOxiPrompt();
            var organisationNeeds = await GetCollectionSurveyAnswersAsync(organisationId, oxiPrompt.OrganisationNeeds);

            var prompt = oxiPrompt.CompanyInformationsPrompt
                .Replace("{companyName}", companyDetails.Name)
                .Replace("{country}", companyDetails.Country?.Name ?? string.Empty)
                .Replace("{companySize}", companyDetails.CompanySize ?? string.Empty)
                .Replace("{businessSectors}", string.Join(", ", companyDetails.OrganisationSectors.Select(x => x.ActivitySector.Name)))
                .Replace("{organisationNeeds}", organisationNeeds)
                .Replace("{question}", question);

            var assistentUrl = _vaultSettings.AiAssistantUrl + "/stream";
            using var request = new HttpRequestMessage(HttpMethod.Post, assistentUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _vaultSettings.AiAssistantBearer);

            var body = new { inputs = new { question = prompt, language = _languageService.GetCurrentIsoCode() } };
            request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            using var response = await _httpClient.SendAsync(
                request, HttpCompletionOption.ResponseHeadersRead, ct);
            response.EnsureSuccessStatusCode();

            var builder = new StringBuilder();

            await using var stream = await response.Content.ReadAsStreamAsync(ct);
            using var reader = new StreamReader(stream);

            string? line;
            while ((line = await reader.ReadLineAsync(ct)) != null)
            {
                ct.ThrowIfCancellationRequested();

                // SSE: only "data:" lines carry payloads; everything else (comments,
                // "event:", blank separators) is ignored.
                if (!line.StartsWith("data:", StringComparison.Ordinal))
                    continue;

                var payload = line.Substring("data:".Length).Trim();
                if (payload.Length == 0)
                    continue;

                if (string.Equals(payload, "[DONE]", StringComparison.OrdinalIgnoreCase))
                    break;

                if (!TryParseChunk(payload, out var text, out var done))
                    continue;

                if (!string.IsNullOrEmpty(text))
                {
                    builder.Append(text);
                    yield return new AssistantStreamChunk { Text = text };
                }

                if (done)
                    break;
            }

            yield return new AssistantStreamChunk
            {
                Done = true,
                Raw = ClearText(builder.ToString())
            };
        }

        public async Task<AssistantAnswerViewModel> AskAsync(
            string question,
            int? organisationId,
            CancellationToken ct)
        {
            string prompt;

            if (organisationId != null)
            {
                var companyDetails = _organizationRepository.GetAllOrganizations()
                .FirstOrDefault(x => x.Id == organisationId);
                if (companyDetails == null)
                {
                    throw new ForbiddenException("Organization not found");
                }

                var oxiPrompt = await _squidexService.GetOxiPrompt();
                var organisationNeeds = await GetCollectionSurveyAnswersAsync((int)organisationId, oxiPrompt.OrganisationNeeds);

                prompt = oxiPrompt.CompanyInformationsPrompt
                   .Replace("{companyName}", companyDetails.Name)
                   .Replace("{country}", companyDetails.Country?.Name ?? string.Empty)
                   .Replace("{companySize}", companyDetails.CompanySize ?? string.Empty)
                   .Replace("{businessSectors}", string.Join(", ", companyDetails.OrganisationSectors.Select(x => x.ActivitySector.Name)))
                   .Replace("{organisationNeeds}", organisationNeeds)
                   .Replace("{question}", question);
            }
            else
            {
                prompt = question;
            }
            var assistentUrl = _vaultSettings.AiAssistantUrl + "/tools";
            using var request = new HttpRequestMessage(HttpMethod.Post, assistentUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _vaultSettings.AiAssistantBearer);

            var body = new { inputs = new { question = prompt, language = _languageService.GetCurrentIsoCode() } };
            request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            using var response = await _httpClient.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(ct);

            var answer = JsonSerializer.Deserialize<AssistantAnswerViewModel>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return answer ?? new AssistantAnswerViewModel();
        }

        /// <summary>
        /// Builds a "Question / Answer" summary of the organisation's latest data
        /// collection survey, used to enrich the prompt with organisation-specific needs.
        /// Returns an empty string when the organisation has not answered that survey.
        /// </summary>
        private async Task<string> GetCollectionSurveyAnswersAsync(int organisationId, string prompt)
        {
            var collectionSurvey = await _organisationSurveyService.GetCollectDataOrganizationSurvey(organisationId);
            if (collectionSurvey?.OrganisationSurveyId == null)
            {
                return string.Empty;
            }

            var details = await _organisationSurveyService.GetOrganizationSurvey(
                collectionSurvey.OrganisationSurveyId.Value, organisationId);
            if (details?.Sections == null)
            {
                return string.Empty;
            }

            var questions = details.Sections
                .SelectMany(s => (s.Questions ?? new List<QuestionAnswersViewModel>())
                    .Concat((s.SubSections ?? new List<SectionDetailsViewModel>())
                        .SelectMany(sub => sub.Questions ?? new List<QuestionAnswersViewModel>())));

            var answeredQuestions = new List<string>();
            foreach (var q in questions)
            {
                var answer = q.Type == Enums.QuestionTypes.Text
                    ? q.Answer
                    : string.Join(", ", (q.Answers ?? new List<AnswerViewModel>())
                        .Where(a => a.Check == true)
                        .Select(a => a.Answer));

                if (!string.IsNullOrWhiteSpace(answer))
                {
                    answeredQuestions.Add($"{answer}");
                }
            }

            if (answeredQuestions.Count == 0)
            {
                return string.Empty;
            }

            return prompt + ": "
                + string.Join("; ", answeredQuestions) + ".";
        }

        /// <summary>
        /// Extracts the incremental text piece (and a completion flag) from one SSE
        /// <c>data:</c> payload.
        /// NOTE: adjust the field mapping below to match the external provider's actual
        /// event schema. Handles a plain-text payload and the common JSON shapes.
        /// </summary>
        private static bool TryParseChunk(string payload, out string? text, out bool done)
        {
            text = null;
            done = false;

            // Some providers stream raw text rather than JSON per event.
            if (payload[0] != '{' && payload[0] != '[')
            {
                text = payload;
                return true;
            }

            try
            {
                using var doc = JsonDocument.Parse(payload);
                if (doc.RootElement.ValueKind != JsonValueKind.Object)
                    return false;

                var root = doc.RootElement;

                // Completion signals seen across providers.
                if (root.TryGetProperty("event", out var ev) && ev.ValueKind == JsonValueKind.String)
                {
                    var name = ev.GetString();
                    if (string.Equals(name, "end", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(name, "done", StringComparison.OrdinalIgnoreCase))
                    {
                        done = true;
                    }
                }
                if ((root.TryGetProperty("done", out var d) && d.ValueKind == JsonValueKind.True) ||
                    (root.TryGetProperty("isFinal", out var f) && f.ValueKind == JsonValueKind.True))
                {
                    done = true;
                }

                // Incremental text under one of the common property names.
                foreach (var key in new[] { "text", "token", "delta", "content", "answer", "chunk", "data" })
                {
                    if (root.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String)
                    {
                        text = value.GetString();
                        break;
                    }
                }

                return true;
            }
            catch (JsonException)
            {
                return false;
            }
        }

        /// <summary>
        /// Strips code-fence delimiters and citation markers from the final HTML,
        /// mirroring the cleanup used by the existing (non-streaming) Copilot service.
        /// </summary>
        private static string ClearText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            text = Regex.Replace(text, @"^```[a-zA-Z]*\s*\r?\n?", "", RegexOptions.Multiline);
            text = Regex.Replace(text, @"\r?\n?```$", "", RegexOptions.Multiline);
            text = Regex.Replace(text, @"\s*\[\d+\]:\s*cite:\d+\s*""[^""]*""", "", RegexOptions.Multiline);
            text = Regex.Replace(text, @"\[\d+\]", "");
            text = Regex.Replace(text, @"[ \t]+$", "", RegexOptions.Multiline);
            text = Regex.Replace(text, @"\n{3,}", "\n\n");

            return text.Trim();
        }
    }
}
