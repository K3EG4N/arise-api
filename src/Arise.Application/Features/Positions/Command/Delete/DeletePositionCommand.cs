using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Positions.Command.Delete
{
    public class DeletePositionCommand : IRequest<Result>
    {
        public Guid PositionId { get; set; }

        public DeletePositionCommand(Guid positionId)
        {
            PositionId = positionId;
        }
    }
}
