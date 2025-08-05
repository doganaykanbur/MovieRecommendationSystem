using System.Collections.Generic;

namespace Backend.DTOs
{
    public class TrainingDatasetDto
    {
        public List<TrainingRatingDto> Ratings { get; set; }
        public List<TrainingMovieDto> Movies { get; set; }
    }

    public class TrainingRatingDto
    {
        public int UserId { get; set; }
        public int MovieId { get; set; }
        public int RatingValue { get; set; }
    }

    public class TrainingMovieDto
    {
        public int FilmId { get; set; } // Python'da tutarlılık için 'filmId' olarak adlandıralım
        public string Baslik { get; set; }
        public string? Genres { get; set; }
        public string? Director { get; set; }
        public string? Cast { get; set; }
        public string? Overview { get; set; } // YENİ
        public double OrtalamaPuan { get; set; } // YENİ
        public int VoteCount { get; set; } // YENİ
    }
}