using NaturalLanguageSqlAgent.Application.DTOs;

namespace NaturalLanguageSqlAgent.Application.Abstractions
{
    public interface IOllamaClient
    {
        Task<OllamaResponse> ChatAsync(
            List<OllamaMessage> messages,
            List<OllamaTool> tools,
            CancellationToken cancellationToken = default);
    }
}
