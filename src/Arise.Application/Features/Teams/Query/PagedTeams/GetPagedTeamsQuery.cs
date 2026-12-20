using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Teams.Query.PagedTeams
{
    public class GetPagedTeamsQuery : BaseFilter, IRequest<Result<PagedResult<GetPagedTeamsResponse>>>
    {

    }
}
