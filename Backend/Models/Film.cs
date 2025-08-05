using System;
using System.Collections.Generic;

namespace Backend.Models
{
    public class Film
    {
        public int FilmId { get; set; }
        public int TmdbId { get; set; }
        public string Baslik { get; set; }
        public string Ozet { get; set; }
        public string AfisPath { get; set; }
        public DateTime? CikisTarihi { get; set; }
        public double OrtalamaPuan { get; set; }
        public string MediaType { get; set; }
        public string? Genres { get; set; }
        public string? Director { get; set; } 
        public string? Cast { get; set; } 

        public int VoteCount { get; set; }
        public virtual ICollection<Puan> Puanlar { get; set; }
        public string? TrailerKey { get; set; } 
       
        public virtual ICollection<Watchlist> Watchlists { get; set; }

      
    }
}