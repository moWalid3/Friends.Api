using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Friends.Api.Migrations;

/// <inheritdoc />
public partial class _20261212191842_ConfigureAdminCredentials : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "AspNetUsers",
            keyColumn: "Id",
            keyValue: "e7e43e60-3af7-47a8-88c4-12090d115b75",
            columns: new[] { "Email", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "UserName" },
            values: new object[] { "admin@gmail.com", "ADMIN@GMAIL.COM", "ADMIN@GMAIL.COM", "AQAAAAIAAYagAAAAED3ge8UvqebyZJp5Nl3QkxEkkEvNvd33ajY3AkNIVq/lnwoanzhfnnRbP/Y5vCyVng==", "admin@gmail.com" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "AspNetUsers",
            keyColumn: "Id",
            keyValue: "e7e43e60-3af7-47a8-88c4-12090d115b75",
            columns: new[] { "Email", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "UserName" },
            values: new object[] { "admin@friends.api", "ADMIN@FRIENDS.API", "ADMIN@FRIENDS.API", null, "admin@friends.api" });
    }
}
