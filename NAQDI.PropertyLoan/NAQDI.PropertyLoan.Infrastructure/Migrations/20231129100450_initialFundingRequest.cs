using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.PropertyLoan.Infrastructure.Migrations
{
    public partial class initialFundingRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PropertyLoansProductTypId",
                table: "InitialFundingRequest",
                newName: "PropertyTypeCode");

            migrationBuilder.RenameColumn(
                name: "LoanAmount",
                table: "InitialFundingRequest",
                newName: "PropertyValue");

            migrationBuilder.RenameColumn(
                name: "FirstPayment",
                table: "InitialFundingRequest",
                newName: "SimahReport");

            migrationBuilder.AlterColumn<bool>(
                name: "TypeOfSalary",
                table: "InitialFundingRequest",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<int>(
                name: "JobSector",
                table: "InitialFundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "OwnerMobileNumber",
                table: "InitialFundingRequest",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PropertyCode",
                table: "InitialFundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PropertyFile",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PropertyId",
                table: "InitialFundingRequest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PropertyLoansProductId",
                table: "InitialFundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PropertyLoansTypeCode",
                table: "InitialFundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PropertyPicture",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PropertyTypeId",
                table: "InitialFundingRequest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RealEstateDeedDetials",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ContentsOfProperty",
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
                    BedRooms = table.Column<int>(type: "int", nullable: false),
                    BathRooms = table.Column<int>(type: "int", nullable: false),
                    LivingRooms = table.Column<int>(type: "int", nullable: false),
                    LandArea = table.Column<int>(type: "int", nullable: false),
                    BuiltUpArea = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContentsOfProperty", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeatureAndAmenity",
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
                    Yard = table.Column<bool>(type: "bit", nullable: false),
                    MaidsRoom = table.Column<bool>(type: "bit", nullable: false),
                    DriverRoom = table.Column<bool>(type: "bit", nullable: false),
                    WalkInCloset = table.Column<bool>(type: "bit", nullable: false),
                    Annex = table.Column<bool>(type: "bit", nullable: false),
                    RoofTop = table.Column<bool>(type: "bit", nullable: false),
                    IndoorParking = table.Column<bool>(type: "bit", nullable: false),
                    AdditionalStairCasee = table.Column<bool>(type: "bit", nullable: false),
                    TwoSeparateEntrances = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeatureAndAmenity", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FixtureAndFitting",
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
                    GypsumBoardDecoration = table.Column<bool>(type: "bit", nullable: false),
                    ElectricalGarageDoor = table.Column<bool>(type: "bit", nullable: false),
                    PorcelainFlooring = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FixtureAndFitting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LocationAndNearby",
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
                    PropertyCoordinates = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PropertyAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    PropertyCity = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    PropertyCityCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationAndNearby", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocationAndNearby_City_CityId",
                        column: x => x.CityId,
                        principalTable: "City",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PropertyAge",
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
                    table.PrimaryKey("PK_PropertyAge", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyType",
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
                    table.PrimaryKey("PK_PropertyType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AdditionalInformation",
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
                    PropertyType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Electricity = table.Column<bool>(type: "bit", nullable: false),
                    Facade = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Water = table.Column<bool>(type: "bit", nullable: false),
                    PropertyLength = table.Column<int>(type: "int", nullable: false),
                    PropertyWidth = table.Column<int>(type: "int", nullable: false),
                    TotalFloors = table.Column<int>(type: "int", nullable: false),
                    Furniture = table.Column<bool>(type: "bit", nullable: false),
                    NumberofParkings = table.Column<int>(type: "int", nullable: false),
                    Apartments = table.Column<int>(type: "int", nullable: false),
                    PropertyAgeId = table.Column<int>(type: "int", nullable: false),
                    Age = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdditionalInformation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdditionalInformation_PropertyAge_PropertyAgeId",
                        column: x => x.PropertyAgeId,
                        principalTable: "PropertyAge",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "PropertyAge",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "من 1 الى 10", "1 to 10" },
                    { 2, 2, true, "من 11 الى 20", "11 to 20" },
                    { 3, 3, true, "أكثر من 20", "20 and above" }
                });

            migrationBuilder.UpdateData(
                table: "PropertyLoansProduct",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "شراء وحدة سكنية جاهزة", "Purchase of ready housing unit" });

            migrationBuilder.UpdateData(
                table: "PropertyLoansProduct",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "شراء وحدة سكنية غير مكتملة", "Purchasing an unfinished housing unit" });

            migrationBuilder.UpdateData(
                table: "PropertyLoansProduct",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "البناء الذاتي", "Self-construction" });

            migrationBuilder.UpdateData(
                table: "PropertyLoansProduct",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "شراء أرض", "Land purchase" });

            migrationBuilder.UpdateData(
                table: "PropertyLoansProduct",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "الرهن العقاري", "Mortgage" });

            migrationBuilder.InsertData(
                table: "PropertyLoansProduct",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[] { 6, 6, true, "صندوق التنمية العقاري", "Real-Estate development fund" });

            migrationBuilder.InsertData(
                table: "PropertyType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "شقة", "Apartment" },
                    { 2, 2, true, "عمارة", "Building" },
                    { 3, 3, true, "دوبلكس", "Duplex" },
                    { 4, 4, true, "أرض", "Land" },
                    { 5, 5, true, "فيلا", "Villa" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_InitialFundingRequest_PropertyId",
                table: "InitialFundingRequest",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_InitialFundingRequest_PropertyLoansProductId",
                table: "InitialFundingRequest",
                column: "PropertyLoansProductId");

            migrationBuilder.CreateIndex(
                name: "IX_InitialFundingRequest_PropertyTypeId",
                table: "InitialFundingRequest",
                column: "PropertyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalInformation_PropertyAgeId",
                table: "AdditionalInformation",
                column: "PropertyAgeId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationAndNearby_CityId",
                table: "LocationAndNearby",
                column: "CityId");

            migrationBuilder.AddForeignKey(
                name: "FK_InitialFundingRequest_PropertyLoansProduct_PropertyLoansProductId",
                table: "InitialFundingRequest",
                column: "PropertyLoansProductId",
                principalTable: "PropertyLoansProduct",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InitialFundingRequest_PropertyType_PropertyId",
                table: "InitialFundingRequest",
                column: "PropertyId",
                principalTable: "PropertyType",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InitialFundingRequest_PropertyType_PropertyTypeId",
                table: "InitialFundingRequest",
                column: "PropertyTypeId",
                principalTable: "PropertyType",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InitialFundingRequest_PropertyLoansProduct_PropertyLoansProductId",
                table: "InitialFundingRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InitialFundingRequest_PropertyType_PropertyId",
                table: "InitialFundingRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_InitialFundingRequest_PropertyType_PropertyTypeId",
                table: "InitialFundingRequest");

            migrationBuilder.DropTable(
                name: "AdditionalInformation");

            migrationBuilder.DropTable(
                name: "ContentsOfProperty");

            migrationBuilder.DropTable(
                name: "FeatureAndAmenity");

            migrationBuilder.DropTable(
                name: "FixtureAndFitting");

            migrationBuilder.DropTable(
                name: "LocationAndNearby");

            migrationBuilder.DropTable(
                name: "PropertyType");

            migrationBuilder.DropTable(
                name: "PropertyAge");

            migrationBuilder.DropIndex(
                name: "IX_InitialFundingRequest_PropertyId",
                table: "InitialFundingRequest");

            migrationBuilder.DropIndex(
                name: "IX_InitialFundingRequest_PropertyLoansProductId",
                table: "InitialFundingRequest");

            migrationBuilder.DropIndex(
                name: "IX_InitialFundingRequest_PropertyTypeId",
                table: "InitialFundingRequest");

            migrationBuilder.DeleteData(
                table: "PropertyLoansProduct",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DropColumn(
                name: "JobSector",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "OwnerMobileNumber",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "PropertyCode",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "PropertyFile",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "PropertyId",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "PropertyLoansProductId",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "PropertyLoansTypeCode",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "PropertyPicture",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "PropertyTypeId",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "RealEstateDeedDetials",
                table: "InitialFundingRequest");

            migrationBuilder.RenameColumn(
                name: "SimahReport",
                table: "InitialFundingRequest",
                newName: "FirstPayment");

            migrationBuilder.RenameColumn(
                name: "PropertyValue",
                table: "InitialFundingRequest",
                newName: "LoanAmount");

            migrationBuilder.RenameColumn(
                name: "PropertyTypeCode",
                table: "InitialFundingRequest",
                newName: "PropertyLoansProductTypId");

            migrationBuilder.AlterColumn<bool>(
                name: "TypeOfSalary",
                table: "InitialFundingRequest",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "PropertyLoansProduct",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "تمويل تعليمي", "Education Finance" });

            migrationBuilder.UpdateData(
                table: "PropertyLoansProduct",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "شراء مديونية", "Loan Buyout" });

            migrationBuilder.UpdateData(
                table: "PropertyLoansProduct",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "إعادة تمويل", "Refinance" });

            migrationBuilder.UpdateData(
                table: "PropertyLoansProduct",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "تمويل المتقاعدين", "Retiree financing" });

            migrationBuilder.UpdateData(
                table: "PropertyLoansProduct",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "أخرى", "Other" });
        }
    }
}
