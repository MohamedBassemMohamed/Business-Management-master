using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Stationery_Store.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalAmount = table.Column<int>(type: "INTEGER", nullable: false),
                    TotalPrice = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    NationalID = table.Column<string>(type: "TEXT", maxLength: 14, nullable: false),
                    Phone = table.Column<string>(type: "TEXT", nullable: false),
                    UserRole = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<double>(type: "REAL", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    Size = table.Column<string>(type: "TEXT", nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Order_Items",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    UnitPrice = table.Column<double>(type: "REAL", nullable: false),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: true),
                    ProductName = table.Column<string>(type: "TEXT", nullable: false),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Order_Items", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Order_Items_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Order_Items_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "ID", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "عسل طبيعي 100%", "عسل سدر" },
                    { 2, "عسل طبيعي 100%", "عسل بردقوش" },
                    { 3, "عسل طبيعي 100%", "عسل برسيم" },
                    { 4, "عسل طبيعي 100%", "عسل الاساي" },
                    { 5, "عسل طبيعي 100%", "عسل ينسون" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "ID", "NationalID", "Password", "Phone", "UserName", "UserRole" },
                values: new object[,]
                {
                    { 1, "12345678912345", "123456", "01061748098", "Ahmed", 0 },
                    { 2, "12345678912345", "123456", "01061748098", "Khaled", 1 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ID", "CategoryId", "Description", "Name", "Price", "Quantity", "Size" },
                values: new object[,]
                {
                    { 1, 1, "عسل سدر طبيعي", "عسل سدر", 80.0, 50, "ربع كيلو" },
                    { 2, 1, "عسل سدر طبيعي", "عسل سدر", 150.0, 50, "نص كيلو" },
                    { 3, 1, "عسل سدر طبيعي", "عسل سدر", 280.0, 40, "كيلو" },
                    { 4, 2, "عسل بردقوش طبيعي", "عسل بردقوش", 65.0, 60, "ربع كيلو" },
                    { 5, 2, "عسل بردقوش طبيعي", "عسل بردقوش", 120.0, 60, "نص كيلو" },
                    { 6, 2, "عسل بردقوش طبيعي", "عسل بردقوش", 220.0, 50, "كيلو" },
                    { 7, 3, "عسل برسيم طبيعي", "عسل برسيم", 55.0, 80, "ربع كيلو" },
                    { 8, 3, "عسل برسيم طبيعي", "عسل برسيم", 100.0, 80, "نص كيلو" },
                    { 9, 3, "عسل برسيم طبيعي", "عسل برسيم", 180.0, 70, "كيلو" },
                    { 10, 4, "عسل أكاسيا طبيعي", "عسل الاساي", 75.0, 45, "ربع كيلو" },
                    { 11, 4, "عسل أكاسيا طبيعي", "عسل الاساي", 140.0, 45, "نص كيلو" },
                    { 12, 4, "عسل أكاسيا طبيعي", "عسل الاساي", 260.0, 35, "كيلو" },
                    { 13, 5, "عسل ينسون طبيعي", "عسل ينسون", 60.0, 55, "ربع كيلو" },
                    { 14, 5, "عسل ينسون طبيعي", "عسل ينسون", 110.0, 55, "نص كيلو" },
                    { 15, 5, "عسل ينسون طبيعي", "عسل ينسون", 200.0, 45, "كيلو" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Order_Items_OrderId",
                table: "Order_Items",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Order_Items_ProductId",
                table: "Order_Items",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Order_Items");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
