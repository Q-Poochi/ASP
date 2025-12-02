using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebQuanLyBanQuanAo.Migrations
{
    public partial class AddMissingTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. TẠO BẢNG tb_Cart (ĐÃ MẤT)
            migrationBuilder.CreateTable(
                name: "tb_Cart",
                columns: table => new
                {
                    CartID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    SessionID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_Cart", x => x.CartID);
                });

            // 2. TẠO BẢNG tb_Discount (BẢNG MỚI BẠN MUỐN THÊM)
            migrationBuilder.CreateTable(
                name: "tb_Discount",
                columns: table => new
                {
                    DiscountID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MinOrderAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxDiscountAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    UsageLimit = table.Column<int>(type: "int", nullable: true),
                    UsedCount = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_Discount", x => x.DiscountID);
                });

            // 3. TẠO BẢNG tb_CartDetail (ĐÃ MẤT)
            migrationBuilder.CreateTable(
                name: "tb_CartDetail",
                columns: table => new
                {
                    CartDetailID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CartID = table.Column<int>(type: "int", nullable: false),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    DetailProductID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AddedDate = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_CartDetail", x => x.CartDetailID);
                    // Foreign Key: tb_Cart (bảng mới được tạo ở trên)
                    table.ForeignKey(
                        name: "FK_tb_CartDetail_tb_Cart_CartID",
                        column: x => x.CartID,
                        principalTable: "tb_Cart",
                        principalColumn: "CartID",
                        onDelete: ReferentialAction.Cascade);
                    // Foreign Key: tb_DetailProduct (bảng này đã tồn tại trong DB)
                    table.ForeignKey(
                        name: "FK_tb_CartDetail_tb_DetailProduct_DetailProductID",
                        column: x => x.DetailProductID,
                        principalTable: "tb_DetailProduct",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    // Foreign Key: Tb_Product (bảng này đã tồn tại trong DB)
                    table.ForeignKey(
                        name: "FK_tb_CartDetail_Tb_Product_ProductID",
                        column: x => x.ProductID,
                        principalTable: "Tb_Product",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Tạo Index cho tb_CartDetail
            migrationBuilder.CreateIndex(
                name: "IX_tb_CartDetail_CartID",
                table: "tb_CartDetail",
                column: "CartID");

            migrationBuilder.CreateIndex(
                name: "IX_tb_CartDetail_DetailProductID",
                table: "tb_CartDetail",
                column: "DetailProductID");

            migrationBuilder.CreateIndex(
                name: "IX_tb_CartDetail_ProductID",
                table: "tb_CartDetail",
                column: "ProductID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Xóa các bảng đã được tạo trong phương thức Up()
            migrationBuilder.DropTable(
                name: "tb_CartDetail");

            migrationBuilder.DropTable(
                name: "tb_Discount");

            migrationBuilder.DropTable(
                name: "tb_Cart");
        }
    }
}