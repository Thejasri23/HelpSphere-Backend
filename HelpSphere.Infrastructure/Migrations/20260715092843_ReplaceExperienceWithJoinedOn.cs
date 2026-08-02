using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HelpSphere.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceExperienceWithJoinedOn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "YearsOfExperience",
                table: "AgentProfiles");

            migrationBuilder.AddColumn<DateTime>(
                name: "JoinedOn",
                table: "AgentProfiles",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(2026, 7, 15));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JoinedOn",
                table: "AgentProfiles");

            migrationBuilder.AddColumn<int>(
                name: "YearsOfExperience",
                table: "AgentProfiles",
                type: "int",
                nullable: true);
        }
    }
}
