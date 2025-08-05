using Backend.Data;
using Backend.DTOs;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RatingsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RatingsController> _logger;

        public RatingsController(
            ApplicationDbContext context,
            ILogger<RatingsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("user")]
        public async Task<ActionResult<IEnumerable<RatedMovieDto>>> GetUserRatings()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId))
            {
                return Unauthorized();
            }

            var ratings = await _context.Puanlar
                .Include(p => p.Film)
                .Where(p => p.KullaniciId == userId && p.Film != null)
                .Select(p => new RatedMovieDto
                {
                    filmId = p.FilmId,
                    baslik = p.Film.Baslik,
                    afisPath = p.Film.AfisPath,
                    userRating = p.Deger
                })
                .ToListAsync();

            return Ok(ratings);
        }

        [HttpPost]
        public async Task<IActionResult> AddRating([FromBody] YeniPuanDto yeniPuan)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId))
            {
                return Unauthorized();
            }

            try
            {
                var film = await _context.Filmler.FindAsync(yeniPuan.FilmId);
                if (film == null)
                {
                    return NotFound("Film bulunamadı.");
                }

                var mevcutPuan = await _context.Puanlar
                    .FirstOrDefaultAsync(p => p.FilmId == yeniPuan.FilmId && p.KullaniciId == userId);

                if (mevcutPuan != null)
                {
                    mevcutPuan.Deger = yeniPuan.Puan;
                    _context.Puanlar.Update(mevcutPuan);
                }
                else
                {
                    var yeniPuanObj = new Puan
                    {
                        FilmId = yeniPuan.FilmId,
                        KullaniciId = userId,
                        Deger = yeniPuan.Puan,
                        PuanlamaTarihi = DateTime.UtcNow
                    };
                    _context.Puanlar.Add(yeniPuanObj);
                }

                var watchlistItem = await _context.Watchlist
                    .FirstOrDefaultAsync(w => w.FilmId == yeniPuan.FilmId && w.KullaniciId == userId);

                if (watchlistItem != null)
                {
                    _context.Watchlist.Remove(watchlistItem);
                    _logger.LogInformation($"Film izleme listesinden kaldırıldı: FilmId={yeniPuan.FilmId}, UserId={userId}");
                }

                await _context.SaveChangesAsync();

                // Film ortalama puanını ve oy sayısını güncelle
                film.OrtalamaPuan = await _context.Puanlar
                    .Where(p => p.FilmId == yeniPuan.FilmId)
                    .AverageAsync(p => p.Deger);

                film.VoteCount = await _context.Puanlar
                    .Where(p => p.FilmId == yeniPuan.FilmId)
                    .CountAsync();

                _context.Filmler.Update(film);
                await _context.SaveChangesAsync();

                return Ok(new { Message = "Puan başarıyla eklendi/güncellendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Puan eklenirken hata oluştu: {ex.Message}");
                return StatusCode(500, "Puan eklenirken bir hata oluştu.");
            }
        }

        [HttpDelete("{filmId:int}")]
        public async Task<IActionResult> DeleteRating(int filmId)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId))
            {
                return Unauthorized();
            }

            try
            {
                var puan = await _context.Puanlar
                    .FirstOrDefaultAsync(p => p.FilmId == filmId && p.KullaniciId == userId);

                if (puan == null)
                {
                    return NotFound("Puan bulunamadı.");
                }

                _context.Puanlar.Remove(puan);
                await _context.SaveChangesAsync();

                var film = await _context.Filmler.FindAsync(filmId);
                if (film != null)
                {
                    var ratings = await _context.Puanlar
                        .Where(p => p.FilmId == filmId)
                        .ToListAsync();

                    film.OrtalamaPuan = ratings.Any() ? ratings.Average(p => p.Deger) : 0;
                    film.VoteCount = ratings.Count;

                    _context.Filmler.Update(film);
                    await _context.SaveChangesAsync();
                }

                return Ok(new { Message = "Puan başarıyla silindi." });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Puan silinirken hata oluştu: {ex.Message}");
                return StatusCode(500, "Puan silinirken bir hata oluştu.");
            }
        }
    }
}
