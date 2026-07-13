using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RSVP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTemplatePrices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Prices_En",
                table: "Templates",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Prices_Hy",
                table: "Templates",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Prices_Ka",
                table: "Templates",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Prices_Ru",
                table: "Templates",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Prices_En",
                table: "Templates");

            migrationBuilder.DropColumn(
                name: "Prices_Hy",
                table: "Templates");

            migrationBuilder.DropColumn(
                name: "Prices_Ka",
                table: "Templates");

            migrationBuilder.DropColumn(
                name: "Prices_Ru",
                table: "Templates");
        }
    }
}
