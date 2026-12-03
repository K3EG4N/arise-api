using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Areas.Command.Delete
{
    public class DeleteAreaCommand : IRequest<Result>
    {
        public Guid AreaId { get; set; }

        public DeleteAreaCommand(Guid areaId)
        {
            AreaId = areaId;
        }
    }
}
