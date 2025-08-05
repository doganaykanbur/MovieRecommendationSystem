using Backend.Data;
using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RecommendationsController : ControllerBase
    {
        private readonly IRecommendationService _recommendationService;
        private readonly ApplicationDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<RecommendationsController> _logger;

        public RecommendationsController(
            IRecommendationService recommendationService,
            ApplicationDbContext context,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<RecommendationsController> logger)
        {
            _recommendationService = recommendationService;
            _context = context;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyRecommendations()
        {
            try
            {
                var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(userIdStr, out var userId))
                {
                    _logger.LogWarning("Geçersiz kullanıcı kimliği: {UserIdStr}", userIdStr);
                    return Unauthorized("Geçersiz kullanıcı kimliği.");
                }

                _logger.LogInformation("Kullanıcı ID {UserId} için öneri isteği alındı.", userId);

                // 1. Adım: Python motorundan önerilen film ID'lerini al (bunlar TMDb ID'leri)
                var recommendedTmdbIds = await _recommendationService.GetRecommendationIdsForUserAsync(userId);
                if (recommendedTmdbIds == null)
                {
                    _logger.LogWarning("Kullanıcı ID {UserId} için Python motorundan öneri alınamadı.", userId);
                    return StatusCode(503, new { message = "Öneri hizmeti şu anda kullanılamıyor." });
                }

                if (!recommendedTmdbIds.Any())
                {
                    _logger.LogInformation("Kullanıcı ID {UserId} için öneri bulunamadı.", userId);
                    return Ok(new List<Film>()); // Boş liste döndür
                }

                _logger.LogInformation("Python'dan {Count} adet film ID'si alındı.", recommendedTmdbIds.Count());

                // 2. Adım: Bu TMDb ID'lerinden hangileri zaten Oracle DB'de var?
                var existingMovies = await _context.Filmler
                    .Where(f => recommendedTmdbIds.Contains(f.TmdbId))
                    .ToListAsync();

                var existingTmdbIds = existingMovies.Select(f => f.TmdbId).ToList();

                // 3. Adım: Yeni, eklenecek filmleri belirle
                var newTmdbIds = recommendedTmdbIds.Except(existingTmdbIds).ToList();
                _logger.LogInformation("Veritabanına eklenecek {Count} yeni film bulundu.", newTmdbIds.Count);

                // 4. Adım: Yeni filmleri TMDb'den çek ve veritabanına kaydet
                if (newTmdbIds.Any())
                {
                    var newFilms = new List<Film>();
                    foreach (var tmdbId in newTmdbIds)
                    {
                        try
                        {
                            var newFilm = await FetchAndMapMovieFromTmdb(tmdbId);
                            if (newFilm != null)
                            {
                                newFilm.TmdbId = tmdbId; // TMDb ID'sini kaydet
                                newFilms.Add(newFilm);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Film ID {FilmId} için TMDb'den veri çekilirken hata oluştu.", tmdbId);
                            // Hata durumunda bu filmi atla ve devam et
                            continue;
                        }
                    }

                    if (newFilms.Any())
                    {
                        try
                        {
                            _context.Filmler.AddRange(newFilms);
                            await _context.SaveChangesAsync();
                            _logger.LogInformation("{Count} adet yeni film başarıyla veritabanına kaydedildi.", newFilms.Count);
                            existingMovies.AddRange(newFilms);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Yeni filmler veritabanına kaydedilirken hata oluştu.");
                            // Kaydetme hatası durumunda mevcut filmleri döndür
                        }
                    }
                }

                // 5. Adım: İzleme listesindeki filmleri filtrele
                var watchlistFilmIds = await _context.Watchlist
                    .Where(w => w.KullaniciId == userId)
                    .Select(w => w.FilmId)
                    .ToListAsync();

                var finalMovies = existingMovies
                    .Where(m => !watchlistFilmIds.Contains(m.FilmId))
                    .ToList();

                // Python'dan gelen sıra ile aynı sırada gönder
                var orderedFinalMovies = finalMovies
                    .OrderBy(m => recommendedTmdbIds.ToList().IndexOf(m.TmdbId))
                    .ToList();

                _logger.LogInformation("Kullanıcı ID {UserId} için {Count} adet filtrelenmiş öneri gönderiliyor.", userId, orderedFinalMovies.Count);
                return Ok(orderedFinalMovies);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Öneri alınırken beklenmedik bir hata oluştu.");
                return StatusCode(500, new { message = "Öneri alınırken bir hata oluştu. Lütfen daha sonra tekrar deneyin." });
            }
        }

        private async Task<Film> FetchAndMapMovieFromTmdb(int tmdbId)
        {
            try
            {
                var apiKey = _configuration["TMDb:ApiKey"];
                var client = _httpClientFactory.CreateClient();
                var url = $"https://api.themoviedb.org/3/movie/{tmdbId}?api_key={apiKey}&language=tr-TR&append_to_response=credits,videos";

                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("TMDb'den film ID {FilmId} çekilemedi. Status: {StatusCode}", tmdbId, response.StatusCode);
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();
                using var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                var film = new Film
                {
                    TmdbId = tmdbId, // TMDb ID'sini kaydet
                    Baslik = root.GetProperty("title").GetString() ?? "Başlık Bulunamadı",
                    Ozet = root.TryGetProperty("overview", out var overview) ? overview.GetString() : "",
                    AfisPath = root.TryGetProperty("poster_path", out var poster) ? poster.GetString() : "",
                    CikisTarihi = root.TryGetProperty("release_date", out var date) && date.ValueKind != JsonValueKind.Null ? date.GetDateTime() : null,
                    OrtalamaPuan = root.TryGetProperty("vote_average", out var voteAvg) ? voteAvg.GetDouble() : 0,
                    VoteCount = root.TryGetProperty("vote_count", out var voteCount) ? voteCount.GetInt32() : 0,
                    Genres = root.TryGetProperty("genres", out var genres) 
                        ? string.Join(", ", genres.EnumerateArray().Select(g => g.GetProperty("name").GetString())) 
                        : "",
                    Director = root.TryGetProperty("credits", out var credits) 
                        ? credits.GetProperty("crew").EnumerateArray()
                            .FirstOrDefault(c => c.GetProperty("job").GetString() == "Director")
                            .GetProperty("name").GetString() ?? "N/A"
                        : "N/A",
                    Cast = root.TryGetProperty("credits", out var castCredits)
                        ? string.Join(", ", castCredits.GetProperty("cast").EnumerateArray()
                            .Take(5)
                            .Select(c => c.GetProperty("name").GetString()))
                        : "",
                    TrailerKey = root.TryGetProperty("videos", out var videos)
                        ? videos.GetProperty("results").EnumerateArray()
                            .FirstOrDefault(v => v.GetProperty("type").GetString() == "Trailer" && 
                                               v.GetProperty("site").GetString() == "YouTube")
                            .GetProperty("key").GetString()
                        : null
                };

                return film;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "TMDb'den film ID {FilmId} verisi işlenirken hata oluştu.", tmdbId);
                return null;
            }
        }
    }
}
