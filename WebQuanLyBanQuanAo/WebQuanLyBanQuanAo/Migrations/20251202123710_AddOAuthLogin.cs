using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebQuanLyBanQuanAo.Migrations
{
    public partial class AddOAuthLogin : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-admin",
                column: "ConcurrencyStamp",
                value: "253692eb-f78a-48e5-91b3-71fa5dbdf9f1");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "role-user",
                column: "ConcurrencyStamp",
                value: "d103870b-bc0f-4fb9-8366-b8e284adddd8");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "admin-001",
                columns: new[] { "ConcurrencyStamp", "CreatedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "06699e42-391b-4e9d-b6c7-454f3be818a8", new DateTime(2025, 11, 30, 22, 37, 0, 229, DateTimeKind.Local).AddTicks(6546), "AQAAAAEAACcQAAAAEHICUOnQ1dyzLcqU+KHM1D2MXln/jl0WA6FOMp6Ovdq+gk7ZD9EOtlxQUAHTTgYLtg==", "0cd0a49e-857a-47b3-853d-8b641b3caf5b" });
        }
    }
}
