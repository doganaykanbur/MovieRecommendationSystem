using Backend.DTOs;
using Backend.Models;

namespace Backend.Services
{
    public interface ITokenService
    {
        TokenDto CreateToken(Kullanici kullanici);
    }
}