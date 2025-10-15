using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_ProductRating : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Star1",
                table: "ProductRating");

            migrationBuilder.DropColumn(
                name: "Star2",
                table: "ProductRating");

            migrationBuilder.DropColumn(
                name: "Star3",
                table: "ProductRating");

            migrationBuilder.DropColumn(
                name: "Star4",
                table: "ProductRating");

            migrationBuilder.DropColumn(
                name: "Star5",
                table: "ProductRating");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Star1",
                table: "ProductRating",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Star2",
                table: "ProductRating",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Star3",
                table: "ProductRating",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Star4",
                table: "ProductRating",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Star5",
                table: "ProductRating",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
