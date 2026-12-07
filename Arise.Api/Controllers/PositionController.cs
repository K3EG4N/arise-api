using Arise.Api.Extensions;
using Arise.Application.Features.Positions.Command.Create;
using Arise.Application.Features.Positions.Command.Delete;
using Arise.Application.Features.Positions.Command.Update;
using Arise.Application.Features.Positions.Query.Options;
using Arise.Application.Features.Positions.Query.PagedPositions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arise.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PositionController : Controller
    {
        private readonly IMediator _mediator;

        public PositionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedPositions([FromQuery] GetPagedPositionsQuery query, CancellationToken ct)
        {
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [HttpGet("options")]
        public async Task<IActionResult> GetPositionOptions([FromQuery] GetPositionOptionsQuery request, CancellationToken ct)
        {
            var result = await _mediator.Send(request, ct);
            return result.ToActionResult();
        }

        [HttpPost]
        public async Task<IActionResult> CreatePosition([FromBody] CreatePositionCommand request, CancellationToken ct)
        {
            var result = await _mediator.Send(request, ct);
            return result.ToActionResult();
        }

        [HttpPut]
        public async Task<IActionResult> UpdatePosition([FromBody] UpdatePositionCommand request, CancellationToken ct)
        {
            var result = await _mediator.Send(request, ct);
            return result.ToActionResult();
        }

        [HttpDelete("{positionId}")]
        public async Task<IActionResult> DeletePosition(Guid positionId, CancellationToken ct)
        {
            var command = new DeletePositionCommand(positionId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }
    }
}
