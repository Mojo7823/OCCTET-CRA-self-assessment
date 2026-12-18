using exp.Services.Languages;

namespace exp.Backend.Helpers
{
    public class LanguageMiddleware
    {
        private readonly RequestDelegate _next;

        public LanguageMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, ILanguageService settingsService)
        {
            int languageId;
            if (context.Request.Cookies.TryGetValue("languageId", out var langIdValue) &&
                  int.TryParse(langIdValue, out var langFromCookie) &&
                  context.Request.Cookies.TryGetValue("languageCode", out var langCodeValue))
            {
                languageId = langFromCookie;
            }
            else
            {
                var language = settingsService.GetDefaultLanguage();
                languageId = language.Id;
                context.Response.Cookies.Append("languageId", language.Id.ToString(), new CookieOptions
                {
                    HttpOnly = false,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.UtcNow.AddYears(1)
                });
                context.Response.Cookies.Append("languageCode", language.Code.ToString(), new CookieOptions
                {
                    HttpOnly = false,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.UtcNow.AddYears(1)
                });
            }

            context.Items["LanguageId"] = languageId;

            await _next(context);
        }

    }
}
