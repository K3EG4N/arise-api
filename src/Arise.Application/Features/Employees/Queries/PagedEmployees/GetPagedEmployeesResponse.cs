using Arise.Domain.Entities;

namespace Arise.Application.Features.Employees.Queries.PagedEmployees
{
    public class GetPagedEmployeesResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Dni { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Photo { get; set; }
        public string Position { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public string HireDate { get; set; } = string.Empty;
        public string BirthDate { get; set; } = string.Empty;
        public string? TerminationDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string StatusCode { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Country { get; set; } = string.Empty;
        public string? Username { get; set; }
    }
}
