using NaturalLanguageSqlAgent.Application.Abstractions;
using System.Text.Json;

namespace NaturalLanguageSqlAgent.Infrastructure.Tools
{
    public class MethodTool : ITool
    {
        private readonly string _name;
        private readonly string _description;
        private readonly object _parametersSchema;
        private readonly Func<JsonElement, CancellationToken, Task<object>> _execute;

        public MethodTool(
            string name,
            string description,
            object parametersSchema,
            Func<JsonElement, CancellationToken, Task<object>> execute)
        {
            _name = name;
            _description = description;
            _parametersSchema = parametersSchema;
            _execute = execute;
        }

        public string Name => _name;

        public string Description => _description;

        public object ParametersSchema => _parametersSchema;

        public Task<object> ExecuteAsync(
            JsonElement arguments,
            CancellationToken cancellationToken = default)
        {
            return _execute(arguments, cancellationToken);
        }
    }
}
