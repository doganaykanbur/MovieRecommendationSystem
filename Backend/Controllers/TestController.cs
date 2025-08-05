using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet("protected")]
        [Authorize] // Bu attribute, bu endpoint'e sadece geçerli bir JWT ile erişilebileceğini belirtir.
        public IActionResult GetProtectedData()
        {
            // Token'dan kullanıcı bilgilerini alabiliriz.
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;

            return Ok(new
            {
                message = "Bu mesajı görüyorsanız, JWT token'ınız geçerli demektir!",
                kullaniciId = userId,
                email = userEmail
            });
        }

        [HttpGet("public")]
        public IActionResult GetPublicData()
        {
            return Ok(new { message = "Bu herkese açık bir mesajdır." });
        }
    }
}