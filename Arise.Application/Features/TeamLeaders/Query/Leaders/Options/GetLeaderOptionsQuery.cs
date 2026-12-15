using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.TeamLeaders.Query.Leaders.Options
{
    public class GetLeaderOptionsQuery : IRequest<Result<List<SelectOptions>>> 
    { 
        public string? Search { get; set; } 
    }
}
