using Microsoft.AspNetCore.Mvc;

namespace Action2Service.Controllers;

[ApiController]
[Route("health")]
public class HealthController(
    ILogger<HealthController> logger) : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        logger.LogInformation("ACTION2: Health check requested.");
        return Ok();
    }
}