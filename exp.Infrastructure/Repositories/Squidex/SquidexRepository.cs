using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace exp.Infrastructure.Repositories.Squidex
{
    public class SquidexRepository : ISquidexRepository
    {
        private readonly HttpClient _httpClient;

        public SquidexRepository(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<T> PostGraphQLAsync<T>(string query)
        {
            var requestBody = new
            {
                query = query
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync(
                $"/api/content/occtet/graphql",
                content);

            var json = await response.Content.ReadAsStringAsync();
      

            return JsonSerializer.Deserialize<T>(json);
        }

        public async Task<(byte[] Content, string ContentType)> GetAsync(string endpoint)
        {
            var response = await _httpClient.GetAsync(endpoint);
            response.EnsureSuccessStatusCode();

            var contentType = response.Content.Headers.ContentType?.ToString()
                             ?? "application/octet-stream";

            var bytes = await response.Content.ReadAsByteArrayAsync();

            return (bytes, contentType);
        }
       
    }
}
