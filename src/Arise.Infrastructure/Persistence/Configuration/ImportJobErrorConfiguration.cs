using Arise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arise.Infrastructure.Persistence.Configuration
{
    public class ImportJobErrorConfiguration : IEntityTypeConfiguration<ImportJobError>
    {
        public void Configure(EntityTypeBuilder<ImportJobError> builder)
        {
            builder.ToTable("importJobErrors", schema: "job");

            builder.Property(x => x.ColumnName).HasMaxLength(100);
            builder.Property(x => x.Message).HasMaxLength(500);

            builder.HasOne(x => x.ImportJob)
                   .WithMany(x => x.Errors)
                   .HasForeignKey(x => x.ImportJobId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
