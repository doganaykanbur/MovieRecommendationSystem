using AutoMapper;
using Backend.DTOs;
using Backend.Models;
using Backend.Repositories;
using Backend.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Services
{
    public class WatchlistService : IWatchlistService
    {
        private readonly IWatchlistRepository _watchlistRepository;
        private readonly IPuanRepository _puanRepository;
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public WatchlistService(IWatchlistRepository watchlistRepository, IPuanRepository puanRepository, IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _watchlistRepository = watchlistRepository;
            _puanRepository = puanRepository;
            _contextFactory = contextFactory;
        }

        public Task<Watchlist> AddToWatchlistAsync(int userId, int filmId)
        {
            var item = new Watchlist { KullaniciId = userId, FilmId = filmId };
            return _watchlistRepository.AddAsync(item);
        }

        public async Task<IEnumerable<WatchlistDto>> GetWatchlistAsync(int userId)
        {
            return await _watchlistRepository.GetByUserIdAsync(userId);
        }
    }
}