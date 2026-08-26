using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.PropertyLoan.Infrastructure.Migrations
{
    public partial class AddAqarIntegration1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdditionalInformation_InitialFundingRequest_InitialFundingRequestId",
                table: "AdditionalInformation");

            migrationBuilder.DropForeignKey(
                name: "FK_ContentsOfProperty_InitialFundingRequest_InitialFundingRequestId",
                table: "ContentsOfProperty");

            migrationBuilder.DropForeignKey(
                name: "FK_FeatureAndAmenity_InitialFundingRequest_InitialFundingRequestId",
                table: "FeatureAndAmenity");

            migrationBuilder.DropForeignKey(
                name: "FK_FixtureAndFitting_InitialFundingRequest_InitialFundingRequestId",
                table: "FixtureAndFitting");

            migrationBuilder.DropForeignKey(
                name: "FK_LocationAndNearby_InitialFundingRequest_InitialFundingRequestId",
                table: "LocationAndNearby");

            migrationBuilder.AlterColumn<long>(
                name: "InitialFundingRequestId",
                table: "LocationAndNearby",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<long>(
                name: "AqarDetailId",
                table: "LocationAndNearby",
                type: "bigint",
                nullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "InitialFundingRequestId",
                table: "FixtureAndFitting",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<long>(
                name: "AqarDetailId",
                table: "FixtureAndFitting",
                type: "bigint",
                nullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "InitialFundingRequestId",
                table: "FeatureAndAmenity",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<long>(
                name: "InitialFundingRequestId",
                table: "ContentsOfProperty",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<string>(
                name: "PropertyFile",
                table: "AqarDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PropertyPicture",
                table: "AqarDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "InitialFundingRequestId",
                table: "AdditionalInformation",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.CreateIndex(
                name: "IX_LocationAndNearby_AqarDetailId",
                table: "LocationAndNearby",
                column: "AqarDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_FixtureAndFitting_AqarDetailId",
                table: "FixtureAndFitting",
                column: "AqarDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdditionalInformation_InitialFundingRequest_InitialFundingRequestId",
                table: "AdditionalInformation",
                column: "InitialFundingRequestId",
                principalTable: "InitialFundingRequest",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContentsOfProperty_InitialFundingRequest_InitialFundingRequestId",
                table: "ContentsOfProperty",
                column: "InitialFundingRequestId",
                principalTable: "InitialFundingRequest",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeatureAndAmenity_InitialFundingRequest_InitialFundingRequestId",
                table: "FeatureAndAmenity",
                column: "InitialFundingRequestId",
                principalTable: "InitialFundingRequest",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FixtureAndFitting_AqarDetail_AqarDetailId",
                table: "FixtureAndFitting",
                column: "AqarDetailId",
                principalTable: "AqarDetail",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FixtureAndFitting_InitialFundingRequest_InitialFundingRequestId",
                table: "FixtureAndFitting",
                column: "InitialFundingRequestId",
                principalTable: "InitialFundingRequest",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LocationAndNearby_AqarDetail_AqarDetailId",
                table: "LocationAndNearby",
                column: "AqarDetailId",
                principalTable: "AqarDetail",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LocationAndNearby_InitialFundingRequest_InitialFundingRequestId",
                table: "LocationAndNearby",
                column: "InitialFundingRequestId",
                principalTable: "InitialFundingRequest",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdditionalInformation_InitialFundingRequest_InitialFundingRequestId",
                table: "AdditionalInformation");

            migrationBuilder.DropForeignKey(
                name: "FK_ContentsOfProperty_InitialFundingRequest_InitialFundingRequestId",
                table: "ContentsOfProperty");

            migrationBuilder.DropForeignKey(
                name: "FK_FeatureAndAmenity_InitialFundingRequest_InitialFundingRequestId",
                table: "FeatureAndAmenity");

            migrationBuilder.DropForeignKey(
                name: "FK_FixtureAndFitting_AqarDetail_AqarDetailId",
                table: "FixtureAndFitting");

            migrationBuilder.DropForeignKey(
                name: "FK_FixtureAndFitting_InitialFundingRequest_InitialFundingRequestId",
                table: "FixtureAndFitting");

            migrationBuilder.DropForeignKey(
                name: "FK_LocationAndNearby_AqarDetail_AqarDetailId",
                table: "LocationAndNearby");

            migrationBuilder.DropForeignKey(
                name: "FK_LocationAndNearby_InitialFundingRequest_InitialFundingRequestId",
                table: "LocationAndNearby");

            migrationBuilder.DropIndex(
                name: "IX_LocationAndNearby_AqarDetailId",
                table: "LocationAndNearby");

            migrationBuilder.DropIndex(
                name: "IX_FixtureAndFitting_AqarDetailId",
                table: "FixtureAndFitting");

            migrationBuilder.DropColumn(
                name: "AqarDetailId",
                table: "LocationAndNearby");

            migrationBuilder.DropColumn(
                name: "AqarDetailId",
                table: "FixtureAndFitting");

            migrationBuilder.DropColumn(
                name: "PropertyFile",
                table: "AqarDetail");

            migrationBuilder.DropColumn(
                name: "PropertyPicture",
                table: "AqarDetail");

            migrationBuilder.AlterColumn<long>(
                name: "InitialFundingRequestId",
                table: "LocationAndNearby",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "InitialFundingRequestId",
                table: "FixtureAndFitting",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "InitialFundingRequestId",
                table: "FeatureAndAmenity",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "InitialFundingRequestId",
                table: "ContentsOfProperty",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "InitialFundingRequestId",
                table: "AdditionalInformation",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AdditionalInformation_InitialFundingRequest_InitialFundingRequestId",
                table: "AdditionalInformation",
                column: "InitialFundingRequestId",
                principalTable: "InitialFundingRequest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContentsOfProperty_InitialFundingRequest_InitialFundingRequestId",
                table: "ContentsOfProperty",
                column: "InitialFundingRequestId",
                principalTable: "InitialFundingRequest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FeatureAndAmenity_InitialFundingRequest_InitialFundingRequestId",
                table: "FeatureAndAmenity",
                column: "InitialFundingRequestId",
                principalTable: "InitialFundingRequest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FixtureAndFitting_InitialFundingRequest_InitialFundingRequestId",
                table: "FixtureAndFitting",
                column: "InitialFundingRequestId",
                principalTable: "InitialFundingRequest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LocationAndNearby_InitialFundingRequest_InitialFundingRequestId",
                table: "LocationAndNearby",
                column: "InitialFundingRequestId",
                principalTable: "InitialFundingRequest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
