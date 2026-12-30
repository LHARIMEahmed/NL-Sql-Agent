using System.Text.Json;

namespace NaturalLanguageSqlAgent.Application.Abstractions
{
    public interface ITool
    {
        string Name { get; }

        string Description { get; }

        object ParametersSchema { get; }

        Task<object> ExecuteAsync(
            JsonElement arguments,
            CancellationToken cancellationToken = default);
    }
}
