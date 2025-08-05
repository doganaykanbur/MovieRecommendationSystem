
using System;

namespace Backend.Models
{
    public class Puan
    {
        public int PuanId { get; set; }
        public int KullaniciId { get; set; }
        public int FilmId { get; set; }
        public int Deger { get; set; } // 1-10 arası puan
        public DateTime PuanlamaTarihi { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual Kullanici Kullanici { get; set; }
        public virtual Film Film { get; set; }
    }
}