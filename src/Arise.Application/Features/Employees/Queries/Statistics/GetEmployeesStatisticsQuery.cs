using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Employees.Queries.Statistics
{
    public class GetEmployeesStatisticsQuery : IRequest<Result<GetEmployeeStatisticsResponse>> { }
}
