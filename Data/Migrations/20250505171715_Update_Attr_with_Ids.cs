using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_Attr_with_Ids : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OdooProductAttributeOdooValueId",
                table: "ProductAttributeValues",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OdooProductAttributeValueId",
                table: "ProductAttributeValues",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OdooProductAttributeId",
                table: "ProductAttributes",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OdooProductAttributeOdooId",
                table: "ProductAttributes",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VariantId",
                table: "ProductAttributeCombinations",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OdooProductAttributeOdooValueId",
                table: "PredefinedProductAttributeValues",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OdooProductAttributeValueId",
                table: "PredefinedProductAttributeValues",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OdooProductAttributeOdooValueId",
                table: "ProductAttributeValues");

            migrationBuilder.DropColumn(
                name: "OdooProductAttributeValueId",
                table: "ProductAttributeValues");

            migrationBuilder.DropColumn(
                name: "OdooProductAttributeId",
                table: "ProductAttributes");

            migrationBuilder.DropColumn(
                name: "OdooProductAttributeOdooId",
                table: "ProductAttributes");

            migrationBuilder.DropColumn(
                name: "VariantId",
                table: "ProductAttributeCombinations");

            migrationBuilder.DropColumn(
                name: "OdooProductAttributeOdooValueId",
                table: "PredefinedProductAttributeValues");

            migrationBuilder.DropColumn(
                name: "OdooProductAttributeValueId",
                table: "PredefinedProductAttributeValues");
        }
    }
}
