using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.AutoLeasing.Infrastructure.Migrations
{
    public partial class AddLogo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VehicleMajorColor",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VehicleMakerLogo",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VehiclePicture",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VehicleRegPlace",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VehicleMajorColor",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleMakerLogo",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehiclePicture",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleRegPlace",
                table: "VehicleDetail");
        }
    }
}
