using System.Collections.Generic;

namespace Backend.Models
{
    public class Kullanici
    {
        public int KullaniciId { get; set; }
        public string KullaniciAdi { get; set; }
        public string Eposta { get; set; }
        public string SifreHash { get; set; }
        public DateTime KayitTarihi { get; set; } = DateTime.UtcNow;
        public virtual ICollection<Puan> Puanlar { get; set; }
        public virtual ICollection<Watchlist> Watchlists { get; set; }
    }
}
