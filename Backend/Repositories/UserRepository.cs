using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Backend.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public UserRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<Kullanici> AddAsync(Kullanici kullanici)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            await context.Kullanicilar.AddAsync(kullanici);
            await context.SaveChangesAsync();
            return kullanici;
        }

        public async Task<Kullanici> GetByEmailAsync(string email)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Kullanicilar.FirstOrDefaultAsync(u => u.Eposta.ToLower() == email.ToLower());
        }

        public async Task<Kullanici> GetByUsernameAsync(string username)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Kullanicilar.FirstOrDefaultAsync(u => u.KullaniciAdi.ToLower() == username.ToLower());
        }
    }
}