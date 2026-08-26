using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class RacCriteriaTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RacCriteria",
                schema: "Prv",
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
                    JobSectorId = table.Column<int>(type: "int", nullable: false),
                    IsSaudi = table.Column<bool>(type: "bit", nullable: false),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false),
                    LengthOfServiceMonths = table.Column<int>(type: "int", nullable: true),
                    MinSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BasicToGrossPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxFinanceAmountRules = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DelinquencyRules = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChequesAllowed = table.Column<bool>(type: "bit", nullable: false),
                    MaxReturnedChequesAllowed = table.Column<int>(type: "int", nullable: true),
                    CourtCasesAllowed = table.Column<bool>(type: "bit", nullable: false),
                    MaxActiveCourtCases = table.Column<int>(type: "int", nullable: true),
                    WriteOffAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MinCreditScore = table.Column<int>(type: "int", nullable: true),
                    Version = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RacCriteria", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RacCriteria_JobSector_JobSectorId",
                        column: x => x.JobSectorId,
                        principalSchema: "Lkp",
                        principalTable: "JobSector",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RacCriteria_ProductType_ProductTypeId",
                        column: x => x.ProductTypeId,
                        principalSchema: "Lkp",
                        principalTable: "ProductType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RacCriteria_Provider_ProviderId",
                        column: x => x.ProviderId,
                        principalSchema: "Prv",
                        principalTable: "Provider",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RacCriteriaVersion",
                schema: "Prv",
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
                    RacCriteriaId = table.Column<long>(type: "bigint", nullable: false),
                    VersionNumber = table.Column<int>(type: "int", nullable: false),
                    CriteriaSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RacCriteriaVersion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RacCriteriaVersion_RacCriteria_RacCriteriaId",
                        column: x => x.RacCriteriaId,
                        principalSchema: "Prv",
                        principalTable: "RacCriteria",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRacEvaluation",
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
                    IsEligible = table.Column<bool>(type: "bit", nullable: false),
                    InquiryId = table.Column<long>(type: "bigint", nullable: false),
                    FundingRequestId = table.Column<long>(type: "bigint", nullable: false),
                    RacCriteriaId = table.Column<long>(type: "bigint", nullable: false),
                    ProviderId = table.Column<long>(type: "bigint", nullable: false),
                    ExternalId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    IsSaudi = table.Column<bool>(type: "bit", nullable: false),
                    ClientIdTypeId = table.Column<int>(type: "int", nullable: false),
                    MinSalaryAccepted = table.Column<bool>(type: "bit", nullable: false),
                    LengthOfServiceAccepted = table.Column<bool>(type: "bit", nullable: false),
                    BasicToGrossAccepted = table.Column<bool>(type: "bit", nullable: false),
                    SimahScoreAccepted = table.Column<bool>(type: "bit", nullable: false),
                    ChequesAccepted = table.Column<bool>(type: "bit", nullable: false),
                    CourtCasesAccepted = table.Column<bool>(type: "bit", nullable: false),
                    WriteOffAccepted = table.Column<bool>(type: "bit", nullable: false),
                    MaxFinanceAmountAccepted = table.Column<bool>(type: "bit", nullable: false),
                    DelinquencyRulesAccepted = table.Column<bool>(type: "bit", nullable: false),
                    EvaluationDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EvaluatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRacEvaluation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRacEvaluation_ClientIdType_ClientIdTypeId",
                        column: x => x.ClientIdTypeId,
                        principalSchema: "Lkp",
                        principalTable: "ClientIdType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_UserRacEvaluation_FundingRequest_FundingRequestId",
                        column: x => x.FundingRequestId,
                        principalSchema: "Fnd",
                        principalTable: "FundingRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_UserRacEvaluation_InquiryRequest_InquiryId",
                        column: x => x.InquiryId,
                        principalSchema: "Inq",
                        principalTable: "InquiryRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_UserRacEvaluation_ProductType_ProductTypeId",
                        column: x => x.ProductTypeId,
                        principalSchema: "Lkp",
                        principalTable: "ProductType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_UserRacEvaluation_Provider_ProviderId",
                        column: x => x.ProviderId,
                        principalSchema: "Prv",
                        principalTable: "Provider",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_UserRacEvaluation_RacCriteria_RacCriteriaId",
                        column: x => x.RacCriteriaId,
                        principalSchema: "Prv",
                        principalTable: "RacCriteria",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RacCriteria_JobSectorId",
                schema: "Prv",
                table: "RacCriteria",
                column: "JobSectorId");

            migrationBuilder.CreateIndex(
                name: "IX_RacCriteria_ProductTypeId",
                schema: "Prv",
                table: "RacCriteria",
                column: "ProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RacCriteria_ProviderId_JobSectorId_IsSaudi_ProductTypeId",
                schema: "Prv",
                table: "RacCriteria",
                columns: new[] { "ProviderId", "JobSectorId", "IsSaudi", "ProductTypeId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_RacCriteriaVersion_RacCriteriaId",
                schema: "Prv",
                table: "RacCriteriaVersion",
                column: "RacCriteriaId");

            migrationBuilder.CreateIndex(
                name: "IX_RacCriteriaVersion_RacCriteriaId_VersionNumber",
                schema: "Prv",
                table: "RacCriteriaVersion",
                columns: new[] { "RacCriteriaId", "VersionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRacEvaluation_ClientIdTypeId",
                schema: "Prv",
                table: "UserRacEvaluation",
                column: "ClientIdTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRacEvaluation_FundingRequestId",
                schema: "Prv",
                table: "UserRacEvaluation",
                column: "FundingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRacEvaluation_InquiryId",
                schema: "Prv",
                table: "UserRacEvaluation",
                column: "InquiryId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRacEvaluation_ProductTypeId",
                schema: "Prv",
                table: "UserRacEvaluation",
                column: "ProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRacEvaluation_ProviderId",
                schema: "Prv",
                table: "UserRacEvaluation",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRacEvaluation_RacCriteriaId",
                schema: "Prv",
                table: "UserRacEvaluation",
                column: "RacCriteriaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RacCriteriaVersion",
                schema: "Prv");

            migrationBuilder.DropTable(
                name: "UserRacEvaluation",
                schema: "Prv");

            migrationBuilder.DropTable(
                name: "RacCriteria",
                schema: "Prv");
        }
    }
}
