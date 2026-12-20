using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Employees.Commands.Create
{
    public class CreateEmployeeCommand : IRequest<Result>
    {
        public string Dni { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string? MiddleName { get; set; }
        public string PaternalLastName { get; set; } = null!;
        public string? MaternalLastName { get; set; }
        public Gender Gender { get; set; }
        public DateOnly BirthDate { get; set; }
        public Guid PositionId { get; set; }
        public Guid CountryId { get; set; }
        public Guid? PhoneCountryId { get; set; }
        public string? Phone { get; set; }
        public DateOnly HireDate { get; set; }
        public DateOnly? TerminationDate { get; set; }
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public Guid RoleId { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid AreaId { get; set; }
        public Guid? SupervisorId { get; set; }
        public FileUpload? Photo { get; set; }
    }
}
