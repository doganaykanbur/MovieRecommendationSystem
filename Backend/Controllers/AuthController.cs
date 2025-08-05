using Backend.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Authentication;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

         
        [HttpPost("login")]
        public async Task<IActionResult> Login(KullaniciLoginDto kullaniciLoginDto)
        {
            try
            {
                var tokenDto = await _authService.LoginAsync(kullaniciLoginDto);
                return Ok(tokenDto);
            }
            catch (AuthenticationException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // Diğer beklenmedik hatalar için
                return StatusCode(500, new { message = "Sunucuda bir hata oluştu."});
            }
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(KullaniciKayitDto kullaniciKayitDto)
        {
            var result = await _authService.RegisterAsync(kullaniciKayitDto);

            if (!result.Success)
            {
                return BadRequest(new { message = result.Message });
            }

            return Ok(new { message = result.Message });
        }
    }
}