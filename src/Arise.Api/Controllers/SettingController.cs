using Arise.Api.Extensions;
using Arise.Application.Features.Settings.Query.GetByCode;
using Arise.Application.Features.Settings.Query.PasswordPolicy;
using Arise.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arise.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SettingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SettingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = ROLE_CODES.ADMIN)]
        [HttpGet]
        public async Task<IActionResult> GetSettingByCode([FromQuery] GetSettingByCodeQuery query, CancellationToken ct)
        {
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        [AllowAnonymous]
        [HttpGet("password-policy")]
        public async Task<IActionResult> GetPasswordPolicy([FromQuery] GetPasswordPolicyQuery query, CancellationToken ct)
        {
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }
    }
}
