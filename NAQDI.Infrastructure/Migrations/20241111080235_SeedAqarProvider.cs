using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class SeedAqarProvider : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "Id",
                schema: "Prp",
                table: "AqarDetail",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("Relational:ColumnOrder", 0)
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.InsertData(
                schema: "Prp",
                table: "AqarProvider",
                columns: new[] { "Id", "CreateDate", "CreateUser", "CreateUserName", "DeleteUserId", "Email", "IsActive", "IsDeleted", "Key", "NameAr", "NameEn", "PhoneNumber", "ServiceUrl", "Token", "UpdateDate", "UpdateUser", "UpdateUserName" },
                values: new object[] { 1L, new DateTime(2024, 11, 11, 11, 2, 32, 779, DateTimeKind.Local).AddTicks(5308), null, null, null, null, true, false, "1", "سكني", "Sakani", null, "1", "1", null, null, null });

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Prp",
                table: "AqarProvider",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                schema: "Prp",
                table: "AqarDetail",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("Relational:ColumnOrder", 0)
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

                }
    }
}
