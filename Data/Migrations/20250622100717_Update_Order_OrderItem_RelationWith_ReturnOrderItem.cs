using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_Order_OrderItem_RelationWith_ReturnOrderItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "ReturnOrder",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "ReturnOrder",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Mobile",
                table: "ReturnOrder",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "OdooCreditNoteId",
                table: "ReturnOrder",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OdooOrderId",
                table: "ReturnOrder",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OdooReturnStatus",
                table: "ReturnOrder",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "ReturnOrder",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnOrderItem_OrderItemId",
                table: "ReturnOrderItem",
                column: "OrderItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReturnOrderItem_OrderItems_OrderItemId",
                table: "ReturnOrderItem",
                column: "OrderItemId",
                principalTable: "OrderItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReturnOrderItem_OrderItems_OrderItemId",
                table: "ReturnOrderItem");

            migrationBuilder.DropIndex(
                name: "IX_ReturnOrderItem_OrderItemId",
                table: "ReturnOrderItem");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "ReturnOrder");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "ReturnOrder");

            migrationBuilder.DropColumn(
                name: "Mobile",
                table: "ReturnOrder");

            migrationBuilder.DropColumn(
                name: "OdooCreditNoteId",
                table: "ReturnOrder");

            migrationBuilder.DropColumn(
                name: "OdooOrderId",
                table: "ReturnOrder");

            migrationBuilder.DropColumn(
                name: "OdooReturnStatus",
                table: "ReturnOrder");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "ReturnOrder");
        }
    }
}
