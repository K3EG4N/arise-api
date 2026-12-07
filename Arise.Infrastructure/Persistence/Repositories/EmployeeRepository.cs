using Arise.Application.DTOs.Employee.Arise.Application.Dtos.Employee;
using Arise.Application.Interfaces.Repository;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Arise.Infrastructure.Persistence.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AriseDbContext _context;

        public EmployeeRepository(AriseDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateNextCodeAsync(CancellationToken ct = default)
        {
            const string prefix = "EMP";

            var lastCode = await _context.Employees
                .Where(e => e.Code.StartsWith(prefix))
                .OrderByDescending(e => e.Code.Length)
                .ThenByDescending(e => e.Code)
                .Select(e => e.Code)
                .FirstOrDefaultAsync(ct);

            var nextNumber = lastCode is not null && int.TryParse(lastCode[prefix.Length..], out var last)
                ? last + 1
                : 1;

            return $"{prefix}{nextNumber:D3}";
        }

        public async Task<EmployeeStatisticsDTO> GetStatisticsAsync()
        {
            var connection = _context.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            await using var command = connection.CreateCommand();
            command.CommandText = "emp.sp_GetEmployeeStatistics";
            command.CommandType = CommandType.StoredProcedure;

            await using var reader = await command.ExecuteReaderAsync();

            var dto = new EmployeeStatisticsDTO();

            if (await reader.ReadAsync())
            {
                dto.Counts = new EmployeeCountsDto
                {
                    Total = reader.GetInt32(reader.GetOrdinal("Total")),
                    Active = reader.GetInt32(reader.GetOrdinal("Active")),
                    Pending = reader.GetInt32(reader.GetOrdinal("Pending")),
                    Inactive = reader.GetInt32(reader.GetOrdinal("Inactive"))
                };
            }

            await reader.NextResultAsync();
            if (await reader.ReadAsync())
            {
                dto.Genders = new GenderCountsDto
                {
                    Male = reader.GetDecimal(reader.GetOrdinal("Male")),
                    Female = reader.GetDecimal(reader.GetOrdinal("Female"))
                };
            }

            await reader.NextResultAsync();
            if (await reader.ReadAsync())
            {
                dto.Incidents = new IncidentCountsDto
                {
                    WithoutUser = reader.GetInt32(reader.GetOrdinal("WithoutUser")),
                    Expired = reader.GetInt32(reader.GetOrdinal("Expired")),
                    ExpiringSoon = reader.GetInt32(reader.GetOrdinal("ExpiringSoon")),
                    Total = reader.GetInt32(reader.GetOrdinal("Total"))
                };
            }

            return dto;
        }
    }
}
