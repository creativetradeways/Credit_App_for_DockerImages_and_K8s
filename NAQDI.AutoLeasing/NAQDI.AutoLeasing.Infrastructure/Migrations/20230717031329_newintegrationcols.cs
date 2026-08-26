using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.AutoLeasing.Infrastructure.Migrations
{
    public partial class newintegrationcols : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_VehicleModelYear_VehicleModelYearId",
                table: "InquiryRequest");

            migrationBuilder.DropTable(
                name: "VehicleModelYear");

            migrationBuilder.DropIndex(
                name: "IX_InquiryRequest_VehicleModelYearId",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "Additionalspecifications",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "Brand",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "Comfortdescription",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "Condition",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "Cylinders",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "Drivetrain",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "EngineSize",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "Extension",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "ExteriorColor",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "Fuel",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "FuelEconomy",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "Gear",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "Interiorcolor",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "Mileage",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "Model",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "Origin",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "QuotationExpiryDate",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "Safetydescription",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "Technologiesdescription",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleDescAr",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehiclePrice",
                table: "VehicleDetail");

            migrationBuilder.RenameColumn(
                name: "YearModel",
                table: "VehicleDetail",
                newName: "VehicleRegExpiryDate");

            migrationBuilder.RenameColumn(
                name: "VehicleNameEn",
                table: "VehicleDetail",
                newName: "VehicleOwnerName");

            migrationBuilder.RenameColumn(
                name: "VehicleNameAr",
                table: "VehicleDetail",
                newName: "VehicleModificationDetails");

            migrationBuilder.RenameColumn(
                name: "VehicleDescEn",
                table: "VehicleDetail",
                newName: "VehicleChassisNumber");

            migrationBuilder.RenameColumn(
                name: "VehicleModelYearId",
                table: "InquiryRequest",
                newName: "VehicleModelYear");

            migrationBuilder.AlterColumn<int>(
                name: "VehicleId",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeductibleValue",
                table: "VehicleDetail",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<int>(
                name: "VehicleAxleWeight",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleBodyTypeCode",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleCylinders",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleEngineSizeCode",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleIdTypeCode",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleLoad",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleMajorColorCode",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleMakerCode",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleMileage",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleMileageExpectedAnnualCode",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleModelCode",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleModelYear",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "VehicleModification",
                table: "VehicleDetail",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "VehicleOwnerTransfer",
                table: "VehicleDetail",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "VehicleRegPlaceCode",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleTransmissionTypeCode",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleUseCode",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<long>(
                name: "VehicleValue",
                table: "VehicleDetail",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<int>(
                name: "VehicleWeight",
                table: "VehicleDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "AdminFees",
                table: "FundingResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "AmountFinancing",
                table: "FundingResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Annualinterest",
                table: "FundingResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "DownPayments",
                table: "FundingResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FinalPayments",
                table: "FundingResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "FinancePeriod",
                table: "FundingResponse",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "FirstPayment",
                table: "FundingResponse",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "InterestRateType",
                table: "FundingResponse",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxLimitOfFinancing",
                table: "FundingResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MonthlyPayment",
                table: "FundingResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ProfitRate",
                table: "FundingResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "RequierdOpenAccount",
                table: "FundingResponse",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SalaryAccount",
                table: "FundingResponse",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ThereIsAccount",
                table: "FundingResponse",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalAmountFinancing",
                table: "FundingResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "VehicleSpecification",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VehicleDetailId = table.Column<long>(type: "bigint", nullable: false),
                    VehicleSpecificationCode = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleSpecification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleSpecification_VehicleDetail_VehicleDetailId",
                        column: x => x.VehicleDetailId,
                        principalTable: "VehicleDetail",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleBodyTypeCode",
                table: "VehicleDetail",
                column: "VehicleBodyTypeCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleEngineSizeCode",
                table: "VehicleDetail",
                column: "VehicleEngineSizeCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleId",
                table: "VehicleDetail",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleMajorColorCode",
                table: "VehicleDetail",
                column: "VehicleMajorColorCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleMakerCode",
                table: "VehicleDetail",
                column: "VehicleMakerCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleMileageExpectedAnnualCode",
                table: "VehicleDetail",
                column: "VehicleMileageExpectedAnnualCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleModelCode",
                table: "VehicleDetail",
                column: "VehicleModelCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleRegPlaceCode",
                table: "VehicleDetail",
                column: "VehicleRegPlaceCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleTransmissionTypeCode",
                table: "VehicleDetail",
                column: "VehicleTransmissionTypeCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleUseCode",
                table: "VehicleDetail",
                column: "VehicleUseCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleSpecification_VehicleDetailId",
                table: "VehicleSpecification",
                column: "VehicleDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_City_VehicleRegPlaceCode",
                table: "VehicleDetail",
                column: "VehicleRegPlaceCode",
                principalTable: "City",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_Mileage_VehicleMileageExpectedAnnualCode",
                table: "VehicleDetail",
                column: "VehicleMileageExpectedAnnualCode",
                principalTable: "Mileage",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_TransmissionType_VehicleTransmissionTypeCode",
                table: "VehicleDetail",
                column: "VehicleTransmissionTypeCode",
                principalTable: "TransmissionType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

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
                name: "FK_VehicleDetail_VehicleEngineSize_VehicleEngineSizeCode",
                table: "VehicleDetail",
                column: "VehicleEngineSizeCode",
                principalTable: "VehicleEngineSize",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_VehicleIdType_VehicleId",
                table: "VehicleDetail",
                column: "VehicleId",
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

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_VehicleUse_VehicleUseCode",
                table: "VehicleDetail",
                column: "VehicleUseCode",
                principalTable: "VehicleUse",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_City_VehicleRegPlaceCode",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_Mileage_VehicleMileageExpectedAnnualCode",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_TransmissionType_VehicleTransmissionTypeCode",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleBodyType_VehicleBodyTypeCode",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleColor_VehicleMajorColorCode",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleEngineSize_VehicleEngineSizeCode",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleIdType_VehicleId",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleMaker_VehicleMakerCode",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleModel_VehicleModelCode",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleUse_VehicleUseCode",
                table: "VehicleDetail");

            migrationBuilder.DropTable(
                name: "VehicleSpecification");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleBodyTypeCode",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleEngineSizeCode",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleId",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleMajorColorCode",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleMakerCode",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleMileageExpectedAnnualCode",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleModelCode",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleRegPlaceCode",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleTransmissionTypeCode",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleUseCode",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "DeductibleValue",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleAxleWeight",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleBodyTypeCode",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleCylinders",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleEngineSizeCode",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleIdTypeCode",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleLoad",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleMajorColorCode",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleMakerCode",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleMileage",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleMileageExpectedAnnualCode",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleModelCode",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleModelYear",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleModification",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleOwnerTransfer",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleRegPlaceCode",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleTransmissionTypeCode",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleUseCode",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleValue",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleWeight",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "AdminFees",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "AmountFinancing",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "Annualinterest",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "DownPayments",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "FinalPayments",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "FinancePeriod",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "FirstPayment",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "InterestRateType",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "MaxLimitOfFinancing",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "MonthlyPayment",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "ProfitRate",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "RequierdOpenAccount",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "SalaryAccount",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "ThereIsAccount",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "TotalAmountFinancing",
                table: "FundingResponse");

            migrationBuilder.RenameColumn(
                name: "VehicleRegExpiryDate",
                table: "VehicleDetail",
                newName: "YearModel");

            migrationBuilder.RenameColumn(
                name: "VehicleOwnerName",
                table: "VehicleDetail",
                newName: "VehicleNameEn");

            migrationBuilder.RenameColumn(
                name: "VehicleModificationDetails",
                table: "VehicleDetail",
                newName: "VehicleNameAr");

            migrationBuilder.RenameColumn(
                name: "VehicleChassisNumber",
                table: "VehicleDetail",
                newName: "VehicleDescEn");

            migrationBuilder.RenameColumn(
                name: "VehicleModelYear",
                table: "InquiryRequest",
                newName: "VehicleModelYearId");

            migrationBuilder.AlterColumn<string>(
                name: "VehicleId",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Additionalspecifications",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Brand",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Comfortdescription",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Condition",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Cylinders",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Drivetrain",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EngineSize",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Extension",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExteriorColor",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Fuel",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FuelEconomy",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Gear",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Interiorcolor",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Mileage",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Model",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Origin",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "QuotationExpiryDate",
                table: "VehicleDetail",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Safetydescription",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Technologiesdescription",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VehicleDescAr",
                table: "VehicleDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VehiclePrice",
                table: "VehicleDetail",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "VehicleModelYear",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleModelYear", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_VehicleModelYearId",
                table: "InquiryRequest",
                column: "VehicleModelYearId");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_VehicleModelYear_VehicleModelYearId",
                table: "InquiryRequest",
                column: "VehicleModelYearId",
                principalTable: "VehicleModelYear",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
