using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FilmRecommendationSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddVoteCountToFilms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VoteCount",
                table: "FILMLER",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VoteCount",
                table: "FILMLER");
        }
    }
}
