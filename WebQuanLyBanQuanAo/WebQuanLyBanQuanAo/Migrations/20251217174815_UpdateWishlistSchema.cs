using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebQuanLyBanQuanAo.Migrations
{
    public partial class UpdateWishlistSchema : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Rename cột id -> Id (Nếu chưa đổi thì chạy, nếu đã đổi rồi thì có thể comment lại)
            // migrationBuilder.RenameColumn(
            //     name: "id",
            //     table: "tb_ProductImage",
            //     newName: "Id");

            // 2. Xử lý dữ liệu NULL trước khi Alter Column (QUAN TRỌNG)
            migrationBuilder.Sql("UPDATE tb_ProductImage SET SortOrder = 0 WHERE SortOrder IS NULL");
            migrationBuilder.Sql("UPDATE tb_ProductImage SET Image = '' WHERE Image IS NULL");
            migrationBuilder.Sql("UPDATE Tb_Product SET Title = 'No Title' WHERE Title IS NULL");

            // 3. Thay đổi cấu trúc bảng tb_ProductImage
            migrationBuilder.AlterColumn<int>(
                name: "SortOrder",
                table: "tb_ProductImage",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Image",
                table: "tb_ProductImage",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            // ⚠️ CÁC CỘT NÀY ĐÃ TỒN TẠI TRONG DB -> COMMENT LẠI ĐỂ TRÁNH LỖI
            // migrationBuilder.AddColumn<bool>(name: "IsActive", table: "tb_QuangCao", ...);
            // migrationBuilder.AddColumn<DateTime>(name: "CreateDate", table: "tb_ProductImage", ...);
            // migrationBuilder.AddColumn<double>(name: "AverageRating", table: "Tb_Product", ...);
            // migrationBuilder.AddColumn<int>(name: "TotalReviews", table: "Tb_Product", ...);
            // migrationBuilder.AddColumn<DateTime>(name: "PaymentDate", table: "tb_Order", ...);

            // 4. Thay đổi cấu trúc bảng Tb_Product
            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Tb_Product",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            // 5. TẠO BẢNG WISHLIST (Đây là phần quan trọng nhất)
            migrationBuilder.CreateTable(
                name: "tb_UserWishlist",
                columns: table => new
                {
                    WishlistID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<string>(type: "nvarchar(450)", nullable: false), // Chuẩn String cho Identity
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_UserWishlist", x => x.WishlistID);

                    // Khóa ngoại trỏ về bảng AspNetUsers (Quan trọng)
                    table.ForeignKey(
                        name: "FK_tb_UserWishlist_AspNetUsers_UserID",
                        column: x => x.UserID,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);

                    // Khóa ngoại trỏ về bảng Tb_Product
                    table.ForeignKey(
                        name: "FK_tb_UserWishlist_Tb_Product_ProductID",
                        column: x => x.ProductID,
                        principalTable: "Tb_Product",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Tạo Index cho khóa ngoại để truy vấn nhanh hơn
            migrationBuilder.CreateIndex(
                name: "IX_tb_UserWishlist_ProductID",
                table: "tb_UserWishlist",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_tb_UserWishlist_UserID",
                table: "tb_UserWishlist",
                column: "UserID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Xóa bảng nếu Rollback
            migrationBuilder.DropTable(name: "tb_UserWishlist");

            // Revert các thay đổi cột (Có thể giữ nguyên hoặc bỏ qua tùy nhu cầu)
            migrationBuilder.AlterColumn<int>(
                name: "SortOrder",
                table: "tb_ProductImage",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            // ... (Các lệnh revert khác)
        }
    }
}