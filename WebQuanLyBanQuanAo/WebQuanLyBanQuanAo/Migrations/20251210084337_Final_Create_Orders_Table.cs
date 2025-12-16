using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebQuanLyBanQuanAo.Migrations
{
    public partial class Final_Create_Orders_Table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-admin",
                column: "ConcurrencyStamp",
                value: "962f5361-0001-4c08-94df-393e905901e7");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-user",
                column: "ConcurrencyStamp",
                value: "e0efc3e5-a60f-4953-8458-2a8a12d4669f");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "admin-001",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a8e58fb6-f63b-4fe9-92c5-f2e8ba66a561", new DateTime(2025, 12, 10, 15, 43, 36, 848, DateTimeKind.Local).AddTicks(2785), "AQAAAAEAACcQAAAAEJgoxUnhQJMcTN2GekXa4zvfxdcuJ1Dgcwrmv4u8+OseWtWcEKZpuzYUWiES1KHX/A==", "b19da7ab-26ae-4383-81e8-804a2b2ff113" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-admin",
                column: "ConcurrencyStamp",
                value: "role-admin-concurrency-stamp");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-user",
                column: "ConcurrencyStamp",
                value: "role-user-concurrency-stamp");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "admin-001",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "admin-user-concurrency-stamp", new DateTime(2025, 12, 10, 0, 0, 0, 0, DateTimeKind.Local), "AQAAAAEAACcQAAAAEKNP6ELE0jYfn/ztqKMTtAF8PPGjYLXfz3krv62+3Hr0Ua0wF55PIlPh0U9sF7RwTA==", "admin-security-stamp" });
        }
    }
}
