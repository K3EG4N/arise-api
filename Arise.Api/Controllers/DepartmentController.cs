using Arise.Api.Extensions;
using Arise.Application.Features.Departments.Command.Create;
using Arise.Application.Features.Departments.Command.Delete;
using Arise.Application.Features.Departments.Command.Update;
using Arise.Application.Features.Departments.Query.Options;
using Arise.Application.Features.Departments.Query.PagedDepartments;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arise.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class DepartmentController : Controller
    {
        private readonly IMediator _mediator;

        public DepartmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetDepartments([FromQuery] GetPagedDepartmentsQuery request, CancellationToken ct)
        {
            var result = await _mediator.Send(request, ct);
            return result.ToActionResult();
        }

        [HttpGet("options")]
        public async Task<IActionResult> GetDepartmentsOptions([FromQuery] GetDepartmentOptionsQuery request, CancellationToken ct)
        {
            var result = await _mediator.Send(request, ct);
            return result.ToActionResult();
        }

        [HttpPost]
        public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentCommand request, CancellationToken ct)
        {
            var result = await _mediator.Send(request, ct);
            return result.ToActionResult();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateDepartment([FromBody] UpdateDepartmentCommand request, CancellationToken ct)
        {
            var result = await _mediator.Send(request, ct);
            return result.ToActionResult();
        }

        [HttpDelete("{departmentId}")]
        public async Task<IActionResult> DeleteDepartment(Guid departmentId, CancellationToken ct)
        {
            var command = new DeleteDepartmentCommand(departmentId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }
    }
}
