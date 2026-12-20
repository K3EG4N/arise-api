using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Areas.Command.Create
{
    public class CreateAreaCommand : IRequest<Result> 
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public Guid DepartmentId { get; set; }
    }
}
