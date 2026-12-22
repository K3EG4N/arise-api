using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Departments.Query.PagedDepartments
{
    public class GetPagedDepartmentsQuery : BaseFilter, IRequest<Result<PagedResult<GetPagedDepartmentsResponse>>> { }
}
