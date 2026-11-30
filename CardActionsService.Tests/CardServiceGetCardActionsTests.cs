
using CardActionsService.Models;
using CardActionsService.Rules;
using CardActionsService.Services;

namespace CardActionsService.Tests;

public class CardServiceGetCardActionsTests
{    
    private readonly ICardService cardService = new CardService(
    Array.Empty<ICardActionStrategy>());
    public static TheoryData<CardDetails, string[]> CardActionTestCases
    {
        get
        {
            var data = new TheoryData<CardDetails, string[]>();

            foreach (var cardType in Enum.GetValues<CardType>())
            {
                foreach (var cardStatus in Enum.GetValues<CardStatus>())
                {
                    foreach (var isPinSet in new[] { false, true })
                    {
                        var card = new CardDetails(
                            "TestCard",
                            cardType,
                            cardStatus,
                            isPinSet);

                        var expectedActions = CardActionRules.Rules
                            .Where(rule => rule.Value.CardTypes.Contains(cardType))
                            .Where(rule => rule.Value.CardStatuses.TryGetValue(
                                cardStatus, out _))
                            .Where(rule =>
                            {
                                var pinRule = rule.Value.CardStatuses[cardStatus];

                                var availability = isPinSet
                                    ? pinRule.WhenPinSet
                                    : pinRule.WhenPinNotSet;

                                return availability == ActionAvailability.Allowed;
                            })
                            .Select(rule => rule.Key)
                            .ToArray();

                        data.Add(card, expectedActions);
                    }
                }
            }

            return data;
        }
    }


    [Theory]
    [MemberData(nameof(CardActionTestCases))]
    public async Task GetCardActions_ReturnsExpectedActions(
        CardDetails card,
        string[] expectedActions)
    {
        // Arrange
        var service = cardService;

        // Act
        var result = await service.GetCardActionsAsync(card, CancellationToken.None);

        // Assert
        Assert.Equal(expectedActions, result.Actions);
    }
    [Fact]
    public async Task GetCardActions_IncludesActionFromStrategy()
    {
        // Arrange
        var rules = new CardActionRule(
            [CardType.Debit],
            new Dictionary<CardStatus, PinRule>
            {
                [CardStatus.Active] = new PinRule(
                    ActionAvailability.Allowed,
                    ActionAvailability.Denied)
            });

        var strategy = new FakeCardActionStrategy("Action1", rules);
        var service = new CardService([strategy]);

        var card = new CardDetails(
            "TestCard",
            CardType.Debit,
            CardStatus.Active,
            true);

        // Act
        var result = await service.GetCardActionsAsync(
            card, CancellationToken.None);

        // Assert
        Assert.Contains("Action1", result.Actions);
    }
}
