using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Departments.Command.Delete
{
    public class DeleteDepartmentCommand : IRequest<Result>
    {
        public Guid DepartmentId { get; set; }

        public DeleteDepartmentCommand(Guid departmentId)
        {
            DepartmentId = departmentId;
        }
    }
}
