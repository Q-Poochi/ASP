using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebQuanLyBanQuanAo.Migrations
{
    public partial class AddProductReviewTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-admin",
                column: "ConcurrencyStamp",
                value: "77e8b84f-f92d-4358-a5ab-f66f87924b4d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-user",
                column: "ConcurrencyStamp",
                value: "ace076a0-4c4d-476b-832d-4b1bb0eb0941");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "admin-001",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e4b0b850-ab33-4bd0-9f3b-b47c9dbb2a31", new DateTime(2025, 12, 10, 14, 3, 57, 134, DateTimeKind.Local).AddTicks(4967), "AQAAAAEAACcQAAAAEKNErGMDTgPwDkwGdCrpRAQ4UYCsn11Zm6IDCyMsYpphE5KAXD9ou7TNegjnjYAHSA==", "cd16eb00-937f-40e5-88bd-a0474815169b" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-admin",
                column: "ConcurrencyStamp",
                value: "4d743f55-50d5-4470-88be-115514922fc4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-user",
                column: "ConcurrencyStamp",
                value: "a31bb104-a83d-417a-be4a-3e4fc4ac436d");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "admin-001",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f14cf762-a299-484e-9ea7-4e0e9d8b5f61", new DateTime(2025, 12, 9, 23, 1, 2, 519, DateTimeKind.Local).AddTicks(1807), "AQAAAAEAACcQAAAAEOS0Z7uKWXlXuO135tVjMms7nu9jQDnwsoAMOAitCI6hf0M+4yWn9W1+8sIoRygTZA==", "62bea880-dd6a-4862-a428-d3278b9184ed" });
        }
    }
}
