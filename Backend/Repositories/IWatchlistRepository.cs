using Backend.DTOs;
using Backend.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Repositories
{
    public interface IWatchlistRepository
    {
        Task<Watchlist> AddAsync(Watchlist item);
        Task<IEnumerable<WatchlistDto>> GetByUserIdAsync(int userId); // GÜNCELLENDİ
    }
}
