using Action2Service.Models;

namespace Action2Service.Rules;

public static class CardAction2Rules
{
    public static readonly Dictionary<string, CardActionRule> Rules = new()
    {
        ["ACTION2"] = new(
            CardTypes: [
                CardType.Prepaid,
                CardType.Debit,
                CardType.Credit
            ],
            CardStatuses: new()
            {
                [CardStatus.Inactive] = new(ActionAvailability.Allowed, ActionAvailability.Allowed)
            }),
    };
}