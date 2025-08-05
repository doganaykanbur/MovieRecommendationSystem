using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.Models;
using Backend.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Repositories
{
    public class WatchlistRepository : IWatchlistRepository
    {
        private readonly ApplicationDbContext _context;

        public WatchlistRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<WatchlistDto>> GetByUserIdAsync(int userId)
        {
            var watchlist = await _context.Watchlist
                .Include(w => w.Film)
                .Include(w => w.Film.Puanlar)
                .Where(w => w.KullaniciId == userId)
                .Select(w => new WatchlistDto
                {
                    FilmId = w.Film.FilmId,
                    Baslik = w.Film.Baslik,
                    AfisPath = w.Film.AfisPath,
                    Genres = w.Film.Genres,
                    userRating = w.Film.Puanlar
                        .Where(p => p.KullaniciId == userId)
                        .Select(p => (double?)p.Deger)
                        .FirstOrDefault()
                })
                .ToListAsync();

            return watchlist;
        }

        public async Task<Watchlist> AddAsync(Watchlist watchlist)
        {
            var existingItem = await _context.Watchlist
                .FirstOrDefaultAsync(w => w.KullaniciId == watchlist.KullaniciId && w.FilmId == watchlist.FilmId);

            if (existingItem != null)
            {
                return existingItem;
            }

            watchlist.EklemeTarihi = System.DateTime.UtcNow;
            _context.Watchlist.Add(watchlist);
            await _context.SaveChangesAsync();
            return watchlist;
        }

        public async Task<bool> RemoveAsync(int userId, int filmId)
        {
            var watchlistItem = await _context.Watchlist
                .FirstOrDefaultAsync(w => w.KullaniciId == userId && w.FilmId == filmId);

            if (watchlistItem == null)
            {
                return false;
            }

            _context.Watchlist.Remove(watchlistItem);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}