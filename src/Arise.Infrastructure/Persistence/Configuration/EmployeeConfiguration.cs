using Arise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arise.Infrastructure.Persistence.Configuration
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("employees", schema: "emp");

            builder.Property(e => e.FirstName).HasMaxLength(100);
            builder.Property(e => e.MiddleName).HasMaxLength(100);
            builder.Property(e => e.PaternalLastName).HasMaxLength(100);
            builder.Property(e => e.MaternalLastName).HasMaxLength(100);
            builder.Property(e => e.Dni).HasMaxLength(20);
            builder.Property(e => e.Code).HasMaxLength(20);
            builder.Property(e => e.Phone).HasMaxLength(20);
            builder.Property(e => e.Photo).HasMaxLength(500);

            builder.HasIndex(e => e.BirthDate);
            builder.HasIndex(e => e.Dni).IsUnique().HasFilter("[DeletedAt] IS NULL");
            builder.HasIndex(e => e.Code).IsUnique();

            builder.HasOne(e => e.User)
                   .WithMany()
                   .HasForeignKey(e => e.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                   .WithMany()
                   .HasForeignKey(e => e.StatusId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
