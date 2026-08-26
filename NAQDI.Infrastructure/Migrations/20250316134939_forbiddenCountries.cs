using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class forbiddenCountries : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProviderForbiddenCountry",
                schema: "Prv",
                columns: table => new
                {
                    ProviderId = table.Column<long>(type: "bigint", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProviderForbiddenCountry", x => new { x.ProviderId, x.CountryId });
                    table.ForeignKey(
                        name: "FK_ProviderForbiddenCountry_Country_CountryId",
                        column: x => x.CountryId,
                        principalSchema: "Lkp",
                        principalTable: "Country",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProviderForbiddenCountry_Provider_ProviderId",
                        column: x => x.ProviderId,
                        principalSchema: "Prv",
                        principalTable: "Provider",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                schema: "Prp",
                table: "AqarProvider",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreateDate",
                value: new DateTime(2025, 3, 16, 16, 49, 38, 208, DateTimeKind.Local).AddTicks(9509));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreateDate",
                value: new DateTime(2025, 3, 16, 16, 49, 38, 208, DateTimeKind.Local).AddTicks(9612));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreateDate",
                value: new DateTime(2025, 3, 16, 16, 49, 38, 208, DateTimeKind.Local).AddTicks(9652));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreateDate",
                value: new DateTime(2025, 3, 16, 16, 49, 38, 208, DateTimeKind.Local).AddTicks(9667));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreateDate",
                value: new DateTime(2025, 3, 16, 16, 49, 38, 208, DateTimeKind.Local).AddTicks(9679));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreateDate",
                value: new DateTime(2025, 3, 16, 16, 49, 38, 208, DateTimeKind.Local).AddTicks(9692));

            migrationBuilder.CreateIndex(
                name: "IX_ProviderForbiddenCountry_CountryId",
                schema: "Prv",
                table: "ProviderForbiddenCountry",
                column: "CountryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProviderForbiddenCountry",
                schema: "Prv");

            migrationBuilder.UpdateData(
                schema: "Prp",
                table: "AqarProvider",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreateDate",
                value: new DateTime(2025, 3, 16, 15, 51, 28, 59, DateTimeKind.Local).AddTicks(5897));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreateDate",
                value: new DateTime(2025, 3, 16, 15, 51, 28, 59, DateTimeKind.Local).AddTicks(5967));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreateDate",
                value: new DateTime(2025, 3, 16, 15, 51, 28, 59, DateTimeKind.Local).AddTicks(6000));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreateDate",
                value: new DateTime(2025, 3, 16, 15, 51, 28, 59, DateTimeKind.Local).AddTicks(6015));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreateDate",
                value: new DateTime(2025, 3, 16, 15, 51, 28, 59, DateTimeKind.Local).AddTicks(6061));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreateDate",
                value: new DateTime(2025, 3, 16, 15, 51, 28, 59, DateTimeKind.Local).AddTicks(6074));
        }
    }
}
