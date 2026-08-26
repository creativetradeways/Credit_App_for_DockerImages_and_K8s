using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.AutoLeasing.Infrastructure.Migrations
{
    public partial class AddNewColumnToInquiry : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FirstPayment",
                table: "InquiryRequest");

            migrationBuilder.AddColumn<int>(
                name: "VehicleMakerId",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleModelId",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleModelYearId",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleValue",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_VehicleMakerId",
                table: "InquiryRequest",
                column: "VehicleMakerId");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_VehicleModelId",
                table: "InquiryRequest",
                column: "VehicleModelId");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_VehicleModelYearId",
                table: "InquiryRequest",
                column: "VehicleModelYearId");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_VehicleMaker_VehicleMakerId",
                table: "InquiryRequest",
                column: "VehicleMakerId",
                principalTable: "VehicleMaker",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_VehicleModel_VehicleModelId",
                table: "InquiryRequest",
                column: "VehicleModelId",
                principalTable: "VehicleModel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_VehicleModelYear_VehicleModelYearId",
                table: "InquiryRequest",
                column: "VehicleModelYearId",
                principalTable: "VehicleModelYear",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_VehicleMaker_VehicleMakerId",
                table: "InquiryRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_VehicleModel_VehicleModelId",
                table: "InquiryRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_VehicleModelYear_VehicleModelYearId",
                table: "InquiryRequest");

            migrationBuilder.DropIndex(
                name: "IX_InquiryRequest_VehicleMakerId",
                table: "InquiryRequest");

            migrationBuilder.DropIndex(
                name: "IX_InquiryRequest_VehicleModelId",
                table: "InquiryRequest");

            migrationBuilder.DropIndex(
                name: "IX_InquiryRequest_VehicleModelYearId",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "VehicleMakerId",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "VehicleModelId",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "VehicleModelYearId",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "VehicleValue",
                table: "InquiryRequest");

            migrationBuilder.AddColumn<DateTime>(
                name: "FirstPayment",
                table: "InquiryRequest",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
