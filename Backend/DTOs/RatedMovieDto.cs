namespace Backend.DTOs
{
    public class RatedMovieDto
    {
        public int filmId { get; set; }
        public string baslik { get; set; }
        public string afisPath { get; set; }
        public int userRating { get; set; }
    }
}
