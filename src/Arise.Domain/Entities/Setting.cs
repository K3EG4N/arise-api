using Arise.Domain.Common;

namespace Arise.Domain.Entities
{
    public class Setting : BaseEntity
    {
        public Guid SettingId { get; set; }
        public Guid SettingCategoryId { get; set; }
        public SettingCategory SettingCategory { get; set; } = null!;
        public string Key { get; set; } = null!;
        public string Value { get; set; } = null!;
    }
}
