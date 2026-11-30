using Action3Service.Rules;
using Microsoft.AspNetCore.Mvc;

namespace Action3Service.Controllers
{
    [ApiController]
    [Route("actions")]
    public class ActionsController(
    ILogger<ActionsController> logger) : ControllerBase
    {
        [HttpGet("availability")]
        public IActionResult GetAvailability()
        {
            logger.LogInformation("ACTION3: Availability check requested.");
            return Ok(new { IsAvailable = true });
        }
        [HttpGet("rules")]
        public IActionResult GetRules()
        {
            logger.LogInformation("ACTION3: Rules requested.");
            return Ok(CardAction3Rules.Rules["ACTION3"]);
        }
    }
}
