using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class SecondaryIncomeRiadhMap : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SecondaryIncomeType",
                schema: "Lkp",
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
                    table.PrimaryKey("PK_SecondaryIncomeType", x => x.Id);
                });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "SecondaryIncomeType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[] { 1, 1, true, "إيرادات استثمارية", "Investments" });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "SecondaryIncomeType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[] { 2, 2, true, "حصيلة ميراث", "Pension" });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "SecondaryIncomeType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[] { 3, 3, true, "ايرادات الايجار", "Rental income" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SecondaryIncomeType",
                schema: "Lkp");
        }
    }
}
