namespace Arise.Application.DTOs.Team
{
    public class TeamPagedDataDTO
    {
        public IReadOnlyList<TeamDetailsDTO> Items { get; set; } = [];
        public int Total { get; set; }
    }

    public class TeamDetailsDTO
    {
        public Guid TeamId { get; set; }
        public string Name { get; set; } = string.Empty;
        public TeamLeaderDetailsDTO? Leader { get; set; }
        public List<TeamMemberDetailsDTO> Members { get; set; } = [];
    }

    public class TeamLeaderDetailsDTO
    {
        public Guid TeamLeaderId { get; set; }
        public Guid EmployeeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Photo { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly? ValidTo { get; set; }
    }

    public class TeamMemberDetailsDTO
    {
        public Guid TeamMemberId { get; set; }
        public Guid EmployeeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Photo { get; set; }
    }
}
