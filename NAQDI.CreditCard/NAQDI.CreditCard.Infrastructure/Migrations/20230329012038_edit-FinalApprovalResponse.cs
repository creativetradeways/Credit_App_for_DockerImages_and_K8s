using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.CreditCard.Infrastructure.Migrations
{
    public partial class editFinalApprovalResponse : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserLoan");

            migrationBuilder.DropColumn(
                name: "AmountFinancing",
                table: "FinalApprovalResponse");

            migrationBuilder.DropColumn(
                name: "AnnualFees",
                table: "FinalApprovalResponse");

            migrationBuilder.DropColumn(
                name: "DownPayments",
                table: "FinalApprovalResponse");

            migrationBuilder.DropColumn(
                name: "FinalPayments",
                table: "FinalApprovalResponse");

            migrationBuilder.DropColumn(
                name: "FinancePeriod",
                table: "FinalApprovalResponse");

            migrationBuilder.DropColumn(
                name: "MonthlyPayment",
                table: "FinalApprovalResponse");

            migrationBuilder.DropColumn(
                name: "ProfitRate",
                table: "FinalApprovalResponse");

            migrationBuilder.DropColumn(
                name: "Allowances",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "BaiscMonthlySalary",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "ClientBankCode",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "ClientBankIban",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "OtherExpenses",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "SimahReport",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "Totalcurrentloansdeduction",
                table: "FinalApprovalRequest");

            migrationBuilder.AddColumn<string>(
                name: "CreditCardDescription",
                table: "FinalApprovalResponse",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreditCardName",
                table: "FinalApprovalResponse",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FinalApprovalFees",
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
                        principalTable: "FeesType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FinalApprovalFees_FinalApprovalResponse_FinalApprovalResponseId",
                        column: x => x.FinalApprovalResponseId,
                        principalTable: "FinalApprovalResponse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserCreditCard",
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
                    Commission = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsCommissionTransfered = table.Column<bool>(type: "bit", nullable: false),
                    CommissionTransferedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false),
                    QuotationNo = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true)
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

            migrationBuilder.CreateIndex(
                name: "IX_FinalApprovalFees_FeesTypeId",
                table: "FinalApprovalFees",
                column: "FeesTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalApprovalFees_FinalApprovalResponseId",
                table: "FinalApprovalFees",
                column: "FinalApprovalResponseId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCreditCard_ProviderId",
                table: "UserCreditCard",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCreditCard_UserId",
                table: "UserCreditCard",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FinalApprovalFees");

            migrationBuilder.DropTable(
                name: "UserCreditCard");

            migrationBuilder.DropColumn(
                name: "CreditCardDescription",
                table: "FinalApprovalResponse");

            migrationBuilder.DropColumn(
                name: "CreditCardName",
                table: "FinalApprovalResponse");

            migrationBuilder.AddColumn<decimal>(
                name: "AmountFinancing",
                table: "FinalApprovalResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "AnnualFees",
                table: "FinalApprovalResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "DownPayments",
                table: "FinalApprovalResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FinalPayments",
                table: "FinalApprovalResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<long>(
                name: "FinancePeriod",
                table: "FinalApprovalResponse",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<decimal>(
                name: "MonthlyPayment",
                table: "FinalApprovalResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ProfitRate",
                table: "FinalApprovalResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Allowances",
                table: "FinalApprovalRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "BaiscMonthlySalary",
                table: "FinalApprovalRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ClientBankCode",
                table: "FinalApprovalRequest",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientBankIban",
                table: "FinalApprovalRequest",
                type: "nvarchar(24)",
                maxLength: 24,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OtherExpenses",
                table: "FinalApprovalRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "SimahReport",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Totalcurrentloansdeduction",
                table: "FinalApprovalRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "UserLoan",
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
                    ProviderId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    AmountTransferedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Commission = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CommissionTransferedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExternalId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    IsAmountTransfered = table.Column<bool>(type: "bit", nullable: false),
                    IsCommissionTransfered = table.Column<bool>(type: "bit", nullable: false),
                    LoanAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false),
                    ProviderName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    QuotationNo = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    ReferenceId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    TransferAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLoan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserLoan_Provider_ProviderId",
                        column: x => x.ProviderId,
                        principalTable: "Provider",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserLoan_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserLoan_ProviderId",
                table: "UserLoan",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLoan_UserId",
                table: "UserLoan",
                column: "UserId");
        }
    }
}
