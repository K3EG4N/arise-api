namespace Arise.Application.Features.Teams.Query.PagedTeams
{
    public class GetPagedTeamsResponse
    {
        public Guid TeamId { get; set; }
        public string Name { get; set; } = null!;
        public Guid TeamLeaderId { get; set; }
        public string LeaderName { get; set; } = null!;
        public string ValidFrom { get; set; } = null!;
        public string ValidTo { get; set; } = null!;
        public List<TeamMembersDTO> Members { get; set; } = [];
    }

    public class TeamMembersDTO
    {
        public Guid MemberId { get; set; }
        public string Name { get; set; } = null!;
        public string? Photo { get; set; }
    }
}
