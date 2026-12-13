using Arise.Application.Features.TeamLeaders.Query.Leaders.Options;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arise.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TeamLeaderController : Controller
    {
        private readonly IMediator _mediator;

        public TeamLeaderController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("leaders/options")]
        public async Task<IActionResult> GetTeamLeader([FromQuery] GetLeaderOptionsQuery query, CancellationToken ct)
        {
            var teamLeader = await _mediator.Send(query, ct);
            return Ok(teamLeader);
        }
    }
}
