
namespace WeatherBroadcast.Api.Controllers;

[ApiController]
public class ErrorController : ControllerBase
{
    [Route("/Error")]
    public IActionResult Error()
    {
        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }
}
