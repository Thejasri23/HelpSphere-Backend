using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HelpSphere.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketClosedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ClosedAt",
                table: "Tickets",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClosedAt",
                table: "Tickets");
        }
    }
}
