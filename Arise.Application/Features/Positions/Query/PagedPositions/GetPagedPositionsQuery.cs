using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Positions.Query.PagedPositions
{
    public class GetPagedPositionsQuery : BaseFilter, IRequest<Result<PagedResult<GetPagedPositionsResponse>>> { }
}
