using Arise.Api.Extensions;
using Arise.Application.Features.Imports.Command.Create;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arise.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    public class ImportController : Controller
    {
        private readonly IMediator _mediator;

        public ImportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateImportJob([FromForm] CreateImportCommand command, CancellationToken ct)
        {
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }
    }
}
