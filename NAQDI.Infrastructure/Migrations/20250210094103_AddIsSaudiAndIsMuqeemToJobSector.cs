using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class AddIsSaudiAndIsMuqeemToJobSector : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsMuqeem",
                schema: "Lkp",
                table: "JobSector",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSaudi",
                schema: "Lkp",
                table: "JobSector",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IsMuqeem", "IsSaudi" },
                values: new object[] { true, true });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "IsMuqeem", "IsSaudi" },
                values: new object[] { true, true });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "IsMuqeem", "IsSaudi" },
                values: new object[] { true, true });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "IsMuqeem", "IsSaudi" },
                values: new object[] { true, true });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 5,
                column: "IsSaudi",
                value: true);

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "IsMuqeem", "IsSaudi" },
                values: new object[] { true, true });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "IsMuqeem", "IsSaudi" },
                values: new object[] { true, true });       
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsMuqeem",
                schema: "Lkp",
                table: "JobSector");

            migrationBuilder.DropColumn(
                name: "IsSaudi",
                schema: "Lkp",
                table: "JobSector");
        
        }
    }
}
