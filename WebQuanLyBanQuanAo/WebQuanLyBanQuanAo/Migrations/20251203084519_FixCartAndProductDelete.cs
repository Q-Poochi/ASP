using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebQuanLyBanQuanAo.Migrations
{
    public partial class FixCartAndProductDelete : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-admin",
                column: "ConcurrencyStamp",
                value: "2142d57c-7356-467f-a9bc-953396eab49e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-user",
                column: "ConcurrencyStamp",
                value: "a9fe780f-c51e-46a5-ab2f-8b12cbf38134");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "admin-001",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b52af76b-c0f1-48f3-b607-1583923f79ad", new DateTime(2025, 12, 3, 15, 45, 19, 26, DateTimeKind.Local).AddTicks(900), "AQAAAAEAACcQAAAAEKw+SNPKvKb2EcpPAMAD3/RqOUn5cD/qZnNRJnXcwamJtQBqwlBwYO7DLOH8IuoYpA==", "c0e9ed0b-c8f9-4d19-9528-18695d67f304" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-admin",
                column: "ConcurrencyStamp",
                value: "6ce9d7fd-bea3-4c5c-a3f7-101232615165");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-user",
                column: "ConcurrencyStamp",
                value: "cabb6f8d-d5b6-4cfe-8657-11ade95892e1");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "admin-001",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "ea988650-6bf4-4d71-943d-5c3d89ce19a7", new DateTime(2025, 12, 3, 15, 26, 15, 756, DateTimeKind.Local).AddTicks(3108), "AQAAAAEAACcQAAAAEOEyLC7xjgv8B2gIdRqPMoO6FBhsrFNIDnvKxhidFpNJqYD/rAo7QCpKtllZ0v9s6g==", "2729fa3f-1e56-4f9a-93b6-7e65ee838611" });
        }
    }
}
