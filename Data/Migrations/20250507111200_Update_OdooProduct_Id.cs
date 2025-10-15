using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_OdooProduct_Id : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OdooId",
                table: "OdooProduct");

            migrationBuilder.AddColumn<int>(
                name: "OdooProductId",
                table: "OdooProduct",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OdooProductId",
                table: "OdooProduct");

            migrationBuilder.AddColumn<int>(
                name: "OdooId",
                table: "OdooProduct",
                type: "integer",
                nullable: true);
        }
    }
}
