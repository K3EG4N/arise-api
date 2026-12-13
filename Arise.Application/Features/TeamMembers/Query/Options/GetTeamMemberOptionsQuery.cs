using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.TeamMembers.Query.Options
{
    public class GetTeamMemberOptionsQuery : IRequest<Result<List<SelectOptions>>> 
    {
        public int Take { get; set; } = 25;
        public string? Search { get; set; }
    }
}
