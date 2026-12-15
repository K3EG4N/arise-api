using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using MediatR;
namespace Arise.Application.Features.Users.Query.Paged
{
    public class GetPagedUsersQuery : BaseFilter, IRequest<Result<PagedResult<GetPagedUsersResponse>>> 
    {
        public bool? HasEmployee { get; set; }
    }
}
