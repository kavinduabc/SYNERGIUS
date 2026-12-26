
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Synergius.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            // Create Departments table
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<Guid>(
                        type: "char(36)",
                        nullable: false),

                    CompanyId = table.Column<Guid>(
                        type: "char(36)",
                        nullable: false),

                    BranchId = table.Column<Guid>(
                        type: "char(36)",
                        nullable: false),

                    ParentDepartmentId = table.Column<Guid>(
                        type: "char(36)",
                        nullable: false),

                    ManagerEmployeeId = table.Column<Guid>(
                        type: "char(36)",
                        nullable: false),

                    Code = table.Column<string>(
                        type: "longtext",
                        nullable: false),

                    Name = table.Column<string>(
                        type: "longtext",
                        nullable: false),

                    CreatedAt = table.Column<DateTime>(
                        type: "datetime(6)",
                        nullable: false),

                    CreatedBy = table.Column<Guid>(
                        type: "char(36)",
                        nullable: true),

                    UpdatedAt = table.Column<DateTime>(
                        type: "datetime(6)",
                        nullable: true),

                    UpdatedBy = table.Column<Guid>(
                        type: "char(36)",
                        nullable: true),

                    IsActive = table.Column<bool>(
                        type: "tinyint(1)",
                        nullable: false),

                    IsDeleted = table.Column<bool>(
                        type: "tinyint(1)",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            // Create Employees table
            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<Guid>(
                        type: "char(36)",
                        nullable: false),

                    CompanyId = table.Column<Guid>(
                        type: "char(36)",
                        nullable: false),

                    DepartmentId = table.Column<Guid>(
                        type: "char(36)",
                        nullable: false),

                    BranchId = table.Column<Guid>(
                        type: "char(36)",
                        nullable: false),

                    TeamId = table.Column<Guid>(
                        type: "char(36)",
                        nullable: false),

                    ManagerId = table.Column<Guid>(
                        type: "char(36)",
                        nullable: false),

                    UserId = table.Column<Guid>(
                        type: "char(36)",
                        nullable: false),

                    EmployeeNo = table.Column<string>(
                        type: "longtext",
                        nullable: false),

                    FirstName = table.Column<string>(
                        type: "longtext",
                        nullable: false),

                    LastName = table.Column<string>(
                        type: "longtext",
                        nullable: false),

                    Email = table.Column<string>(
                        type: "longtext",
                        nullable: false),

                    JobTitle = table.Column<string>(
                        type: "longtext",
                        nullable: false),

                    Phone = table.Column<string>(
                        type: "longtext",
                        nullable: false),

                    HireDate = table.Column<DateOnly>(
                        type: "date",
                        nullable: false),

                    CreatedAt = table.Column<DateTime>(
                        type: "datetime(6)",
                        nullable: false),

                    CreatedBy = table.Column<Guid>(
                        type: "char(36)",
                        nullable: true),

                    UpdatedAt = table.Column<DateTime>(
                        type: "datetime(6)",
                        nullable: true),

                    UpdatedBy = table.Column<Guid>(
                        type: "char(36)",
                        nullable: true),

                    IsActive = table.Column<bool>(
                        type: "tinyint(1)",
                        nullable: false),

                    IsDeleted = table.Column<bool>(
                        type: "tinyint(1)",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            // Create Teams table
            migrationBuilder.CreateTable(
                name: "Teams",
                columns: table => new
                {
                    Id = table.Column<Guid>(
                        type: "char(36)",
                        nullable: false),

                    DepartmentId = table.Column<Guid>(
                        type: "char(36)",
                        nullable: false),

                    LeadEmployeeId = table.Column<Guid>(
                        type: "char(36)",
                        nullable: false),

                    Name = table.Column<string>(
                        type: "longtext",
                        nullable: false),

                    CreatedAt = table.Column<DateTime>(
                        type: "datetime(6)",
                        nullable: false),

                    CreatedBy = table.Column<Guid>(
                        type: "char(36)",
                        nullable: true),

                    UpdatedAt = table.Column<DateTime>(
                        type: "datetime(6)",
                        nullable: true),

                    UpdatedBy = table.Column<Guid>(
                        type: "char(36)",
                        nullable: true),

                    IsActive = table.Column<bool>(
                        type: "tinyint(1)",
                        nullable: false),

                    IsDeleted = table.Column<bool>(
                        type: "tinyint(1)",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teams", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Teams");
        }
    }
}
