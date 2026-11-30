using Action3Service.Models;

namespace Action3Service.Rules;

public static class CardAction3Rules
{
    public static readonly Dictionary<string, CardActionRule> Rules = new()
    {
        ["ACTION3"] = new(
            CardTypes: [
                CardType.Prepaid,
                CardType.Debit,
                CardType.Credit
            ],
            CardStatuses: new()
            {
                [CardStatus.Ordered] = new(ActionAvailability.Allowed, ActionAvailability.Allowed),
                [CardStatus.Inactive] = new(ActionAvailability.Allowed, ActionAvailability.Allowed),
                [CardStatus.Active] = new(ActionAvailability.Allowed, ActionAvailability.Allowed),
                [CardStatus.Restricted] = new(ActionAvailability.Allowed, ActionAvailability.Allowed),
                [CardStatus.Blocked] = new(ActionAvailability.Allowed, ActionAvailability.Allowed),
                [CardStatus.Expired] = new(ActionAvailability.Allowed, ActionAvailability.Allowed),
                [CardStatus.Closed] = new(ActionAvailability.Allowed, ActionAvailability.Allowed)
            }),
    };
}
