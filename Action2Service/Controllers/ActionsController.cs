using Action2Service.Rules;
using Microsoft.AspNetCore.Mvc;

namespace Action2Service.Controllers;

[ApiController]
[Route("actions")]
public class ActionsController(
    ILogger<ActionsController> logger) : ControllerBase
{
    [HttpGet("availability")]
    public IActionResult GetAvailability()
    {
        logger.LogInformation("ACTION2: Availability check requested.");
        return Ok(new { IsAvailable = true });
    }
    [HttpGet("rules")]
    public IActionResult GetRules()
    {
        logger.LogInformation("ACTION2: Rules requested.");
        return Ok(CardAction2Rules.Rules["ACTION2"]);
    }
}