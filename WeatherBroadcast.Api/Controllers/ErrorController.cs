
namespace WeatherBroadcast.Api.Controllers;

[ApiController]
public class ErrorController : Controller
{
    [Route("/Error")]
    public IActionResult Error()
    {
        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }
}
