using AutoMapper;
using Backend.DTOs;
using Backend.Models;
using Backend.Helpers;
using Backend.Repositories;
using System.Threading.Tasks;
using System.Security.Authentication; 

namespace Backend.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly ITokenService _tokenService; 

        public AuthService(IUserRepository userRepository, IMapper mapper, ITokenService tokenService) // GÜNCELLENDİ
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _tokenService = tokenService; 
        }
        
         
        public async Task<TokenDto> LoginAsync(KullaniciLoginDto kullaniciLoginDto)
        {
            var user = await _userRepository.GetByEmailAsync(kullaniciLoginDto.Eposta);

            if (user == null)
            {
                throw new AuthenticationException("E-posta veya şifre hatalı.");
            }

            if (!PasswordHelper.VerifyPassword(kullaniciLoginDto.Sifre, user.SifreHash))
            {
                throw new AuthenticationException("E-posta veya şifre hatalı.");
            }

            return _tokenService.CreateToken(user);
        }

        public async Task<(bool Success, string Message)> RegisterAsync(KullaniciKayitDto kullaniciKayitDto)
        {
            if (await _userRepository.GetByUsernameAsync(kullaniciKayitDto.KullaniciAdi) != null)
            {
                return (false, "Bu kullanıcı adı zaten alınmış.");
            }

            if (await _userRepository.GetByEmailAsync(kullaniciKayitDto.Eposta) != null)
            {
                return (false, "Bu e-posta adresi zaten kullanılıyor.");
            }

            var kullanici = _mapper.Map<Kullanici>(kullaniciKayitDto);
            kullanici.SifreHash = PasswordHelper.HashPassword(kullaniciKayitDto.Sifre);
            await _userRepository.AddAsync(kullanici);

            return (true, "Kullanıcı başarıyla oluşturuldu.");
        }
    }
}