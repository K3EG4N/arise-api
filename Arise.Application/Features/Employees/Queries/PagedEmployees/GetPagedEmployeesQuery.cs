using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Employees.Queries.PagedEmployees
{
    public class GetPagedEmployeesQuery : BaseFilter, IRequest<Result<PagedResult<GetPagedEmployeesResponse>>> { }
}
