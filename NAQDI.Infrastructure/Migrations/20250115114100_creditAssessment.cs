using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class creditAssessment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "ClientIdType",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "ProductType",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.EnsureSchema(
                name: "Prv");

            migrationBuilder.EnsureSchema(
                name: "Intg");

            migrationBuilder.RenameTable(
                name: "Provider",
                newName: "Provider",
                newSchema: "Prv");

            migrationBuilder.RenameTable(
                name: "IBANClarification",
                newName: "IBANClarification",
                newSchema: "Lkp");

            migrationBuilder.AddColumn<int>(
                name: "ProviderTypeId",
                schema: "Prv",
                table: "Provider",
                type: "int",
                nullable: true,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CreditAssessment",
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
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProviderId = table.Column<int>(type: "int", nullable: false),
                    ProviderId1 = table.Column<long>(type: "bigint", nullable: true),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false),
                    IsSaudi = table.Column<bool>(type: "bit", nullable: false),
                    MinLoanAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaxLoanAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MinSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MinFinancingPeriodMonths = table.Column<int>(type: "int", nullable: false),
                    DPR = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MinAgeYears = table.Column<int>(type: "int", nullable: false),
                    MaxAgeYears = table.Column<int>(type: "int", nullable: false),
                    MinWorkingMonths = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreditAssessment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CreditAssessment_ProductType_ProductTypeId",
                        column: x => x.ProductTypeId,
                        principalSchema: "Lkp",
                        principalTable: "ProductType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CreditAssessment_Provider_ProviderId1",
                        column: x => x.ProviderId1,
                        principalSchema: "Prv",
                        principalTable: "Provider",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CreditAssessmentJobSector",
                schema: "Prv",
                columns: table => new
                {
                    ProviderId = table.Column<int>(type: "int", nullable: false),
                    JobSectorId = table.Column<int>(type: "int", nullable: false),
                    ProviderId1 = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreditAssessmentJobSector", x => new { x.ProviderId, x.JobSectorId });
                    table.ForeignKey(
                        name: "FK_CreditAssessmentJobSector_JobSector_JobSectorId",
                        column: x => x.JobSectorId,
                        principalSchema: "Lkp",
                        principalTable: "JobSector",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CreditAssessmentJobSector_Provider_ProviderId1",
                        column: x => x.ProviderId1,
                        principalSchema: "Prv",
                        principalTable: "Provider",
                        principalColumn: "Id");
                });

          

            migrationBuilder.CreateTable(
                name: "ProviderType",
                schema: "Prv",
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
                    table.PrimaryKey("PK_ProviderType", x => x.Id);
                });

           
            migrationBuilder.InsertData(
                schema: "Prv",
                table: "ProviderType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "Integration", "Integration" },
                    { 2, 2, true, "Dashboard", "Dashboard" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Provider_ProviderTypeId",
                schema: "Prv",
                table: "Provider",
                column: "ProviderTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CreditAssessment_ProductTypeId",
                schema: "Prv",
                table: "CreditAssessment",
                column: "ProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CreditAssessment_ProviderId1",
                schema: "Prv",
                table: "CreditAssessment",
                column: "ProviderId1");

            migrationBuilder.CreateIndex(
                name: "IX_CreditAssessmentJobSector_JobSectorId",
                schema: "Prv",
                table: "CreditAssessmentJobSector",
                column: "JobSectorId");

            migrationBuilder.CreateIndex(
                name: "IX_CreditAssessmentJobSector_ProviderId1",
                schema: "Prv",
                table: "CreditAssessmentJobSector",
                column: "ProviderId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Provider_ProviderType_ProviderTypeId",
                schema: "Prv",
                table: "Provider",
                column: "ProviderTypeId",
                principalSchema: "Prv",
                principalTable: "ProviderType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Provider_ProviderType_ProviderTypeId",
                schema: "Prv",
                table: "Provider");

            migrationBuilder.DropTable(
                name: "CreditAssessment",
                schema: "Prv");

            migrationBuilder.DropTable(
                name: "CreditAssessmentJobSector",
                schema: "Prv");

            migrationBuilder.DropTable(
                name: "ProviderType",
                schema: "Prv");

            migrationBuilder.DropTable(
                name: "YakeenClient",
                schema: "Intg");

            migrationBuilder.DropIndex(
                name: "IX_Provider_ProviderTypeId",
                schema: "Prv",
                table: "Provider");

            migrationBuilder.DropColumn(
                name: "ProviderTypeId",
                schema: "Prv",
                table: "Provider");

            migrationBuilder.RenameTable(
                name: "Provider",
                schema: "Prv",
                newName: "Provider");

            migrationBuilder.RenameTable(
                name: "IBANClarification",
                schema: "Lkp",
                newName: "IBANClarification");

            migrationBuilder.UpdateData(
                schema: "Prp",
                table: "AqarProvider",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreateDate",
                value: new DateTime(2025, 1, 13, 17, 13, 55, 807, DateTimeKind.Local).AddTicks(9377));

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "ClientIdType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[] { 3, 3, true, "شركة", "Company" });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "JobSector",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 6, 6, true, "ضابط", "Officer" },
                    { 7, 7, true, "موظف بنك", "Banker" },
                    { 8, 8, true, "مؤسسة", "Corporation" }
                });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "ProductType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[] { 5, 5, true, "نقاط بيع", "Point Of Sales" });

                 }
    }
}
