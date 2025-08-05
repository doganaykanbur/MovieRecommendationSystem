using Backend.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeaderboardController : ControllerBase
    {
        private readonly IPuanRepository _puanRepository;

        public LeaderboardController(IPuanRepository puanRepository)
        {
            _puanRepository = puanRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetLeaderboard()
        {
            var topRaters = await _puanRepository.GetTopRatersAsync(10);
            return Ok(topRaters);
        }
    }
} 