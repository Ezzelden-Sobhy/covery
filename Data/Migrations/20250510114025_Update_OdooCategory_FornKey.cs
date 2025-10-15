using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_OdooCategory_FornKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OdooCategory_OdooCategory_ParentOdooCategoryId1",
                table: "OdooCategory");

            migrationBuilder.DropIndex(
                name: "IX_OdooCategory_ParentOdooCategoryId1",
                table: "OdooCategory");

            migrationBuilder.DropColumn(
                name: "ParentOdooCategoryId1",
                table: "OdooCategory");

            migrationBuilder.CreateIndex(
                name: "IX_OdooCategory_ParentOdooCategoryId",
                table: "OdooCategory",
                column: "ParentOdooCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_OdooCategory_OdooCategory_ParentOdooCategoryId",
                table: "OdooCategory",
                column: "ParentOdooCategoryId",
                principalTable: "OdooCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OdooCategory_OdooCategory_ParentOdooCategoryId",
                table: "OdooCategory");

            migrationBuilder.DropIndex(
                name: "IX_OdooCategory_ParentOdooCategoryId",
                table: "OdooCategory");

            migrationBuilder.AddColumn<int>(
                name: "ParentOdooCategoryId1",
                table: "OdooCategory",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OdooCategory_ParentOdooCategoryId1",
                table: "OdooCategory",
                column: "ParentOdooCategoryId1");

            migrationBuilder.AddForeignKey(
                name: "FK_OdooCategory_OdooCategory_ParentOdooCategoryId1",
                table: "OdooCategory",
                column: "ParentOdooCategoryId1",
                principalTable: "OdooCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
