using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Employees.Queries.Statistics
{
    public class GetEmployeesStatisticsQueryHandler : IRequestHandler<GetEmployeesStatisticsQuery, Result<GetEmployeeStatisticsResponse>>
    {
        private readonly IEmployeeRepository _employeeRepository;

        public GetEmployeesStatisticsQueryHandler(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<Result<GetEmployeeStatisticsResponse>> Handle(GetEmployeesStatisticsQuery request, CancellationToken cancellationToken)
        {
            var statistics = await _employeeRepository.GetStatisticsAsync();

            return Result<GetEmployeeStatisticsResponse>.Success(new GetEmployeeStatisticsResponse()
            {
                Counts = new()
                {
                    Active = statistics.Counts.Active,
                    Inactive = statistics.Counts.Inactive,
                    Pending = statistics.Counts.Pending,
                    Total = statistics.Counts.Total,
                },
                Genders = new()
                {
                    Male = statistics.Genders.Male,
                    Female = statistics.Genders.Female,
                },
                Incidents = new()
                {
                    WithoutUser = statistics.Incidents.WithoutUser,
                    Expired = statistics.Incidents.Expired,
                    ExpiringSoon = statistics.Incidents.ExpiringSoon,
                    Total = statistics.Incidents.Total,
                }
            });
        }
    }
}
