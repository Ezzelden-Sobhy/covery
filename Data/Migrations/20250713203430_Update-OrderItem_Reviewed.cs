using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOrderItem_Reviewed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductReviews_OrderItemId",
                table: "ProductReviews");

            migrationBuilder.DropColumn(
                name: "Reviewed",
                table: "OrderItems");

            migrationBuilder.AddColumn<bool>(
                name: "IsRejected",
                table: "ProductReviews",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_ProductReviews_OrderItemId",
                table: "ProductReviews",
                column: "OrderItemId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductReviews_OrderItemId",
                table: "ProductReviews");

            migrationBuilder.DropColumn(
                name: "IsRejected",
                table: "ProductReviews");

            migrationBuilder.AddColumn<bool>(
                name: "Reviewed",
                table: "OrderItems",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_ProductReviews_OrderItemId",
                table: "ProductReviews",
                column: "OrderItemId");
        }
    }
}
