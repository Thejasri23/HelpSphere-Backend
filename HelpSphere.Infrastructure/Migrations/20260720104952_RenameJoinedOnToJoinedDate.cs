using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HelpSphere.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameJoinedOnToJoinedDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JoinedOn",
                table: "AgentProfiles");

            migrationBuilder.AddColumn<DateTime>(
                name: "JoinedDate",
                table: "AgentProfiles",
                type: "date",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JoinedDate",
                table: "AgentProfiles");

            migrationBuilder.AddColumn<DateTime>(
                name: "JoinedOn",
                table: "AgentProfiles",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
