using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class VerifyUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "UserAddresses",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EnableVerification",
                table: "Configuration",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "MaxVerificationAttempts",
                table: "Configuration",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "SMSArTemplateToken",
                table: "Configuration",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SMSEnTemplateToken",
                table: "Configuration",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SMSEnvironment",
                table: "Configuration",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "SMSMisrPassword",
                table: "Configuration",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SMSMisrSender",
                table: "Configuration",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SMSMisrUsername",
                table: "Configuration",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SmsMisrBaseUrl",
                table: "Configuration",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VerificationAttemptPeriodHours",
                table: "Configuration",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "UserInfo_ConfirmedMobile",
                table: "AspNetUsers",
                type: "boolean",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "UserAddresses");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "EnableVerification",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "MaxVerificationAttempts",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "SMSArTemplateToken",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "SMSEnTemplateToken",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "SMSEnvironment",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "SMSMisrPassword",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "SMSMisrSender",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "SMSMisrUsername",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "SmsMisrBaseUrl",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "VerificationAttemptPeriodHours",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "UserInfo_ConfirmedMobile",
                table: "AspNetUsers");
        }
    }
}
