using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_Attr_Remove_OdoId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OdooProductAttributeId",
                table: "ProductAttributes");

            migrationBuilder.DropColumn(
                name: "OdooProductAttributeValueId",
                table: "PredefinedProductAttributeValues");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OdooProductAttributeId",
                table: "ProductAttributes",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OdooProductAttributeValueId",
                table: "PredefinedProductAttributeValues",
                type: "integer",
                nullable: true);
        }
    }
}
