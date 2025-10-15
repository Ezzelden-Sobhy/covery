using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_Product_lines_RM : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ValueIds",
                table: "OdooProductVariantLine");

            migrationBuilder.DropColumn(
                name: "ValueName",
                table: "OdooProductVariantLine");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<List<int>>(
                name: "ValueIds",
                table: "OdooProductVariantLine",
                type: "integer[]",
                nullable: true);

            migrationBuilder.AddColumn<List<string>>(
                name: "ValueName",
                table: "OdooProductVariantLine",
                type: "text[]",
                nullable: true);
        }
    }
}
