using System.Text.Json.Serialization;

namespace exp.Models.ViewModels
{
    public class OxiPromptViewModel
    {
        public string CompanyInformationsPrompt { get; set; } = string.Empty;
        public string OrganisationNeeds { get; set; } = string.Empty;
    }
    public class TokenResponse
    {
        [JsonPropertyName("access_token")]
        public string Access_token { get; set; } = default!;
        [JsonPropertyName("expires_in")]
        public int Expires_in { get; set; }
    }
}
