using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FilmRecommendationSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddWatchlistAndTrailers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TrailerKey",
                table: "FILMLER",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "WATCHLISTS",
                columns: table => new
                {
                    WatchlistId = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    KullaniciId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    FilmId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    EklemeTarihi = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WATCHLISTS", x => x.WatchlistId);
                    table.ForeignKey(
                        name: "FK_WATCHLISTS_FILMLER_FilmId",
                        column: x => x.FilmId,
                        principalTable: "FILMLER",
                        principalColumn: "FilmId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WATCHLISTS_KULLANICILAR_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "KULLANICILAR",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WATCHLISTS_FilmId",
                table: "WATCHLISTS",
                column: "FilmId");

            migrationBuilder.CreateIndex(
                name: "IX_WATCHLISTS_KullaniciId_FilmId",
                table: "WATCHLISTS",
                columns: new[] { "KullaniciId", "FilmId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WATCHLISTS");

            migrationBuilder.DropColumn(
                name: "TrailerKey",
                table: "FILMLER");
        }
    }
}
