using Arise.Domain.Common;

namespace Arise.Domain.Entities
{
    public class Position : BaseEntity
    {
        public Guid PositionId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsLeadership { get; set; }
        public Guid AreaId { get; set; } 
        public Area Area { get; set; } = null!;
    }
}
