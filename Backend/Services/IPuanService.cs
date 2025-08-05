using Backend.DTOs;
using Backend.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Services
{
    public interface IPuanService
    {
        Task<IEnumerable<RatedMovieDto>> GetRatedMoviesForUserAsync(int userId);
        Task<Puan> PuanVerAsync(int kullaniciId, YeniPuanDto yeniPuanDto);
    }
}