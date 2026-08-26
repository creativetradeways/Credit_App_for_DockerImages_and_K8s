using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class assessmentLogId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClientTypeId",
                table: "User",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "UserCreditAssessment",
                schema: "Prv",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    AssessmentSuccess = table.Column<bool>(type: "bit", nullable: false),
                    InquiryId = table.Column<long>(type: "bigint", nullable: false),
                    FundingRequestId = table.Column<long>(type: "bigint", nullable: false),
                    CreditAssessmentId = table.Column<long>(type: "bigint", nullable: false),
                    ProviderId = table.Column<long>(type: "bigint", nullable: false),
                    ExternalId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    IsSaudi = table.Column<bool>(type: "bit", nullable: false),
                    ClientIdTypeId = table.Column<int>(type: "int", nullable: false),
                    MinSalaryAccepted = table.Column<bool>(type: "bit", nullable: false),
                    MinFinancingPeriodMonthsAccepted = table.Column<bool>(type: "bit", nullable: false),
                    MinAgeYearsAccepted = table.Column<bool>(type: "bit", nullable: false),
                    MaxAgeYearsAccepted = table.Column<bool>(type: "bit", nullable: false),
                    MinWorkingMonthsAccepted = table.Column<bool>(type: "bit", nullable: false),
                    MaxFinancingPeriodMonthsAccepted = table.Column<bool>(type: "bit", nullable: false),
                    MinLoanAmountAccepted = table.Column<bool>(type: "bit", nullable: false),
                    MaxLoanAmountAccepted = table.Column<bool>(type: "bit", nullable: false),
                    MilitaryRetirementAgeAccepted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserCreditAssessment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserCreditAssessment_ClientIdType_ClientIdTypeId",
                        column: x => x.ClientIdTypeId,
                        principalSchema: "Lkp",
                        principalTable: "ClientIdType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_UserCreditAssessment_CreditAssessment_CreditAssessmentId",
                        column: x => x.CreditAssessmentId,
                        principalSchema: "Prv",
                        principalTable: "CreditAssessment",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserCreditAssessment_FundingRequest_FundingRequestId",
                        column: x => x.FundingRequestId,
                        principalSchema: "Fnd",
                        principalTable: "FundingRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_UserCreditAssessment_InquiryRequest_InquiryId",
                        column: x => x.InquiryId,
                        principalSchema: "Inq",
                        principalTable: "InquiryRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_UserCreditAssessment_ProductType_ProductTypeId",
                        column: x => x.ProductTypeId,
                        principalSchema: "Lkp",
                        principalTable: "ProductType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

          
            migrationBuilder.CreateIndex(
                name: "IX_UserCreditAssessment_ClientIdTypeId",
                schema: "Prv",
                table: "UserCreditAssessment",
                column: "ClientIdTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCreditAssessment_CreditAssessmentId",
                schema: "Prv",
                table: "UserCreditAssessment",
                column: "CreditAssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCreditAssessment_FundingRequestId",
                schema: "Prv",
                table: "UserCreditAssessment",
                column: "FundingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCreditAssessment_InquiryId",
                schema: "Prv",
                table: "UserCreditAssessment",
                column: "InquiryId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCreditAssessment_ProductTypeId",
                schema: "Prv",
                table: "UserCreditAssessment",
                column: "ProductTypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserCreditAssessment",
                schema: "Prv");

            migrationBuilder.DropColumn(
                name: "ClientTypeId",
                table: "User");

            }
    }
}
