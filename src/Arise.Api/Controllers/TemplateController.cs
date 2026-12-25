using Arise.Api.Extensions;
using Arise.Application.Features.Templates.Query.GetTemplateByCode;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arise.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    public class TemplateController : Controller
    {
        private readonly IMediator _mediator;

        public TemplateController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetByCode([FromQuery] GetTemplateByCodeQuery query, CancellationToken ct)
        {
            var result = await _mediator.Send(query);

            if (!result.IsSuccess)
                return result.ToActionResult();

            var file = result.Value!;
            return File(file.Content, file.ContentType, file.FileName);
        }
    }
}
