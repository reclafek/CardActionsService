using Microsoft.AspNetCore.Mvc;

namespace Action3Service.Controllers;

[ApiController]
[Route("health")]
public class HealthController(
    ILogger<HealthController> logger) : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        logger.LogInformation("ACTION3: Health check requested.");
        return Ok();
    }
}