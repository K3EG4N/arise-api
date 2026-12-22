using Arise.Domain.Common;

namespace Arise.Domain.Entities
{
    public class Area: BaseEntity
    {
        public Guid AreaId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Guid DepartmentId { get; set; }
        public Department Department { get; set; } = null!;
    }
}
