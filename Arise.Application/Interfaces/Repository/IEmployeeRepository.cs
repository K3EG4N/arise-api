using Arise.Application.DTOs.Employee.Arise.Application.Dtos.Employee;

namespace Arise.Application.Interfaces.Repository
{
    public interface IEmployeeRepository
    {
        Task<EmployeeStatisticsDTO> GetStatisticsAsync();
    }
}
