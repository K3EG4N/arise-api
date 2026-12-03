using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Areas.Command.Update
{
    public class UpdateAreaCommand : IRequest<Result>
    {
        public Guid AreaId { get; set; }
        public string Name { get; set; } = null!;
        public Guid DepartmentId { get; set; }
        public string? Description { get; set; }
    }
}
