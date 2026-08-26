using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class submitInquiryRiaydhBank : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_Education_EducationCode",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_SocialStatus_SocialStatusCode",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropIndex(
                name: "IX_InquiryRequest_SocialStatusCode",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "SocialStatusCode",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.RenameColumn(
                name: "EducationCode",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "SocialStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_InquiryRequest_EducationCode",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "IX_InquiryRequest_SocialStatusId");

            migrationBuilder.AddColumn<int>(
                name: "EducationId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ResidentialTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SecondaryIncomeTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_EducationId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "EducationId");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_ResidentialTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "ResidentialTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_SecondaryIncomeTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "SecondaryIncomeTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_Education_EducationId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "EducationId",
                principalSchema: "Lkp",
                principalTable: "Education",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_ResidentialType_ResidentialTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "ResidentialTypeId",
                principalSchema: "Lkp",
                principalTable: "ResidentialType",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_SecondaryIncomeType_SecondaryIncomeTypeId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "SecondaryIncomeTypeId",
                principalSchema: "Lkp",
                principalTable: "SecondaryIncomeType",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_SocialStatus_SocialStatusId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "SocialStatusId",
                principalSchema: "Lkp",
                principalTable: "SocialStatus",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_Education_EducationId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_ResidentialType_ResidentialTypeId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_SecondaryIncomeType_SecondaryIncomeTypeId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_SocialStatus_SocialStatusId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropIndex(
                name: "IX_InquiryRequest_EducationId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropIndex(
                name: "IX_InquiryRequest_ResidentialTypeId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropIndex(
                name: "IX_InquiryRequest_SecondaryIncomeTypeId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "EducationId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "ResidentialTypeId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "SecondaryIncomeTypeId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.RenameColumn(
                name: "SocialStatusId",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "EducationCode");

            migrationBuilder.RenameIndex(
                name: "IX_InquiryRequest_SocialStatusId",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "IX_InquiryRequest_EducationCode");

            migrationBuilder.AddColumn<int>(
                name: "SocialStatusCode",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                maxLength: 2,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_SocialStatusCode",
                schema: "Inq",
                table: "InquiryRequest",
                column: "SocialStatusCode");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_Education_EducationCode",
                schema: "Inq",
                table: "InquiryRequest",
                column: "EducationCode",
                principalSchema: "Lkp",
                principalTable: "Education",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_SocialStatus_SocialStatusCode",
                schema: "Inq",
                table: "InquiryRequest",
                column: "SocialStatusCode",
                principalSchema: "Lkp",
                principalTable: "SocialStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
