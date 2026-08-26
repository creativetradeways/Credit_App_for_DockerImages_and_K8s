using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.AutoLeasing.Infrastructure.Migrations
{
    public partial class ApplyLookupsChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleBodyType_VehicleBodyTypeCode",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleColor_VehicleMajorColorCode",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleIdType_VehicleIdTypeCode",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleMaker_VehicleMakerCode",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleModel_VehicleModelCode",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleBodyTypeCode",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleIdTypeCode",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleMajorColorCode",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleMakerCode",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleModelCode",
                table: "VehicleDetail");

            migrationBuilder.AlterColumn<int>(
                name: "VehicleModelCode",
                table: "VehicleDetail",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "VehicleMakerCode",
                table: "VehicleDetail",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "VehicleMajorColorCode",
                table: "VehicleDetail",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "VehicleIdTypeCode",
                table: "VehicleDetail",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "VehicleBodyTypeCode",
                table: "VehicleDetail",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "VehicleBodyTypeId",
                table: "VehicleDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleIdTypeId",
                table: "VehicleDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleMajorColorId",
                table: "VehicleDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleMakerId",
                table: "VehicleDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleModelId",
                table: "VehicleDetail",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleBodyTypeId",
                table: "VehicleDetail",
                column: "VehicleBodyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleIdTypeId",
                table: "VehicleDetail",
                column: "VehicleIdTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleMajorColorId",
                table: "VehicleDetail",
                column: "VehicleMajorColorId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleMakerId",
                table: "VehicleDetail",
                column: "VehicleMakerId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleModelId",
                table: "VehicleDetail",
                column: "VehicleModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_VehicleBodyType_VehicleBodyTypeId",
                table: "VehicleDetail",
                column: "VehicleBodyTypeId",
                principalTable: "VehicleBodyType",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_VehicleColor_VehicleMajorColorId",
                table: "VehicleDetail",
                column: "VehicleMajorColorId",
                principalTable: "VehicleColor",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_VehicleIdType_VehicleIdTypeId",
                table: "VehicleDetail",
                column: "VehicleIdTypeId",
                principalTable: "VehicleIdType",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_VehicleMaker_VehicleMakerId",
                table: "VehicleDetail",
                column: "VehicleMakerId",
                principalTable: "VehicleMaker",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_VehicleModel_VehicleModelId",
                table: "VehicleDetail",
                column: "VehicleModelId",
                principalTable: "VehicleModel",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleBodyType_VehicleBodyTypeId",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleColor_VehicleMajorColorId",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleIdType_VehicleIdTypeId",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleMaker_VehicleMakerId",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleModel_VehicleModelId",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleBodyTypeId",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleIdTypeId",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleMajorColorId",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleMakerId",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleModelId",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleBodyTypeId",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleIdTypeId",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleMajorColorId",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleMakerId",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleModelId",
                table: "VehicleDetail");

            migrationBuilder.AlterColumn<int>(
                name: "VehicleModelCode",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "VehicleMakerCode",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "VehicleMajorColorCode",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "VehicleIdTypeCode",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "VehicleBodyTypeCode",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleBodyTypeCode",
                table: "VehicleDetail",
                column: "VehicleBodyTypeCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleIdTypeCode",
                table: "VehicleDetail",
                column: "VehicleIdTypeCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleMajorColorCode",
                table: "VehicleDetail",
                column: "VehicleMajorColorCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleMakerCode",
                table: "VehicleDetail",
                column: "VehicleMakerCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleModelCode",
                table: "VehicleDetail",
                column: "VehicleModelCode");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_VehicleBodyType_VehicleBodyTypeCode",
                table: "VehicleDetail",
                column: "VehicleBodyTypeCode",
                principalTable: "VehicleBodyType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_VehicleColor_VehicleMajorColorCode",
                table: "VehicleDetail",
                column: "VehicleMajorColorCode",
                principalTable: "VehicleColor",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_VehicleIdType_VehicleIdTypeCode",
                table: "VehicleDetail",
                column: "VehicleIdTypeCode",
                principalTable: "VehicleIdType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_VehicleMaker_VehicleMakerCode",
                table: "VehicleDetail",
                column: "VehicleMakerCode",
                principalTable: "VehicleMaker",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_VehicleModel_VehicleModelCode",
                table: "VehicleDetail",
                column: "VehicleModelCode",
                principalTable: "VehicleModel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
