using Arise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arise.Infrastructure.Persistence.Configuration
{
    public class TeamLeaderConfiguration : IEntityTypeConfiguration<TeamLeader>
    {
        public void Configure(EntityTypeBuilder<TeamLeader> builder)
        {
            builder.ToTable("TeamLeaders", "emp", t =>
                t.HasCheckConstraint(
                    "CK_TeamLeaders_Dates",
                    "[ValidTo] IS NULL OR [ValidTo] >= [ValidFrom]"));

            builder.HasKey(x => x.TeamLeaderId);

            builder.Property(x => x.Type)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.Reason)
                .HasMaxLength(200);

            builder.HasOne(x => x.Team)
                .WithMany()
                .HasForeignKey(x => x.TeamId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Employee)
                .WithMany()
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            //builder.HasIndex(x => new { x.TeamId, x.Type })
            //    .IsUnique()
            //    .HasFilter("[ValidTo] IS NULL AND [DeletedAt] IS NULL")
            //    .HasDatabaseName("UX_TeamLeaders_Team_Type_Active");

            builder.HasIndex(x => x.EmployeeId);
        }
    }
}
