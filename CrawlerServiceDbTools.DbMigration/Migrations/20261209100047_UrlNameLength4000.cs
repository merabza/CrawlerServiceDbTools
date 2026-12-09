using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrawlerServiceDbTools.DbMigration.Migrations;

/// <inheritdoc />
public partial class _20261209100047_UrlNameLength4000 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "UrlName",
            table: "Urls",
            type: "nvarchar(4000)",
            maxLength: 4000,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(2048)",
            oldMaxLength: 2048);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "UrlName",
            table: "Urls",
            type: "nvarchar(2048)",
            maxLength: 2048,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(4000)",
            oldMaxLength: 4000);
    }
}
