using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrawlerServiceDbTools.DbMigration.Migrations;

/// <inheritdoc />
public partial class AddPseudoFolders : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "PseudoFolderId",
            table: "Urls",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "WordsCount",
            table: "Urls",
            type: "int",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "PseudoFolders",
            columns: table => new
            {
                PfId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ParentPseudoFolderId = table.Column<int>(type: "int", nullable: true),
                SchemeId = table.Column<int>(type: "int", nullable: false),
                HostId = table.Column<int>(type: "int", nullable: false),
                FolderPath = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                FolderHashCode = table.Column<int>(type: "int", nullable: false),
                WordsCount = table.Column<long>(type: "bigint", nullable: false),
                PagesCount = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PseudoFolders", x => x.PfId);
                table.ForeignKey(
                    name: "FK_PseudoFolders_Hosts_HostId",
                    column: x => x.HostId,
                    principalTable: "Hosts",
                    principalColumn: "HostId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PseudoFolders_PseudoFolders_ParentPseudoFolderId",
                    column: x => x.ParentPseudoFolderId,
                    principalTable: "PseudoFolders",
                    principalColumn: "PfId");
                table.ForeignKey(
                    name: "FK_PseudoFolders_Schemes_SchemeId",
                    column: x => x.SchemeId,
                    principalTable: "Schemes",
                    principalColumn: "SchId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Urls_PseudoFolderId",
            table: "Urls",
            column: "PseudoFolderId");

        migrationBuilder.CreateIndex(
            name: "IX_PseudoFolders_FolderHashCode_HostId_SchemeId",
            table: "PseudoFolders",
            columns: new[] { "FolderHashCode", "HostId", "SchemeId" });

        migrationBuilder.CreateIndex(
            name: "IX_PseudoFolders_HostId",
            table: "PseudoFolders",
            column: "HostId");

        migrationBuilder.CreateIndex(
            name: "IX_PseudoFolders_ParentPseudoFolderId",
            table: "PseudoFolders",
            column: "ParentPseudoFolderId");

        migrationBuilder.CreateIndex(
            name: "IX_PseudoFolders_SchemeId",
            table: "PseudoFolders",
            column: "SchemeId");

        migrationBuilder.AddForeignKey(
            name: "FK_Urls_PseudoFolders_PseudoFolderId",
            table: "Urls",
            column: "PseudoFolderId",
            principalTable: "PseudoFolders",
            principalColumn: "PfId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Urls_PseudoFolders_PseudoFolderId",
            table: "Urls");

        migrationBuilder.DropTable(
            name: "PseudoFolders");

        migrationBuilder.DropIndex(
            name: "IX_Urls_PseudoFolderId",
            table: "Urls");

        migrationBuilder.DropColumn(
            name: "PseudoFolderId",
            table: "Urls");

        migrationBuilder.DropColumn(
            name: "WordsCount",
            table: "Urls");
    }
}
