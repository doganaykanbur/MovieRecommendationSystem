using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Repositories
{
    public class FilmRepository : IFilmRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public FilmRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Film>> GetByIdsAsync(List<int> filmIds) 
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Filmler.Where(f => filmIds.Contains(f.FilmId)).ToListAsync();
        }

        public async Task<IEnumerable<Film>> GetAllAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Filmler.ToListAsync();
        }

        public async Task AddRangeAsync(IEnumerable<Film> filmler)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            await context.Filmler.AddRangeAsync(filmler);
            await context.SaveChangesAsync();
        }

        public async Task<List<int>> GetAllTmdbIdsAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Filmler.Select(f => f.TmdbId).ToListAsync();
        }

        public async Task<List<Film>> GetByTmdbIdsAsync(IEnumerable<int> tmdbIds)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Filmler.Where(f => tmdbIds.Contains(f.TmdbId)).ToListAsync();
        }
    }
}