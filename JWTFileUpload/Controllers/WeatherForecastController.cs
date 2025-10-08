using Microsoft.AspNetCore.Mvc;

namespace JWTFileUpload.Controllers
{
    [ApiController]
    [Route("api/weather")]
    public class WeatherForecastController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok(new[] { new { Message = "OK" } });
    }
}
