using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebQuanLyBanQuanAo.Migrations
{
    public partial class FixCartUserRelationship : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tb_Cart_AspNetUsers_UserID",
                table: "tb_Cart");

            migrationBuilder.DropForeignKey(
                name: "FK_tb_CartDetail_tb_DetailProduct_DetailProductID",
                table: "tb_CartDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_tb_CartDetail_Tb_Product_ProductID",
                table: "tb_CartDetail");

            migrationBuilder.DropIndex(
                name: "IX_tb_Cart_UserID",
                table: "tb_Cart");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-admin",
                column: "ConcurrencyStamp",
                value: "60a95fb2-ac3c-479a-b406-078dacfdb486");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-user",
                column: "ConcurrencyStamp",
                value: "e91aa66c-3074-448f-93e0-ddbf5736c39a");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "admin-001",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5c6bb5cc-2ac7-4dde-bd8c-1774f39b9a61", new DateTime(2025, 12, 2, 22, 56, 37, 838, DateTimeKind.Local).AddTicks(9491), "AQAAAAEAACcQAAAAELJ99OYnaqGrF9bR8Wyn8pw7R0sABkfVIfk//ibKSXS4uT6Dx46OnKeK24tV4+3ZVQ==", "89253c9e-ae4a-4ba2-b252-d94beeddb51c" });

            migrationBuilder.CreateIndex(
                name: "IX_TbCart_UserID_IsActive_Unique",
                table: "tb_Cart",
                columns: new[] { "UserID", "IsActive" },
                unique: true,
                filter: "[UserID] IS NOT NULL AND [IsActive] = 1");

            migrationBuilder.AddForeignKey(
                name: "FK_tb_Cart_AspNetUsers_UserID",
                table: "tb_Cart",
                column: "UserID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_tb_CartDetail_tb_DetailProduct_DetailProductID",
                table: "tb_CartDetail",
                column: "DetailProductID",
                principalTable: "tb_DetailProduct",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tb_CartDetail_Tb_Product_ProductID",
                table: "tb_CartDetail",
                column: "ProductID",
                principalTable: "Tb_Product",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tb_Cart_AspNetUsers_UserID",
                table: "tb_Cart");

            migrationBuilder.DropForeignKey(
                name: "FK_tb_CartDetail_tb_DetailProduct_DetailProductID",
                table: "tb_CartDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_tb_CartDetail_Tb_Product_ProductID",
                table: "tb_CartDetail");

            migrationBuilder.DropIndex(
                name: "IX_TbCart_UserID_IsActive_Unique",
                table: "tb_Cart");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-admin",
                column: "ConcurrencyStamp",
                value: "b693190e-e949-486b-8578-e86eacd182eb");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-user",
                column: "ConcurrencyStamp",
                value: "2b4b97d0-6a48-4215-9eb2-ab4a4964482d");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "admin-001",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5b951ff3-0d03-48c7-922b-d5c998db7f1d", new DateTime(2025, 12, 2, 19, 37, 10, 149, DateTimeKind.Local).AddTicks(8746), "AQAAAAEAACcQAAAAEJlm4/OQ5Updy6X2u/iSD9JVxKfJIKFGCXIEbXY/Nxoegn1LpDmFNgmP9j89sigVrA==", "e1c6ec0d-cee6-4d7c-8dc5-87774ad8272b" });

            migrationBuilder.CreateIndex(
                name: "IX_tb_Cart_UserID",
                table: "tb_Cart",
                column: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_tb_Cart_AspNetUsers_UserID",
                table: "tb_Cart",
                column: "UserID",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_tb_CartDetail_tb_DetailProduct_DetailProductID",
                table: "tb_CartDetail",
                column: "DetailProductID",
                principalTable: "tb_DetailProduct",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tb_CartDetail_Tb_Product_ProductID",
                table: "tb_CartDetail",
                column: "ProductID",
                principalTable: "Tb_Product",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
