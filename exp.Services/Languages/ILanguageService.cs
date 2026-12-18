using exp.Models.ViewModels;

namespace exp.Services.Languages
{
    public interface ILanguageService
    {
        Task<List<LanguageViewModel>> GetLanguages();
        LanguageViewModel? VerifyIfExistLanguage(int languageId);
        string GetCurrentIsoCode();
        LanguageShortDetailsViewModel GetDefaultLanguage();
    }
}
