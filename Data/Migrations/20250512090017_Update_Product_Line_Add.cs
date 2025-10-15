using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_Product_Line_Add : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ValueIds",
                table: "OdooProductVariantLine",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ValueName",
                table: "OdooProductVariantLine",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ValueIds",
                table: "OdooProductVariantLine");

            migrationBuilder.DropColumn(
                name: "ValueName",
                table: "OdooProductVariantLine");
        }
    }
}
