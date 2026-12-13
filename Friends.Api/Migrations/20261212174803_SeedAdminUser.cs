using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Friends.Api.Migrations;

/// <inheritdoc />
public partial class _20261212174803_SeedAdminUser : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "AspNetRoles",
            columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
            values: new object[] { "5f5759d3-bcc0-490e-82ef-87bf1deb044b", "959ccec3-4fc3-4760-a823-6144cbf23baf", "Moderator", "MODERATOR" });

        migrationBuilder.InsertData(
            table: "AspNetUsers",
            columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RefreshToken", "RefreshTokenExpiry", "SecurityStamp", "TwoFactorEnabled", "UserName" },
            values: new object[] { "e7e43e60-3af7-47a8-88c4-12090d115b75", 0, "2eec5f29-8db9-4cd7-9880-825eaa81b9cb", "admin@friends.api", true, false, null, "ADMIN@FRIENDS.API", "ADMIN@FRIENDS.API", null, null, false, null, null, "d8e6e5d5-578a-4416-8a83-16aec775adfc", false, "admin@friends.api" });

        migrationBuilder.InsertData(
            table: "AspNetUserRoles",
            columns: new[] { "RoleId", "UserId" },
            values: new object[] { "4bcb3a23-758c-4c51-8973-af3cd49efbba", "e7e43e60-3af7-47a8-88c4-12090d115b75" });

        migrationBuilder.InsertData(
            table: "Members",
            columns: new[] { "Id", "City", "Country", "Created", "DateOfBirth", "Description", "Gender", "ImageUrl", "LastActive", "Name", "UserId" },
            values: new object[] { "6bc72192-a83e-4e15-8fcf-9963d012a54d", "Unknown", "Unknown", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateOnly(2000, 1, 1), null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Admin", "e7e43e60-3af7-47a8-88c4-12090d115b75" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "5f5759d3-bcc0-490e-82ef-87bf1deb044b");

        migrationBuilder.DeleteData(
            table: "AspNetUserRoles",
            keyColumns: new[] { "RoleId", "UserId" },
            keyValues: new object[] { "4bcb3a23-758c-4c51-8973-af3cd49efbba", "e7e43e60-3af7-47a8-88c4-12090d115b75" });

        migrationBuilder.DeleteData(
            table: "Members",
            keyColumn: "Id",
            keyValue: "6bc72192-a83e-4e15-8fcf-9963d012a54d");

        migrationBuilder.DeleteData(
            table: "AspNetUsers",
            keyColumn: "Id",
            keyValue: "e7e43e60-3af7-47a8-88c4-12090d115b75");
    }
}
