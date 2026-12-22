using Arise.Api.Extensions;
using Arise.Application.Features.Areas.Command.Create;
using Arise.Application.Features.Areas.Command.Delete;
using Arise.Application.Features.Areas.Command.Update;
using Arise.Application.Features.Areas.Query.Options;
using Arise.Application.Features.Areas.Query.PagedAreas;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arise.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AreaController : Controller
    {
        private readonly IMediator _mediator;

        public AreaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAreas([FromQuery] GetPagedAreasQuery request, CancellationToken ct)
        {
            var result = await _mediator.Send(request, ct);
            return result.ToActionResult();
        }

        [HttpGet("options")]
        public async Task<IActionResult> GetAreaOptions([FromQuery] GetAreaOptionsQuery request, CancellationToken ct)
        {
            var result = await _mediator.Send(request, ct);
            return result.ToActionResult();
        }

        [HttpPost]
        public async Task<IActionResult> CreateArea([FromBody] CreateAreaCommand request, CancellationToken ct)
        {
            var result = await _mediator.Send(request, ct);
            return result.ToActionResult();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateArea([FromBody] UpdateAreaCommand request, CancellationToken ct)
        {
            var result = await _mediator.Send(request, ct);
            return result.ToActionResult();
        }

        [HttpDelete("{areaId}")]
        public async Task<IActionResult> DeleteArea(Guid areaId, CancellationToken ct)
        {
            var query = new DeleteAreaCommand(areaId);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }
    }
}
