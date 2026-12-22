using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arise.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployeeStatisticsProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // EXEC: CREATE PROCEDURE debe ser la primera sentencia del lote (requerido por el script idempotente)
            migrationBuilder.Sql(@"EXEC(N'
CREATE OR ALTER PROCEDURE emp.sp_GetEmployeeStatistics
AS
BEGIN
    SET NOCOUNT ON;

    -- TOTAL EMPLOYEES
    SELECT
        COUNT(*) AS Total,
        COUNT(CASE WHEN es.Code = ''ACT'' THEN 1 END) AS Active,
        COUNT(CASE WHEN es.Code = ''PEN'' THEN 1 END) AS Pending,
        COUNT(CASE WHEN es.Code = ''INA'' THEN 1 END) AS Inactive
    FROM emp.employees e
    JOIN emp.employeeStatuses es
        ON e.StatusId = es.EmployeeStatusId
    WHERE e.DeletedAt IS NULL;

    -- GENDERS
    SELECT
        CAST(
            COUNT(CASE WHEN e.Gender = 1 THEN 1 END) * 100.0
            / COUNT(*)
            AS DECIMAL(5,2)
        ) AS Male,

        CAST(
            COUNT(CASE WHEN e.Gender = 0 THEN 1 END) * 100.0
            / COUNT(*)
            AS DECIMAL(5,2)
        ) AS Female
    FROM emp.employees e
    WHERE e.DeletedAt IS NULL;

    -- INCIDENTS
    SELECT
        WithoutUser,
        Expired,
        ExpiringSoon,
        WithoutUser + Expired + ExpiringSoon AS Total
    FROM (
        SELECT
            COUNT(CASE
                WHEN e.UserId IS NULL THEN 1
            END) AS WithoutUser,

            COUNT(CASE
                WHEN e.TerminationDate < CAST(GETDATE() AS DATE) THEN 1
            END) AS Expired,

            COUNT(CASE
                WHEN e.TerminationDate >= CAST(GETDATE() AS DATE)
                 AND e.TerminationDate <= DATEADD(DAY, 7, CAST(GETDATE() AS DATE))
                THEN 1
            END) AS ExpiringSoon
        FROM emp.employees e
        WHERE e.DeletedAt IS NULL
    ) x;
END
')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS emp.sp_GetEmployeeStatistics;");
        }
    }
}
