using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.AutoLeasing.Infrastructure.Migrations
{
    public partial class AddMissingCol : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "SayarahResponse",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .Annotation("Relational:ColumnOrder", 5);

            migrationBuilder.AddColumn<string>(
                name: "CreateUser",
                table: "SayarahResponse",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AddColumn<string>(
                name: "CreateUserName",
                table: "SayarahResponse",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 2);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "SayarahResponse",
                type: "datetime2",
                nullable: true)
                .Annotation("Relational:ColumnOrder", 6);

            migrationBuilder.AddColumn<string>(
                name: "UpdateUser",
                table: "SayarahResponse",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 3);

            migrationBuilder.AddColumn<string>(
                name: "UpdateUserName",
                table: "SayarahResponse",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 4);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "SayarahResponse");

            migrationBuilder.DropColumn(
                name: "CreateUser",
                table: "SayarahResponse");

            migrationBuilder.DropColumn(
                name: "CreateUserName",
                table: "SayarahResponse");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "SayarahResponse");

            migrationBuilder.DropColumn(
                name: "UpdateUser",
                table: "SayarahResponse");

            migrationBuilder.DropColumn(
                name: "UpdateUserName",
                table: "SayarahResponse");
        }
    }
}
