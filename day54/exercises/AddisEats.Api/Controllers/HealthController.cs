using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;


[ApiController]
[Route("api/v1/[controller]")]
public class HealthContoller : ControllerBase
{
    private readonly IWebHostEnvironment _environment;
    private readonly IClock _clock;

    public HealthContoller(IWebHostEnvironment environment, IClock clock){
        _environment = environment;
        _clock = _clock;
    }
    [HttpGet]
    public IActionResult GetHealth()
    {
        return Ok(new
        {
            UtcTime =_clock.GetCurrentTime(),
            Environment = _environment.EnvironmentName
        });
    }

}