using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arise.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPositionAndArea : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_employees_departments_DepartmentId",
                schema: "emp",
                table: "employees");

            migrationBuilder.RenameColumn(
                name: "DepartmentId",
                schema: "emp",
                table: "employees",
                newName: "PositionId");

            migrationBuilder.RenameIndex(
                name: "IX_employees_DepartmentId",
                schema: "emp",
                table: "employees",
                newName: "IX_employees_PositionId");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "HireDate",
                schema: "emp",
                table: "employees",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "BirthDate",
                schema: "emp",
                table: "employees",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<Guid>(
                name: "CountryId",
                schema: "emp",
                table: "employees",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateOnly>(
                name: "TerminationDate",
                schema: "emp",
                table: "employees",
                type: "date",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Areas",
                schema: "emp",
                columns: table => new
                {
                    AreaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Areas", x => x.AreaId);
                    table.ForeignKey(
                        name: "FK_Areas_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "emp",
                        principalTable: "departments",
                        principalColumn: "DepartmentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Positions",
                schema: "emp",
                columns: table => new
                {
                    PositionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AreaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Positions", x => x.PositionId);
                    table.ForeignKey(
                        name: "FK_Positions_Areas_AreaId",
                        column: x => x.AreaId,
                        principalSchema: "emp",
                        principalTable: "Areas",
                        principalColumn: "AreaId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_employees_CountryId",
                schema: "emp",
                table: "employees",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Areas_DepartmentId",
                schema: "emp",
                table: "Areas",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Positions_AreaId",
                schema: "emp",
                table: "Positions",
                column: "AreaId");

            migrationBuilder.AddForeignKey(
                name: "FK_employees_Countries_CountryId",
                schema: "emp",
                table: "employees",
                column: "CountryId",
                principalSchema: "emp",
                principalTable: "Countries",
                principalColumn: "CountryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_employees_Positions_PositionId",
                schema: "emp",
                table: "employees",
                column: "PositionId",
                principalSchema: "emp",
                principalTable: "Positions",
                principalColumn: "PositionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_employees_Countries_CountryId",
                schema: "emp",
                table: "employees");

            migrationBuilder.DropForeignKey(
                name: "FK_employees_Positions_PositionId",
                schema: "emp",
                table: "employees");

            migrationBuilder.DropTable(
                name: "Positions",
                schema: "emp");

            migrationBuilder.DropTable(
                name: "Areas",
                schema: "emp");

            migrationBuilder.DropIndex(
                name: "IX_employees_CountryId",
                schema: "emp",
                table: "employees");

            migrationBuilder.DropColumn(
                name: "CountryId",
                schema: "emp",
                table: "employees");

            migrationBuilder.DropColumn(
                name: "TerminationDate",
                schema: "emp",
                table: "employees");

            migrationBuilder.RenameColumn(
                name: "PositionId",
                schema: "emp",
                table: "employees",
                newName: "DepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_employees_PositionId",
                schema: "emp",
                table: "employees",
                newName: "IX_employees_DepartmentId");

            migrationBuilder.AlterColumn<DateTime>(
                name: "HireDate",
                schema: "emp",
                table: "employees",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<DateTime>(
                name: "BirthDate",
                schema: "emp",
                table: "employees",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AddForeignKey(
                name: "FK_employees_departments_DepartmentId",
                schema: "emp",
                table: "employees",
                column: "DepartmentId",
                principalSchema: "emp",
                principalTable: "departments",
                principalColumn: "DepartmentId");
        }
    }
}
