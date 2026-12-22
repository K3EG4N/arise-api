using Arise.Api.Extensions;
using Arise.Application.Features.TeamMembers.Query.Options;
using Arise.Application.Features.TeamMembers.Query.Paged;
using Arise.Application.Features.Teams.Query.PagedTeams;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arise.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TeamMemberController : Controller
    {
        private readonly IMediator _mediator;

        public TeamMemberController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{teamId}")]
        public async Task<IActionResult> GetTeamMembers(Guid teamId, [FromQuery] GetPagedTeamMembersQuery request, CancellationToken ct)
        {
            request.TeamId = teamId;
            var result = await _mediator.Send(request, ct);
            return result.ToActionResult();
        }

        [HttpGet("members/options")]
        public async Task<IActionResult> GetTeamMemberOptions([FromQuery] GetTeamMemberOptionsQuery request, CancellationToken ct)
        {
            var result = await _mediator.Send(request, ct);
            return result.ToActionResult();
        }
    }
}
