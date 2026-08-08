using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HelpDesk.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RaisedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Tickets",
                columns: new[] { "Id", "CreatedDate", "Description", "Priority", "RaisedBy", "Status", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 8, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Need remote access VPN credentials for working from home.", "High", "John Doe", "Open", "VPN Access Request" },
                    { 2, new DateTime(2026, 8, 3, 14, 30, 0, 0, DateTimeKind.Utc), "Visual Studio Professional license expired today.", "Medium", "Alice Smith", "In Progress", "Software License Renewal" },
                    { 3, new DateTime(2026, 8, 5, 9, 15, 0, 0, DateTimeKind.Utc), "Secondary display flickers intermittently when using HDMI.", "Low", "Robert Johnson", "Closed", "Monitor Flicker Issue" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tickets");
        }
    }
}
