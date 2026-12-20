using Arise.Domain.Constants;
using Arise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arise.Infrastructure.Persistence.Configuration
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("roles", schema: "usr");

            builder.HasKey(x => x.RoleId);

            builder.HasData(
                new Role
                {
                    RoleId = Guid.Parse("8D205BCA-DBF2-4F86-BA5E-1D1E1AB718A5"),
                    Code = ROLE_CODES.ADMIN,
                    Name = "Admin",
                },
                new Role
                {
                    RoleId = Guid.Parse("3344EF77-BA02-442E-8F3D-B61D8C8024B6"),
                    Code = ROLE_CODES.USER,
                    Name = "Usuario",
                },
                new Role
                {
                    RoleId = Guid.Parse("200C0177-83F7-4488-AFAE-DC1950C63CFD"),
                    Code = ROLE_CODES.SUPERVISOR,
                    Name = "Supervisor",
                }
            );
        }
    }
}
