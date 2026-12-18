using exp.Infrastructure.Context;
using exp.Infrastructure.Repositories.Languages;
using exp.Infrastructure.Repositories.LanguageTranslations;
using exp.Models.ViewModels;
using Ganss.Xss;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace exp.Services.Languages
{
    public class LanguageService : ILanguageService
    {
        private readonly ILanguageTranslationRepository _languageTranslationRepository;
        private readonly ILanguageRepository _languageRepository;
        private readonly IHttpContextAccessor _http;

        public LanguageService(ILanguageTranslationRepository languageTranslationRepository
            , ILanguageRepository languageRepository
            , IHttpContextAccessor http)
        {
            _languageTranslationRepository = languageTranslationRepository;
            _languageRepository = languageRepository;
            _http = http;
        }

        public int LanguageId =>
            (int)(_http.HttpContext?.Items["LanguageId"] ?? 0);

        public async Task<List<LanguageViewModel>> GetLanguages()
        {
            return _languageTranslationRepository.GetAllLanguages().Select(x => new LanguageViewModel
            {
                Id = x.Languageid,
                Name = x.Name,
                Code = x.Language.Code,
                IsDefault = x.Language.IsDefault
            }).ToList();
        }
        public LanguageViewModel? VerifyIfExistLanguage(int languageId)
        {
            var language = _languageRepository.GetAllQuerable().FirstOrDefault(x => x.Id == languageId);

            if (language == null)
            {
                return null;
            }

            return new LanguageViewModel
            {
                Code = language.Code,
                Name = language.Name
            };
        }
        public string? GetCurrentIsoCode()
        {
            var language = _languageRepository.GetAllQuerable().FirstOrDefault(x => x.Id == LanguageId);

            if (language == null)
            {
                throw new Exception("This language is not set!");
            }

            return language.Code;
        }
        public LanguageShortDetailsViewModel GetDefaultLanguage()
        {
            var language = _languageRepository.GetAllQuerable().FirstOrDefault(x => x.IsDefault == true);

            if (language == null)
            {
                throw new Exception("Default language is not set!");
            }

            return new LanguageShortDetailsViewModel
            {
                Code = language.Code,
                Id = language.Id
            };
        }
    }
}
