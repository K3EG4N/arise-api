using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arise.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexesToEmployeeDniAndCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_employees_Code",
                schema: "emp",
                table: "employees",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_employees_Dni",
                schema: "emp",
                table: "employees",
                column: "Dni",
                unique: true,
                filter: "[DeletedAt] IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_employees_Code",
                schema: "emp",
                table: "employees");

            migrationBuilder.DropIndex(
                name: "IX_employees_Dni",
                schema: "emp",
                table: "employees");
        }
    }
}
