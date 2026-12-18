using System.Text.Json.Serialization;

namespace exp.Models.ViewModels
{
    public class AssistantStreamChunk
    {
        public string? Text { get; set; }   // one incremental piece of the answer
        public bool Done { get; set; }       // true on the terminal chunk
        public string? Raw { get; set; }     // full HTML, delivered only on the final chunk
    }

    public class AssistantAnswerViewModel
    {
        [JsonPropertyName("message")]
        public string? Message { get; set; }

        [JsonPropertyName("recommendations")]
        public List<string> Recommendations { get; set; } = new();
    }
}
