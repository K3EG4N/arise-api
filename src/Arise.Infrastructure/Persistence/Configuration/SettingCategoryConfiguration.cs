using Arise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arise.Infrastructure.Persistence.Configuration
{
    public class SettingCategoryConfiguration : IEntityTypeConfiguration<SettingCategory>
    {
        public void Configure(EntityTypeBuilder<SettingCategory> builder)
        {
            builder.ToTable("settingCategories", schema: "cfg");

            builder.Property(s => s.Name).HasMaxLength(100);
            builder.Property(s => s.Code).HasMaxLength(20);
        }
    }
}
