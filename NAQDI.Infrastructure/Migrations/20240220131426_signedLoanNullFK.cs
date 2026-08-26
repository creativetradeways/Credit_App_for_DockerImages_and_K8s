using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class signedLoanNullFK : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SignedLoanContractAttachment_UserLoan_UserLoanId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment");

            migrationBuilder.DropForeignKey(
                name: "FK_SignedLoanContractAttachment_UserVehcile_UserVehcileId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment");

            migrationBuilder.RenameColumn(
                name: "AttachmntNameEn",
                table: "AttachmentToUpload",
                newName: "AttachmentNameEn");

            migrationBuilder.RenameColumn(
                name: "AttachmntNameAr",
                table: "AttachmentToUpload",
                newName: "AttachmentNameAr");

            migrationBuilder.AlterColumn<long>(
                name: "UserVehcileId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<long>(
                name: "UserLoanId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "ProductType",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "قروض التمويل التأجيري", "Auto Leasing Loans" });

            //migrationBuilder.InsertData(
            //    table: "Provider",
            //    columns: new[] { "Id", "ALInitialQuotaionUrl", "ALQuotaionUrl", "ALSubmitAttachmentUrl", "Address", "AlApprovalUrl", "BankCode", "CrNumber", "CrdApprovalUrl", "CrdInitialQuotaionUrl", "CrdQuotaionUrl", "CrdSubmitAttachmentUrl", "CreateDate", "CreateUser", "CreateUserName", "DeleteUserId", "DescriptionAr", "DescriptionEn", "Email", "HLApprovalUrl", "HLInitialQuotaionUrl", "HLQuotaionUrl", "HLSubmitAttachmentUrl", "IsActive", "IsBank", "IsDeleted", "Key", "LastEnd", "LastStart", "LastSuccess", "MaxTrials", "NameAr", "NameEn", "PLApprovalUrl", "PLInitialQuotaionUrl", "PLQuotaionUrl", "PLSubmitAttachmentUrl", "PhoneNumber", "Token", "UpdateDate", "UpdateUser", "UpdateUserName", "VatNumber" },
            //    values: new object[,]
            //    {
            //        { 1L, "http://37.224.26.67:8073/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8073/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8073/api/FundingRequest/SubmitAttachment", null, "http://37.224.26.67:8073/api/FundingRequest/FakeApproval", "01", null, "http://37.224.26.67:8088/api/FundingRequest/FakeApproval", "http://37.224.26.67:8088/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8088/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8088/api/FundingRequest/SubmitAttachment", new DateTime(2024, 2, 20, 16, 14, 18, 898, DateTimeKind.Local).AddTicks(3896), null, null, null, "al bilad", "al bilad", null, "http://37.224.26.67:8055/api/FundingRequest/FakeApproval", "http://37.224.26.67:8055/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8055/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8055/api/FundingRequest/SubmitAttachment", true, true, false, "albilad", null, null, null, 1, "بنك البلاد", "albilad bank", "http://37.224.26.67:8099/api/FundingRequest/FakeApproval", "http://37.224.26.67:8099/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8099/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8099/api/FundingRequest/SubmitAttachment", null, "test", null, null, null, null },
            //        { 2L, "http://37.224.26.67:8073/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8073/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8073/api/FundingRequest/SubmitAttachment", null, "http://37.224.26.67:8073/api/FundingRequest/FakeApproval", "02", null, "http://37.224.26.67:8088/api/FundingRequest/FakeApproval", "http://37.224.26.67:8088/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8088/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8088/api/FundingRequest/SubmitAttachment", new DateTime(2024, 2, 20, 16, 14, 18, 898, DateTimeKind.Local).AddTicks(4004), null, null, null, "sab", "sab", null, "http://37.224.26.67:8055/api/FundingRequest/FakeApproval", "http://37.224.26.67:8055/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8055/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8055/api/FundingRequest/SubmitAttachment", true, true, false, "sab", null, null, null, 1, "بنك ساب", "sab bank", "http://37.224.26.67:8099/api/FundingRequest/FakeApproval", "http://37.224.26.67:8099/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8099/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8099/api/FundingRequest/SubmitAttachment", null, "test", null, null, null, null },
            //        { 3L, "http://37.224.26.67:8073/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8073/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8073/api/FundingRequest/SubmitAttachment", null, "http://37.224.26.67:8073/api/FundingRequest/FakeApproval", "02", null, "http://37.224.26.67:8088/api/FundingRequest/FakeApproval", "http://37.224.26.67:8088/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8088/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8088/api/FundingRequest/SubmitAttachment", new DateTime(2024, 2, 20, 16, 14, 18, 898, DateTimeKind.Local).AddTicks(4025), null, null, null, "alinma", "alinma", null, "http://37.224.26.67:8055/api/FundingRequest/FakeApproval", "http://37.224.26.67:8055/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8055/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8055/api/FundingRequest/SubmitAttachment", true, true, false, "alinma", null, null, null, 1, "الانماء", "alinma bank", "http://37.224.26.67:8099/api/FundingRequest/FakeApproval", "http://37.224.26.67:8099/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8099/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8099/api/FundingRequest/SubmitAttachment", null, "test", null, null, null, null },
            //        { 4L, "http://37.224.26.67:8073/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8073/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8073/api/FundingRequest/SubmitAttachment", null, "http://37.224.26.67:8073/api/FundingRequest/FakeApproval", "02", null, "http://37.224.26.67:8088/api/FundingRequest/FakeApproval", "http://37.224.26.67:8088/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8088/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8088/api/FundingRequest/SubmitAttachment", new DateTime(2024, 2, 20, 16, 14, 18, 898, DateTimeKind.Local).AddTicks(4044), null, null, null, "sbn", "sbn", null, "http://37.224.26.67:8055/api/FundingRequest/FakeApproval", "http://37.224.26.67:8055/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8055/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8055/api/FundingRequest/SubmitAttachment", true, true, false, "sbn", null, null, null, 1, "البنك الاهلى السعودى", "sbn bank", "http://37.224.26.67:8099/api/FundingRequest/FakeApproval", "http://37.224.26.67:8099/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8099/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8099/api/FundingRequest/SubmitAttachment", null, "test", null, null, null, null },
            //        { 5L, "http://37.224.26.67:8073/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8073/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8073/api/FundingRequest/SubmitAttachment", null, "http://37.224.26.67:8073/api/FundingRequest/FakeApproval", "02", null, "http://37.224.26.67:8088/api/FundingRequest/FakeApproval", "http://37.224.26.67:8088/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8088/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8088/api/FundingRequest/SubmitAttachment", new DateTime(2024, 2, 20, 16, 14, 18, 898, DateTimeKind.Local).AddTicks(4095), null, null, null, "aljazira", "aljazira", null, "http://37.224.26.67:8055/api/FundingRequest/FakeApproval", "http://37.224.26.67:8055/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8055/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8055/api/FundingRequest/SubmitAttachment", true, true, false, "aljazira", null, null, null, 1, "بنك الجزيرة", "aljazira bank", "http://37.224.26.67:8099/api/FundingRequest/FakeApproval", "http://37.224.26.67:8099/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8099/api/FundingRequest/AlahliQuotation", "http://37.224.26.67:8099/api/FundingRequest/SubmitAttachment", null, "test", null, null, null, null }
            //    });

            migrationBuilder.AddForeignKey(
                name: "FK_SignedLoanContractAttachment_UserLoan_UserLoanId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                column: "UserLoanId",
                principalSchema: "Aprv",
                principalTable: "UserLoan",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SignedLoanContractAttachment_UserVehcile_UserVehcileId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                column: "UserVehcileId",
                principalSchema: "AprvVcl",
                principalTable: "UserVehcile",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SignedLoanContractAttachment_UserLoan_UserLoanId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment");

            migrationBuilder.DropForeignKey(
                name: "FK_SignedLoanContractAttachment_UserVehcile_UserVehcileId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment");

            migrationBuilder.DeleteData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 5L);

            migrationBuilder.RenameColumn(
                name: "AttachmentNameEn",
                table: "AttachmentToUpload",
                newName: "AttachmntNameEn");

            migrationBuilder.RenameColumn(
                name: "AttachmentNameAr",
                table: "AttachmentToUpload",
                newName: "AttachmntNameAr");

            migrationBuilder.AlterColumn<long>(
                name: "UserVehcileId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "UserLoanId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "ProductType",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "قروض السيارات", "Car Loans" });

            migrationBuilder.AddForeignKey(
                name: "FK_SignedLoanContractAttachment_UserLoan_UserLoanId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                column: "UserLoanId",
                principalSchema: "Aprv",
                principalTable: "UserLoan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SignedLoanContractAttachment_UserVehcile_UserVehcileId",
                schema: "Aprv",
                table: "SignedLoanContractAttachment",
                column: "UserVehcileId",
                principalSchema: "AprvVcl",
                principalTable: "UserVehcile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
