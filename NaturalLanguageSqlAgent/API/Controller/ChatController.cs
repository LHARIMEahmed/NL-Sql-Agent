using Microsoft.AspNetCore.Mvc;
using NaturalLanguageSqlAgent.Application.Abstractions;
using NaturalLanguageSqlAgent.Application.DTOs;

namespace NaturalLanguageSqlAgent.API.Controller
{
    [ApiController]
    [Route("/api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IAgentService _agentService;

        public ChatController(IAgentService agentService)
        {
            _agentService = agentService;
        }

        [HttpPost]
        public async Task<ActionResult<ChatResponse>> Chat(
        [FromBody] ChatRequest request,
        CancellationToken cancellationToken)
        {
            var response = await _agentService.ProcessAsync(
                request,
                cancellationToken);

            return Ok(response);
        }
    }
}
