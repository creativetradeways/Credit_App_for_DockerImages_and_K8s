using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class makecolumnNullable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_CreditCardsProduct_CreditCardsProductTypeId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_PersonalLoansProduct_PersonalLoansProductTypeId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_PropertyLoansProduct_PropertyLoansProductTypeId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_VehicleMaker_VehicleMakerId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_VehicleModel_VehicleModelId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.AlterColumn<int>(
                name: "VehicleModelYear",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "VehicleModelId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "VehicleMakerId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "PropertyLoansProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "PersonalLoansProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "CreditCardsProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_CreditCardsProduct_CreditCardsProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "CreditCardsProductTypeId",
                principalSchema: "LkpCrd",
                principalTable: "CreditCardsProduct",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_PersonalLoansProduct_PersonalLoansProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "PersonalLoansProductTypeId",
                principalSchema: "Lkp",
                principalTable: "PersonalLoansProduct",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_PropertyLoansProduct_PropertyLoansProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "PropertyLoansProductTypeId",
                principalSchema: "LkpPrp",
                principalTable: "PropertyLoansProduct",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_VehicleMaker_VehicleMakerId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "VehicleMakerId",
                principalSchema: "LkpVcl",
                principalTable: "VehicleMaker",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_VehicleModel_VehicleModelId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "VehicleModelId",
                principalSchema: "LkpVcl",
                principalTable: "VehicleModel",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_CreditCardsProduct_CreditCardsProductTypeId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_PersonalLoansProduct_PersonalLoansProductTypeId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_PropertyLoansProduct_PropertyLoansProductTypeId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_VehicleMaker_VehicleMakerId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_VehicleModel_VehicleModelId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.AlterColumn<int>(
                name: "VehicleModelYear",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "VehicleModelId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "VehicleMakerId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "PropertyLoansProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "PersonalLoansProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CreditCardsProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_CreditCardsProduct_CreditCardsProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "CreditCardsProductTypeId",
                principalSchema: "LkpCrd",
                principalTable: "CreditCardsProduct",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_PersonalLoansProduct_PersonalLoansProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "PersonalLoansProductTypeId",
                principalSchema: "Lkp",
                principalTable: "PersonalLoansProduct",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_PropertyLoansProduct_PropertyLoansProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "PropertyLoansProductTypeId",
                principalSchema: "LkpPrp",
                principalTable: "PropertyLoansProduct",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_VehicleMaker_VehicleMakerId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "VehicleMakerId",
                principalSchema: "LkpVcl",
                principalTable: "VehicleMaker",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_VehicleModel_VehicleModelId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "VehicleModelId",
                principalSchema: "LkpVcl",
                principalTable: "VehicleModel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
