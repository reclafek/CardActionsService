using Action1Service.Models;
using Microsoft.VisualBasic;

namespace Action1Service.Rules;

public static class CardAction1Rules
{
    public static readonly Dictionary<string, CardActionRule> Rules = new()
    {
        ["ACTION1"] = new(
            CardTypes: [
                CardType.Prepaid,
                CardType.Debit,
                CardType.Credit
            ],
            CardStatuses: new()
            {
                [CardStatus.Active] = new(ActionAvailability.Allowed, ActionAvailability.Allowed)
            }),     
    };
}