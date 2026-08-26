using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Auth.Infrastructure.Migrations
{
    public partial class otpUserType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM UserOTP");

            migrationBuilder.AddColumn<int>(
                name: "UserTypeId",
                table: "UserOTP",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_UserOTP_UserTypeId",
                table: "UserOTP",
                column: "UserTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserOTP_UserType_UserTypeId",
                table: "UserOTP",
                column: "UserTypeId",
                principalTable: "UserType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserOTP_UserType_UserTypeId",
                table: "UserOTP");

            migrationBuilder.DropIndex(
                name: "IX_UserOTP_UserTypeId",
                table: "UserOTP");

            migrationBuilder.DropColumn(
                name: "UserTypeId",
                table: "UserOTP");
        }
    }
}
