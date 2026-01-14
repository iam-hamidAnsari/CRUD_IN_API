using Microsoft.AspNetCore.Mvc;

namespace CRUD_IN_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet("/Test/{i}")]
        //[Route("/Test")]
        public IActionResult GetName(int i)
        {
            switch (i) {
                case 1:
                    return Ok("MY Name is Hamid");
                case 2:
                    return NotFound("NOt Found error");
                case 3:
                    return BadRequest("Bad Request Error");
                case 4:
                    return Unauthorized("Unauthorized Error");
                default:
                    return Ok("MY Name is Hamid");
            }


        }
    }
}
