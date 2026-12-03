using Arise.Domain.Common;

namespace Arise.Domain.Entities
{
    public class Team : BaseEntity
    {
        public Guid TeamId { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid? ParentTeamId { get; set; }
        public Team? ParentTeam { get; set; }
    }
}
