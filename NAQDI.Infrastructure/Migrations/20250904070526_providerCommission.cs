using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class providerCommission : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CommissionType",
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
                    table.PrimaryKey("PK_CommissionType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProviderCommission",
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
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ProductTypeId = table.Column<int>(type: "int", nullable: true),
                    AmountFrom = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AmountTo = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CommissionTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProviderCommission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProviderCommission_CommissionType_CommissionTypeId",
                        column: x => x.CommissionTypeId,
                        principalSchema: "Prv",
                        principalTable: "CommissionType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProviderCommission_ProductType_ProductTypeId",
                        column: x => x.ProductTypeId,
                        principalSchema: "Lkp",
                        principalTable: "ProductType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProviderCommission_Provider_ProviderId",
                        column: x => x.ProviderId,
                        principalSchema: "Prv",
                        principalTable: "Provider",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "Prv",
                table: "CommissionType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[] { 1, 1, true, "المبلغ المحدد", "Fixed Amount" });

            migrationBuilder.InsertData(
                schema: "Prv",
                table: "CommissionType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[] { 2, 2, true, "قيمة النسبة المئوية", "Percentage" });

            migrationBuilder.CreateIndex(
                name: "IX_ProviderCommission_CommissionTypeId",
                schema: "Prv",
                table: "ProviderCommission",
                column: "CommissionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProviderCommission_ProductTypeId",
                schema: "Prv",
                table: "ProviderCommission",
                column: "ProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProviderCommission_ProviderId",
                schema: "Prv",
                table: "ProviderCommission",
                column: "ProviderId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProviderCommission",
                schema: "Prv");

            migrationBuilder.DropTable(
                name: "CommissionType",
                schema: "Prv");
        }
    }
}
