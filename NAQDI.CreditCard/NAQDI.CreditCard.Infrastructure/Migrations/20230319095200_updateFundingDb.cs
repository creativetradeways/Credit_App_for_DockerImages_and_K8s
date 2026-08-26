using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.CreditCard.Infrastructure.Migrations
{
    public partial class updateFundingDb : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FinancePeriod",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "LoanAmount",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "AdminFees",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "AmountFinancing",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "AnnualInterest",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "FinancePeriod",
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

            migrationBuilder.RenameColumn(
                name: "TotalAmountFinancing",
                table: "FundingResponse",
                newName: "Limit");

            migrationBuilder.AddColumn<string>(
                name: "CreditCardDescription",
                table: "FundingResponse",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreditCardName",
                table: "FundingResponse",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FeesType",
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
                name: "FundingFees",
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
                    FundingResponseId = table.Column<long>(type: "bigint", nullable: false),
                    FeesTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FundingFees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FundingFees_FeesType_FeesTypeId",
                        column: x => x.FeesTypeId,
                        principalTable: "FeesType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FundingFees_FundingResponse_FundingResponseId",
                        column: x => x.FundingResponseId,
                        principalTable: "FundingResponse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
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

            migrationBuilder.CreateIndex(
                name: "IX_FundingFees_FeesTypeId",
                table: "FundingFees",
                column: "FeesTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FundingFees_FundingResponseId",
                table: "FundingFees",
                column: "FundingResponseId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FundingFees");

            migrationBuilder.DropTable(
                name: "FeesType");

            migrationBuilder.DropColumn(
                name: "CreditCardDescription",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "CreditCardName",
                table: "FundingResponse");

            migrationBuilder.RenameColumn(
                name: "Limit",
                table: "FundingResponse",
                newName: "TotalAmountFinancing");

            migrationBuilder.AddColumn<int>(
                name: "FinancePeriod",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "LoanAmount",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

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
                name: "AnnualInterest",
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
        }
    }
}
