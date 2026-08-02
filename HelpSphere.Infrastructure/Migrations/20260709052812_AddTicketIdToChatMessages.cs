using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HelpSphere.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketIdToChatMessages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TicketId",
                table: "ChatMessages",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TicketId",
                table: "ChatMessages");
        }
    }
}
