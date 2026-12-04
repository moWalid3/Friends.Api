using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Friends.Api.Migrations;

/// <inheritdoc />
public partial class _20261204165013_SeedRoles : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "AspNetRoles",
            columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
            values: new object[,]
            {
                { "4bcb3a23-758c-4c51-8973-af3cd49efbba", "7e80cd17-8176-4668-819f-9377010db437", "Admin", "ADMIN" },
                { "84e26b8f-dbca-486d-94e4-7e7a660d809d", "0a63ce37-8b31-4984-a979-6492a6074d3f", "Member", "MEMBER" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "4bcb3a23-758c-4c51-8973-af3cd49efbba");

        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "84e26b8f-dbca-486d-94e4-7e7a660d809d");
    }
}
