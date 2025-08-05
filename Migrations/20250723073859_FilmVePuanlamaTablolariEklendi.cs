using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FilmRecommendationSystem.Migrations
{
    /// <inheritdoc />
    public partial class FilmVePuanlamaTablolariEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FILMLER",
                columns: table => new
                {
                    FilmId = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    TmdbId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Baslik = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    Ozet = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    AfisPath = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    CikisTarihi = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true),
                    OrtalamaPuan = table.Column<double>(type: "BINARY_DOUBLE", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FILMLER", x => x.FilmId);
                });

            migrationBuilder.CreateTable(
                name: "KULLANICILAR",
                columns: table => new
                {
                    KullaniciId = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    KullaniciAdi = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    Eposta = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    SifreHash = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KULLANICILAR", x => x.KullaniciId);
                });

            migrationBuilder.CreateTable(
                name: "PUANLAR",
                columns: table => new
                {
                    PuanId = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    KullaniciId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    FilmId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Deger = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    PuanlamaTarihi = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PUANLAR", x => x.PuanId);
                    table.ForeignKey(
                        name: "FK_PUANLAR_FILMLER_FilmId",
                        column: x => x.FilmId,
                        principalTable: "FILMLER",
                        principalColumn: "FilmId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PUANLAR_KULLANICILAR_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "KULLANICILAR",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FILMLER_TmdbId",
                table: "FILMLER",
                column: "TmdbId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PUANLAR_FilmId",
                table: "PUANLAR",
                column: "FilmId");

            migrationBuilder.CreateIndex(
                name: "IX_PUANLAR_KullaniciId_FilmId",
                table: "PUANLAR",
                columns: new[] { "KullaniciId", "FilmId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PUANLAR");

            migrationBuilder.DropTable(
                name: "FILMLER");

            migrationBuilder.DropTable(
                name: "KULLANICILAR");
        }
    }
}
