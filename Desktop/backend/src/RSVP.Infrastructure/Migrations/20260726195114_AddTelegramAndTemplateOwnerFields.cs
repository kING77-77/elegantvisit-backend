using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RSVP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTelegramAndTemplateOwnerFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AdminId",
                table: "Templates",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GuestCount",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsAttending",
                table: "Orders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Templates_AdminId",
                table: "Templates",
                column: "AdminId");

            migrationBuilder.AddForeignKey(
                name: "FK_Templates_Admins_AdminId",
                table: "Templates",
                column: "AdminId",
                principalTable: "Admins",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Templates_Admins_AdminId",
                table: "Templates");

            migrationBuilder.DropIndex(
                name: "IX_Templates_AdminId",
                table: "Templates");

            migrationBuilder.DropColumn(
                name: "AdminId",
                table: "Templates");

            migrationBuilder.DropColumn(
                name: "GuestCount",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "IsAttending",
                table: "Orders");
        }
    }
}
