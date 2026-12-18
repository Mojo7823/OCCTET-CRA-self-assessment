using exp.backend.Auth;
using exp.Models.ViewModels;
using exp.Services.AiAssistant;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace exp.Backend.Hubs
{
    [Authorize]
    public class AssistantHub : Hub
    {
        private readonly IAiAssistantService _assistant;

        public AssistantHub(IAiAssistantService assistant)
        {
            _assistant = assistant;
        }

        public IAsyncEnumerable<AssistantStreamChunk> Stream(string question, CancellationToken ct)
        {
            var organisationId = Convert.ToInt32(Context.User.GetOrganisationID());
            return _assistant.StreamAsync(question, organisationId, ct);
        }
    }
}
