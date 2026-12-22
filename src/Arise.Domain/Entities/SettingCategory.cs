using Arise.Domain.Common;

namespace Arise.Domain.Entities
{
    public class SettingCategory : BaseEntity
    {
        public Guid SettingCategoryId { get; set; }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string? Description { get; set; }
    }
}
