using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Integration.Infrastructure.Migrations
{
    public partial class HyperPayAmountTableAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           
            migrationBuilder.CreateTable(
                name: "HyperPayAmount",
                schema: "Lkp",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HyperPayAmount", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HyperPayAmount_ProductType_ProductTypeId",
                        column: x => x.ProductTypeId,
                        principalSchema: "Lkp",
                        principalTable: "ProductType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "HyperPayAmount",
                columns: new[] { "Id", "Amount", "ProductTypeId" },
                values: new object[,]
                {
                    { 1, 15m, 1 },
                    { 2, 15m, 2 },
                    { 3, 15m, 3 },
                    { 4, 15m, 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_HyperPayAmount_ProductTypeId",
                schema: "Lkp",
                table: "HyperPayAmount",
                column: "ProductTypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HyperPayAmount",
                schema: "Lkp");

            migrationBuilder.DropTable(
                name: "ProductType",
                schema: "Lkp");
        }
    }
}
