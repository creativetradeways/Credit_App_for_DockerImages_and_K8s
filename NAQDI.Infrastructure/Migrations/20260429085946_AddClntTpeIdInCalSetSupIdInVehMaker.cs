using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class AddClntTpeIdInCalSetSupIdInVehMaker : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VehicleSupplierId",
                schema: "LkpVcl",
                table: "VehicleMaker",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientTypeId",
                schema: "Prv",
                table: "CalculatorSettings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleMaker_VehicleSupplierId",
                schema: "LkpVcl",
                table: "VehicleMaker",
                column: "VehicleSupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_CalculatorSettings_ClientTypeId",
                schema: "Prv",
                table: "CalculatorSettings",
                column: "ClientTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_CalculatorSettings_ClientIdType_ClientTypeId",
                schema: "Prv",
                table: "CalculatorSettings",
                column: "ClientTypeId",
                principalSchema: "Lkp",
                principalTable: "ClientIdType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleMaker_VehicleSupplier_VehicleSupplierId",
                schema: "LkpVcl",
                table: "VehicleMaker",
                column: "VehicleSupplierId",
                principalSchema: "LkpVcl",
                principalTable: "VehicleSupplier",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CalculatorSettings_ClientIdType_ClientTypeId",
                schema: "Prv",
                table: "CalculatorSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleMaker_VehicleSupplier_VehicleSupplierId",
                schema: "LkpVcl",
                table: "VehicleMaker");

            migrationBuilder.DropIndex(
                name: "IX_VehicleMaker_VehicleSupplierId",
                schema: "LkpVcl",
                table: "VehicleMaker");

            migrationBuilder.DropIndex(
                name: "IX_CalculatorSettings_ClientTypeId",
                schema: "Prv",
                table: "CalculatorSettings");

            migrationBuilder.DropColumn(
                name: "VehicleSupplierId",
                schema: "LkpVcl",
                table: "VehicleMaker");

            migrationBuilder.DropColumn(
                name: "ClientTypeId",
                schema: "Prv",
                table: "CalculatorSettings");
        }
    }
}
