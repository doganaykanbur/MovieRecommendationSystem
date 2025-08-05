using Backend.DTOs;
using Backend.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Services
{
    public interface IWatchlistService
    {
        Task<Watchlist> AddToWatchlistAsync(int userId, int filmId);
        Task<IEnumerable<WatchlistDto>> GetWatchlistAsync(int userId);
    }
}