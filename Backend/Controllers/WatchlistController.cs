using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WatchlistController : ControllerBase
    {
        private readonly IWatchlistService _watchlistService;

        public WatchlistController(IWatchlistService watchlistService)
        {
            _watchlistService = watchlistService;
        }

        /// <summary>
        /// Giriş yapmış kullanıcının izleme listesindeki filmleri getirir.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetMyWatchlist()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId))
            {
                return Unauthorized("Geçersiz kullanıcı kimliği.");
            }

            try
            {
                var watchlistItems = await _watchlistService.GetWatchlistAsync(userId);
                return Ok(watchlistItems);
            }
            catch (Exception ex)
            {
                // ILogger'ı buraya da ekleyebilirsiniz.
                return StatusCode(500, new { message = "İzleme listesi alınırken bir sunucu hatası oluştu." });
            }
        }

        /// <summary>
        /// Giriş yapmış kullanıcının izleme listesine bir film ekler.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddToWatchlist([FromBody] int filmId)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId))
            {
                return Unauthorized("Geçersiz kullanıcı kimliği.");
            }

            try
            {
                var result = await _watchlistService.AddToWatchlistAsync(userId, filmId);
                if (result == null)
                {
                    // Depoda zaten mevcut olduğu için null döndürebilir.
                    return Conflict(new { message = "Bu film zaten izleme listenizde mevcut." });
                }
                return CreatedAtAction(nameof(GetMyWatchlist), null, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "İzleme listesine eklenirken bir hata oluştu." });
            }
        }
    }
}