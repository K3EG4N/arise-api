using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Departments.Query.Options
{
    public class GetDepartmentOptionsQuery : IRequest<Result<List<SelectOptions>>> { }
}
