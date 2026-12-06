using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Departments.Command.Update
{
    public class UpdateDepartmentCommand : IRequest<Result>
    {
        public Guid DepartmentId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }
}
