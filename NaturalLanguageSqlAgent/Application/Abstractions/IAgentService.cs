using NaturalLanguageSqlAgent.Application.DTOs;

namespace NaturalLanguageSqlAgent.Application.Abstractions
{
    public interface IAgentService
    {
        Task<ChatResponse> ProcessAsync(ChatRequest request, CancellationToken cancellationToken = default);
    }
}
