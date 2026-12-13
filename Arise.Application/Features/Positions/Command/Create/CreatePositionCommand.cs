using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Positions.Command.Create
{
    public class CreatePositionCommand : IRequest<Result>
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public Guid AreaId { get; set; }
        public bool IsLeadership { get; set; }
    }
}
