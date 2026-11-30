using Microsoft.AspNetCore.Rewrite;

namespace Action1Service.Models;

public record CardActionRule(
    HashSet<CardType> CardTypes,
    Dictionary<CardStatus, PinRule> CardStatuses
);
