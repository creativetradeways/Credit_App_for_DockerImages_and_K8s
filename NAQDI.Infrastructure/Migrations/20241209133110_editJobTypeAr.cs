using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class editJobTypeAr : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "حكومي");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "شبه حكومي");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "عسكري");

         
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
          
            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "حكومى");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "شبه حكومى");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "عسكرى");

         
        }
    }
}
