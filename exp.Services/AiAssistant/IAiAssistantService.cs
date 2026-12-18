using exp.Models.ViewModels;

namespace exp.Services.AiAssistant
{
    public interface IAiAssistantService
    {
        IAsyncEnumerable<AssistantStreamChunk> StreamAsync(string question, int organisationId, CancellationToken ct);
        Task<AssistantAnswerViewModel> AskAsync(string question, int? organisationId, CancellationToken ct);
    }
}
