namespace Backend.DTOs
{
    public class WatchlistDto
    {
        public int FilmId { get; set; }
        public string Baslik { get; set; }
        public string AfisPath { get; set; }
        public string Genres { get; set; }
        public double? userRating { get; set; } // Kullanıcının verdiği puan
    }
} 