using System;

namespace Backend.DTOs
{
    public class FilmDto
    {
        public int FilmId { get; set; }
        public string Baslik { get; set; }
        public string AfisPath { get; set; }
        public string TrailerKey { get; set; }
        public double OrtalamaPuan { get; set; }
        public string Genres { get; set; }
        public string Ozet { get; set; }
        public DateTime? CikisTarihi { get; set; }
        public int VoteCount { get; set; }
        public string Director { get; set; }
        public string Cast { get; set; }
    }
}
