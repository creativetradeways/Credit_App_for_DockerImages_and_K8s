using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.AutoLeasing.Infrastructure.Migrations
{
    public partial class AddSayarahIntegrationTbls : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SayarahRequest",
                columns: table => new
                {
                    CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReferenceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExternalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClientId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleMakerCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleModelCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleModelYear = table.Column<int>(type: "int", nullable: false),
                    NewVehicle = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SayarahRequest", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SayarahResponse",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReferenceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusCode = table.Column<int>(type: "int", nullable: false),
                    Errors = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuotationNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuotationExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    QuotationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SayarahRequestId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SayarahResponse", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SayarahResponse_SayarahRequest_SayarahRequestId",
                        column: x => x.SayarahRequestId,
                        principalTable: "SayarahRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleDetail",
                columns: table => new
                {
                    CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuotationExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VehiclePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YearModel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Extension = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExteriorColor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Interiorcolor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Origin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fuel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gear = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cylinders = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Condition = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EngineSize = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Drivetrain = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Mileage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FuelEconomy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Safetydescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Comfortdescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Technologiesdescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Additionalspecifications = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleDescAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleDescEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SayarahResponseId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleDetail_SayarahResponse_SayarahResponseId",
                        column: x => x.SayarahResponseId,
                        principalTable: "SayarahResponse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SayarahResponse_SayarahRequestId",
                table: "SayarahResponse",
                column: "SayarahRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDetail_SayarahResponseId",
                table: "VehicleDetail",
                column: "SayarahResponseId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VehicleDetail");

            migrationBuilder.DropTable(
                name: "SayarahResponse");

            migrationBuilder.DropTable(
                name: "SayarahRequest");
        }
    }
}
