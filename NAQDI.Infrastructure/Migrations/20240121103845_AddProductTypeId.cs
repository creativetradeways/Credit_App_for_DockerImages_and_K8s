using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class AddProductTypeId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductType",
                schema: "Fnd",
                table: "InitialFundingRequest");

            migrationBuilder.EnsureSchema(
                name: "Lkp");

            migrationBuilder.EnsureSchema(
                name: "LkpCrd");

            migrationBuilder.EnsureSchema(
                name: "LkpVcl");

            migrationBuilder.EnsureSchema(
                name: "LkpPrp");

            migrationBuilder.RenameTable(
                name: "VehicleUse",
                schema: "lkpVcl",
                newName: "VehicleUse",
                newSchema: "LkpVcl");

            migrationBuilder.RenameTable(
                name: "VehicleSpecificationCode",
                schema: "lkpVcl",
                newName: "VehicleSpecificationCode",
                newSchema: "LkpVcl");

            migrationBuilder.RenameTable(
                name: "VehicleModel",
                schema: "lkpVcl",
                newName: "VehicleModel",
                newSchema: "LkpVcl");

            migrationBuilder.RenameTable(
                name: "VehicleMaker",
                schema: "lkpVcl",
                newName: "VehicleMaker",
                newSchema: "LkpVcl");

            migrationBuilder.RenameTable(
                name: "VehicleIdType",
                schema: "lkpVcl",
                newName: "VehicleIdType",
                newSchema: "LkpVcl");

            migrationBuilder.RenameTable(
                name: "VehicleEngineSize",
                schema: "lkpVcl",
                newName: "VehicleEngineSize",
                newSchema: "LkpVcl");

            migrationBuilder.RenameTable(
                name: "VehicleColor",
                schema: "lkpVcl",
                newName: "VehicleColor",
                newSchema: "LkpVcl");

            migrationBuilder.RenameTable(
                name: "VehicleBodyType",
                schema: "lkpVcl",
                newName: "VehicleBodyType",
                newSchema: "LkpVcl");

            migrationBuilder.RenameTable(
                name: "TransmissionType",
                schema: "lkpVcl",
                newName: "TransmissionType",
                newSchema: "LkpVcl");

            migrationBuilder.RenameTable(
                name: "SocialStatus",
                schema: "lkp",
                newName: "SocialStatus",
                newSchema: "Lkp");

            migrationBuilder.RenameTable(
                name: "PropertyType",
                schema: "lkpPrp",
                newName: "PropertyType",
                newSchema: "LkpPrp");

            migrationBuilder.RenameTable(
                name: "PropertyLoansProduct",
                schema: "lkpPrp",
                newName: "PropertyLoansProduct",
                newSchema: "LkpPrp");

            migrationBuilder.RenameTable(
                name: "PropertyAge",
                schema: "lkpPrp",
                newName: "PropertyAge",
                newSchema: "LkpPrp");

            migrationBuilder.RenameTable(
                name: "ProductType",
                schema: "lkp",
                newName: "ProductType",
                newSchema: "Lkp");

            migrationBuilder.RenameTable(
                name: "PriceType",
                schema: "lkpVcl",
                newName: "PriceType",
                newSchema: "LkpVcl");

            migrationBuilder.RenameTable(
                name: "PersonalLoansProduct",
                schema: "lkp",
                newName: "PersonalLoansProduct",
                newSchema: "Lkp");

            migrationBuilder.RenameTable(
                name: "Occupation",
                schema: "lkp",
                newName: "Occupation",
                newSchema: "Lkp");

            migrationBuilder.RenameTable(
                name: "Nationality",
                schema: "lkp",
                newName: "Nationality",
                newSchema: "Lkp");

            migrationBuilder.RenameTable(
                name: "Mileage",
                schema: "lkpVcl",
                newName: "Mileage",
                newSchema: "LkpVcl");

            migrationBuilder.RenameTable(
                name: "LoanType",
                schema: "lkp",
                newName: "LoanType",
                newSchema: "Lkp");

            migrationBuilder.RenameTable(
                name: "JobSector",
                schema: "lkp",
                newName: "JobSector",
                newSchema: "Lkp");

            migrationBuilder.RenameTable(
                name: "Gender",
                schema: "lkp",
                newName: "Gender",
                newSchema: "Lkp");

            migrationBuilder.RenameTable(
                name: "FeesType",
                schema: "lkpCrd",
                newName: "FeesType",
                newSchema: "LkpCrd");

            migrationBuilder.RenameTable(
                name: "ErrorCode",
                schema: "lkp",
                newName: "ErrorCode",
                newSchema: "Lkp");

            migrationBuilder.RenameTable(
                name: "Education",
                schema: "lkp",
                newName: "Education",
                newSchema: "Lkp");

            migrationBuilder.RenameTable(
                name: "DwellingType",
                schema: "lkp",
                newName: "DwellingType",
                newSchema: "Lkp");

            migrationBuilder.RenameTable(
                name: "CreditCardsProduct",
                schema: "lkpCrd",
                newName: "CreditCardsProduct",
                newSchema: "LkpCrd");

            migrationBuilder.RenameTable(
                name: "Country",
                schema: "lkp",
                newName: "Country",
                newSchema: "Lkp");

            migrationBuilder.RenameTable(
                name: "ClientIdType",
                schema: "lkp",
                newName: "ClientIdType",
                newSchema: "Lkp");

            migrationBuilder.RenameTable(
                name: "City",
                schema: "lkp",
                newName: "City",
                newSchema: "Lkp");

            migrationBuilder.RenameTable(
                name: "BankCode",
                schema: "lkp",
                newName: "BankCode",
                newSchema: "Lkp");

            migrationBuilder.RenameTable(
                name: "AttachmentFormat",
                schema: "lkp",
                newName: "AttachmentFormat",
                newSchema: "Lkp");

            migrationBuilder.AddColumn<int>(
                name: "ProductTypeId",
                schema: "Fnd",
                table: "InitialFundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductTypeId",
                schema: "Fnd",
                table: "FundingResponse",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductTypeId",
                schema: "Fnd",
                table: "FundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductTypeId",
                schema: "Aprv",
                table: "FinalApprovalResponse",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductTypeId",
                schema: "Aprv",
                table: "FinalApprovalRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_InitialFundingRequest_ProductTypeId",
                schema: "Fnd",
                table: "InitialFundingRequest",
                column: "ProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FundingResponse_ProductTypeId",
                schema: "Fnd",
                table: "FundingResponse",
                column: "ProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FundingRequest_ProductTypeId",
                schema: "Fnd",
                table: "FundingRequest",
                column: "ProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalApprovalResponse_ProductTypeId",
                schema: "Aprv",
                table: "FinalApprovalResponse",
                column: "ProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalApprovalRequest_ProductTypeId",
                schema: "Aprv",
                table: "FinalApprovalRequest",
                column: "ProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovementQueue_ProductTypeId",
                schema: "Aprv",
                table: "ApprovementQueue",
                column: "ProductTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovementQueue_ProductType_ProductTypeId",
                schema: "Aprv",
                table: "ApprovementQueue",
                column: "ProductTypeId",
                principalSchema: "Lkp",
                principalTable: "ProductType",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_FinalApprovalRequest_ProductType_ProductTypeId",
                schema: "Aprv",
                table: "FinalApprovalRequest",
                column: "ProductTypeId",
                principalSchema: "Lkp",
                principalTable: "ProductType",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_FinalApprovalResponse_ProductType_ProductTypeId",
                schema: "Aprv",
                table: "FinalApprovalResponse",
                column: "ProductTypeId",
                principalSchema: "Lkp",
                principalTable: "ProductType",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_FundingRequest_ProductType_ProductTypeId",
                schema: "Fnd",
                table: "FundingRequest",
                column: "ProductTypeId",
                principalSchema: "Lkp",
                principalTable: "ProductType",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_FundingResponse_ProductType_ProductTypeId",
                schema: "Fnd",
                table: "FundingResponse",
                column: "ProductTypeId",
                principalSchema: "Lkp",
                principalTable: "ProductType",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_InitialFundingRequest_ProductType_ProductTypeId",
                schema: "Fnd",
                table: "InitialFundingRequest",
                column: "ProductTypeId",
                principalSchema: "Lkp",
                principalTable: "ProductType",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApprovementQueue_ProductType_ProductTypeId",
                schema: "Aprv",
                table: "ApprovementQueue");

            migrationBuilder.DropForeignKey(
                name: "FK_FinalApprovalRequest_ProductType_ProductTypeId",
                schema: "Aprv",
                table: "FinalApprovalRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_FinalApprovalResponse_ProductType_ProductTypeId",
                schema: "Aprv",
                table: "FinalApprovalResponse");

            migrationBuilder.DropForeignKey(
                name: "FK_FundingRequest_ProductType_ProductTypeId",
                schema: "Fnd",
                table: "FundingRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_FundingResponse_ProductType_ProductTypeId",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropForeignKey(
                name: "FK_InitialFundingRequest_ProductType_ProductTypeId",
                schema: "Fnd",
                table: "InitialFundingRequest");

            migrationBuilder.DropIndex(
                name: "IX_InitialFundingRequest_ProductTypeId",
                schema: "Fnd",
                table: "InitialFundingRequest");

            migrationBuilder.DropIndex(
                name: "IX_FundingResponse_ProductTypeId",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropIndex(
                name: "IX_FundingRequest_ProductTypeId",
                schema: "Fnd",
                table: "FundingRequest");

            migrationBuilder.DropIndex(
                name: "IX_FinalApprovalResponse_ProductTypeId",
                schema: "Aprv",
                table: "FinalApprovalResponse");

            migrationBuilder.DropIndex(
                name: "IX_FinalApprovalRequest_ProductTypeId",
                schema: "Aprv",
                table: "FinalApprovalRequest");

            migrationBuilder.DropIndex(
                name: "IX_ApprovementQueue_ProductTypeId",
                schema: "Aprv",
                table: "ApprovementQueue");

            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                schema: "Fnd",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                schema: "Fnd",
                table: "FundingRequest");

            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                schema: "Aprv",
                table: "FinalApprovalResponse");

            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                schema: "Aprv",
                table: "FinalApprovalRequest");

            migrationBuilder.EnsureSchema(
                name: "lkp");

            migrationBuilder.EnsureSchema(
                name: "lkpCrd");

            migrationBuilder.EnsureSchema(
                name: "lkpVcl");

            migrationBuilder.EnsureSchema(
                name: "lkpPrp");

            migrationBuilder.RenameTable(
                name: "VehicleUse",
                schema: "LkpVcl",
                newName: "VehicleUse",
                newSchema: "lkpVcl");

            migrationBuilder.RenameTable(
                name: "VehicleSpecificationCode",
                schema: "LkpVcl",
                newName: "VehicleSpecificationCode",
                newSchema: "lkpVcl");

            migrationBuilder.RenameTable(
                name: "VehicleModel",
                schema: "LkpVcl",
                newName: "VehicleModel",
                newSchema: "lkpVcl");

            migrationBuilder.RenameTable(
                name: "VehicleMaker",
                schema: "LkpVcl",
                newName: "VehicleMaker",
                newSchema: "lkpVcl");

            migrationBuilder.RenameTable(
                name: "VehicleIdType",
                schema: "LkpVcl",
                newName: "VehicleIdType",
                newSchema: "lkpVcl");

            migrationBuilder.RenameTable(
                name: "VehicleEngineSize",
                schema: "LkpVcl",
                newName: "VehicleEngineSize",
                newSchema: "lkpVcl");

            migrationBuilder.RenameTable(
                name: "VehicleColor",
                schema: "LkpVcl",
                newName: "VehicleColor",
                newSchema: "lkpVcl");

            migrationBuilder.RenameTable(
                name: "VehicleBodyType",
                schema: "LkpVcl",
                newName: "VehicleBodyType",
                newSchema: "lkpVcl");

            migrationBuilder.RenameTable(
                name: "TransmissionType",
                schema: "LkpVcl",
                newName: "TransmissionType",
                newSchema: "lkpVcl");

            migrationBuilder.RenameTable(
                name: "SocialStatus",
                schema: "Lkp",
                newName: "SocialStatus",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "PropertyType",
                schema: "LkpPrp",
                newName: "PropertyType",
                newSchema: "lkpPrp");

            migrationBuilder.RenameTable(
                name: "PropertyLoansProduct",
                schema: "LkpPrp",
                newName: "PropertyLoansProduct",
                newSchema: "lkpPrp");

            migrationBuilder.RenameTable(
                name: "PropertyAge",
                schema: "LkpPrp",
                newName: "PropertyAge",
                newSchema: "lkpPrp");

            migrationBuilder.RenameTable(
                name: "ProductType",
                schema: "Lkp",
                newName: "ProductType",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "PriceType",
                schema: "LkpVcl",
                newName: "PriceType",
                newSchema: "lkpVcl");

            migrationBuilder.RenameTable(
                name: "PersonalLoansProduct",
                schema: "Lkp",
                newName: "PersonalLoansProduct",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "Occupation",
                schema: "Lkp",
                newName: "Occupation",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "Nationality",
                schema: "Lkp",
                newName: "Nationality",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "Mileage",
                schema: "LkpVcl",
                newName: "Mileage",
                newSchema: "lkpVcl");

            migrationBuilder.RenameTable(
                name: "LoanType",
                schema: "Lkp",
                newName: "LoanType",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "JobSector",
                schema: "Lkp",
                newName: "JobSector",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "Gender",
                schema: "Lkp",
                newName: "Gender",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "FeesType",
                schema: "LkpCrd",
                newName: "FeesType",
                newSchema: "lkpCrd");

            migrationBuilder.RenameTable(
                name: "ErrorCode",
                schema: "Lkp",
                newName: "ErrorCode",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "Education",
                schema: "Lkp",
                newName: "Education",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "DwellingType",
                schema: "Lkp",
                newName: "DwellingType",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "CreditCardsProduct",
                schema: "LkpCrd",
                newName: "CreditCardsProduct",
                newSchema: "lkpCrd");

            migrationBuilder.RenameTable(
                name: "Country",
                schema: "Lkp",
                newName: "Country",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "ClientIdType",
                schema: "Lkp",
                newName: "ClientIdType",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "City",
                schema: "Lkp",
                newName: "City",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "BankCode",
                schema: "Lkp",
                newName: "BankCode",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "AttachmentFormat",
                schema: "Lkp",
                newName: "AttachmentFormat",
                newSchema: "lkp");

            migrationBuilder.AddColumn<string>(
                name: "ProductType",
                schema: "Fnd",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
