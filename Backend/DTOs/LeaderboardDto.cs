namespace Backend.DTOs
{
    public class LeaderboardDto
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public int TotalRatings { get; set; }
        public int TotalWatchlist { get; set; } // Kullanıcının izleme listesi sayısı (ekstra)
    }
} 