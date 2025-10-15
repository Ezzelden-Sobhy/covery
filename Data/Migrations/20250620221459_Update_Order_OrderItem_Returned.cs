using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_Order_OrderItem_Returned : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ShopperComment",
                table: "ReturnOrder",
                newName: "Note");

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "ReturnOrderItem",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Returned",
                table: "OrderItems",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "ReturnOrderItem");

            migrationBuilder.DropColumn(
                name: "Returned",
                table: "OrderItems");

            migrationBuilder.RenameColumn(
                name: "Note",
                table: "ReturnOrder",
                newName: "ShopperComment");
        }
    }
}
