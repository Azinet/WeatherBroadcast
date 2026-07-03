

namespace WeatherBroadcast.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : Controller
    {
        private readonly IWeatherService _weatherService;

        public WeatherController(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var json = await _weatherService.GetWeatherDetail(cancellationToken);
            if (json is null)
                return Ok(null);

            return Content(json, "application/json");
        }
    }
}
