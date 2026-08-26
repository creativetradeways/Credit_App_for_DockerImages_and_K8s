using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.PropertyLoan.Infrastructure.Migrations
{
    public partial class removeAuditCols : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "RealEstateDetails");

            migrationBuilder.DropColumn(
                name: "CreateUser",
                table: "RealEstateDetails");

            migrationBuilder.DropColumn(
                name: "CreateUserName",
                table: "RealEstateDetails");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "RealEstateDetails");

            migrationBuilder.DropColumn(
                name: "UpdateUser",
                table: "RealEstateDetails");

            migrationBuilder.DropColumn(
                name: "UpdateUserName",
                table: "RealEstateDetails");

            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "RealEstateBorderDetails");

            migrationBuilder.DropColumn(
                name: "CreateUser",
                table: "RealEstateBorderDetails");

            migrationBuilder.DropColumn(
                name: "CreateUserName",
                table: "RealEstateBorderDetails");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "RealEstateBorderDetails");

            migrationBuilder.DropColumn(
                name: "UpdateUser",
                table: "RealEstateBorderDetails");

            migrationBuilder.DropColumn(
                name: "UpdateUserName",
                table: "RealEstateBorderDetails");

            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "OwnerDetails");

            migrationBuilder.DropColumn(
                name: "CreateUser",
                table: "OwnerDetails");

            migrationBuilder.DropColumn(
                name: "CreateUserName",
                table: "OwnerDetails");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "OwnerDetails");

            migrationBuilder.DropColumn(
                name: "UpdateUser",
                table: "OwnerDetails");

            migrationBuilder.DropColumn(
                name: "UpdateUserName",
                table: "OwnerDetails");

            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "DeedLimitsDetails");

            migrationBuilder.DropColumn(
                name: "CreateUser",
                table: "DeedLimitsDetails");

            migrationBuilder.DropColumn(
                name: "CreateUserName",
                table: "DeedLimitsDetails");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "DeedLimitsDetails");

            migrationBuilder.DropColumn(
                name: "UpdateUser",
                table: "DeedLimitsDetails");

            migrationBuilder.DropColumn(
                name: "UpdateUserName",
                table: "DeedLimitsDetails");

            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "DeedInfo");

            migrationBuilder.DropColumn(
                name: "CreateUser",
                table: "DeedInfo");

            migrationBuilder.DropColumn(
                name: "CreateUserName",
                table: "DeedInfo");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "DeedInfo");

            migrationBuilder.DropColumn(
                name: "UpdateUser",
                table: "DeedInfo");

            migrationBuilder.DropColumn(
                name: "UpdateUserName",
                table: "DeedInfo");

            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "DeedDetails");

            migrationBuilder.DropColumn(
                name: "CreateUser",
                table: "DeedDetails");

            migrationBuilder.DropColumn(
                name: "CreateUserName",
                table: "DeedDetails");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "DeedDetails");

            migrationBuilder.DropColumn(
                name: "UpdateUser",
                table: "DeedDetails");

            migrationBuilder.DropColumn(
                name: "UpdateUserName",
                table: "DeedDetails");

            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "CourtDetails");

            migrationBuilder.DropColumn(
                name: "CreateUser",
                table: "CourtDetails");

            migrationBuilder.DropColumn(
                name: "CreateUserName",
                table: "CourtDetails");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "CourtDetails");

            migrationBuilder.DropColumn(
                name: "UpdateUser",
                table: "CourtDetails");

            migrationBuilder.DropColumn(
                name: "UpdateUserName",
                table: "CourtDetails");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "RealEstateDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .Annotation("Relational:ColumnOrder", 5);

            migrationBuilder.AddColumn<string>(
                name: "CreateUser",
                table: "RealEstateDetails",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AddColumn<string>(
                name: "CreateUserName",
                table: "RealEstateDetails",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 2);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "RealEstateDetails",
                type: "datetime2",
                nullable: true)
                .Annotation("Relational:ColumnOrder", 6);

            migrationBuilder.AddColumn<string>(
                name: "UpdateUser",
                table: "RealEstateDetails",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 3);

            migrationBuilder.AddColumn<string>(
                name: "UpdateUserName",
                table: "RealEstateDetails",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 4);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "RealEstateBorderDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .Annotation("Relational:ColumnOrder", 5);

            migrationBuilder.AddColumn<string>(
                name: "CreateUser",
                table: "RealEstateBorderDetails",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AddColumn<string>(
                name: "CreateUserName",
                table: "RealEstateBorderDetails",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 2);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "RealEstateBorderDetails",
                type: "datetime2",
                nullable: true)
                .Annotation("Relational:ColumnOrder", 6);

            migrationBuilder.AddColumn<string>(
                name: "UpdateUser",
                table: "RealEstateBorderDetails",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 3);

            migrationBuilder.AddColumn<string>(
                name: "UpdateUserName",
                table: "RealEstateBorderDetails",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 4);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "OwnerDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .Annotation("Relational:ColumnOrder", 5);

            migrationBuilder.AddColumn<string>(
                name: "CreateUser",
                table: "OwnerDetails",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AddColumn<string>(
                name: "CreateUserName",
                table: "OwnerDetails",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 2);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "OwnerDetails",
                type: "datetime2",
                nullable: true)
                .Annotation("Relational:ColumnOrder", 6);

            migrationBuilder.AddColumn<string>(
                name: "UpdateUser",
                table: "OwnerDetails",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 3);

            migrationBuilder.AddColumn<string>(
                name: "UpdateUserName",
                table: "OwnerDetails",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 4);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "DeedLimitsDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .Annotation("Relational:ColumnOrder", 5);

            migrationBuilder.AddColumn<string>(
                name: "CreateUser",
                table: "DeedLimitsDetails",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AddColumn<string>(
                name: "CreateUserName",
                table: "DeedLimitsDetails",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 2);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "DeedLimitsDetails",
                type: "datetime2",
                nullable: true)
                .Annotation("Relational:ColumnOrder", 6);

            migrationBuilder.AddColumn<string>(
                name: "UpdateUser",
                table: "DeedLimitsDetails",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 3);

            migrationBuilder.AddColumn<string>(
                name: "UpdateUserName",
                table: "DeedLimitsDetails",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 4);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "DeedInfo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .Annotation("Relational:ColumnOrder", 5);

            migrationBuilder.AddColumn<string>(
                name: "CreateUser",
                table: "DeedInfo",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AddColumn<string>(
                name: "CreateUserName",
                table: "DeedInfo",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 2);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "DeedInfo",
                type: "datetime2",
                nullable: true)
                .Annotation("Relational:ColumnOrder", 6);

            migrationBuilder.AddColumn<string>(
                name: "UpdateUser",
                table: "DeedInfo",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 3);

            migrationBuilder.AddColumn<string>(
                name: "UpdateUserName",
                table: "DeedInfo",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 4);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "DeedDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .Annotation("Relational:ColumnOrder", 5);

            migrationBuilder.AddColumn<string>(
                name: "CreateUser",
                table: "DeedDetails",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AddColumn<string>(
                name: "CreateUserName",
                table: "DeedDetails",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 2);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "DeedDetails",
                type: "datetime2",
                nullable: true)
                .Annotation("Relational:ColumnOrder", 6);

            migrationBuilder.AddColumn<string>(
                name: "UpdateUser",
                table: "DeedDetails",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 3);

            migrationBuilder.AddColumn<string>(
                name: "UpdateUserName",
                table: "DeedDetails",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 4);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "CourtDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .Annotation("Relational:ColumnOrder", 5);

            migrationBuilder.AddColumn<string>(
                name: "CreateUser",
                table: "CourtDetails",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AddColumn<string>(
                name: "CreateUserName",
                table: "CourtDetails",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 2);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "CourtDetails",
                type: "datetime2",
                nullable: true)
                .Annotation("Relational:ColumnOrder", 6);

            migrationBuilder.AddColumn<string>(
                name: "UpdateUser",
                table: "CourtDetails",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 3);

            migrationBuilder.AddColumn<string>(
                name: "UpdateUserName",
                table: "CourtDetails",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 4);
        }
    }
}
