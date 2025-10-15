using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymobConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PaymobApiKey",
                table: "Configuration",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PaymobApplePayIntegrationId",
                table: "Configuration",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PaymobCardIntegrationId",
                table: "Configuration",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PaymobCashIntegrationId",
                table: "Configuration",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PaymobExpiration",
                table: "Configuration",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PaymobHMAC",
                table: "Configuration",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PaymobMobileWalletIntegrationId",
                table: "Configuration",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PaymobPublicKey",
                table: "Configuration",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymobSecretKey",
                table: "Configuration",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PaymobVaLUIntegrationId",
                table: "Configuration",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymobApiKey",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "PaymobApplePayIntegrationId",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "PaymobCardIntegrationId",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "PaymobCashIntegrationId",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "PaymobExpiration",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "PaymobHMAC",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "PaymobMobileWalletIntegrationId",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "PaymobPublicKey",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "PaymobSecretKey",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "PaymobVaLUIntegrationId",
                table: "Configuration");
        }
    }
}
