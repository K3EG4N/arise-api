using Arise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arise.Infrastructure.Persistence.Configuration
{
    public class PositionConfiguration : IEntityTypeConfiguration<Position>
    {
        public void Configure(EntityTypeBuilder<Position> builder)
        {
            builder.ToTable("Positions", schema: "emp");

            builder.HasKey(x => x.PositionId);

            builder.Property(x => x.IsLeadership)
                .HasDefaultValue(false);

            builder.HasOne(x => x.Area)
               .WithMany()
               .HasForeignKey(x => x.AreaId)
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
