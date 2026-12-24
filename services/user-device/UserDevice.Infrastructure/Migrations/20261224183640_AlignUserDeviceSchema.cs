using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserDevice.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AlignUserDeviceSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_device_otps_user-devices_UserDeviceId",
                table: "device_otps");

            migrationBuilder.Sql("DELETE FROM device_otps;");

            migrationBuilder.DropPrimaryKey(
                name: "PK_user-devices",
                table: "user-devices");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "device_otps");

            migrationBuilder.RenameTable(
                name: "user-devices",
                newName: "user_devices");

            migrationBuilder.RenameIndex(
                name: "IX_device_otps_UserDeviceId_IsUsed_ExpiredAt",
                table: "device_otps",
                newName: "ix_device_otps_device_used_expired");

            migrationBuilder.RenameIndex(
                name: "IX_device_otps_UserDeviceId",
                table: "device_otps",
                newName: "ix_device_otps_user_device_id");

            migrationBuilder.AlterColumn<bool>(
                name: "IsUsed",
                table: "device_otps",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ExpiredAt",
                table: "device_otps",
                type: "timestamptz",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "device_otps",
                type: "timestamptz",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<int>(
                name: "FailedAttempts",
                table: "device_otps",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsLocked",
                table: "device_otps",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "OtpHash",
                table: "device_otps",
                type: "varchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "VerifiedAt",
                table: "device_otps",
                type: "timestamptz",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "user_devices",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "Unknown",
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<bool>(
                name: "IsTrusted",
                table: "user_devices",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AddColumn<string>(
                name: "Browser",
                table: "user_devices",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "user_devices",
                type: "timestamptz",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "DeviceName",
                table: "user_devices",
                type: "varchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "IpAddress",
                table: "user_devices",
                type: "varchar(45)",
                maxLength: 45,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OperatingSystem",
                table: "user_devices",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "user_devices",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "user_devices",
                type: "timestamptz",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.Sql(
                """
                UPDATE user_devices
                SET "CreatedAt" = "LastLoginAt",
                    "UpdatedAt" = "LastLoginAt",
                    "DeviceName" = COALESCE(NULLIF("DeviceId", ''), 'Unknown'),
                    "Status" = CASE WHEN "IsTrusted" THEN 'Active' ELSE 'PendingVerification' END;
                """);

            migrationBuilder.AddPrimaryKey(
                name: "PK_user_devices",
                table: "user_devices",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "ix_user_devices_user_status",
                table: "user_devices",
                columns: new[] { "UserId", "Status" });

            migrationBuilder.AddForeignKey(
                name: "FK_device_otps_user_devices_UserDeviceId",
                table: "device_otps",
                column: "UserDeviceId",
                principalTable: "user_devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_device_otps_user_devices_UserDeviceId",
                table: "device_otps");

            migrationBuilder.DropPrimaryKey(
                name: "PK_user_devices",
                table: "user_devices");

            migrationBuilder.DropIndex(
                name: "ix_user_devices_user_status",
                table: "user_devices");

            migrationBuilder.DropColumn(
                name: "FailedAttempts",
                table: "device_otps");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "device_otps");

            migrationBuilder.DropColumn(
                name: "OtpHash",
                table: "device_otps");

            migrationBuilder.DropColumn(
                name: "VerifiedAt",
                table: "device_otps");

            migrationBuilder.DropColumn(
                name: "Browser",
                table: "user_devices");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "user_devices");

            migrationBuilder.DropColumn(
                name: "DeviceName",
                table: "user_devices");

            migrationBuilder.DropColumn(
                name: "IpAddress",
                table: "user_devices");

            migrationBuilder.DropColumn(
                name: "OperatingSystem",
                table: "user_devices");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "user_devices");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "user_devices");

            migrationBuilder.RenameTable(
                name: "user_devices",
                newName: "user-devices");

            migrationBuilder.RenameIndex(
                name: "ix_device_otps_user_device_id",
                table: "device_otps",
                newName: "IX_device_otps_UserDeviceId");

            migrationBuilder.RenameIndex(
                name: "ix_device_otps_device_used_expired",
                table: "device_otps",
                newName: "IX_device_otps_UserDeviceId_IsUsed_ExpiredAt");

            migrationBuilder.AlterColumn<bool>(
                name: "IsUsed",
                table: "device_otps",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ExpiredAt",
                table: "device_otps",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamptz");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "device_otps",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamptz");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "device_otps",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "user-devices",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 255,
                oldDefaultValue: "Unknown");

            migrationBuilder.AlterColumn<bool>(
                name: "IsTrusted",
                table: "user-devices",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_user-devices",
                table: "user-devices",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_device_otps_user-devices_UserDeviceId",
                table: "device_otps",
                column: "UserDeviceId",
                principalTable: "user-devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
