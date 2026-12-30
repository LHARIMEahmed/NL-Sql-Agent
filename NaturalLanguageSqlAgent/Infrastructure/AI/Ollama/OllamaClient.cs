using NaturalLanguageSqlAgent.Application.Abstractions;
using NaturalLanguageSqlAgent.Application.DTOs;

namespace NaturalLanguageSqlAgent.Infrastructure.AI.Ollama
{
    public class OllamaClient : IOllamaClient
    {
        private readonly HttpClient _httpClient;

        public OllamaClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<OllamaResponse> ChatAsync(
            List<OllamaMessage> messages,
            List<OllamaTool> tools,
            CancellationToken cancellationToken = default)
        {
            var request = new
            {
                model = "qwen3",
                messages,
                tools,
                stream = false
            };

            var response = await _httpClient.PostAsJsonAsync(
                "/api/chat",
                request,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<OllamaResponse>(
                cancellationToken);

            return result
                ?? throw new InvalidOperationException(
                    "Ollama returned an empty response.");
        }
    }
}
