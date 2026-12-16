using Arise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arise.Infrastructure.Persistence.Configuration
{
    public class SettingConfiguration : IEntityTypeConfiguration<Setting>
    {
        public void Configure(EntityTypeBuilder<Setting> builder)
        {
            builder.ToTable("settings", schema: "cfg");

            builder.Property(s => s.Key).HasMaxLength(100);

            builder.HasOne(s => s.SettingCategory)
                   .WithMany()
                   .HasForeignKey(s => s.SettingCategoryId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
