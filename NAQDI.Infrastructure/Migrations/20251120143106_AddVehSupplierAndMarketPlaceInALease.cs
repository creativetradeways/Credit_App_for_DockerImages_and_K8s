using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class AddVehSupplierAndMarketPlaceInALease : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VehicleMarketPlaceCode",
                schema: "Vcl",
                table: "VehicleDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleMarketPlaceId",
                schema: "Vcl",
                table: "VehicleDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleSupplierCode",
                schema: "Vcl",
                table: "VehicleDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleSupplierId",
                schema: "Vcl",
                table: "VehicleDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleMarketPlaceId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VehicleMarketPlaceOther",
                schema: "Inq",
                table: "InquiryRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleSupplierId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VehicleSupplierOther",
                schema: "Inq",
                table: "InquiryRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "VehicleMarketPlace",
                schema: "LkpVcl",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleMarketPlace", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleSupplier",
                schema: "LkpVcl",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleSupplier", x => x.Id);
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleMarketPlace",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "موتري", "Motory" },
                    { 2, 2, true, "سيارتي", "Syarati" },
                    { 3, 3, true, "أخرى", "Other" }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "الجبر", "Al Jabr" },
                    { 2, 2, true, "الجزيرة", "Al Jazeerah" },
                    { 3, 3, true, "الوعلان", "Al Wallan" },
                    { 4, 4, true, "عبداللطيف جميل", "Abdul Latif Jameel" },
                    { 5, 5, true, "العيسى", "Alissa" },
                    { 6, 6, true, "أخرى", "Other" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleMarketPlaceId",
                schema: "Vcl",
                table: "VehicleDetail",
                column: "VehicleMarketPlaceId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_VehicleSupplierId",
                schema: "Vcl",
                table: "VehicleDetail",
                column: "VehicleSupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_VehicleMarketPlaceId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "VehicleMarketPlaceId");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_VehicleSupplierId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "VehicleSupplierId");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_VehicleMarketPlace_VehicleMarketPlaceId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "VehicleMarketPlaceId",
                principalSchema: "LkpVcl",
                principalTable: "VehicleMarketPlace",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_VehicleSupplier_VehicleSupplierId",
                schema: "Inq",
                table: "InquiryRequest",
                column: "VehicleSupplierId",
                principalSchema: "LkpVcl",
                principalTable: "VehicleSupplier",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_VehicleSupplier_VehicleMarketPlaceId",
                schema: "Vcl",
                table: "VehicleDetail",
                column: "VehicleMarketPlaceId",
                principalSchema: "LkpVcl",
                principalTable: "VehicleSupplier",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleDetail_VehicleSupplier_VehicleSupplierId",
                schema: "Vcl",
                table: "VehicleDetail",
                column: "VehicleSupplierId",
                principalSchema: "LkpVcl",
                principalTable: "VehicleSupplier",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_VehicleMarketPlace_VehicleMarketPlaceId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_VehicleSupplier_VehicleSupplierId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleSupplier_VehicleMarketPlaceId",
                schema: "Vcl",
                table: "VehicleDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleDetail_VehicleSupplier_VehicleSupplierId",
                schema: "Vcl",
                table: "VehicleDetail");

            migrationBuilder.DropTable(
                name: "VehicleMarketPlace",
                schema: "LkpVcl");

            migrationBuilder.DropTable(
                name: "VehicleSupplier",
                schema: "LkpVcl");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleMarketPlaceId",
                schema: "Vcl",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_VehicleDetail_VehicleSupplierId",
                schema: "Vcl",
                table: "VehicleDetail");

            migrationBuilder.DropIndex(
                name: "IX_InquiryRequest_VehicleMarketPlaceId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropIndex(
                name: "IX_InquiryRequest_VehicleSupplierId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "VehicleMarketPlaceCode",
                schema: "Vcl",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleMarketPlaceId",
                schema: "Vcl",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleSupplierCode",
                schema: "Vcl",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleSupplierId",
                schema: "Vcl",
                table: "VehicleDetail");

            migrationBuilder.DropColumn(
                name: "VehicleMarketPlaceId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "VehicleMarketPlaceOther",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "VehicleSupplierId",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "VehicleSupplierOther",
                schema: "Inq",
                table: "InquiryRequest");
        }
    }
}
