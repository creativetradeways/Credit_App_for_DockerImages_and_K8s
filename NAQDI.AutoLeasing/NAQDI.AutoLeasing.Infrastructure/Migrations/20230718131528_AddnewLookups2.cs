using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.AutoLeasing.Infrastructure.Migrations
{
    public partial class AddnewLookups2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VehicleMakerId",
                table: "VehicleModel",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                table: "VehicleMaker",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[] { 1, 1, true, "BMW", "BMW" });

            migrationBuilder.InsertData(
                table: "VehicleMaker",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[] { 2, 2, true, "Changan", "Changan" });

            migrationBuilder.InsertData(
                table: "VehicleMaker",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[] { 3, 3, true, "Honda", "Honda" });

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModel_VehicleMakerId",
                table: "VehicleModel",
                column: "VehicleMakerId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleModel_VehicleMaker_VehicleMakerId",
                table: "VehicleModel",
                column: "VehicleMakerId",
                principalTable: "VehicleMaker",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VehicleModel_VehicleMaker_VehicleMakerId",
                table: "VehicleModel");

            migrationBuilder.DropIndex(
                name: "IX_VehicleModel_VehicleMakerId",
                table: "VehicleModel");

            migrationBuilder.DeleteData(
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DropColumn(
                name: "VehicleMakerId",
                table: "VehicleModel");
        }
    }
}
