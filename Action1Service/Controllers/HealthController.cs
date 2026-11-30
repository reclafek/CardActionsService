using Microsoft.AspNetCore.Mvc;

namespace Action1Service.Controllers;

[ApiController]
[Route("health")]
public class HealthController(
    ILogger<HealthController> logger) : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        logger.LogInformation("ACTION1: Health check requested.");

        return Ok();
    }
}