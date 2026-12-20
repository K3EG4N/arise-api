using Arise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arise.Infrastructure.Persistence.Configuration
{
    public class TeamConfiguration : IEntityTypeConfiguration<Team>
    {
        public void Configure(EntityTypeBuilder<Team> builder)
        {
            builder.ToTable("Teams", "emp");

            builder.HasKey(x => x.TeamId);

            builder.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.HasIndex(x => x.Name)
                .IsUnique()
                .HasFilter("[DeletedAt] IS NULL");

            builder.HasOne(x => x.ParentTeam)
            .WithMany()
            .HasForeignKey(x => x.ParentTeamId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.ParentTeamId);
        }
    }
}
