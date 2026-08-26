using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class AddAutoLeasingPropertyDb : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SignedLoanContractAttachments_AttachmentFormat_AttachmentCode",
                table: "SignedLoanContractAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_SignedLoanContractAttachments_UserLoan_UserLoanId",
                table: "SignedLoanContractAttachments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SignedLoanContractAttachments",
                table: "SignedLoanContractAttachments");

            migrationBuilder.EnsureSchema(
                name: "Vcl");

            migrationBuilder.EnsureSchema(
                name: "Prp");

            migrationBuilder.EnsureSchema(
                name: "Aprv");

            migrationBuilder.EnsureSchema(
                name: "lkp");

            migrationBuilder.EnsureSchema(
                name: "lkpCrd");

            migrationBuilder.EnsureSchema(
                name: "AprvCrd");

            migrationBuilder.EnsureSchema(
                name: "FndCrd");

            migrationBuilder.EnsureSchema(
                name: "Fnd");

            migrationBuilder.EnsureSchema(
                name: "Inq");

            migrationBuilder.EnsureSchema(
                name: "lkpVcl");

            migrationBuilder.EnsureSchema(
                name: "lkpPrp");

            migrationBuilder.EnsureSchema(
                name: "AprvVcl");

            migrationBuilder.RenameTable(
                name: "UserLoan",
                newName: "UserLoan",
                newSchema: "Aprv");

            migrationBuilder.RenameTable(
                name: "SocialStatus",
                newName: "SocialStatus",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "RequestedProviderAttachment",
                newName: "RequestedProviderAttachment",
                newSchema: "Fnd");

            migrationBuilder.RenameTable(
                name: "ProductType",
                newName: "ProductType",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "PersonalLoansProduct",
                newName: "PersonalLoansProduct",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "Occupation",
                newName: "Occupation",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "Nationality",
                newName: "Nationality",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "LoanType",
                newName: "LoanType",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "JobSector",
                newName: "JobSector",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "InvoiceFile",
                newName: "InvoiceFile",
                newSchema: "Aprv");

            migrationBuilder.RenameTable(
                name: "Invoice",
                newName: "Invoice",
                newSchema: "Aprv");

            migrationBuilder.RenameTable(
                name: "InquiryRequest",
                newName: "InquiryRequest",
                newSchema: "Inq");

            migrationBuilder.RenameTable(
                name: "InitInquiry",
                newName: "InitInquiry",
                newSchema: "Inq");

            migrationBuilder.RenameTable(
                name: "InitialFundingRequest",
                newName: "InitialFundingRequest",
                newSchema: "Fnd");

            migrationBuilder.RenameTable(
                name: "Gender",
                newName: "Gender",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "FundingResponseAttachment",
                newName: "FundingResponseAttachment",
                newSchema: "Fnd");

            migrationBuilder.RenameTable(
                name: "FundingResponse",
                newName: "FundingResponse",
                newSchema: "Fnd");

            migrationBuilder.RenameTable(
                name: "FundingRequestAttachment",
                newName: "FundingRequestAttachment",
                newSchema: "Fnd");

            migrationBuilder.RenameTable(
                name: "FundingRequest",
                newName: "FundingRequest",
                newSchema: "Fnd");

            migrationBuilder.RenameTable(
                name: "FinalApprovalResponse",
                newName: "FinalApprovalResponse",
                newSchema: "Aprv");

            migrationBuilder.RenameTable(
                name: "FinalApprovalRequestAttachment",
                newName: "FinalApprovalRequestAttachment",
                newSchema: "Aprv");

            migrationBuilder.RenameTable(
                name: "FinalApprovalRequest",
                newName: "FinalApprovalRequest",
                newSchema: "Aprv");

            migrationBuilder.RenameTable(
                name: "ErrorCode",
                newName: "ErrorCode",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "Education",
                newName: "Education",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "DwellingType",
                newName: "DwellingType",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "Country",
                newName: "Country",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "ClientIdType",
                newName: "ClientIdType",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "City",
                newName: "City",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "BankCode",
                newName: "BankCode",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "AttachmentFormat",
                newName: "AttachmentFormat",
                newSchema: "lkp");

            migrationBuilder.RenameTable(
                name: "ApprovementQueue",
                newName: "ApprovementQueue",
                newSchema: "Aprv");

            migrationBuilder.RenameTable(
                name: "Agreement",
                newName: "Agreement",
                newSchema: "Aprv");

            migrationBuilder.RenameTable(
                name: "SignedLoanContractAttachments",
                newName: "SignedLoanContractAttachment",
                newSchema: "Aprv");

            migrationBuilder.RenameIndex(
                name: "IX_SignedLoanContractAttachments_UserLoanId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                newName: "IX_SignedLoanContractAttachment_UserLoanId");

            migrationBuilder.RenameIndex(
                name: "IX_SignedLoanContractAttachments_AttachmentCode",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                newName: "IX_SignedLoanContractAttachment_AttachmentCode");

            migrationBuilder.AddColumn<string>(
                name: "ReferenceId",
                table: "FundingIban",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreditCardsProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "OwnerDOB",
                schema: "Inq",
                table: "InquiryRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerNationalId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerPhoneNo",
                schema: "Inq",
                table: "InquiryRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PropertyLoansProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "PropertyValue",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QuotationPdf",
                schema: "Inq",
                table: "InquiryRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SAQDate",
                schema: "Inq",
                table: "InquiryRequest",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "SAQNo",
                schema: "Inq",
                table: "InquiryRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SourceOfProperty",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "StructureNo",
                schema: "Inq",
                table: "InquiryRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleMakerId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleModelId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VehicleModelYear",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "VehicleValue",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "BaiscMonthlySalary",
                schema: "Fnd",
                table: "InitialFundingRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "CreditCardsProductTypId",
                schema: "Fnd",
                table: "InitialFundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FinancePeriod",
                schema: "Fnd",
                table: "InitialFundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "FirstPayment",
                schema: "Fnd",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JobSector",
                schema: "Fnd",
                table: "InitialFundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "LoanAmount",
                schema: "Fnd",
                table: "InitialFundingRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ProductType",
                schema: "Fnd",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductTypes",
                schema: "Fnd",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QuotationNo",
                schema: "Fnd",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "SimahClientId",
                schema: "Fnd",
                table: "InitialFundingRequest",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "SimahReport",
                schema: "Fnd",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreditCardDescription",
                schema: "Fnd",
                table: "FundingResponse",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreditCardFeatures",
                schema: "Fnd",
                table: "FundingResponse",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreditCardName",
                schema: "Fnd",
                table: "FundingResponse",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreditCardsProductTypeId",
                schema: "Fnd",
                table: "FundingResponse",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "DownPayments",
                schema: "Fnd",
                table: "FundingResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FinalPayments",
                schema: "Fnd",
                table: "FundingResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "FirstPayment",
                schema: "Fnd",
                table: "FundingResponse",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "AqarDetailId",
                schema: "Fnd",
                table: "FundingRequest",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "SelectedVehicleId",
                schema: "Fnd",
                table: "FundingRequest",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                schema: "Aprv",
                table: "FinalApprovalResponse",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "TimeOfDeposited",
                schema: "Aprv",
                table: "FinalApprovalResponse",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreditCardDescription",
                schema: "Aprv",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreditCardFeatures",
                schema: "Aprv",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreditCardName",
                schema: "Aprv",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreditCardType",
                schema: "Aprv",
                table: "FinalApprovalRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "InterestRateType",
                schema: "Aprv",
                table: "FinalApprovalRequest",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "UserCreditCardId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UserVehcileId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SignedLoanContractAttachment",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "AdditionalDriver",
                schema: "Vcl",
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
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    DriverId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ExternalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfBirth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PermissibleDrivingRatio = table.Column<int>(type: "int", nullable: false),
                    InquiryRequestId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdditionalDriver", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdditionalDriver_InquiryRequest_InquiryRequestId",
                        column: x => x.InquiryRequestId,
                        principalSchema: "Inq",
                        principalTable: "InquiryRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AqarProvider",
                schema: "Prp",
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
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Key = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ServiceUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Token = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AqarProvider", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AqarRequest",
                schema: "Prp",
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
                    ReferenceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExternalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClientId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PropertyTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PropertyCityId = table.Column<int>(type: "int", nullable: false),
                    InquiryRequestId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AqarRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AqarRequest_InquiryRequest_InquiryRequestId",
                        column: x => x.InquiryRequestId,
                        principalSchema: "Inq",
                        principalTable: "InquiryRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CreditCardsProduct",
                schema: "lkpCrd",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreditCardsProduct", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeesType",
                schema: "lkpCrd",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeesType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Mileage",
                schema: "lkpVcl",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mileage", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PriceType",
                schema: "lkpVcl",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyAge",
                schema: "lkpPrp",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyAge", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyLoansProduct",
                schema: "lkpPrp",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyLoansProduct", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyType",
                schema: "lkpPrp",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SayarahRequest",
                schema: "Vcl",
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
                    ReferenceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExternalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClientId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleMakerCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleModelCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleModelYear = table.Column<int>(type: "int", nullable: false),
                    NewVehicle = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SayarahRequest", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransmissionType",
                schema: "lkpVcl",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransmissionType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserCreditCard",
                schema: "AprvCrd",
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
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ExternalId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ReferenceId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ProviderId = table.Column<long>(type: "bigint", nullable: false),
                    ProviderName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TransferDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeliverProduct = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false),
                    QuotationNo = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IsContractSignedByNafith = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserCreditCard", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserCreditCard_Provider_ProviderId",
                        column: x => x.ProviderId,
                        principalTable: "Provider",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserCreditCard_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserVehcile",
                schema: "AprvVcl",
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
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ExternalId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ReferenceId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ProviderId = table.Column<long>(type: "bigint", nullable: false),
                    ProviderName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false),
                    QuotationNo = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    VehicleIdTypeCode = table.Column<int>(type: "int", nullable: false),
                    VehicleId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstimatedVehicleDeliveryTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeliveredDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsContractSignedByNafith = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserVehcile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserVehcile_Provider_ProviderId",
                        column: x => x.ProviderId,
                        principalTable: "Provider",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserVehcile_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "VehicleBodyType",
                schema: "lkpVcl",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleBodyType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleColor",
                schema: "lkpVcl",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleColor", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleEngineSize",
                schema: "lkpVcl",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleEngineSize", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleIdType",
                schema: "lkpVcl",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleIdType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleMaker",
                schema: "lkpVcl",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleMaker", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleSpecificationCode",
                schema: "lkpVcl",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleSpecificationCode", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleUse",
                schema: "lkpVcl",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleUse", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WatheqDetails",
                schema: "Prp",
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
                    SaqNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerNationalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Request = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeedStatus = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WatheqDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AqarResponse",
                schema: "Prp",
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
                    ReferenceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusCode = table.Column<int>(type: "int", nullable: false),
                    Errors = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuotationNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuotationExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    QuotationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AqarRequestId = table.Column<long>(type: "bigint", nullable: false),
                    ProviderId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AqarResponse", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AqarResponse_AqarRequest_AqarRequestId",
                        column: x => x.AqarRequestId,
                        principalSchema: "Prp",
                        principalTable: "AqarRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AqarResponse_Provider_ProviderId",
                        column: x => x.ProviderId,
                        principalTable: "Provider",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FinalApprovalFees",
                schema: "AprvCrd",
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
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    FeesValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PercentageValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FinalApprovalResponseId = table.Column<long>(type: "bigint", nullable: false),
                    FeesTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinalApprovalFees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinalApprovalFees_FeesType_FeesTypeId",
                        column: x => x.FeesTypeId,
                        principalSchema: "lkpCrd",
                        principalTable: "FeesType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FinalApprovalFees_FinalApprovalResponse_FinalApprovalResponseId",
                        column: x => x.FinalApprovalResponseId,
                        principalSchema: "Aprv",
                        principalTable: "FinalApprovalResponse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FundingFees",
                schema: "FndCrd",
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
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    FeesValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PercentageValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FundingResponseId = table.Column<long>(type: "bigint", nullable: false),
                    FeesTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FundingFees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FundingFees_FeesType_FeesTypeId",
                        column: x => x.FeesTypeId,
                        principalSchema: "lkpCrd",
                        principalTable: "FeesType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FundingFees_FundingResponse_FundingResponseId",
                        column: x => x.FundingResponseId,
                        principalSchema: "Fnd",
                        principalTable: "FundingResponse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SayarahResponse",
                schema: "Vcl",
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
                    ReferenceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusCode = table.Column<int>(type: "int", nullable: false),
                    Errors = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuotationNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuotationExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    QuotationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SayarahRequestId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SayarahResponse", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SayarahResponse_SayarahRequest_SayarahRequestId",
                        column: x => x.SayarahRequestId,
                        principalSchema: "Vcl",
                        principalTable: "SayarahRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleModel",
                schema: "lkpVcl",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleMakerId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleModel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleModel_VehicleMaker_VehicleMakerId",
                        column: x => x.VehicleMakerId,
                        principalSchema: "lkpVcl",
                        principalTable: "VehicleMaker",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourtDetails",
                schema: "Prp",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeedSource = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeedCity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WatheqDetailId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourtDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourtDetails_WatheqDetails_WatheqDetailId",
                        column: x => x.WatheqDetailId,
                        principalSchema: "Prp",
                        principalTable: "WatheqDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeedDetails",
                schema: "Prp",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeedNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeedSerial = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeedDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeedText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WatheqDetailId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeedDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeedDetails_WatheqDetails_WatheqDetailId",
                        column: x => x.WatheqDetailId,
                        principalSchema: "Prp",
                        principalTable: "WatheqDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeedInfo",
                schema: "Prp",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeedArea = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DeedAreaText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRealEstateConstrained = table.Column<bool>(type: "bit", nullable: false),
                    IsRealEstateHalted = table.Column<bool>(type: "bit", nullable: false),
                    IsRealEstateMortgaged = table.Column<bool>(type: "bit", nullable: false),
                    IsRealEstateTestamented = table.Column<bool>(type: "bit", nullable: false),
                    WatheqDetailId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeedInfo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeedInfo_WatheqDetails_WatheqDetailId",
                        column: x => x.WatheqDetailId,
                        principalSchema: "Prp",
                        principalTable: "WatheqDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeedLimitsDetails",
                schema: "Prp",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NorthLimitName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NorthLimitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NorthLimitLength = table.Column<float>(type: "real", nullable: false),
                    NorthLimitLengthChar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SouthLimitName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SouthLimitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SouthLimitLength = table.Column<float>(type: "real", nullable: false),
                    SouthLimitLengthChar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EastLimitName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EastLimitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EastLimitLength = table.Column<float>(type: "real", nullable: false),
                    EastLimitLengthChar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WestLimitName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WestLimitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WestLimitLength = table.Column<float>(type: "real", nullable: false),
                    WestLimitLengthChar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WatheqDetailId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeedLimitsDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeedLimitsDetails_WatheqDetails_WatheqDetailId",
                        column: x => x.WatheqDetailId,
                        principalSchema: "Prp",
                        principalTable: "WatheqDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OwnerDetails",
                schema: "Prp",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OwnerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirthDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdTypeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nationality = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwningArea = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OwningAmount = table.Column<int>(type: "int", nullable: false),
                    Constrained = table.Column<int>(type: "int", nullable: false),
                    Halt = table.Column<int>(type: "int", nullable: false),
                    Pawned = table.Column<int>(type: "int", nullable: false),
                    Testament = table.Column<int>(type: "int", nullable: false),
                    WatheqDetailId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OwnerDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OwnerDetails_WatheqDetails_WatheqDetailId",
                        column: x => x.WatheqDetailId,
                        principalSchema: "Prp",
                        principalTable: "WatheqDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RealEstateDetails",
                schema: "Prp",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeedSerial = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegionCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CityCode = table.Column<int>(type: "int", nullable: false),
                    CityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RealEstateTypeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LandNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PlanNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Area = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AreaText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DistrictCode = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DistrictName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Constrained = table.Column<int>(type: "int", nullable: false),
                    Halt = table.Column<int>(type: "int", nullable: false),
                    Pawned = table.Column<int>(type: "int", nullable: false),
                    Testament = table.Column<int>(type: "int", nullable: false),
                    IsNorthRiyadhExceptioned = table.Column<int>(type: "int", nullable: false),
                    WatheqDetailId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RealEstateDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RealEstateDetails_WatheqDetails_WatheqDetailId",
                        column: x => x.WatheqDetailId,
                        principalSchema: "Prp",
                        principalTable: "WatheqDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AqarDetail",
                schema: "Prp",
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
                    PropertyCode = table.Column<int>(type: "int", nullable: false),
                    PropertyFile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PropertyPicture = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AqarResponseId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AqarDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AqarDetail_AqarResponse_AqarResponseId",
                        column: x => x.AqarResponseId,
                        principalSchema: "Prp",
                        principalTable: "AqarResponse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleDetail",
                schema: "Vcl",
                columns: table => new
                {
                    CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleId = table.Column<int>(type: "int", nullable: false),
                    VehicleModelYear = table.Column<int>(type: "int", nullable: false),
                    VehicleIdTypeCode = table.Column<int>(type: "int", nullable: true),
                    VehicleIdTypeId = table.Column<int>(type: "int", nullable: true),
                    VehicleMakerCode = table.Column<int>(type: "int", nullable: true),
                    VehicleMakerId = table.Column<int>(type: "int", nullable: true),
                    VehicleModelCode = table.Column<int>(type: "int", nullable: true),
                    VehicleModelId = table.Column<int>(type: "int", nullable: true),
                    VehicleMajorColorCode = table.Column<int>(type: "int", nullable: true),
                    VehicleMajorColorId = table.Column<int>(type: "int", nullable: true),
                    VehicleBodyTypeCode = table.Column<int>(type: "int", nullable: true),
                    VehicleBodyTypeId = table.Column<int>(type: "int", nullable: true),
                    VehicleRegPlaceCode = table.Column<int>(type: "int", nullable: false),
                    VehicleRegExpiryDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleCylinders = table.Column<int>(type: "int", nullable: false),
                    VehicleWeight = table.Column<int>(type: "int", nullable: false),
                    VehicleLoad = table.Column<int>(type: "int", nullable: false),
                    VehicleOwnerTransfer = table.Column<bool>(type: "bit", nullable: false),
                    VehicleChassisNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleOwnerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleValue = table.Column<long>(type: "bigint", nullable: false),
                    DeductibleValue = table.Column<long>(type: "bigint", nullable: false),
                    VehicleEngineSizeCode = table.Column<int>(type: "int", nullable: false),
                    VehicleUseCode = table.Column<int>(type: "int", nullable: false),
                    VehicleMileage = table.Column<int>(type: "int", nullable: false),
                    VehicleTransmissionTypeCode = table.Column<int>(type: "int", nullable: false),
                    VehicleMileageExpectedAnnualCode = table.Column<int>(type: "int", nullable: false),
                    VehicleAxleWeight = table.Column<int>(type: "int", nullable: false),
                    VehicleModification = table.Column<bool>(type: "bit", nullable: false),
                    VehicleModificationDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SayarahResponseId = table.Column<long>(type: "bigint", nullable: false),
                    VehicleMajorColor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleRegPlace = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehiclePicture = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleMakerLogo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleFuel = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleDetail_City_VehicleRegPlaceCode",
                        column: x => x.VehicleRegPlaceCode,
                        principalSchema: "lkp",
                        principalTable: "City",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleDetail_Mileage_VehicleMileageExpectedAnnualCode",
                        column: x => x.VehicleMileageExpectedAnnualCode,
                        principalSchema: "lkpVcl",
                        principalTable: "Mileage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleDetail_SayarahResponse_SayarahResponseId",
                        column: x => x.SayarahResponseId,
                        principalSchema: "Vcl",
                        principalTable: "SayarahResponse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleDetail_TransmissionType_VehicleTransmissionTypeCode",
                        column: x => x.VehicleTransmissionTypeCode,
                        principalSchema: "lkpVcl",
                        principalTable: "TransmissionType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleDetail_VehicleBodyType_VehicleBodyTypeId",
                        column: x => x.VehicleBodyTypeId,
                        principalSchema: "lkpVcl",
                        principalTable: "VehicleBodyType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VehicleDetail_VehicleColor_VehicleMajorColorId",
                        column: x => x.VehicleMajorColorId,
                        principalSchema: "lkpVcl",
                        principalTable: "VehicleColor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VehicleDetail_VehicleEngineSize_VehicleEngineSizeCode",
                        column: x => x.VehicleEngineSizeCode,
                        principalSchema: "lkpVcl",
                        principalTable: "VehicleEngineSize",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleDetail_VehicleIdType_VehicleIdTypeId",
                        column: x => x.VehicleIdTypeId,
                        principalSchema: "lkpVcl",
                        principalTable: "VehicleIdType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VehicleDetail_VehicleMaker_VehicleMakerId",
                        column: x => x.VehicleMakerId,
                        principalSchema: "lkpVcl",
                        principalTable: "VehicleMaker",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VehicleDetail_VehicleModel_VehicleModelId",
                        column: x => x.VehicleModelId,
                        principalSchema: "lkpVcl",
                        principalTable: "VehicleModel",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VehicleDetail_VehicleUse_VehicleUseCode",
                        column: x => x.VehicleUseCode,
                        principalSchema: "lkpVcl",
                        principalTable: "VehicleUse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RealEstateBorderDetails",
                schema: "Prp",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NorthLimitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NorthLimitLength = table.Column<float>(type: "real", nullable: false),
                    NorthLimitLengthChar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SouthLimitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SouthLimitLength = table.Column<float>(type: "real", nullable: false),
                    SouthLimitLengthChar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EastLimitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EastLimitLength = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EastLimitLengthChar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WestLimitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WestLimitLength = table.Column<float>(type: "real", nullable: false),
                    WestLimitLengthChar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RealEstateDetailId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RealEstateBorderDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RealEstateBorderDetails_RealEstateDetails_RealEstateDetailId",
                        column: x => x.RealEstateDetailId,
                        principalSchema: "Prp",
                        principalTable: "RealEstateDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AdditionalInformation",
                schema: "Prp",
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
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    PropertyType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Electricity = table.Column<bool>(type: "bit", nullable: false),
                    Facade = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Water = table.Column<bool>(type: "bit", nullable: false),
                    PropertyLength = table.Column<int>(type: "int", nullable: false),
                    PropertyWidth = table.Column<int>(type: "int", nullable: false),
                    TotalFloors = table.Column<int>(type: "int", nullable: false),
                    Furniture = table.Column<bool>(type: "bit", nullable: false),
                    NumberofParkings = table.Column<int>(type: "int", nullable: false),
                    Apartments = table.Column<int>(type: "int", nullable: false),
                    PropertyAgeId = table.Column<int>(type: "int", nullable: false),
                    Age = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AqarDetailId = table.Column<long>(type: "bigint", nullable: true),
                    InitialFundingRequestId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdditionalInformation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdditionalInformation_AqarDetail_AqarDetailId",
                        column: x => x.AqarDetailId,
                        principalSchema: "Prp",
                        principalTable: "AqarDetail",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AdditionalInformation_InitialFundingRequest_InitialFundingRequestId",
                        column: x => x.InitialFundingRequestId,
                        principalSchema: "Fnd",
                        principalTable: "InitialFundingRequest",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AdditionalInformation_PropertyAge_PropertyAgeId",
                        column: x => x.PropertyAgeId,
                        principalSchema: "lkpPrp",
                        principalTable: "PropertyAge",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContentsOfProperty",
                schema: "Prp",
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
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    BedRooms = table.Column<int>(type: "int", nullable: false),
                    BathRooms = table.Column<int>(type: "int", nullable: false),
                    LivingRooms = table.Column<int>(type: "int", nullable: false),
                    LandArea = table.Column<int>(type: "int", nullable: false),
                    BuiltUpArea = table.Column<int>(type: "int", nullable: false),
                    AqarDetailId = table.Column<long>(type: "bigint", nullable: true),
                    InitialFundingRequestId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContentsOfProperty", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContentsOfProperty_AqarDetail_AqarDetailId",
                        column: x => x.AqarDetailId,
                        principalSchema: "Prp",
                        principalTable: "AqarDetail",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ContentsOfProperty_InitialFundingRequest_InitialFundingRequestId",
                        column: x => x.InitialFundingRequestId,
                        principalSchema: "Fnd",
                        principalTable: "InitialFundingRequest",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FeaturesAndAmenities",
                schema: "Prp",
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
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    Yard = table.Column<bool>(type: "bit", nullable: false),
                    MaidsRoom = table.Column<bool>(type: "bit", nullable: false),
                    DriverRoom = table.Column<bool>(type: "bit", nullable: false),
                    WalkInCloset = table.Column<bool>(type: "bit", nullable: false),
                    Annex = table.Column<bool>(type: "bit", nullable: false),
                    RoofTop = table.Column<bool>(type: "bit", nullable: false),
                    IndoorParking = table.Column<bool>(type: "bit", nullable: false),
                    AdditionalStairCasee = table.Column<bool>(type: "bit", nullable: false),
                    TwoSeparateEntrances = table.Column<bool>(type: "bit", nullable: false),
                    AqarDetailId = table.Column<long>(type: "bigint", nullable: true),
                    InitialFundingRequestId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeaturesAndAmenities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeaturesAndAmenities_AqarDetail_AqarDetailId",
                        column: x => x.AqarDetailId,
                        principalSchema: "Prp",
                        principalTable: "AqarDetail",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FeaturesAndAmenities_InitialFundingRequest_InitialFundingRequestId",
                        column: x => x.InitialFundingRequestId,
                        principalSchema: "Fnd",
                        principalTable: "InitialFundingRequest",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FixturesAndFittings",
                schema: "Prp",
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
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    GypsumBoardDecoration = table.Column<bool>(type: "bit", nullable: false),
                    ElectricalGarageDoor = table.Column<bool>(type: "bit", nullable: false),
                    PorcelainFlooring = table.Column<bool>(type: "bit", nullable: false),
                    AqarDetailId = table.Column<long>(type: "bigint", nullable: true),
                    InitialFundingRequestId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FixturesAndFittings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FixturesAndFittings_AqarDetail_AqarDetailId",
                        column: x => x.AqarDetailId,
                        principalSchema: "Prp",
                        principalTable: "AqarDetail",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FixturesAndFittings_InitialFundingRequest_InitialFundingRequestId",
                        column: x => x.InitialFundingRequestId,
                        principalSchema: "Fnd",
                        principalTable: "InitialFundingRequest",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "LocationAndNearby",
                schema: "Prp",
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
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    PropertyCoordinates = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PropertyAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    PropertyCity = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    PropertyCityCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    AqarDetailId = table.Column<long>(type: "bigint", nullable: true),
                    InitialFundingRequestId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationAndNearby", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocationAndNearby_AqarDetail_AqarDetailId",
                        column: x => x.AqarDetailId,
                        principalSchema: "Prp",
                        principalTable: "AqarDetail",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LocationAndNearby_City_CityId",
                        column: x => x.CityId,
                        principalSchema: "lkp",
                        principalTable: "City",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LocationAndNearby_InitialFundingRequest_InitialFundingRequestId",
                        column: x => x.InitialFundingRequestId,
                        principalSchema: "Fnd",
                        principalTable: "InitialFundingRequest",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "VehicleSpecification",
                schema: "Vcl",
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
                        principalSchema: "Vcl",
                        principalTable: "VehicleDetail",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "lkpCrd",
                table: "CreditCardsProduct",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, " بطاقة بلاتينيوم الائتمانية ", "Platinum Credit Card" },
                    { 2, 2, true, " بطاقة بلاتينيوم بلس ", "Platinum Plus Card" },
                    { 3, 3, true, " بطاقة مزيد للاسترجاع النقدي ", "More Cash Recovery Card" },
                    { 4, 4, true, " بطاقة إنفينيت ", "Infinite Card" },
                    { 5, 5, true, " بطاقة فيزا الكلاسيكية ", "Classic Visa Card" },
                    { 6, 6, true, " بطاقة ماستر كارد كلاسيك ", "Mastercard Classic Card" },
                    { 7, 7, true, " بطاقة فيزا الذهبية ", "Visa Gold Card" },
                    { 8, 8, true, " بطاقة ماستر كارد الذهبية ", "Master Cardold Card" },
                    { 9, 9, true, " بطاقة فيزا الذهبية توافق ", "Visa Gold Card Agrees" },
                    { 10, 10, true, " Visa Classic ", "Visa Classic" },
                    { 11, 11, true, " بطاقة ماستر كارد تيتانيوم ", "Master CardTitanium Card" },
                    { 12, 12, true, " بطاقة ماستر كارد بلاتينيوم ", "Mastercard Platinum Card" },
                    { 13, 13, true, " بطاقة فيزا بلاتينيوم ", "Visa Platinum Card" },
                    { 14, 14, true, " Agrees بطاقة فيزا بلاتينيوم توافق ", "Visa Platinum Card" },
                    { 15, 15, true, " بطاقة فيزا سيجنتشر ", "Visa Signal Card" },
                    { 16, 16, true, " بطاقة فيزا انفينيت ", "Visa Infinite Card" },
                    { 17, 17, true, " بطاقة ماستر كارد وورلد ", "World Card" },
                    { 18, 18, true, null, "Visa Infinite card agrees بطاقة فيزا انفينيت توافق " },
                    { 19, 19, true, "  بطاقة فيزا الخطوط الجوية الفرنسية و الملكية الهولندية - بلاتينيوم", "Visa card for French and Royal Netherlands - Platinum Airlines" },
                    { 20, 20, true, "  بطاقة فيزا الخطوط الجوية الفرنسية و الملكية الهولندية - سيجنتشر", "Visa card for French and Royal Dutch Airlines - Siegencher" },
                    { 21, 21, true, "  بطاقة فيزا إنفينيت الخطوط الجوية الفرنسية و الملكية الهولندية", "Visa Infinite card for French and Royal Dutch Airlines" },
                    { 22, 22, true, " بطاقة فيزا بلاتينيوم توافق الخطوط الجوية الفرنسية و الملكية الهولندية", "Visa Platinum card approves French and Royal Dutch Airlines" },
                    { 23, 23, true, "  بطاقة فيزا سيجنتشر توافق الخطوط الجوية الفرنسية و الملكية الهولندية", "Visa Siegencher card agrees with French and Royal Dutch Airlines" },
                    { 24, 24, true, " بطاقة فيزا إنفينيت توافق الخطوط الجوية الفرنسية و الملكية الهولندية", "Visa Infinite card approves French and Royal Dutch Airlines" },
                    { 25, 25, true, " - Your Wage	بطاقة رواتب العمالة المنزلية - أجرك", "Property Worker's Salary Card" },
                    { 26, 26, true, " بطاقة الذهبية", "Gold Card" },
                    { 27, 27, true, " بطاقة التايتينيوم", "Titinium Card" },
                    { 28, 28, true, " بطاقة البلاتينية", "Platinum Card" },
                    { 29, 29, true, "  بطاقة وورلد", "World Card" },
                    { 30, 30, true, " بطاقة الفرسان البلاتينية", "Platinum Cavalry Card" },
                    { 31, 31, true, "  بطاقة الفرسان فيزا الحد الائتماني المنخفض للحد الائتماني اقل من ١٠٠٠", "Riders Visa has a low credit limit of less than 1000" },
                    { 32, 32, true, "  بطاقة قطاف تيتانيوم", "Titanium Hook Card" },
                    { 33, 33, true, " Titanium Hat بطاقة الحد الأدنى قطاف تيتانيوم", "Minimum Card" },
                    { 34, 34, true, " بطاقة الفرسان فيزا الحد الائتماني المنخفض للحد الائتماني أكثر من ١٠٠٠", "Riders Visa Credit Low Credit Limit over 1000" },
                    { 35, 35, true, " بطاقة ماستركارد تيتانيوم الائتمانية", "Mastercard Titanium Credit Card" },
                    { 36, 36, true, "  بطاقة ماستر كارد ورلدإليت الائتمانية", "Mastercard Worldalet Credit Card" },
                    { 37, 37, true, "  بطاقة أجواء إنفينيت الائتمانية", "Infinite Weather Credit Card" },
                    { 38, 38, true, "	بطاقة أجواء سيجنتشر الائتمانية", "Siegencher's Weather Credit Card" },
                    { 39, 39, true, "  بطاقة أجواء البلاتينية الائتمانية", "Platinum Weather Credit Card" },
                    { 40, 40, true, "  بطاقات الجزيرة إنفينبت الائتمانية", "Island Infinite credit cards" },
                    { 41, 41, true, "	بطاقات الجزيرة البلاتينية الائتمانية", "Island's Platinum Credit Cards" },
                    { 42, 42, true, " بطاقات الجزيرة الكلاسيكية الائتمانية", "Island Classic credit cards" }
                });

            migrationBuilder.InsertData(
                schema: "lkpCrd",
                table: "CreditCardsProduct",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 43, 43, true, "  بطاقة العملات ذات الحد الائتماني المنخفض", "Low Credit Limit Currency Card" },
                    { 44, 45, true, "  بطاقة طموح ذات الحد الائتماني المنخفض", "An ambitious low - credit card" },
                    { 45, 46, true, " بطاقة ساب بريميير", "Saab Premier Card" },
                    { 46, 47, true, " بطاقة ساب الإمارات", "Saab UAE Card" },
                    { 47, 48, true, "  بطاقة ساب أدفانس", "Saab Advans Card" },
                    { 48, 49, true, "  بطاقة ساب البلاتينية", "Saab Platinum Card" },
                    { 49, 50, true, "  بطاقة ساب تيتانيوم", "Saab Titanium Card" },
                    { 50, 51, true, " ساب بطاقتي", "Sap my card" },
                    { 51, 52, true, "  بطاقة ساب الكلاسيكية", "SAP Classic Card" },
                    { 52, 53, true, " بطاقة ساب عملتي", "Saab's card did my job." },
                    { 53, 54, true, "ماستركارد تيتانيوم", "Mastercard Titanium " },
                    { 54, 55, true, " فيزا الأساسية * للعملاء الحاليين", "Basic Visa * for existing clients" },
                    { 55, 56, true, "ماستركارد بلاتينيوم", "Mastercard Platinum " },
                    { 56, 57, true, "  فيزا بلاتينيوم * للعملاء الحاليين", "Visa Platinum * for current customers" },
                    { 57, 58, true, " بطاقة بلاتينيوم", "Platinum Card" },
                    { 58, 59, true, " بطاقة سيجنيتشر", "Signitcher Card" },
                    { 59, 60, true, " بطاقة انفينيت", "Infinite Card" },
                    { 60, 61, true, " البطاقات الإئتمانية(حسم شهري)", "Credit cards(monthly resolution)" },
                    { 61, 62, true, "  بطاقة ائتمانية منخفضة الرصيد(تسوق)", "Low credit card(shopping)" },
                    { 62, 63, true, " بطاقة ائتمانية منخفضة الرصيد", "Low - balance credit card" },
                    { 63, 64, true, "  بطاقة الفرسان منخفضة الرصيد", "Low - balance cavalry card" },
                    { 64, 65, true, "	بطاقة سفر بلس منخفضة الرصيد", "Paul's low-balance travel card" },
                    { 65, 66, true, " بطاقة وورلد ماستركارد الائتمانية", "World Mastercard credit card " },
                    { 66, 67, true, "  بطاقة فيزا سيغنتشر الائتمانية", "Visa Seguncher Credit Card" },
                    { 67, 68, true, "  بطاقة وورلد إيليت ماستركارد الائتمانية", "World Ellet Mastercard credit card" },
                    { 68, 69, true, "  بطاقة فيزا سيغنتشر كاش باك الائتمانية", "Visa Tech Cash Pak Credit Card" },
                    { 69, 70, true, "  بطاقة فيزا سيغنتشر الائتمانية للسيدات", "Visa Singer Ladies Credit Card" },
                    { 70, 71, true, " بطاقة فيزا البلاتينية الائتمانية", "Visa Platinum Credit Card" },
                    { 71, 72, true, " Mastercard بطاقة تيتانيوم الائتمانية ماستركارد", "Titanium Credit Card" },
                    { 72, 73, true, "  بطاقة مسبقة الدفع", "Pre - payment card" },
                    { 73, 74, true, "  البطاقة الرقمية", "Digital Card" },
                    { 74, 75, true, "  العادية(بلاتينية)", "Normal(platinum) " },
                    { 75, 76, true, "  المملكة(بلاتينية)", "The Kingdom(Platinum)" },
                    { 76, 77, true, " سوني(بلاتينية)", "Sony(Platinum)" },
                    { 77, 78, true, "  بطاقة فيزا الفضية", "Visa Silver Card" },
                    { 78, 79, true, "  بطاقة فيزا الذهبية", "Visa Gold Card" },
                    { 79, 80, true, "  بطاقة فيزا البلاتينية", "Visa Platinum Card" },
                    { 80, 81, true, "  فيزا سيغنتشر", "Visa Seguncher" },
                    { 81, 82, true, " بطاقة ماستركارد الكلاسيكية", "Classic Mastercard Card" },
                    { 82, 83, true, " ماستركارد تيتانيوم", "Mastercard Titanium" },
                    { 83, 84, true, "  بطاقة ماستركارد البلاتينية", "Mastercard Platinum Card" },
                    { 84, 85, true, "  بطاقة وورلد", "World Card" }
                });

            migrationBuilder.InsertData(
                schema: "lkpCrd",
                table: "CreditCardsProduct",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 85, 86, true, " البطاقة البلاتينية", "Platinum Card" },
                    { 86, 87, true, " بطاقة فيزا الفضية الائتمانية", "Visa Silver Credit Card" },
                    { 87, 88, true, "  بطاقة فيزا البلاتينية", "Visa Platinum Card" },
                    { 88, 89, true, " بطاقة فيزا سيغنتشر", "Visa Seguncher Card" },
                    { 89, 90, true, "  بطاقة فيزا انفينيت", "Visa Infinite Card" },
                    { 90, 91, true, " بطاقة انفينيت", "Infinite Card" },
                    { 91, 92, true, " بطاقة سيغنتشر", "Signitcher Card" },
                    { 92, 93, true, " بطاقة أميال العربي ورلد", "Arab World Miles Card" },
                    { 93, 94, true, " بطاقة أميال العربي", "Arab Miles Card" },
                    { 94, 95, true, " بطاقة بلاتينوم", "Platinum Card" },
                    { 95, 96, true, " بطاقة تيتـانيــوم", "Titanium Card" },
                    { 96, 97, true, " and Gold بطاقة كلاسيك ", "Classic Card" }
                });

            migrationBuilder.InsertData(
                schema: "lkpCrd",
                table: "FeesType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "الرسوم السنوية", "Annual Fees" },
                    { 2, 2, true, "معدل النسبة السنوية", "Annual ratio rate" },
                    { 3, 3, true, "الرسوم السنوية للبطاقة الإضافية", "Annual fees for the extra card" },
                    { 4, 4, true, "رسوم البطاقة البديلة", "Replacement card fees" },
                    { 5, 5, true, "رسوم إصدار البطاقة الدولية البديلة", "International alternative card issuance fees" },
                    { 6, 6, true, "النقد مع رسوم السحب", "Cash with draw fees" },
                    { 7, 7, true, "كشف حساب بديل إضافي", "Additional alternative account statement" },
                    { 8, 8, true, "الاعتراض على عملية", "Objection to an operation" },
                    { 9, 9, true, "رسوم إضافية للمعاملات بخلاف الريال السعودي", "Additional fees for transactions other than SAR" },
                    { 10, 10, true, "الرسوم الإدارية", "Admin Fees" }
                });

            migrationBuilder.InsertData(
                schema: "lkpVcl",
                table: "Mileage",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "أقل من 50000 )كيلومتر (", "Less than 50,000 KM" },
                    { 2, 2, true, "من 50000 إلى 100000 )كيلومتر (", "50,000 - 100,000 KM" },
                    { 3, 3, true, "أكثر من 100000 )كيلومتر (", "More than 100,000 KM" }
                });

            migrationBuilder.InsertData(
                schema: "lkpPrp",
                table: "PropertyAge",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "من 1 الى 10", "1 to 10" },
                    { 2, 2, true, "من 11 الى 20", "11 to 20" },
                    { 3, 3, true, "أكثر من 20", "20 and above" }
                });

            migrationBuilder.InsertData(
                schema: "lkpPrp",
                table: "PropertyLoansProduct",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "شراء وحدة سكنية جاهزة", "Purchase of ready housing unit" },
                    { 2, 2, true, "شراء وحدة سكنية غير مكتملة", "Purchasing an unfinished housing unit" },
                    { 3, 3, true, "البناء الذاتي", "Self-construction" },
                    { 4, 4, true, "شراء أرض", "Land purchase" },
                    { 5, 5, true, "الرهن العقاري", "Mortgage" },
                    { 6, 6, true, "صندوق التنمية العقاري", "Real-Estate development fund" }
                });

            migrationBuilder.InsertData(
                schema: "lkpPrp",
                table: "PropertyType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "شقة", "Apartment" },
                    { 2, 2, true, "عمارة", "Building" },
                    { 3, 3, true, "دوبلكس", "Duplex" },
                    { 4, 4, true, "أرض", "Land" },
                    { 5, 5, true, "فيلا", "Villa" }
                });

            migrationBuilder.InsertData(
                schema: "lkpVcl",
                table: "TransmissionType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "يدوي", "Manual" },
                    { 2, 2, true, "أوتوماتيك", "Automatic" }
                });

            migrationBuilder.InsertData(
                schema: "lkpVcl",
                table: "VehicleBodyType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[] { 1, 1, true, "دراجة نارية 2 دولاب", "VehicleBodyType" });

            migrationBuilder.InsertData(
                schema: "lkpVcl",
                table: "VehicleBodyType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 2, 2, true, "دراجة نارية 3 دولاب", "Motorcycle 3 Wheels" },
                    { 3, 3, true, "دراجة نارية 4 دولاب", "Motorcycle 4 Wheels" },
                    { 4, 4, true, "سيارة صغيرة 2 با ب", "Small Car 2 Doors" },
                    { 5, 5, true, "سيارة صغيرة 4 با ب", "Small Car 4 Doors" },
                    { 6, 6, true, "سيارة صالو ن", "" },
                    { 7, 7, true, "سيارة مكشوفة 2 با ب", "Open-Air Car 2 Doors" },
                    { 8, 8, true, "سيارة مكشوفة 4 با ب", "Open-Air Car 3 Doors" },
                    { 9, 9, true, "سيارة طوار ى", "Emergency Car" },
                    { 10, 10, true, "سيارة سياحة", "Tourism Car" },
                    { 11, 11, true, "سيارة رياضية", "Sport Car" },
                    { 12, 12, true, "شاحنة أقل من 3500 ك ج", "Truck Less Than 3500 KG" },
                    { 13, 13, true, "شاحنة", "Truck" },
                    { 14, 14, true, "صهريج (وايت )", "Tank - White" },
                    { 15, 15, true, "قلاب", "Inverter" },
                    { 16, 16, true, "حافلة حتى 21 مقعد", "Bus Up To 12 Benches" },
                    { 17, 17, true, "حافلة فوق 21 مقعد", "Bus Above 12 Benches" },
                    { 18, 18, true, "مقطور ة", "Trailer" },
                    { 19, 19, true, "معدات ثقيلة زراعية", "Agricultural Heavy Equipment" },
                    { 20, 20, true, "معدات للشغال العامة", "Public Works Equipment" },
                    { 21, 21, true, "غيره", "Other" }
                });

            migrationBuilder.InsertData(
                schema: "lkpVcl",
                table: "VehicleColor",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "أبيض", "White" },
                    { 2, 2, true, "أسود", "Black" },
                    { 3, 3, true, "أزرق", "Blue" },
                    { 4, 4, true, "أحمر", "Red" },
                    { 5, 5, true, "أخضر", "Green" },
                    { 6, 6, true, "أصفر", "Yellow" },
                    { 7, 7, true, "ذهبي", "Gold" },
                    { 8, 8, true, "فضي", "Silver" },
                    { 9, 9, true, "برتقالي", "Orange" },
                    { 10, 10, true, "وردي", "Pink" },
                    { 11, 11, true, "بني", "Brown" },
                    { 12, 12, true, "بيج", "Beige" },
                    { 13, 13, true, "رمادي", "Gray" },
                    { 14, 14, true, "سماوي", "light Blue" },
                    { 15, 15, true, "أخضر غامق", "Dark Green" },
                    { 16, 16, true, "لولي", "Pearl" },
                    { 17, 17, true, "بنفسجي", "Purple" },
                    { 18, 18, true, "زيتي", "Oliy" },
                    { 19, 19, true, "عنابي", "Burgundy" },
                    { 20, 20, true, "رملي", "Sandy" },
                    { 21, 21, true, "برونزي", "Bronze" },
                    { 22, 22, true, "كحلي", "Dark Blue" }
                });

            migrationBuilder.InsertData(
                schema: "lkpVcl",
                table: "VehicleColor",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 23, 23, true, "فستقي", "Pistachio" },
                    { 24, 24, true, "آخر", "Other" }
                });

            migrationBuilder.InsertData(
                schema: "lkpVcl",
                table: "VehicleEngineSize",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "حتى 2,000 )سنتمتر مكعب(", "Up To 2,000 CC" },
                    { 2, 2, true, "من 2,000 إلى 4,000 )سنتم رت مكعب (", "2000 CC to 4,000 CC" },
                    { 3, 3, true, "فوق 4,000 )سنتم رت مكعب(", "Above 4,000 CC" }
                });

            migrationBuilder.InsertData(
                schema: "lkpVcl",
                table: "VehicleIdType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "الرقم التسلسلى", "Sequence Number" },
                    { 2, 2, true, "البطاقة الجمركية", "Custom Card" }
                });

            migrationBuilder.InsertData(
                schema: "lkpVcl",
                table: "VehicleMaker",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "بى ام دبليو", "BMW" },
                    { 2, 2, true, "Changan", "Changan" },
                    { 3, 3, true, "هوندا", "Honda" }
                });

            migrationBuilder.InsertData(
                schema: "lkpVcl",
                table: "VehicleSpecificationCode",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "جهاز إنذار ضد السرقة", "Anti-Theft Alarm" },
                    { 2, 2, true, "طفاية الحريق", "Fire Extinguisher" },
                    { 3, 3, true, "نظام مكابح مانع للإنزلاق", "Anti-Lock Brake System" },
                    { 4, 4, true, "نظام مكابح أتوماتيكي )لمنع من وقوع الاصطدام الوشيك او الحد من آثاره (", "Auto Braking System" },
                    { 5, 5, true, "مثبت السرعة", "Cruise Control" },
                    { 6, 6, true, "مثبت السرعة التكيفي", "Adaptive Cruise Control" },
                    { 7, 7, true, "حساسات خلفية", "Rear Sensors" },
                    { 8, 8, true, "حساسات أمامية", "Front Sensors" },
                    { 9, 9, true, "كاميرا خلفية", "Rear Camera" },
                    { 10, 10, true, "كاميرا أمامية", "Front Camera" },
                    { 11, 11, true, "كاميرا ذات 360 درجة", "360 Camera" }
                });

            migrationBuilder.InsertData(
                schema: "lkpVcl",
                table: "VehicleUse",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "شخصي", "Private" },
                    { 2, 2, true, "تجاري", "Commercial" }
                });

            migrationBuilder.InsertData(
                schema: "lkpVcl",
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

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_CreditCardsProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "CreditCardsProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_PropertyLoansProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "PropertyLoansProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_VehicleMakerId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "VehicleMakerId");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_VehicleModelId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "VehicleModelId");

            migrationBuilder.CreateIndex(
                name: "IX_FundingResponse_CreditCardsProductTypeId",
                schema: "Fnd",
                table: "FundingResponse",
                column: "CreditCardsProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FundingRequest_AqarDetailId",
                schema: "Fnd",
                table: "FundingRequest",
                column: "AqarDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_SignedLoanContractAttachment_UserCreditCardId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                column: "UserCreditCardId");

            migrationBuilder.CreateIndex(
                name: "IX_SignedLoanContractAttachment_UserVehcileId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                column: "UserVehcileId");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalDriver_InquiryRequestId",
                schema: "Vcl",
                table: "AdditionalDriver",
                column: "InquiryRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalInformation_AqarDetailId",
                schema: "Prp",
                table: "AdditionalInformation",
                column: "AqarDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalInformation_InitialFundingRequestId",
                schema: "Prp",
                table: "AdditionalInformation",
                column: "InitialFundingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalInformation_PropertyAgeId",
                schema: "Prp",
                table: "AdditionalInformation",
                column: "PropertyAgeId");

            migrationBuilder.CreateIndex(
                name: "IX_AqarDetail_AqarResponseId",
                schema: "Prp",
                table: "AqarDetail",
                column: "AqarResponseId");

            migrationBuilder.CreateIndex(
                name: "IX_AqarRequest_InquiryRequestId",
                schema: "Prp",
                table: "AqarRequest",
                column: "InquiryRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_AqarResponse_AqarRequestId",
                schema: "Prp",
                table: "AqarResponse",
                column: "AqarRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_AqarResponse_ProviderId",
                schema: "Prp",
                table: "AqarResponse",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentsOfProperty_AqarDetailId",
                schema: "Prp",
                table: "ContentsOfProperty",
                column: "AqarDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentsOfProperty_InitialFundingRequestId",
                schema: "Prp",
                table: "ContentsOfProperty",
                column: "InitialFundingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_CourtDetails_WatheqDetailId",
                schema: "Prp",
                table: "CourtDetails",
                column: "WatheqDetailId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeedDetails_WatheqDetailId",
                schema: "Prp",
                table: "DeedDetails",
                column: "WatheqDetailId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeedInfo_WatheqDetailId",
                schema: "Prp",
                table: "DeedInfo",
                column: "WatheqDetailId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeedLimitsDetails_WatheqDetailId",
                schema: "Prp",
                table: "DeedLimitsDetails",
                column: "WatheqDetailId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FeaturesAndAmenities_AqarDetailId",
                schema: "Prp",
                table: "FeaturesAndAmenities",
                column: "AqarDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_FeaturesAndAmenities_InitialFundingRequestId",
                schema: "Prp",
                table: "FeaturesAndAmenities",
                column: "InitialFundingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalApprovalFees_FeesTypeId",
                schema: "AprvCrd",
                table: "FinalApprovalFees",
                column: "FeesTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalApprovalFees_FinalApprovalResponseId",
                schema: "AprvCrd",
                table: "FinalApprovalFees",
                column: "FinalApprovalResponseId");

            migrationBuilder.CreateIndex(
                name: "IX_FixturesAndFittings_AqarDetailId",
                schema: "Prp",
                table: "FixturesAndFittings",
                column: "AqarDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_FixturesAndFittings_InitialFundingRequestId",
                schema: "Prp",
                table: "FixturesAndFittings",
                column: "InitialFundingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_FundingFees_FeesTypeId",
                schema: "FndCrd",
                table: "FundingFees",
                column: "FeesTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FundingFees_FundingResponseId",
                schema: "FndCrd",
                table: "FundingFees",
                column: "FundingResponseId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationAndNearby_AqarDetailId",
                schema: "Prp",
                table: "LocationAndNearby",
                column: "AqarDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationAndNearby_CityId",
                schema: "Prp",
                table: "LocationAndNearby",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationAndNearby_InitialFundingRequestId",
                schema: "Prp",
                table: "LocationAndNearby",
                column: "InitialFundingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_OwnerDetails_WatheqDetailId",
                schema: "Prp",
                table: "OwnerDetails",
                column: "WatheqDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_RealEstateBorderDetails_RealEstateDetailId",
                schema: "Prp",
                table: "RealEstateBorderDetails",
                column: "RealEstateDetailId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RealEstateDetails_WatheqDetailId",
                schema: "Prp",
                table: "RealEstateDetails",
                column: "WatheqDetailId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SayarahResponse_SayarahRequestId",
                schema: "Vcl",
                table: "SayarahResponse",
                column: "SayarahRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCreditCard_ProviderId",
                schema: "AprvCrd",
                table: "UserCreditCard",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCreditCard_UserId",
                schema: "AprvCrd",
                table: "UserCreditCard",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserVehcile_ProviderId",
                schema: "AprvVcl",
                table: "UserVehcile",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_UserVehcile_UserId",
                schema: "AprvVcl",
                table: "UserVehcile",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_SayarahResponseId",
                schema: "Vcl",
                table: "VehicleDetail",
                column: "SayarahResponseId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleBodyTypeId",
                schema: "Vcl",
                table: "VehicleDetail",
                column: "VehicleBodyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleEngineSizeCode",
                schema: "Vcl",
                table: "VehicleDetail",
                column: "VehicleEngineSizeCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleIdTypeId",
                schema: "Vcl",
                table: "VehicleDetail",
                column: "VehicleIdTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleMajorColorId",
                schema: "Vcl",
                table: "VehicleDetail",
                column: "VehicleMajorColorId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleMakerId",
                schema: "Vcl",
                table: "VehicleDetail",
                column: "VehicleMakerId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleMileageExpectedAnnualCode",
                schema: "Vcl",
                table: "VehicleDetail",
                column: "VehicleMileageExpectedAnnualCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleModelId",
                schema: "Vcl",
                table: "VehicleDetail",
                column: "VehicleModelId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleRegPlaceCode",
                schema: "Vcl",
                table: "VehicleDetail",
                column: "VehicleRegPlaceCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleTransmissionTypeCode",
                schema: "Vcl",
                table: "VehicleDetail",
                column: "VehicleTransmissionTypeCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleUseCode",
                schema: "Vcl",
                table: "VehicleDetail",
                column: "VehicleUseCode");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModel_VehicleMakerId",
                schema: "lkpVcl",
                table: "VehicleModel",
                column: "VehicleMakerId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleSpecification_VehicleDetailId",
                schema: "Vcl",
                table: "VehicleSpecification",
                column: "VehicleDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_FundingRequest_AqarDetail_AqarDetailId",
                schema: "Fnd",
                table: "FundingRequest",
                column: "AqarDetailId",
                principalSchema: "Prp",
                principalTable: "AqarDetail",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FundingResponse_CreditCardsProduct_CreditCardsProductTypeId",
                schema: "Fnd",
                table: "FundingResponse",
                column: "CreditCardsProductTypeId",
                principalSchema: "lkpCrd",
                principalTable: "CreditCardsProduct",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_CreditCardsProduct_CreditCardsProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "CreditCardsProductTypeId",
                principalSchema: "lkpCrd",
                principalTable: "CreditCardsProduct",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_PropertyLoansProduct_PropertyLoansProductTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "PropertyLoansProductTypeId",
                principalSchema: "lkpPrp",
                principalTable: "PropertyLoansProduct",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_VehicleMaker_VehicleMakerId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "VehicleMakerId",
                principalSchema: "lkpVcl",
                principalTable: "VehicleMaker",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_VehicleModel_VehicleModelId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "VehicleModelId",
                principalSchema: "lkpVcl",
                principalTable: "VehicleModel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SignedLoanContractAttachment_AttachmentFormat_AttachmentCode",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                column: "AttachmentCode",
                principalSchema: "lkp",
                principalTable: "AttachmentFormat",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SignedLoanContractAttachment_UserCreditCard_UserCreditCardId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                column: "UserCreditCardId",
                principalSchema: "AprvCrd",
                principalTable: "UserCreditCard",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SignedLoanContractAttachment_UserLoan_UserLoanId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                column: "UserLoanId",
                principalSchema: "Aprv",
                principalTable: "UserLoan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SignedLoanContractAttachment_UserVehcile_UserVehcileId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                column: "UserVehcileId",
                principalSchema: "AprvVcl",
                principalTable: "UserVehcile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FundingRequest_AqarDetail_AqarDetailId",
                schema: "Fnd",
                table: "FundingRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_FundingResponse_CreditCardsProduct_CreditCardsProductTypeId",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_CreditCardsProduct_CreditCardsProductTypeId",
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

            migrationBuilder.DropForeignKey(
                name: "FK_SignedLoanContractAttachment_AttachmentFormat_AttachmentCode",
                schema: "Aprv",
                table: "SignedLoanContractAttachment");

            migrationBuilder.DropForeignKey(
                name: "FK_SignedLoanContractAttachment_UserCreditCard_UserCreditCardId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment");

            migrationBuilder.DropForeignKey(
                name: "FK_SignedLoanContractAttachment_UserLoan_UserLoanId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment");

            migrationBuilder.DropForeignKey(
                name: "FK_SignedLoanContractAttachment_UserVehcile_UserVehcileId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment");

            migrationBuilder.DropTable(
                name: "AdditionalDriver",
                schema: "Vcl");

            migrationBuilder.DropTable(
                name: "AdditionalInformation",
                schema: "Prp");

            migrationBuilder.DropTable(
                name: "AqarProvider",
                schema: "Prp");

            migrationBuilder.DropTable(
                name: "ContentsOfProperty",
                schema: "Prp");

            migrationBuilder.DropTable(
                name: "CourtDetails",
                schema: "Prp");

            migrationBuilder.DropTable(
                name: "CreditCardsProduct",
                schema: "lkpCrd");

            migrationBuilder.DropTable(
                name: "DeedDetails",
                schema: "Prp");

            migrationBuilder.DropTable(
                name: "DeedInfo",
                schema: "Prp");

            migrationBuilder.DropTable(
                name: "DeedLimitsDetails",
                schema: "Prp");

            migrationBuilder.DropTable(
                name: "FeaturesAndAmenities",
                schema: "Prp");

            migrationBuilder.DropTable(
                name: "FinalApprovalFees",
                schema: "AprvCrd");

            migrationBuilder.DropTable(
                name: "FixturesAndFittings",
                schema: "Prp");

            migrationBuilder.DropTable(
                name: "FundingFees",
                schema: "FndCrd");

            migrationBuilder.DropTable(
                name: "LocationAndNearby",
                schema: "Prp");

            migrationBuilder.DropTable(
                name: "OwnerDetails",
                schema: "Prp");

            migrationBuilder.DropTable(
                name: "PriceType",
                schema: "lkpVcl");

            migrationBuilder.DropTable(
                name: "PropertyLoansProduct",
                schema: "lkpPrp");

            migrationBuilder.DropTable(
                name: "PropertyType",
                schema: "lkpPrp");

            migrationBuilder.DropTable(
                name: "RealEstateBorderDetails",
                schema: "Prp");

            migrationBuilder.DropTable(
                name: "UserCreditCard",
                schema: "AprvCrd");

            migrationBuilder.DropTable(
                name: "UserVehcile",
                schema: "AprvVcl");

            migrationBuilder.DropTable(
                name: "VehicleSpecification",
                schema: "Vcl");

            migrationBuilder.DropTable(
                name: "VehicleSpecificationCode",
                schema: "lkpVcl");

            migrationBuilder.DropTable(
                name: "PropertyAge",
                schema: "lkpPrp");

            migrationBuilder.DropTable(
                name: "FeesType",
                schema: "lkpCrd");

            migrationBuilder.DropTable(
                name: "AqarDetail",
                schema: "Prp");

            migrationBuilder.DropTable(
                name: "RealEstateDetails",
                schema: "Prp");

            migrationBuilder.DropTable(
                name: "VehicleDetail",
                schema: "Vcl");

            migrationBuilder.DropTable(
                name: "AqarResponse",
                schema: "Prp");

            migrationBuilder.DropTable(
                name: "WatheqDetails",
                schema: "Prp");

            migrationBuilder.DropTable(
                name: "Mileage",
                schema: "lkpVcl");

            migrationBuilder.DropTable(
                name: "SayarahResponse",
                schema: "Vcl");

            migrationBuilder.DropTable(
                name: "TransmissionType",
                schema: "lkpVcl");

            migrationBuilder.DropTable(
                name: "VehicleBodyType",
                schema: "lkpVcl");

            migrationBuilder.DropTable(
                name: "VehicleColor",
                schema: "lkpVcl");

            migrationBuilder.DropTable(
                name: "VehicleEngineSize",
                schema: "lkpVcl");

            migrationBuilder.DropTable(
                name: "VehicleIdType",
                schema: "lkpVcl");

            migrationBuilder.DropTable(
                name: "VehicleModel",
                schema: "lkpVcl");

            migrationBuilder.DropTable(
                name: "VehicleUse",
                schema: "lkpVcl");

            migrationBuilder.DropTable(
                name: "AqarRequest",
                schema: "Prp");

            migrationBuilder.DropTable(
                name: "SayarahRequest",
                schema: "Vcl");

            migrationBuilder.DropTable(
                name: "VehicleMaker",
                schema: "lkpVcl");

            migrationBuilder.DropIndex(
                name: "IX_InquiryRequest_CreditCardsProductTypeId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropIndex(
                name: "IX_InquiryRequest_PropertyLoansProductTypeId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropIndex(
                name: "IX_InquiryRequest_VehicleMakerId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropIndex(
                name: "IX_InquiryRequest_VehicleModelId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropIndex(
                name: "IX_FundingResponse_CreditCardsProductTypeId",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropIndex(
                name: "IX_FundingRequest_AqarDetailId",
                schema: "Fnd",
                table: "FundingRequest");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SignedLoanContractAttachment",
                schema: "Aprv",
                table: "SignedLoanContractAttachment");

            migrationBuilder.DropIndex(
                name: "IX_SignedLoanContractAttachment_UserCreditCardId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment");

            migrationBuilder.DropIndex(
                name: "IX_SignedLoanContractAttachment_UserVehcileId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment");

            migrationBuilder.DropColumn(
                name: "ReferenceId",
                table: "FundingIban");

            migrationBuilder.DropColumn(
                name: "CreditCardsProductTypeId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "OwnerDOB",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "OwnerNationalId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "OwnerPhoneNo",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "PropertyLoansProductTypeId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "PropertyValue",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "QuotationPdf",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "SAQDate",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "SAQNo",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "SourceOfProperty",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "StructureNo",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "VehicleMakerId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "VehicleModelId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "VehicleModelYear",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "VehicleValue",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "BaiscMonthlySalary",
                schema: "Fnd",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "CreditCardsProductTypId",
                schema: "Fnd",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "FinancePeriod",
                schema: "Fnd",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "FirstPayment",
                schema: "Fnd",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "JobSector",
                schema: "Fnd",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "LoanAmount",
                schema: "Fnd",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "ProductType",
                schema: "Fnd",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "ProductTypes",
                schema: "Fnd",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "QuotationNo",
                schema: "Fnd",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "SimahClientId",
                schema: "Fnd",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "SimahReport",
                schema: "Fnd",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "CreditCardDescription",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "CreditCardFeatures",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "CreditCardName",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "CreditCardsProductTypeId",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "DownPayments",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "FinalPayments",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "FirstPayment",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "AqarDetailId",
                schema: "Fnd",
                table: "FundingRequest");

            migrationBuilder.DropColumn(
                name: "SelectedVehicleId",
                schema: "Fnd",
                table: "FundingRequest");

            migrationBuilder.DropColumn(
                name: "DueDate",
                schema: "Aprv",
                table: "FinalApprovalResponse");

            migrationBuilder.DropColumn(
                name: "TimeOfDeposited",
                schema: "Aprv",
                table: "FinalApprovalResponse");

            migrationBuilder.DropColumn(
                name: "CreditCardDescription",
                schema: "Aprv",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "CreditCardFeatures",
                schema: "Aprv",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "CreditCardName",
                schema: "Aprv",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "CreditCardType",
                schema: "Aprv",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "InterestRateType",
                schema: "Aprv",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "UserCreditCardId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment");

            migrationBuilder.DropColumn(
                name: "UserVehcileId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment");

            migrationBuilder.RenameTable(
                name: "UserLoan",
                schema: "Aprv",
                newName: "UserLoan");

            migrationBuilder.RenameTable(
                name: "SocialStatus",
                schema: "lkp",
                newName: "SocialStatus");

            migrationBuilder.RenameTable(
                name: "RequestedProviderAttachment",
                schema: "Fnd",
                newName: "RequestedProviderAttachment");

            migrationBuilder.RenameTable(
                name: "ProductType",
                schema: "lkp",
                newName: "ProductType");

            migrationBuilder.RenameTable(
                name: "PersonalLoansProduct",
                schema: "lkp",
                newName: "PersonalLoansProduct");

            migrationBuilder.RenameTable(
                name: "Occupation",
                schema: "lkp",
                newName: "Occupation");

            migrationBuilder.RenameTable(
                name: "Nationality",
                schema: "lkp",
                newName: "Nationality");

            migrationBuilder.RenameTable(
                name: "LoanType",
                schema: "lkp",
                newName: "LoanType");

            migrationBuilder.RenameTable(
                name: "JobSector",
                schema: "lkp",
                newName: "JobSector");

            migrationBuilder.RenameTable(
                name: "InvoiceFile",
                schema: "Aprv",
                newName: "InvoiceFile");

            migrationBuilder.RenameTable(
                name: "Invoice",
                schema: "Aprv",
                newName: "Invoice");

            migrationBuilder.RenameTable(
                name: "InquiryRequest",
                schema: "Inq",
                newName: "InquiryRequest");

            migrationBuilder.RenameTable(
                name: "InitInquiry",
                schema: "Inq",
                newName: "InitInquiry");

            migrationBuilder.RenameTable(
                name: "InitialFundingRequest",
                schema: "Fnd",
                newName: "InitialFundingRequest");

            migrationBuilder.RenameTable(
                name: "Gender",
                schema: "lkp",
                newName: "Gender");

            migrationBuilder.RenameTable(
                name: "FundingResponseAttachment",
                schema: "Fnd",
                newName: "FundingResponseAttachment");

            migrationBuilder.RenameTable(
                name: "FundingResponse",
                schema: "Fnd",
                newName: "FundingResponse");

            migrationBuilder.RenameTable(
                name: "FundingRequestAttachment",
                schema: "Fnd",
                newName: "FundingRequestAttachment");

            migrationBuilder.RenameTable(
                name: "FundingRequest",
                schema: "Fnd",
                newName: "FundingRequest");

            migrationBuilder.RenameTable(
                name: "FinalApprovalResponse",
                schema: "Aprv",
                newName: "FinalApprovalResponse");

            migrationBuilder.RenameTable(
                name: "FinalApprovalRequestAttachment",
                schema: "Aprv",
                newName: "FinalApprovalRequestAttachment");

            migrationBuilder.RenameTable(
                name: "FinalApprovalRequest",
                schema: "Aprv",
                newName: "FinalApprovalRequest");

            migrationBuilder.RenameTable(
                name: "ErrorCode",
                schema: "lkp",
                newName: "ErrorCode");

            migrationBuilder.RenameTable(
                name: "Education",
                schema: "lkp",
                newName: "Education");

            migrationBuilder.RenameTable(
                name: "DwellingType",
                schema: "lkp",
                newName: "DwellingType");

            migrationBuilder.RenameTable(
                name: "Country",
                schema: "lkp",
                newName: "Country");

            migrationBuilder.RenameTable(
                name: "ClientIdType",
                schema: "lkp",
                newName: "ClientIdType");

            migrationBuilder.RenameTable(
                name: "City",
                schema: "lkp",
                newName: "City");

            migrationBuilder.RenameTable(
                name: "BankCode",
                schema: "lkp",
                newName: "BankCode");

            migrationBuilder.RenameTable(
                name: "AttachmentFormat",
                schema: "lkp",
                newName: "AttachmentFormat");

            migrationBuilder.RenameTable(
                name: "ApprovementQueue",
                schema: "Aprv",
                newName: "ApprovementQueue");

            migrationBuilder.RenameTable(
                name: "Agreement",
                schema: "Aprv",
                newName: "Agreement");

            migrationBuilder.RenameTable(
                name: "SignedLoanContractAttachment",
                schema: "Aprv",
                newName: "SignedLoanContractAttachments");

            migrationBuilder.RenameIndex(
                name: "IX_SignedLoanContractAttachment_UserLoanId",
                table: "SignedLoanContractAttachments",
                newName: "IX_SignedLoanContractAttachments_UserLoanId");

            migrationBuilder.RenameIndex(
                name: "IX_SignedLoanContractAttachment_AttachmentCode",
                table: "SignedLoanContractAttachments",
                newName: "IX_SignedLoanContractAttachments_AttachmentCode");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SignedLoanContractAttachments",
                table: "SignedLoanContractAttachments",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SignedLoanContractAttachments_AttachmentFormat_AttachmentCode",
                table: "SignedLoanContractAttachments",
                column: "AttachmentCode",
                principalTable: "AttachmentFormat",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SignedLoanContractAttachments_UserLoan_UserLoanId",
                table: "SignedLoanContractAttachments",
                column: "UserLoanId",
                principalTable: "UserLoan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
