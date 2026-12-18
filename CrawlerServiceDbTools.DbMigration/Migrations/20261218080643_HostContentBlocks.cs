using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrawlerServiceDbTools.DbMigration.Migrations;

/// <inheritdoc />
public partial class _20261218080643_HostContentBlocks : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "HostContentBlocks",
            columns: table => new
            {
                HostId = table.Column<int>(type: "int", nullable: false),
                BlockHash = table.Column<long>(type: "bigint", nullable: false),
                PagesCount = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HostContentBlocks", x => new { x.HostId, x.BlockHash });
                table.ForeignKey(
                    name: "FK_HostContentBlocks_Hosts_HostId",
                    column: x => x.HostId,
                    principalTable: "Hosts",
                    principalColumn: "HostId",
                    onDelete: ReferentialAction.Cascade);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "HostContentBlocks");
    }
}
