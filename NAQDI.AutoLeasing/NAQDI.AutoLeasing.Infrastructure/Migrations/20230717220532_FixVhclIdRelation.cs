using Microsoft.EntityFrameworkCore.Migrations;
 
#nullable disable

namespace NAQDI.AutoLeasing.Infrastructure.Migrations
{
    public partial class FixVhclIdRelation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleIdType_VehicleId",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleId",
                table: "VehicleDetail");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleIdTypeCode",
                table: "VehicleDetail",
                column: "VehicleIdTypeCode");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_VehicleIdType_VehicleIdTypeCode",
                table: "VehicleDetail",
                column: "VehicleIdTypeCode",
                principalTable: "VehicleIdType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleIdType_VehicleIdTypeCode",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleIdTypeCode",
                table: "VehicleDetail");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleId",
                table: "VehicleDetail",
                column: "VehicleId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_VehicleIdType_VehicleId",
                table: "VehicleDetail",
                column: "VehicleId",
                principalTable: "VehicleIdType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
