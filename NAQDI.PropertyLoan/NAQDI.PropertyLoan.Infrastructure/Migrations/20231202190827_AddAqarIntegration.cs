using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.PropertyLoan.Infrastructure.Migrations
{
    public partial class AddAqarIntegration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AqarNo",
                table: "AqarDetail");

            migrationBuilder.RenameColumn(
                name: "AqarType",
                table: "AqarRequest",
                newName: "PropertyTypeCode");

            migrationBuilder.RenameColumn(
                name: "AqarType",
                table: "AqarDetail",
                newName: "PropertyCode");

            migrationBuilder.AddColumn<long>(
                name: "AqarDetailId",
                table: "FeatureAndAmenity",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "AqarDetailId",
                table: "ContentsOfProperty",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PropertyCityId",
                table: "AqarRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<long>(
                name: "AqarDetailId",
                table: "AdditionalInformation",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AqarProvider",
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
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Key = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ServiceUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Token = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AqarProvider", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FeatureAndAmenity_AqarDetailId",
                table: "FeatureAndAmenity",
                column: "AqarDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentsOfProperty_AqarDetailId",
                table: "ContentsOfProperty",
                column: "AqarDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalInformation_AqarDetailId",
                table: "AdditionalInformation",
                column: "AqarDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdditionalInformation_AqarDetail_AqarDetailId",
                table: "AdditionalInformation",
                column: "AqarDetailId",
                principalTable: "AqarDetail",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContentsOfProperty_AqarDetail_AqarDetailId",
                table: "ContentsOfProperty",
                column: "AqarDetailId",
                principalTable: "AqarDetail",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeatureAndAmenity_AqarDetail_AqarDetailId",
                table: "FeatureAndAmenity",
                column: "AqarDetailId",
                principalTable: "AqarDetail",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdditionalInformation_AqarDetail_AqarDetailId",
                table: "AdditionalInformation");

            migrationBuilder.DropForeignKey(
                name: "FK_ContentsOfProperty_AqarDetail_AqarDetailId",
                table: "ContentsOfProperty");

            migrationBuilder.DropForeignKey(
                name: "FK_FeatureAndAmenity_AqarDetail_AqarDetailId",
                table: "FeatureAndAmenity");

            migrationBuilder.DropTable(
                name: "AqarProvider");

            migrationBuilder.DropIndex(
                name: "IX_FeatureAndAmenity_AqarDetailId",
                table: "FeatureAndAmenity");

            migrationBuilder.DropIndex(
                name: "IX_ContentsOfProperty_AqarDetailId",
                table: "ContentsOfProperty");

            migrationBuilder.DropIndex(
                name: "IX_AdditionalInformation_AqarDetailId",
                table: "AdditionalInformation");

            migrationBuilder.DropColumn(
                name: "AqarDetailId",
                table: "FeatureAndAmenity");

            migrationBuilder.DropColumn(
                name: "AqarDetailId",
                table: "ContentsOfProperty");

            migrationBuilder.DropColumn(
                name: "PropertyCityId",
                table: "AqarRequest");

            migrationBuilder.DropColumn(
                name: "AqarDetailId",
                table: "AdditionalInformation");

            migrationBuilder.RenameColumn(
                name: "PropertyTypeCode",
                table: "AqarRequest",
                newName: "AqarType");

            migrationBuilder.RenameColumn(
                name: "PropertyCode",
                table: "AqarDetail",
                newName: "AqarType");

            migrationBuilder.AddColumn<int>(
                name: "AqarNo",
                table: "AqarDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
