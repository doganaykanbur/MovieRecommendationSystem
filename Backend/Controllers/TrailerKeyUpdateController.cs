using Backend.Data;
using Backend.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrailerKeyUpdateController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<TrailerKeyUpdater> _logger;

        public TrailerKeyUpdateController(
            ApplicationDbContext context,
            IHttpClientFactory httpClientFactory,
            ILogger<TrailerKeyUpdater> logger)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        [HttpPost("update-all")]
        public async Task<IActionResult> UpdateAllTrailerKeys()
        {
            var apiKey = "4f18c4f9ff05dddade564cede66d82d7"; // TMDb API anahtarını buraya yaz
            var httpClient = _httpClientFactory.CreateClient();
            var updater = new TrailerKeyUpdater(_context, httpClient, apiKey, _logger);

            await updater.UpdateAllMissingTrailerKeysAsync();

            return Ok("Tüm filmler için TrailerKey güncelleme işlemi tamamlandı.");
        }
    }
} 