using Backend.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Repositories
{
    public interface IFilmRepository
    {
        Task<IEnumerable<Film>> GetAllAsync();
        Task AddRangeAsync(IEnumerable<Film> filmler);
        Task<List<int>> GetAllTmdbIdsAsync();
        Task<List<Film>> GetByTmdbIdsAsync(IEnumerable<int> tmdbIds);
        Task<List<Film>> GetByIdsAsync(List<int> filmIds); 
    }
}