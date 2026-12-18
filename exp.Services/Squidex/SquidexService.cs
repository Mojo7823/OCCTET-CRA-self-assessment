using exp.Infrastructure.Repositories.Squidex;
using exp.Models.ViewModels;
using exp.Services.Languages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Buffers;
using System.Text.Json;

namespace exp.Services.Squidex
{
    public class SquidexService : ISquidexService
    {
        private readonly ISquidexRepository _squidexRepository;
        private readonly ILanguageService _languageService;
        public SquidexService(ISquidexRepository squidexRepository, ILanguageService languageService)
        {
            _squidexRepository = squidexRepository;
            _languageService = languageService;
        }

        public async Task<object> PostGraphQLAsync(string query)
        {
            var result = await _squidexRepository.PostGraphQLAsync<object>(query);
            return result;
        }
       
        public async Task<(byte[] Content, string ContentType)> GetAsset(string assetCode)
        {
            var endpoint = $"/api/assets/occtet/{assetCode}";
             var result = await _squidexRepository.GetAsync(endpoint);
            return result;
        }
        public async Task<OxiPromptViewModel> GetOxiPrompt()
        {
            string languageIsoCode = _languageService.GetCurrentIsoCode();
            var query = $"{{\r\n  findOxyModalSingleton {{\r\n    data {{\r\n      companyInformationsPrompt {{\r\n        {languageIsoCode}\r\n      }}\r\n\r\n   \r\n\r\n      formattingRules {{\r\n        {languageIsoCode}\r\n      }}\r\n    organisationNeeds{{\r\n\r\n        {languageIsoCode}\r\n\r\n      }}\r\n    }}\r\n  }}\r\n}}";
            var result = await _squidexRepository.PostGraphQLAsync<JsonElement>(query);

            var oxiPrompt = new OxiPromptViewModel();

            if (result.TryGetProperty("data", out var data) &&
                data.TryGetProperty("findOxyModalSingleton", out var singleton) &&
                singleton.ValueKind == JsonValueKind.Object &&
                singleton.TryGetProperty("data", out var content) &&
                content.ValueKind == JsonValueKind.Object)
            {
                oxiPrompt.CompanyInformationsPrompt = GetLocalizedField(content, "companyInformationsPrompt", languageIsoCode);
                oxiPrompt.OrganisationNeeds = GetLocalizedField(content, "organisationNeeds", languageIsoCode);
            }

            return oxiPrompt;
        }

        private static string GetLocalizedField(JsonElement content, string fieldName, string languageIsoCode)
        {
            if (content.TryGetProperty(fieldName, out var field) &&
                field.ValueKind == JsonValueKind.Object &&
                field.TryGetProperty(languageIsoCode, out var localized) &&
                localized.ValueKind == JsonValueKind.String)
            {
                return localized.GetString() ?? string.Empty;
            }

            return string.Empty;
        }
    }
}
