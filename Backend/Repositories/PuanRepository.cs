using Backend.Data;
using Backend.DTOs;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Repositories
{
    public class PuanRepository : IPuanRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        private readonly ILogger<PuanRepository> _logger;

        public PuanRepository(IDbContextFactory<ApplicationDbContext> contextFactory, ILogger<PuanRepository> logger)
        {
            _contextFactory = contextFactory;
            _logger = logger;
        }


        public async Task<Puan> AddPuanAsync(Puan puan)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            await context.Puanlar.AddAsync(puan);
            await context.SaveChangesAsync();
            return puan;
        }
        public async Task<Puan> UpdatePuanAsync(int puanId, int yeniDeger)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var existingPuan = await context.Puanlar.FindAsync(puanId);
            if (existingPuan == null) return null;
            existingPuan.Deger = yeniDeger;
            existingPuan.PuanlamaTarihi = System.DateTime.UtcNow;
            await context.SaveChangesAsync();
            return existingPuan;
        }

        public async Task<Puan> GetPuanAsync(int kullaniciId, int filmId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Puanlar.FirstOrDefaultAsync(p => p.KullaniciId == kullaniciId && p.FilmId == filmId);
        }
       

        public async Task<IEnumerable<LeaderboardDto>> GetTopRatersAsync(int count)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Puanlar
                .GroupBy(p => p.KullaniciId)
                .Select(g => new { UserId = g.Key, TotalRatings = g.Count() })
                .OrderByDescending(x => x.TotalRatings)
                .Take(count)
                .Join(context.Kullanicilar,
                      ratingInfo => ratingInfo.UserId,
                      user => user.KullaniciId,
                      (ratingInfo, user) => new LeaderboardDto
                      {
                          UserId = ratingInfo.UserId,
                          Username = user.KullaniciAdi,
                          TotalRatings = ratingInfo.TotalRatings
                      })
                .ToListAsync();
        }
        public async Task<IEnumerable<Puan>> GetAllAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Puanlar.ToListAsync();
        }
       
     
        public async Task<IEnumerable<RatedMovieDto>> GetRatingsByUserIdAsync(int userId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Puanlar
                .Where(p => p.KullaniciId == userId && p.Film != null)
                .Select(p => new RatedMovieDto
                {
                    filmId = p.FilmId,
                    baslik = p.Film.Baslik,
                    afisPath = p.Film.AfisPath,
                    userRating = p.Deger
                })
                .ToListAsync();
        }
    }
}