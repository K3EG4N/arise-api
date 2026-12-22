namespace Arise.Application.Features.TeamMembers.Query.Paged
{
    public class GetPagedTeamMembersResponse
    {
        public Guid TeamMemberId { get; set; }
        public string Name { get; set; } = null!;
        public string Dni { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string? Photo { get; set; }
        public string Position { get; set; } = null!;
        public string StartDate { get; set; } = null!;
        public string EndDate { get; set; } = null!;
    }
}
