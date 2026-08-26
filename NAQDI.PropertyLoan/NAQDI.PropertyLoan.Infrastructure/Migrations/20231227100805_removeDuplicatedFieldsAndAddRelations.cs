using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.PropertyLoan.Infrastructure.Migrations
{
    public partial class removeDuplicatedFieldsAndAddRelations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InitialFundingRequest_PropertyLoansProduct_PropertyLoansProductId",
                table: "InitialFundingRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InitialFundingRequest_PropertyType_PropertyId",
                table: "InitialFundingRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InitialFundingRequest_PropertyType_PropertyTypeId",
                table: "InitialFundingRequest");

            migrationBuilder.DropIndex(
                name: "IX_InitialFundingRequest_PropertyId",
                table: "InitialFundingRequest");

            migrationBuilder.DropIndex(
                name: "IX_InitialFundingRequest_PropertyLoansProductId",
                table: "InitialFundingRequest");

            migrationBuilder.DropIndex(
                name: "IX_InitialFundingRequest_PropertyTypeId",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "OwnerMobileNumber",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "PropertyCode",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "PropertyFile",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "PropertyId",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "PropertyLoansProductId",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "PropertyLoansTypeCode",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "PropertyPicture",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "PropertyTypeCode",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "PropertyTypeId",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "PropertyValue",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "RealEstateDeedDetials",
                table: "InitialFundingRequest");

            migrationBuilder.AddColumn<long>(
                name: "ProviderId",
                table: "AqarResponse",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "InquiryRequestId",
                table: "AqarRequest",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_AqarResponse_ProviderId",
                table: "AqarResponse",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_AqarRequest_InquiryRequestId",
                table: "AqarRequest",
                column: "InquiryRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_AqarRequest_InquiryRequest_InquiryRequestId",
                table: "AqarRequest",
                column: "InquiryRequestId",
                principalTable: "InquiryRequest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AqarResponse_Provider_ProviderId",
                table: "AqarResponse",
                column: "ProviderId",
                principalTable: "Provider",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AqarRequest_InquiryRequest_InquiryRequestId",
                table: "AqarRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_AqarResponse_Provider_ProviderId",
                table: "AqarResponse");

            migrationBuilder.DropIndex(
                name: "IX_AqarResponse_ProviderId",
                table: "AqarResponse");

            migrationBuilder.DropIndex(
                name: "IX_AqarRequest_InquiryRequestId",
                table: "AqarRequest");

            migrationBuilder.DropColumn(
                name: "ProviderId",
                table: "AqarResponse");

            migrationBuilder.DropColumn(
                name: "InquiryRequestId",
                table: "AqarRequest");

            migrationBuilder.AddColumn<string>(
                name: "OwnerMobileNumber",
                table: "InitialFundingRequest",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PropertyCode",
                table: "InitialFundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PropertyFile",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PropertyId",
                table: "InitialFundingRequest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PropertyLoansProductId",
                table: "InitialFundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PropertyLoansTypeCode",
                table: "InitialFundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PropertyPicture",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PropertyTypeCode",
                table: "InitialFundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PropertyTypeId",
                table: "InitialFundingRequest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PropertyValue",
                table: "InitialFundingRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "RealEstateDeedDetials",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InitialFundingRequest_PropertyId",
                table: "InitialFundingRequest",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_InitialFundingRequest_PropertyLoansProductId",
                table: "InitialFundingRequest",
                column: "PropertyLoansProductId");

            migrationBuilder.CreateIndex(
                name: "IX_InitialFundingRequest_PropertyTypeId",
                table: "InitialFundingRequest",
                column: "PropertyTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_InitialFundingRequest_PropertyLoansProduct_PropertyLoansProductId",
                table: "InitialFundingRequest",
                column: "PropertyLoansProductId",
                principalTable: "PropertyLoansProduct",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InitialFundingRequest_PropertyType_PropertyId",
                table: "InitialFundingRequest",
                column: "PropertyId",
                principalTable: "PropertyType",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InitialFundingRequest_PropertyType_PropertyTypeId",
                table: "InitialFundingRequest",
                column: "PropertyTypeId",
                principalTable: "PropertyType",
                principalColumn: "Id");
        }
    }
}
