using Arise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arise.Infrastructure.Persistence.Configuration
{
    public class TeamMemberConfiguration : IEntityTypeConfiguration<TeamMember>
    {
        public void Configure(EntityTypeBuilder<TeamMember> builder)
        {
            builder.ToTable("TeamMembers", "emp", t =>
                t.HasCheckConstraint(
                    "CK_TeamMembers_Dates",
                    "[ValidTo] IS NULL OR [ValidTo] >= [ValidFrom]"));

            builder.HasKey(x => x.TeamMemberId);

            builder.HasOne(x => x.Team)
                .WithMany()
                .HasForeignKey(x => x.TeamId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Employee)
                .WithMany()
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.EmployeeId)
                .IsUnique()
                .HasFilter("[ValidTo] IS NULL AND [DeletedAt] IS NULL")
                .HasDatabaseName("UX_TeamMembers_Employee_Active");

            builder.HasIndex(x => x.TeamId);
        }
    }
}
