using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Add_ArabicName_To_Odoo_Models : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ArName",
                table: "OdooShippingMethod",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ArName",
                table: "OdooProductAttributeValue",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ArName",
                table: "OdooProductAttribute",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ArName",
                table: "OdooProduct",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ArName",
                table: "OdooCategory",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArName",
                table: "OdooShippingMethod");

            migrationBuilder.DropColumn(
                name: "ArName",
                table: "OdooProductAttributeValue");

            migrationBuilder.DropColumn(
                name: "ArName",
                table: "OdooProductAttribute");

            migrationBuilder.DropColumn(
                name: "ArName",
                table: "OdooProduct");

            migrationBuilder.DropColumn(
                name: "ArName",
                table: "OdooCategory");
        }
    }
}
