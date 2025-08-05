using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Threading.Tasks;
using System.Security.Claims;
using System; 
using System.Net.Http; 

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;
        private readonly ILogger<MoviesController> _logger; 

        public MoviesController(IMovieService movieService, ILogger<MoviesController> logger) // GÜNCELLENDİ
        {
            _movieService = movieService;
            _logger = logger; 
        }


        [HttpGet]
        public async Task<IActionResult> GetMovies()
        {
            var filmler = await _movieService.GetFilmlerAsync();
            return Ok(filmler);
        }

        [HttpPost("import-popular-movies")] // Endpoint ismi daha açıklayıcı hale getirildi
        public async Task<IActionResult> ImportPopularMovies([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] object dummy = null)
        {
            await _movieService.ImportPopularMoviesAsync();
            return Ok(new { message = "Popüler filmler başarıyla veritabanına aktarıldı." });
        }

        [HttpPost("import-top-rated-movies")] 
        public async Task<IActionResult> ImportTopRatedMovies([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] object dummy = null)
        {
            await _movieService.ImportTopRatedMoviesAsync();
            return Ok(new { message = "En yüksek puanlı filmler başarıyla veritabanına aktarıldı." });
        }

        [HttpPost("import-popular-tv")] 
        public async Task<IActionResult> ImportPopularTvShows([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] object dummy = null)
        {
            await _movieService.ImportPopularTvShowsAsync();
            return Ok(new { message = "Popüler diziler başarıyla veritabanına aktarıldı." });
        }

        [HttpPost("import-top-rated-tv")] 
        public async Task<IActionResult> ImportTopRatedTvShows([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] object dummy = null)
        {
            await _movieService.ImportTopRatedTvShowsAsync();
            return Ok(new { message = "En yüksek puanlı diziler başarıyla veritabanına aktarıldı." });
        }



        [HttpGet("for-rating")]
        public async Task<IActionResult> GetMoviesForRating()
        {
            try
            {
                var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();

                var userId = int.Parse(userIdStr);
                var filmler = await _movieService.GetMoviesForRatingAsync(userId);
                return Ok(filmler);
            }
            catch (HttpRequestException ex)
            {
                // Bu hata genellikle TMDb API anahtarının yanlış olması veya TMDb servisinin
                // ayakta olmamasından kaynaklanır.
                _logger.LogError(ex, "TMDb API'sine erişirken bir ağ hatası oluştu.");
                return StatusCode(503, new { message = "Film veritabanına (TMDb) ulaşılamadı. Lütfen API anahtarınızı kontrol edin." });
            }
            catch (Exception ex)
            {
                // Diğer tüm beklenmedik sunucu hataları için.
                _logger.LogError(ex, "GetMoviesForRating endpoint'inde beklenmedik bir hata oluştu.");
                return StatusCode(500, new { message = "Sunucuda beklenmedik bir hata oluştu." });
            }
        }

        }
}