using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class UpdateMilitaryJobSeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 1, true, "Soldier" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 2, true, "First Soldier" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 3, true, "Corporal" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 4, true, "Sergeant Deputy" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 5, true, "Sergeant" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 6, true, "First Sergeant" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 7, true, "Chief of Sergeants" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 8, true, "Lieutenant" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 9, true, "First Lieutenant" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 10, true, "Captain" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 11, true, "Major" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 12, true, "Lieutenant Colonel" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 13, true, "Colonel" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 14, true, "Brigadier General" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 15, true, "Major General" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 16, true, "Lieutenant General" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 17, true, "General" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 18, true, "Lieutenant - Pilot" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 19, true, "First Lieutenant - Pilot" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 20, true, "Captain - Pilot" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 21, true, "Major - Pilot" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 22, true, "Lieutenant Colonel - Pilot" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 23, true, "Colonel - Pilot" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 24, true, "Brigadier General - Pilot" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 25, true, "Major General - Pilot" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 26, true, "Lieutenant General - Pilot" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 27, true, "General - Pilot" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Code", "IsActive", "NameEn" },
                values: new object[] { 0, false, null });
         
        }
    }
}
