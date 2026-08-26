using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.AutoLeasing.Infrastructure.Migrations
{
    public partial class AddnewLookups3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 1, 1, true, "The iX", "The iX", 1 },
                    { 2, 2, true, "The iX1", "The iX1", 1 },
                    { 3, 3, true, "The iX3", "The iX3", 1 },
                    { 4, 4, true, "The i4", "The i4", 1 },
                    { 5, 5, true, "The i5", "The i5", 1 },
                    { 6, 1, true, "CS35 Plus", "CS35 Plus", 2 },
                    { 7, 2, true, "CS85", "CS85", 2 },
                    { 8, 3, true, "CS95", "CS95", 2 },
                    { 9, 4, true, "CS75 Plus", "CS75 Plus", 2 },
                    { 10, 5, true, "Eado Plus", "Eado Plus", 2 },
                    { 11, 1, true, "Accord EHV Sport", "Accord EHV Sport", 3 },
                    { 12, 2, true, "Accord EX-l", "Accord EX-l", 3 },
                    { 13, 3, true, "Accord 1.5L LX", "Accord 1.5L LX", 3 },
                    { 14, 4, true, "Accord 1.5L EX", "Accord 1.5L EX", 3 },
                    { 15, 5, true, "Accord 1.5LEX-L", "Accord 1.5LEX-L", 3 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 15);
        }
    }
}
