using Backend.Helpers;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiKeyAuth] // Bu attribute, bu controller'a sadece doğru API anahtarı ile erişilebileceğini belirtir.
    public class DataExportController : ControllerBase
    {
        private readonly IDataForTrainingService _dataForTrainingService;

        public DataExportController(IDataForTrainingService dataForTrainingService)
        {
            _dataForTrainingService = dataForTrainingService;
        }

        [HttpGet("training-set")]
        public async Task<IActionResult> GetTrainingSet()
        {
            var data = await _dataForTrainingService.GetTrainingDataAsync();
            return Ok(data);
        }
    }
}