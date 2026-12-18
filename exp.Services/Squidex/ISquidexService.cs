using exp.Models.ViewModels;

namespace exp.Services.Squidex
{
    public interface ISquidexService
    {
        Task<object> PostGraphQLAsync(string query);
        Task<(byte[] Content, string ContentType)> GetAsset(string assetCode);
        Task<OxiPromptViewModel> GetOxiPrompt();
    }
}
