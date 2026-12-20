using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Positions.Query.Options
{
    public class GetPositionOptionsQuery : IRequest<Result<List<SelectOptions>>>
    {
        public Guid? AreaId { get; set; }
    }
}
