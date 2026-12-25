using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arise.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddImportJobErrors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Errors",
                schema: "job",
                table: "importJobs");

            migrationBuilder.CreateTable(
                name: "importJobErrors",
                schema: "job",
                columns: table => new
                {
                    ImportJobErrorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImportJobId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RowNumber = table.Column<int>(type: "int", nullable: false),
                    ColumnName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_importJobErrors", x => x.ImportJobErrorId);
                    table.ForeignKey(
                        name: "FK_importJobErrors_importJobs_ImportJobId",
                        column: x => x.ImportJobId,
                        principalSchema: "job",
                        principalTable: "importJobs",
                        principalColumn: "ImportJobId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_importJobErrors_ImportJobId",
                schema: "job",
                table: "importJobErrors",
                column: "ImportJobId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "importJobErrors",
                schema: "job");

            migrationBuilder.AddColumn<string>(
                name: "Errors",
                schema: "job",
                table: "importJobs",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
