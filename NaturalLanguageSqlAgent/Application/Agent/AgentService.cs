
using NaturalLanguageSqlAgent.Application.Abstractions;
using NaturalLanguageSqlAgent.Application.DTOs;
using NaturalLanguageSqlAgent.Infrastructure.Tools;
using System.Text.Json;

namespace NaturalLanguageSqlAgent.Application.Agent;

public class AgentService : IAgentService
{
    private readonly IOllamaClient _llmService;
    private readonly CustomerTools _customerTools;

    public AgentService(
        IOllamaClient llmService,
        CustomerTools customerTools)
    {
        _llmService = llmService;
        _customerTools = customerTools;
    }

    public async Task<ChatResponse> ProcessAsync(
        ChatRequest request,
        CancellationToken cancellationToken)
    {
        var messages = new List<OllamaMessage>
        {
            new OllamaMessage(
                "system",
                """
                You are a careful customer database assistant.
                Use the provided tools for every database fact or change.
                Never invent data and never produce SQL.
                You may call multiple tools in sequence.

                For "how many customers", call GetCustomers and use its count.
                For orders, first find the customer by name, then call GetCustomerOrders.
                Create one tool call per customer when adding multiple customers.

                DeleteCustomer is allowed only when the user's message clearly
                and explicitly requests deletion; otherwise explain that
                confirmation is needed.

                Answer the user in the same language as their question.
                Keep answers concise and clear.
                """,
                null),

            new OllamaMessage(
                "user",
                request.Message,
                null)
        };

        var tools = new List<OllamaTool>
        {
            new OllamaTool(
                "function",
                new OllamaToolFunction(
                    "GetCustomerById",
                    "Find a customer by their numeric ID.",
                    new
                    {
                        type = "object",
                        properties = new
                        {
                            id = new
                            {
                                type = "integer",
                                description = "The customer ID."
                            }
                        },
                        required = new[] { "id" }
                    })),

            new OllamaTool(
                "function",
                new OllamaToolFunction(
                    "GetCustomerByName",
                    "Find a customer by their first name and last name.",
                    new
                    {
                        type = "object",
                        properties = new
                        {
                            firstName = new
                            {
                                type = "string",
                                description = "The customer's first name."
                            },
                            lastName = new
                            {
                                type = "string",
                                description = "The customer's last name."
                            }
                        },
                        required = new[] { "firstName", "lastName" }
                    })),

            new OllamaTool(
                "function",
                new OllamaToolFunction(
                    "GetCustomers",
                    "Retrieve all customers from the database.",
                    new
                    {
                        type = "object",
                        properties = new { },
                        required = Array.Empty<string>()
                    })),

            new OllamaTool(
                "function",
                new OllamaToolFunction(
                    "CreateCustomer",
                    "Create a new customer using the provided information.",
                    new
                    {
                        type = "object",
                        properties = new
                        {
                            firstName = new
                            {
                                type = "string",
                                description = "The customer's first name."
                            },
                            lastName = new
                            {
                                type = "string",
                                description = "The customer's last name."
                            },
                            phoneNumber = new
                            {
                                type = "string",
                                description = "The customer's phone number."
                            },
                            email = new
                            {
                                type = "string",
                                description = "The customer's email address."
                            }
                        },
                        required = new[]
                        {
                            "firstName",
                            "lastName",
                            "phoneNumber",
                            "email"
                        }
                    })),

            new OllamaTool(
                "function",
                new OllamaToolFunction(
                    "UpdateCustomer",
                    "Update a customer's phone number and/or email using their ID.",
                    new
                    {
                        type = "object",
                        properties = new
                        {
                            id = new
                            {
                                type = "integer",
                                description = "The customer ID."
                            },
                            phoneNumber = new
                            {
                                type = "string",
                                description = "The customer's new phone number."
                            },
                            email = new
                            {
                                type = "string",
                                description = "The customer's new email address."
                            }
                        },
                        required = new[] { "id" }
                    })),

            new OllamaTool(
                "function",
                new OllamaToolFunction(
                    "DeleteCustomer",
                    "Delete a customer by their ID. Only use when explicitly requested.",
                    new
                    {
                        type = "object",
                        properties = new
                        {
                            id = new
                            {
                                type = "integer",
                                description = "The customer ID."
                            }
                        },
                        required = new[] { "id" }
                    })),

            new OllamaTool(
                "function",
                new OllamaToolFunction(
                    "GetCustomerOrders",
                    "Retrieve all orders belonging to a customer.",
                    new
                    {
                        type = "object",
                        properties = new
                        {
                            customerId = new
                            {
                                type = "integer",
                                description = "The customer ID."
                            }
                        },
                        required = new[] { "customerId" }
                    }))
        };

        const int maxToolRounds = 5;

        for (var round = 0; round < maxToolRounds; round++)
        {
            var result = await _llmService.ChatAsync(
                messages,
                tools,
                cancellationToken);

            if (result.Message.ToolCalls is null ||
                result.Message.ToolCalls.Count == 0)
            {
                return new ChatResponse(result.Message.Content);
            }

            messages.Add(result.Message);

            foreach (var toolCall in result.Message.ToolCalls)
            {
                cancellationToken.ThrowIfCancellationRequested();

                object toolResult;

                try
                {
                    var arguments = toolCall.Function.Arguments;

                    switch (toolCall.Function.Name)
                    {
                        case "GetCustomerById":
                        {
                            var id = arguments["id"].GetInt32();

                            toolResult = await _customerTools.GetCustomerById(
                                id,
                                cancellationToken);

                            break;
                        }

                        case "GetCustomerByName":
                        {
                            var firstName = arguments["firstName"].GetString()!;
                            var lastName = arguments["lastName"].GetString()!;

                            toolResult = await _customerTools.GetCustomerByName(
                                firstName,
                                lastName,
                                cancellationToken);

                            break;
                        }

                        case "GetCustomers":
                        {
                            toolResult = await _customerTools.GetCustomers(
                                cancellationToken);

                            break;
                        }

                        case "CreateCustomer":
                        {
                            var firstName = arguments["firstName"].GetString()!;
                            var lastName = arguments["lastName"].GetString()!;
                            var phoneNumber = arguments["phoneNumber"].GetString()!;
                            var email = arguments["email"].GetString()!;

                            toolResult = await _customerTools.CreateCustomer(
                                firstName,
                                lastName,
                                phoneNumber,
                                email,
                                cancellationToken);

                            break;
                        }

                        case "UpdateCustomer":
                        {
                            var id = arguments["id"].GetInt32();

                            string? phoneNumber = null;
                            string? email = null;

                            if (arguments.TryGetValue("phoneNumber", out var phoneValue) &&
                                phoneValue.ValueKind != JsonValueKind.Null)
                            {
                                phoneNumber = phoneValue.GetString();
                            }

                            if (arguments.TryGetValue("email", out var emailValue) &&
                                emailValue.ValueKind != JsonValueKind.Null)
                            {
                                email = emailValue.GetString();
                            }

                            toolResult = await _customerTools.UpdateCustomer(
                                id,
                                phoneNumber,
                                email,
                                cancellationToken);

                            break;
                        }

                        case "DeleteCustomer":
                        {
                            var id = arguments["id"].GetInt32();

                            toolResult = await _customerTools.DeleteCustomer(
                                id,
                                cancellationToken);

                            break;
                        }

                        case "GetCustomerOrders":
                        {
                            var customerId = arguments["customerId"].GetInt32();

                            toolResult = await _customerTools.GetCustomerOrders(
                                customerId,
                                cancellationToken);

                            break;
                        }

                        default:
                        {
                            toolResult = new
                            {
                                success = false,
                                message = $"Unknown tool: {toolCall.Function.Name}"
                            };

                            break;
                        }
                    }
                }
                catch (KeyNotFoundException)
                {
                    toolResult = new
                    {
                        success = false,
                        message = "A required tool argument is missing."
                    };
                }
                catch (JsonException)
                {
                    toolResult = new
                    {
                        success = false,
                        message = "The tool arguments contain invalid JSON data."
                    };
                }
                catch (InvalidOperationException)
                {
                    toolResult = new
                    {
                        success = false,
                        message = "One or more tool arguments have an invalid type."
                    };
                }

                messages.Add(
                    new OllamaMessage(
                        "tool",
                        JsonSerializer.Serialize(toolResult),
                        null));
            }
        }

        throw new InvalidOperationException(
            "The agent exceeded its maximum tool-call rounds.");
    }
}
