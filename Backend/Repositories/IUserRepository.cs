using Backend.Models;
using System.Threading.Tasks;

namespace Backend.Repositories
{
    public interface IUserRepository
    {
        Task<Kullanici> GetByEmailAsync(string email);
        Task<Kullanici> GetByUsernameAsync(string username);
        Task<Kullanici> AddAsync(Kullanici kullanici);
    }
}