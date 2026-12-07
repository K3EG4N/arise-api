using Arise.Api.Extensions;
using Arise.Application.Features.Employees.Commands.Create;
using Arise.Application.Features.Employees.Queries;
using Arise.Application.Features.Employees.Queries.PagedEmployees;
using Arise.Application.Features.Employees.Queries.Statistics;
using Arise.Application.Features.Employees.Queries.ValidateDni;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arise.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EmployeeController(
            IMediator mediator
        )
        {
            _mediator = mediator;
        }

        [HttpGet("by-userId/{userId}")]
        public async Task<IActionResult> GetEmployeeByUserId(Guid userId)
        {
            var query = new GetEmployeeByUserIdQuery(userId);
            var result = await _mediator.Send(query);
            return result.ToActionResult();
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployees([FromQuery] GetPagedEmployeesQuery request, CancellationToken ct)
        {
            var result = await _mediator.Send(request, ct);
            return result.ToActionResult();
        }

        [HttpGet("validate-dni/{dni}")]
        public async Task<IActionResult> ValidateDni(string dni)
        {
            var query = new ValidateEmployeeDniQuery(dni);
            var result = await _mediator.Send(query);
            return result.ToActionResult();
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetEmployeesStats([FromQuery] GetEmployeesStatisticsQuery request, CancellationToken ct)
        {
            var result = await _mediator.Send(request, ct);
            return result.ToActionResult();
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromForm] CreateEmployeeCommand request, CancellationToken ct)
        {
            var result = await _mediator.Send(request, ct);
            return result.ToActionResult();
        }
    }
}
