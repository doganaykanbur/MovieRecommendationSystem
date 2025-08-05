using Backend.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Services
{
    public interface ITmdbService
    {
        Task<IEnumerable<Film>> GetPopularMoviesAsync();
        Task<IEnumerable<Film>> GetTopRatedMoviesAsync(int pageCount = 5);
        Task<IEnumerable<Film>> GetPopularTvShowsAsync();
        Task<IEnumerable<Film>> GetTopRatedTvShowsAsync();
    }
}
