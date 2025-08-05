using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Film> Filmler { get; set; }
        public DbSet<Puan> Puanlar { get; set; }
        public DbSet<Watchlist> Watchlist { get; set; }

            
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Kullanici>().ToTable("KULLANICILAR");

            modelBuilder.Entity<Watchlist>(entity =>
            {
                entity.ToTable("WATCHLISTS");
                entity.HasIndex(e => new { e.KullaniciId, e.FilmId }).IsUnique();
                entity.HasOne(w => w.Kullanici).WithMany(k => k.Watchlists).HasForeignKey(w => w.KullaniciId);
                entity.HasOne(w => w.Film).WithMany(f => f.Watchlists).HasForeignKey(w => w.FilmId);
            });
            // Film Tablosu Yapılandırması
            modelBuilder.Entity<Film>(entity =>
            {
                entity.ToTable("FILMLER");
                entity.HasIndex(e => e.TmdbId).IsUnique();
                entity.Property(e => e.Baslik).IsRequired();

                
                entity.Property(e => e.Ozet).IsRequired(false);
            });

            // Puan Tablosu Yapılandırması
            modelBuilder.Entity<Puan>(entity =>
            {
                entity.ToTable("PUANLAR");
                entity.HasIndex(e => new { e.KullaniciId, e.FilmId }).IsUnique();
                entity.HasOne(p => p.Kullanici).WithMany(k => k.Puanlar).HasForeignKey(p => p.KullaniciId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(p => p.Film).WithMany(f => f.Puanlar).HasForeignKey(p => p.FilmId).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}