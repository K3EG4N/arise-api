using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Areas.Query.PagedAreas
{
    public class GetPagedAreasQuery : BaseFilter, IRequest<Result<PagedResult<GetPagedAreasResponse>>> { }
}
