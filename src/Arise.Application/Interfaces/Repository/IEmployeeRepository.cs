using Arise.Application.DTOs.Employee.Arise.Application.Dtos.Employee;
using Arise.Domain.Entities;

namespace Arise.Application.Interfaces.Repository
{
    public interface IEmployeeRepository : IRepository<Employee>
    {
        Task<EmployeeStatisticsDTO> GetStatisticsAsync();

        Task<string> GenerateNextCodeAsync(CancellationToken ct = default);
    }
}
