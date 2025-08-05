using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FilmRecommendationSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddMediaTypeToFilm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MediaType",
                table: "FILMLER",
                type: "NVARCHAR2(2000)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MediaType",
                table: "FILMLER");
        }
    }
}
