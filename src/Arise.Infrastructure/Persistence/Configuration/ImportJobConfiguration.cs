using Arise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arise.Infrastructure.Persistence.Configuration
{
    public class ImportJobConfiguration : IEntityTypeConfiguration<ImportJob>
    {
        public void Configure(EntityTypeBuilder<ImportJob> builder)
        {
            builder.ToTable("importJobs", schema: "job");

            builder.Property(x => x.FileName).HasMaxLength(255);
            builder.Property(x => x.BlobPath).HasMaxLength(500);
            builder.Property(x => x.Message).HasMaxLength(500);
            builder.Property(x => x.Type).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);

            builder.HasOne(x => x.RequestedByUser)
                   .WithMany()
                   .HasForeignKey(x => x.RequestedBy)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
