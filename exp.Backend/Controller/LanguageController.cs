using exp.Services.Languages;
using Microsoft.AspNetCore.Mvc;

namespace exp.Backend.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanguageController : ControllerBase
    {
        private readonly ILanguageService _languageTranslationService;

        public LanguageController(ILanguageService languageTranslationService)
        {
            _languageTranslationService = languageTranslationService;
        }

        [HttpGet("getLanguages")]
        public async Task<IActionResult> GetLanguages()
        {
            var result = await _languageTranslationService.GetLanguages();

            return Ok(result);
        }

    }
}
