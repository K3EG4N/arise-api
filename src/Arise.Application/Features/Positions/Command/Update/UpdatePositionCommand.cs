using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Positions.Command.Update
{
    public class UpdatePositionCommand : IRequest<Result>
    {
        public Guid PositionId { get; set; }
        public string Name { get; set; } = null!;
        public Guid AreaId { get; set; }
        public string? Description { get; set; }
        public bool IsLeadership { get; set; }
    }
}
