using CardActionsService.Models;
using CardActionsService.Services;

namespace CardActionsService.Tests;

public class FakeCardService : ICardService
{
    public Task<CardDetails?> GetCardDetails(
        string userId,
        string cardNumber,
        CancellationToken cancellationToken)
    {
        if (userId == "User1" && cardNumber == "Card112")
        {
            return Task.FromResult<CardDetails?>(
                new CardDetails(
                    CardNumber: "Card112",
                    CardType: CardType.Debit,
                    CardStatus: CardStatus.Active,
                    IsPinSet: true));
        }

        return Task.FromResult<CardDetails?>(null);
    }

    public Task<CardActions> GetCardActionsAsync(
        CardDetails card,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(new CardActions(["ACTION1"]));
    }
}