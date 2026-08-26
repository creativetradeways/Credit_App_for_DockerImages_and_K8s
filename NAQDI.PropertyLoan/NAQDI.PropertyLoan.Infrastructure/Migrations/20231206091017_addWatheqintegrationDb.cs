using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.PropertyLoan.Infrastructure.Migrations
{
    public partial class addWatheqintegrationDb : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WatheqDetails",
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
                    SaqNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerNationalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Request = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeedStatus = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WatheqDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CourtDetails",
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
                    DeedSource = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeedCity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WatheqDetailId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourtDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourtDetails_WatheqDetails_WatheqDetailId",
                        column: x => x.WatheqDetailId,
                        principalTable: "WatheqDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeedDetails",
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
                    DeedNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeedSerial = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeedDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeedText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WatheqDetailId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeedDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeedDetails_WatheqDetails_WatheqDetailId",
                        column: x => x.WatheqDetailId,
                        principalTable: "WatheqDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeedInfo",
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
                    DeedArea = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DeedAreaText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRealEstateConstrained = table.Column<bool>(type: "bit", nullable: false),
                    IsRealEstateHalted = table.Column<bool>(type: "bit", nullable: false),
                    IsRealEstateMortgaged = table.Column<bool>(type: "bit", nullable: false),
                    IsRealEstateTestamented = table.Column<bool>(type: "bit", nullable: false),
                    WatheqDetailId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeedInfo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeedInfo_WatheqDetails_WatheqDetailId",
                        column: x => x.WatheqDetailId,
                        principalTable: "WatheqDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeedLimitsDetails",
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
                    NorthLimitName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NorthLimitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NorthLimitLength = table.Column<float>(type: "real", nullable: false),
                    NorthLimitLengthChar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SouthLimitName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SouthLimitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SouthLimitLength = table.Column<float>(type: "real", nullable: false),
                    SouthLimitLengthChar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EastLimitName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EastLimitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EastLimitLength = table.Column<float>(type: "real", nullable: false),
                    EastLimitLengthChar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WestLimitName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WestLimitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WestLimitLength = table.Column<float>(type: "real", nullable: false),
                    WestLimitLengthChar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WatheqDetailId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeedLimitsDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeedLimitsDetails_WatheqDetails_WatheqDetailId",
                        column: x => x.WatheqDetailId,
                        principalTable: "WatheqDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OwnerDetails",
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
                    OwnerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirthDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdTypeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nationality = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwningArea = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OwningAmount = table.Column<int>(type: "int", nullable: false),
                    Constrained = table.Column<int>(type: "int", nullable: false),
                    Halt = table.Column<int>(type: "int", nullable: false),
                    Pawned = table.Column<int>(type: "int", nullable: false),
                    Testament = table.Column<int>(type: "int", nullable: false),
                    WatheqDetailId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OwnerDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OwnerDetails_WatheqDetails_WatheqDetailId",
                        column: x => x.WatheqDetailId,
                        principalTable: "WatheqDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RealEstateDetails",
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
                    DeedSerial = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegionCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CityCode = table.Column<int>(type: "int", nullable: false),
                    CityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RealEstateTypeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LandNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PlanNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Area = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AreaText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DistrictCode = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DistrictName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Constrained = table.Column<int>(type: "int", nullable: false),
                    Halt = table.Column<int>(type: "int", nullable: false),
                    Pawned = table.Column<int>(type: "int", nullable: false),
                    Testament = table.Column<int>(type: "int", nullable: false),
                    IsNorthRiyadhExceptioned = table.Column<int>(type: "int", nullable: false),
                    WatheqDetailId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RealEstateDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RealEstateDetails_WatheqDetails_WatheqDetailId",
                        column: x => x.WatheqDetailId,
                        principalTable: "WatheqDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RealEstateBorderDetails",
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
                    NorthLimitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NorthLimitLength = table.Column<float>(type: "real", nullable: false),
                    NorthLimitLengthChar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SouthLimitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SouthLimitLength = table.Column<float>(type: "real", nullable: false),
                    SouthLimitLengthChar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EastLimitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EastLimitLength = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EastLimitLengthChar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WestLimitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WestLimitLength = table.Column<float>(type: "real", nullable: false),
                    WestLimitLengthChar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RealEstateDetailId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RealEstateBorderDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RealEstateBorderDetails_RealEstateDetails_RealEstateDetailId",
                        column: x => x.RealEstateDetailId,
                        principalTable: "RealEstateDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CourtDetails_WatheqDetailId",
                table: "CourtDetails",
                column: "WatheqDetailId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeedDetails_WatheqDetailId",
                table: "DeedDetails",
                column: "WatheqDetailId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeedInfo_WatheqDetailId",
                table: "DeedInfo",
                column: "WatheqDetailId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeedLimitsDetails_WatheqDetailId",
                table: "DeedLimitsDetails",
                column: "WatheqDetailId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OwnerDetails_WatheqDetailId",
                table: "OwnerDetails",
                column: "WatheqDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_RealEstateBorderDetails_RealEstateDetailId",
                table: "RealEstateBorderDetails",
                column: "RealEstateDetailId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RealEstateDetails_WatheqDetailId",
                table: "RealEstateDetails",
                column: "WatheqDetailId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourtDetails");

            migrationBuilder.DropTable(
                name: "DeedDetails");

            migrationBuilder.DropTable(
                name: "DeedInfo");

            migrationBuilder.DropTable(
                name: "DeedLimitsDetails");

            migrationBuilder.DropTable(
                name: "OwnerDetails");

            migrationBuilder.DropTable(
                name: "RealEstateBorderDetails");

            migrationBuilder.DropTable(
                name: "RealEstateDetails");

            migrationBuilder.DropTable(
                name: "WatheqDetails");
        }
    }
}
