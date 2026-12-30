using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProjectTracker.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261230051905_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Projects",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Owner = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                EndDate = table.Column<DateOnly>(type: "date", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Projects", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Tasks",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ProjectId = table.Column<int>(type: "int", nullable: false),
                Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                Owner = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                DueDate = table.Column<DateOnly>(type: "date", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tasks", x => x.Id);
                table.ForeignKey(
                    name: "FK_Tasks_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Projects",
            columns: new[] { "Id", "EndDate", "Name", "Owner", "StartDate" },
            values: new object[,]
            {
                { 1, new DateOnly(2027, 2, 28), "Customer Portal Revamp", "Priya", new DateOnly(2026, 10, 1) },
                { 2, new DateOnly(2027, 1, 31), "Data Platform Migration", "Rahul", new DateOnly(2026, 9, 15) },
                { 3, new DateOnly(2027, 4, 30), "Mobile App v2", "Meera", new DateOnly(2026, 11, 1) }
            });

        migrationBuilder.InsertData(
            table: "Tasks",
            columns: new[] { "Id", "DueDate", "Owner", "ProjectId", "Status", "Title" },
            values: new object[,]
            {
                { 1, new DateOnly(2026, 11, 20), "Sana", 1, "Done", "Design login page" },
                { 2, new DateOnly(2026, 11, 28), "Priya", 1, "InProgress", "Integrate payment API" },
                { 3, new DateOnly(2026, 12, 5), "Kiran", 1, "NotStarted", "Accessibility review" },
                { 4, new DateOnly(2027, 1, 15), "Rahul", 1, "NotStarted", "Load testing" },
                { 5, new DateOnly(2026, 10, 30), "Rahul", 2, "Done", "Schema mapping" },
                { 6, new DateOnly(2026, 11, 25), "Kiran", 2, "Blocked", "Migrate customer tables" },
                { 7, new DateOnly(2026, 12, 3), "Sana", 2, "InProgress", "Reconciliation scripts" },
                { 8, new DateOnly(2027, 1, 10), "Rahul", 2, "NotStarted", "Cut-over plan" },
                { 9, new DateOnly(2026, 11, 15), "Meera", 3, "Done", "UX wireframes" },
                { 10, new DateOnly(2027, 1, 20), "Priya", 3, "InProgress", "Push notifications" },
                { 11, new DateOnly(2027, 2, 10), "Sana", 3, "NotStarted", "Offline mode spike" },
                { 12, new DateOnly(2027, 3, 1), "Meera", 3, "NotStarted", "App store listing" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Tasks_Owner",
            table: "Tasks",
            column: "Owner");

        migrationBuilder.CreateIndex(
            name: "IX_Tasks_ProjectId",
            table: "Tasks",
            column: "ProjectId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Tasks");

        migrationBuilder.DropTable(
            name: "Projects");
    }
}
