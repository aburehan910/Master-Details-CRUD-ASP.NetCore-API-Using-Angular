using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductManager.Server.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductCategory",
                columns: table => new
                {
                    ProductCategoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductCategory", x => x.ProductCategoryID);
                });

            migrationBuilder.CreateTable(
                name: "Product",
                columns: table => new
                {
                    ProductID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StandardCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ListPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Size = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProductCategoryID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product", x => x.ProductID);
                    table.ForeignKey(
                        name: "FK_Product_ProductCategory_ProductCategoryID",
                        column: x => x.ProductCategoryID,
                        principalTable: "ProductCategory",
                        principalColumn: "ProductCategoryID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ProductCategory",
                columns: new[] { "ProductCategoryID", "Name" },
                values: new object[,]
                {
                    { 1, "Bikes" },
                    { 2, "Components" },
                    { 3, "Clothing" },
                    { 4, "Accessories" },
                    { 5, "Mountain Bikes" }
                });

            migrationBuilder.InsertData(
                table: "Product",
                columns: new[] { "ProductID", "Color", "ListPrice", "Name", "ProductCategoryID", "ProductNumber", "Size", "StandardCost", "Weight" },
                values: new object[,]
                {
                    { 1, "Red", 337.22m, "LL Road Frame - Red, 44", 2, "FR-R38R-44", 44, 187.1571m, 1052.33m },
                    { 2, "Red", 337.22m, "LL Road Frame - Red, 48", 2, "FR-R38R-48", 48, 187.1571m, 1070.47m },
                    { 3, "Red", 337.22m, "LL Road Frame - Red, 52", 2, "FR-R38R-52", 52, 187.1571m, 1088.62m },
                    { 4, "Red", 337.22m, "LL Road Frame - Red, 58", 3, "FR-R38R-58", 58, 187.1571m, 1115.83m },
                    { 5, "Red", 337.22m, "LL Road Frame - Red, 60", 3, "FR-R38R-60", 60, 187.1571m, 1124.9m },
                    { 6, "Red", 337.22m, "LL Road Frame - Red, 62", 4, "FR-R38R-62", 62, 187.1571m, 1133.98m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Product_ProductCategoryID",
                table: "Product",
                column: "ProductCategoryID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Product");

            migrationBuilder.DropTable(
                name: "ProductCategory");
        }
    }
}
