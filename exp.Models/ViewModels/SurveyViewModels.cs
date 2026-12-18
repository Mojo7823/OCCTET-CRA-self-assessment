using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text.Json.Serialization;

namespace exp.Models.ViewModels
{
    public class GroupedSurveyDetailsViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? OrderIndex { get; set; }
        public int NumberOfFinishedSurveys { get; set; }
        public int? ProgressedSurveyId { get; set; }
        public bool NewVersion { get; set; }
        public int SurveyVersionId { get; set; }
        public string? Image { get; set; }
        public string? ContentTag { get; set; }
    }
    public class GroupedSurveyAdmDetailsViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int NumberOfFinishedSurveys { get; set; }
    }
    public class SurveyDetailsViewModel
    {
        public int Id { get; set; }
        public int SurveyVersionId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? SurveyType { get; set; }
        public List<HistorySurveyDetailsViewModel> Surveys { get; set; } = default!;
        public bool NewVersion { get; set; }
    }
    public class SurveyPublicDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? ContentTag { get; set; }
        public bool IsPublic { get; set; } = false;
    }
    public class SurveyVersionsDetailsViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? SurveyType { get; set; }
        public string? Description { get; set; }
        public VersionViewModel LastVersions { get; set; }
    }
    public class VersionViewModel
    {
        public int Id { get; set; }
        public string Version { get; set; } = null!;
    }
    public class MaturityReportsViewModel
    {
        public List<ResultReportsViewModel> OrganisationResult { get; set; }
        public string? TotalScore { get; set; } = default!;

    }
    public class OrganisationsOnCountriesViewModel
    {
        public int TotalCompanies { get; set; }
        public List<BaseReportViewModel> Countries { get; set; }
    }
    public class ResultReportsViewModel
    {
        public string Result { get; set; } = default!;
        public string DefaultResult { get; set; } = default;
        public string Category { get; set; } = default!;

    }
    public class HistorySurveyDetailsViewModel
    {
        public DateTime? StartDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string Status { get; set; } = default!;
        public string? Result { get; set; }
        public string Version { get; set; }
        public int? OrganisationSurveyId { get; set; }
        public int SurveyVersionId { get; set; }
    }
    public class AttachmentsDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Content { get; set; } = default!;
    }
    public class FilterPagingSurveyAdmViewModel : PagingFilterViewModel
    {
        public required int OrganisationId { get; set; }
    }

    #region Json result
    //rule json
    public class RuleSetViewModel
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("rules")]
        public List<RuleViewModel> Rules { get; set; }

        [JsonPropertyName("defaultResults")]
        public List<ResultViewModel> DefaultResults { get; set; }
    }

    public class RuleViewModel
    {
        [JsonPropertyName("conditions")]
        public List<RuleConditionViewModel> Conditions { get; set; }

        [JsonPropertyName("operator")]
        public string Operator { get; set; } 

        [JsonPropertyName("results")]
        public List<ResultViewModel> Results { get; set; }
    }
    public class ResultViewModel
    {
        [JsonPropertyName("lang")]
        public string Language { get; set; }
        [JsonPropertyName("value")]
        public string Value { get; set; }
    }
    public class RuleConditionViewModel
    {
        [JsonPropertyName("questionId")]
        public int QuestionId { get; set; }

        [JsonPropertyName("answerId")]
        public int AnswerId { get; set; }
    }
    //score json
    public class ScoreRuleViewModel
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "score";

        [JsonPropertyName("round")]
        public int Round { get; set; }

        [JsonPropertyName("scores")]
        public Dictionary<string, ItemRuleViewModel> Scores { get; set; } = new();
    }
  
    public class ItemRuleViewModel
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("method")]
        public string Method { get; set; } = "average";

        [JsonPropertyName("inputs")]
        public List<InputRuleViewModel> Inputs { get; set; } = new();
    }
    public class InputRuleViewModel
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "question";

        [JsonPropertyName("id")]
        public string Id { get; set; } = "";

        [JsonPropertyName("weight")]
        public double? Weight { get; set; } = 1;
    }
    //data manipulation
    public class QuestionsResponseViewModel
    {
        public int QuestionId { get; set; }
        public string Value { get; set; }
    }
    public class SurveyExecutionResult
    {
        public List<ResultViewModel>? TextResults { get; set; }
        public List<ScoreResultViewModel>? ScoreResults { get; set; }

        public bool HasText => TextResults != null && TextResults.Any();
        public bool HasScores => ScoreResults != null && ScoreResults.Any();
    }
    public class ScoreResultViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public double Score { get; set; }
    }
    #endregion
}
