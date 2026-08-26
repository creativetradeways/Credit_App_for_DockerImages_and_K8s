using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.PropertyLoan.Infrastructure.Migrations
{
    public partial class initialFundingRequest2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "InitialFundingRequestId",
                table: "LocationAndNearby",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "InitialFundingRequestId",
                table: "FixtureAndFitting",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "InitialFundingRequestId",
                table: "FeatureAndAmenity",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "InitialFundingRequestId",
                table: "ContentsOfProperty",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "InitialFundingRequestId",
                table: "AdditionalInformation",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_LocationAndNearby_InitialFundingRequestId",
                table: "LocationAndNearby",
                column: "InitialFundingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_FixtureAndFitting_InitialFundingRequestId",
                table: "FixtureAndFitting",
                column: "InitialFundingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_FeatureAndAmenity_InitialFundingRequestId",
                table: "FeatureAndAmenity",
                column: "InitialFundingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentsOfProperty_InitialFundingRequestId",
                table: "ContentsOfProperty",
                column: "InitialFundingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalInformation_InitialFundingRequestId",
                table: "AdditionalInformation",
                column: "InitialFundingRequestId");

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
                name: "FK_FixtureAndFitting_InitialFundingRequest_InitialFundingRequestId",
                table: "FixtureAndFitting");

            migrationBuilder.DropForeignKey(
                name: "FK_LocationAndNearby_InitialFundingRequest_InitialFundingRequestId",
                table: "LocationAndNearby");

            migrationBuilder.DropIndex(
                name: "IX_LocationAndNearby_InitialFundingRequestId",
                table: "LocationAndNearby");

            migrationBuilder.DropIndex(
                name: "IX_FixtureAndFitting_InitialFundingRequestId",
                table: "FixtureAndFitting");

            migrationBuilder.DropIndex(
                name: "IX_FeatureAndAmenity_InitialFundingRequestId",
                table: "FeatureAndAmenity");

            migrationBuilder.DropIndex(
                name: "IX_ContentsOfProperty_InitialFundingRequestId",
                table: "ContentsOfProperty");

            migrationBuilder.DropIndex(
                name: "IX_AdditionalInformation_InitialFundingRequestId",
                table: "AdditionalInformation");

            migrationBuilder.DropColumn(
                name: "InitialFundingRequestId",
                table: "LocationAndNearby");

            migrationBuilder.DropColumn(
                name: "InitialFundingRequestId",
                table: "FixtureAndFitting");

            migrationBuilder.DropColumn(
                name: "InitialFundingRequestId",
                table: "FeatureAndAmenity");

            migrationBuilder.DropColumn(
                name: "InitialFundingRequestId",
                table: "ContentsOfProperty");

            migrationBuilder.DropColumn(
                name: "InitialFundingRequestId",
                table: "AdditionalInformation");
        }
    }
}
