using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Departments.Command.Create
{
    public class CreateDepartmentCommand : IRequest<Result>
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }
}
