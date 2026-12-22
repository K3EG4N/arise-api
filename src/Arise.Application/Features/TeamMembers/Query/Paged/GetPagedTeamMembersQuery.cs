using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.TeamMembers.Query.Paged
{
    public class GetPagedTeamMembersQuery : BaseFilter, IRequest<Result<PagedResult<GetPagedTeamMembersResponse>>>
    {
        public Guid TeamId { get; set; }
    }
}
