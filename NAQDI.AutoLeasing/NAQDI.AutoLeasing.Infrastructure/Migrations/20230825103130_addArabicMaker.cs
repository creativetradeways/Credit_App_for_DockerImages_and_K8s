using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.AutoLeasing.Infrastructure.Migrations
{
    public partial class addArabicMaker : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "بى ام دبليو");

            migrationBuilder.UpdateData(
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "هوندا");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "BMW");

            migrationBuilder.UpdateData(
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "Honda");
        }
    }
}
