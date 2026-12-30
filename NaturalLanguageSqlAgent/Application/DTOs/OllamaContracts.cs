
namespace NaturalLanguageSqlAgent.Application.DTOs;
using System.Text.Json;

public sealed record OllamaResponse(
    OllamaMessage Message
);

public sealed record OllamaMessage(
    string Role,
    string Content,
    List<OllamaToolCall>? ToolCalls
);

public sealed record OllamaToolCall(
    OllamaFunction Function
);

public sealed record OllamaFunction(
    string Name,
    Dictionary<string, JsonElement> Arguments
);

public sealed record OllamaTool(
    string Type,
    OllamaToolFunction Function
);

public sealed record OllamaToolFunction(
    string Name,
    string Description,
    object Parameters
);
