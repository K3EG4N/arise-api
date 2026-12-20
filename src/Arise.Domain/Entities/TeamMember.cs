using Arise.Domain.Common;

namespace Arise.Domain.Entities
{
    public class TeamMember : BaseEntity
    {
        public Guid TeamMemberId { get; set; }
        public Guid TeamId { get; set; }
        public Team Team { get; set; } = null!;
        public Guid EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;
        public DateOnly ValidFrom { get; set; }
        public DateOnly? ValidTo { get; set; }
    }
}
