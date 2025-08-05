using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FilmRecommendationSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddDirectorAndCastToFilms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Cast",
                table: "FILMLER",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Director",
                table: "FILMLER",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Genres",
                table: "FILMLER",
                type: "NVARCHAR2(2000)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cast",
                table: "FILMLER");

            migrationBuilder.DropColumn(
                name: "Director",
                table: "FILMLER");

            migrationBuilder.DropColumn(
                name: "Genres",
                table: "FILMLER");
        }
    }
}
