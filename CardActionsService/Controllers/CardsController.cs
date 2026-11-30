using CardActionsService.Models;
using CardActionsService.Services;
using Microsoft.AspNetCore.Mvc;

namespace CardActionsService.Controllers;

[Route("api/[controller]")]
public class CardsController : ControllerBase   //DI - primary constructor 
{
    //deklaracje ProducesResponseType dla dopumentacji API (Swagger/OpenAPI)
    [ProducesResponseType(typeof(CardActions), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]

    [HttpGet("{userId}/{cardNumber}")]
    public async Task<ActionResult<CardActions>> GetCard(
    string userId,
    string cardNumber,
    [FromServices] ICardService cardService,
    CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userId) ||
            string.IsNullOrWhiteSpace(cardNumber))
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid request",
                detail: "userId and cardNumber cannot be empty or whitespace.");
        }
        var card = await cardService.GetCardDetails(userId, cardNumber, cancellationToken);

        if (card is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Card not found",
                detail: $"Card '{cardNumber}' was not found for user '{userId}'.");
        }

        var cardActions = await cardService.GetCardActionsAsync(card, cancellationToken);

        return Ok(cardActions);
    }
}
