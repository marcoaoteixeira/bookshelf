using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nameless.Bookshelf.Api.Infrastructure.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration {
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder) {
        migrationBuilder.CreateTable(
            name: "Books",
            columns: table => new {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                Author = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                CoverImageUrl = table.Column<string>(type: "TEXT", maxLength: 2048, nullable: true),
                Rating = table.Column<int>(type: "INTEGER", nullable: true)
            },
            constraints: table => {
                table.PrimaryKey("PK_Books", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Books_UserId",
            table: "Books",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder) {
        migrationBuilder.DropTable(
            name: "Books");
    }
}
