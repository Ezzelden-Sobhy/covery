using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class updateUserForIntegrate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOnUtc",
                table: "UserOTPs",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Deleted",
                table: "UserOTPs",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "UserOTPs",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Hidden",
                table: "UserOTPs",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOnUtc",
                table: "UserOTPs",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "FirstTimeLogin",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsMigrated",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedOnUtc",
                table: "UserOTPs");

            migrationBuilder.DropColumn(
                name: "Deleted",
                table: "UserOTPs");

            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "UserOTPs");

            migrationBuilder.DropColumn(
                name: "Hidden",
                table: "UserOTPs");

            migrationBuilder.DropColumn(
                name: "UpdatedOnUtc",
                table: "UserOTPs");

            migrationBuilder.DropColumn(
                name: "FirstTimeLogin",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "IsMigrated",
                table: "AspNetUsers");
        }
    }
}
