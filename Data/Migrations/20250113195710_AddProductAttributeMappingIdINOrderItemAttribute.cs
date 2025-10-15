using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class AddProductAttributeMappingIdINOrderItemAttribute : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderItemAttributes_ProductAttributes_ProductAttributeId",
                table: "OrderItemAttributes");

            migrationBuilder.RenameColumn(
                name: "ProductAttributeId",
                table: "OrderItemAttributes",
                newName: "ProductAttributeMappingId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderItemAttributes_ProductAttributeId",
                table: "OrderItemAttributes",
                newName: "IX_OrderItemAttributes_ProductAttributeMappingId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItemAttributes_ProductAttributeMappings_ProductAttribu~",
                table: "OrderItemAttributes",
                column: "ProductAttributeMappingId",
                principalTable: "ProductAttributeMappings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderItemAttributes_ProductAttributeMappings_ProductAttribu~",
                table: "OrderItemAttributes");

            migrationBuilder.RenameColumn(
                name: "ProductAttributeMappingId",
                table: "OrderItemAttributes",
                newName: "ProductAttributeId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderItemAttributes_ProductAttributeMappingId",
                table: "OrderItemAttributes",
                newName: "IX_OrderItemAttributes_ProductAttributeId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItemAttributes_ProductAttributes_ProductAttributeId",
                table: "OrderItemAttributes",
                column: "ProductAttributeId",
                principalTable: "ProductAttributes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
