using Microsoft.AspNetCore.Mvc;

namespace basic.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private string xxx = "This is a test string for demonstration purposes.";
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
        [HttpGet("test")]
        public IActionResult GetTest() => Ok(new { branch = "test", status = "ready" });

        [HttpGet("secret")]
        public IActionResult GetSecret([FromServices] IConfiguration config)
        {
            var demoKey = config["API_DEMO_KEY"] ?? config["ApiDemo:Key"];
            var hasDemoKey = !string.IsNullOrWhiteSpace(demoKey);

            return Ok(new
            {
                branch = "test",
                status = "ready",
                hasDemoKey,
                keyLength = hasDemoKey ? demoKey!.Length : 0
            });
        }
        [HttpGet("health")]
        public IActionResult GetHealth([FromServices] IConfiguration config, [FromServices] IHostEnvironment env)
        {
            var hasDemoKey = !string.IsNullOrWhiteSpace(config["API_DEMO_KEY"]);

            return Ok(new
            {
                status = "healthy",
                environment = env.EnvironmentName,
                hasDemoKey,
                utcTime = DateTime.UtcNow,
                test = "This is a test endpoint for health checks.",
                anothertest = "This is another test endpoint for health checks.",
                moretest = "This is yet another test endpoint for health checks."
            });
        }
    }
}
