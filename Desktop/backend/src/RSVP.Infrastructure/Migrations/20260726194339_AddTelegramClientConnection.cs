using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RSVP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTelegramClientConnection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "TelegramChatId",
                table: "Admins",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TelegramConnectToken",
                table: "Admins",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TelegramConnectTokenExpiresAt",
                table: "Admins",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TelegramConnectedAt",
                table: "Admins",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TelegramUsername",
                table: "Admins",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Admins_TelegramConnectToken",
                table: "Admins",
                column: "TelegramConnectToken");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Admins_TelegramConnectToken",
                table: "Admins");

            migrationBuilder.DropColumn(
                name: "TelegramChatId",
                table: "Admins");

            migrationBuilder.DropColumn(
                name: "TelegramConnectToken",
                table: "Admins");

            migrationBuilder.DropColumn(
                name: "TelegramConnectTokenExpiresAt",
                table: "Admins");

            migrationBuilder.DropColumn(
                name: "TelegramConnectedAt",
                table: "Admins");

            migrationBuilder.DropColumn(
                name: "TelegramUsername",
                table: "Admins");
        }
    }
}
