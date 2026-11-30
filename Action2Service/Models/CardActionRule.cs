namespace Action2Service.Models;

public record CardActionRule(
    HashSet<CardType> CardTypes,
    Dictionary<CardStatus, PinRule> CardStatuses
);
