using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCombineIdInCart : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductAttributeCombinationId",
                table: "CartItems",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductAttributeCombinationId",
                table: "CartItems",
                column: "ProductAttributeCombinationId");

            migrationBuilder.AddForeignKey(
                name: "FK_CartItems_ProductAttributeCombinations_ProductAttributeComb~",
                table: "CartItems",
                column: "ProductAttributeCombinationId",
                principalTable: "ProductAttributeCombinations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CartItems_ProductAttributeCombinations_ProductAttributeComb~",
                table: "CartItems");

            migrationBuilder.DropIndex(
                name: "IX_CartItems_ProductAttributeCombinationId",
                table: "CartItems");

            migrationBuilder.DropColumn(
                name: "ProductAttributeCombinationId",
                table: "CartItems");
        }
    }
}
