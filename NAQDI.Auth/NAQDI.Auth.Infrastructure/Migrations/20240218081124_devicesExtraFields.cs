using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Auth.Infrastructure.Migrations
{
    public partial class devicesExtraFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MobileDeviceModel",
                table: "Device",
                newName: "OperatingSystemBrief");

            migrationBuilder.AddColumn<string>(
                name: "MobileDeviceModelUniqueNumber",
                table: "Device",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MobileDeviceType",
                table: "Device",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MobileDeviceModelUniqueNumber",
                table: "Device");

            migrationBuilder.DropColumn(
                name: "MobileDeviceType",
                table: "Device");

            migrationBuilder.RenameColumn(
                name: "OperatingSystemBrief",
                table: "Device",
                newName: "MobileDeviceModel");
        }
    }
}
