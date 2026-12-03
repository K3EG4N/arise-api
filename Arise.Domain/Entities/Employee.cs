
using Arise.Domain.Common;

namespace Arise.Domain.Entities
{
    public class Employee : BaseEntity
    {
        public Guid EmployeeId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string? MiddleName { get; set; }

        public string PaternalLastName { get; set; } = string.Empty;

        public string? MaternalLastName { get; set; }

        public DateOnly HireDate { get; set; }
        
        public DateOnly? TerminationDate { get; set; }

        public DateOnly BirthDate { get; set; }

        public string? Photo { get; set; }

        public Guid? UserId { get; set; }

        public User? User { get; set; }

        public string Dni { get; set; } = string.Empty;

        public Gender Gender { get; set; } = Gender.Male;

        public string Code { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public Guid StatusId { get; set; }

        public EmployeeStatus Status { get; set; } = null!;

        public Guid? PositionId { get; set; }
        
        public Position Position { get; set; } = null!;

        public Guid CountryId { get; set; }
        
        public Country Country { get; set; } = null!;
    }

    public enum Gender
    {
        Male,
        Female,
        Other
    }
}
