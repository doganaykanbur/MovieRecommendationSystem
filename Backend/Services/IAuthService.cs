using Backend.DTOs;
using System.Threading.Tasks;

namespace Backend.Services
{
    public interface IAuthService
    {
        Task<(bool Success, string Message)> RegisterAsync(KullaniciKayitDto kullaniciKayitDto);
        Task<TokenDto> LoginAsync(KullaniciLoginDto kullaniciLoginDto); 
    }
}