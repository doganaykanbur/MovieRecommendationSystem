using Backend.DTOs;
using Backend.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Repositories
{
    public interface IPuanRepository
    {
        Task<Puan> AddPuanAsync(Puan puan);
        Task<Puan> UpdatePuanAsync(int puanId, int yeniDeger);
        Task<Puan> GetPuanAsync(int kullaniciId, int filmId);
        Task<IEnumerable<RatedMovieDto>> GetRatingsByUserIdAsync(int userId);
        Task<IEnumerable<LeaderboardDto>> GetTopRatersAsync(int count);

        Task<IEnumerable<Puan>> GetAllAsync();
    }
}
