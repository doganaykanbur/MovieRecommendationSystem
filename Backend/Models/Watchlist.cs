using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models
{
    public class Watchlist
    {
        public int WatchlistId { get; set; }
        public int KullaniciId { get; set; }
        public int FilmId { get; set; }
        public DateTime EklemeTarihi { get; set; } = DateTime.UtcNow;

        [ForeignKey("KullaniciId")]
        public virtual Kullanici Kullanici { get; set; }

        [ForeignKey("FilmId")]
        public virtual Film Film { get; set; }
    }
}
