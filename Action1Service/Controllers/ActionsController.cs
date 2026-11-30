using Action1Service.Rules;
using Microsoft.AspNetCore.Mvc;

namespace Action1Service.Controllers;

[ApiController]
[Route("actions")]
public class ActionsController(
    ILogger<ActionsController> logger) : ControllerBase
{
    [HttpGet("availability")]
    public IActionResult GetAvailability()
    {
        logger.LogInformation("ACTION1: Availability check requested.");

        return Ok(new { IsAvailable = true });
    }
    [HttpGet("rules")]
    public IActionResult GetRules()
    {
        logger.LogInformation("ACTION1: Rules requested.");
        return Ok(CardAction1Rules.Rules["ACTION1"]);
    }
}