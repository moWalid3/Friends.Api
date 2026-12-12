using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Friends.Api.Migrations;

/// <inheritdoc />
public partial class _20261212135519_AddMessages : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Messages",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SenderId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                RecipientId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Content = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                MessageSent = table.Column<DateTime>(type: "datetime2", nullable: false),
                DateRead = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Messages", x => x.Id);
                table.ForeignKey(
                    name: "FK_Messages_Members_RecipientId",
                    column: x => x.RecipientId,
                    principalTable: "Members",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Messages_Members_SenderId",
                    column: x => x.SenderId,
                    principalTable: "Members",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Messages_RecipientId_SenderId_MessageSent",
            table: "Messages",
            columns: new[] { "RecipientId", "SenderId", "MessageSent" });

        migrationBuilder.CreateIndex(
            name: "IX_Messages_SenderId_RecipientId_MessageSent",
            table: "Messages",
            columns: new[] { "SenderId", "RecipientId", "MessageSent" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Messages");
    }
}
