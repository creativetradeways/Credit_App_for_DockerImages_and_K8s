using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Auth.Infrastructure.Migrations
{
    public partial class DefNewColtoTicketing : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TicketRequesterClientId",
                table: "UserTickets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TicketRequesterEmail",
                table: "UserTickets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TicketRequesterName",
                table: "UserTickets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TicketRequesterPhoneNumber",
                table: "UserTickets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2026, 2, 17, 15, 28, 46, 117, DateTimeKind.Local).AddTicks(3092));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2026, 2, 17, 15, 28, 46, 117, DateTimeKind.Local).AddTicks(3126));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "CreateDate",
                value: new DateTime(2026, 2, 17, 15, 28, 46, 117, DateTimeKind.Local).AddTicks(3131));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2026, 2, 17, 15, 28, 46, 117, DateTimeKind.Local).AddTicks(3135));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "CreateDate",
                value: new DateTime(2026, 2, 17, 15, 28, 46, 117, DateTimeKind.Local).AddTicks(3141));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "CreateDate",
                value: new DateTime(2026, 2, 17, 15, 28, 46, 117, DateTimeKind.Local).AddTicks(3146));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "CreateDate",
                value: new DateTime(2026, 2, 17, 15, 28, 46, 117, DateTimeKind.Local).AddTicks(3155));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TicketRequesterClientId",
                table: "UserTickets");

            migrationBuilder.DropColumn(
                name: "TicketRequesterEmail",
                table: "UserTickets");

            migrationBuilder.DropColumn(
                name: "TicketRequesterName",
                table: "UserTickets");

            migrationBuilder.DropColumn(
                name: "TicketRequesterPhoneNumber",
                table: "UserTickets");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2026, 2, 2, 11, 26, 7, 252, DateTimeKind.Local).AddTicks(8691));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2026, 2, 2, 11, 26, 7, 252, DateTimeKind.Local).AddTicks(8711));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "CreateDate",
                value: new DateTime(2026, 2, 2, 11, 26, 7, 252, DateTimeKind.Local).AddTicks(8716));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2026, 2, 2, 11, 26, 7, 252, DateTimeKind.Local).AddTicks(8721));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "CreateDate",
                value: new DateTime(2026, 2, 2, 11, 26, 7, 252, DateTimeKind.Local).AddTicks(8737));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "CreateDate",
                value: new DateTime(2026, 2, 2, 11, 26, 7, 252, DateTimeKind.Local).AddTicks(8748));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "CreateDate",
                value: new DateTime(2026, 2, 2, 11, 26, 7, 252, DateTimeKind.Local).AddTicks(8752));
        }
    }
}
