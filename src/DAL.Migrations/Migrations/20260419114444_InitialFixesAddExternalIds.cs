using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Madladelax.DAL.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class InitialFixesAddExternalIds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsLive",
                table: "BetSituations");

            migrationBuilder.AddColumn<string>(
                name: "ExternalId",
                table: "Tournaments",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExternalId",
                table: "Teams",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExternalId",
                table: "GameSessions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExternalId",
                table: "BetSessions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsLive",
                table: "BetSessions",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Tournaments_ExternalId",
                table: "Tournaments",
                column: "ExternalId",
                unique: true,
                filter: "\"ExternalId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Teams_ExternalId",
                table: "Teams",
                column: "ExternalId",
                unique: true,
                filter: "\"ExternalId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_GameSessions_ExternalId",
                table: "GameSessions",
                column: "ExternalId",
                unique: true,
                filter: "\"ExternalId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BetSessions_ExternalId",
                table: "BetSessions",
                column: "ExternalId",
                unique: true,
                filter: "\"ExternalId\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Tournaments_ExternalId",
                table: "Tournaments");

            migrationBuilder.DropIndex(
                name: "IX_Teams_ExternalId",
                table: "Teams");

            migrationBuilder.DropIndex(
                name: "IX_GameSessions_ExternalId",
                table: "GameSessions");

            migrationBuilder.DropIndex(
                name: "IX_BetSessions_ExternalId",
                table: "BetSessions");

            migrationBuilder.DropColumn(
                name: "ExternalId",
                table: "Tournaments");

            migrationBuilder.DropColumn(
                name: "ExternalId",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "ExternalId",
                table: "GameSessions");

            migrationBuilder.DropColumn(
                name: "ExternalId",
                table: "BetSessions");

            migrationBuilder.DropColumn(
                name: "IsLive",
                table: "BetSessions");

            migrationBuilder.AddColumn<bool>(
                name: "IsLive",
                table: "BetSituations",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
