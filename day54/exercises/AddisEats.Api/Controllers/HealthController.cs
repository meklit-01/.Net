using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;


[ApiController]
[Route("api/v1/[controller]")]
public class HealthContoller : ControllerBase
{
    private readonly IWebHostEnvironment _environment;

    public HealthContoller(IWebHostEnvironment environment){
        _environment = environment;
    }
    [HttpGet]
    public IActionResult GetHealth()
    {
        return Ok(new
        {
            UtcTime = DateTime.UtcNow,
            Environment = _environment.EnvironmentName
        });
    }

}