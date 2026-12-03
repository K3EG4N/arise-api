using Arise.Domain.Common;

namespace Arise.Domain.Entities
{
    public class TeamLeader : BaseEntity
    {
        public Guid TeamLeaderId { get; set; }
        public Guid TeamId { get; set; }
        public Team Team { get; set; } = null!;
        public Guid EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;
        public TeamLeaderType Type { get; set; } = TeamLeaderType.Titular;
        public string? Reason { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly? ValidTo { get; set; }
    }

    public enum TeamLeaderType
    {
        Titular = 1,
        Interim = 2
    }
}
