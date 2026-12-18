using exp.Models.Helpers;
using exp.Models.ViewModels;
using Newtonsoft.Json.Linq;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace exp.Infrastructure.Repositories.Squidex
{
    public class AuthHandler : DelegatingHandler
    {
        private readonly VaultSettings _settings;
        private readonly HttpClient _httpClient;

        private string? _accessToken;
        private DateTime _expiresAt = DateTime.MinValue;

        public AuthHandler(VaultSettings settings, IHttpClientFactory httpClientFactory)
        {
            _settings = settings;
            _httpClient = httpClientFactory.CreateClient();
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (_accessToken == null || DateTime.UtcNow >= _expiresAt)
            {
                await RefreshToken(cancellationToken);
            }

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);

            return await base.SendAsync(request, cancellationToken);
        }

        private async Task RefreshToken(CancellationToken cancellationToken)
        {
            var body = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = _settings.SquidexClientId,
                ["client_secret"] = _settings.SquidexClientSecret,
                ["scope"] = "squidex-api"
            });

            var response = await _httpClient.PostAsync($"{_settings.SquidexDomain}/identity-server/connect/token", body, cancellationToken);


            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);

            var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(json)!;

            _accessToken = tokenResponse.Access_token;

            _expiresAt = DateTime.UtcNow.AddSeconds(tokenResponse.Expires_in - 60);
        }
    }
}
