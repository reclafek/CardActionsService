using CardActionsService.Models;
using CardActionsService.Services;

namespace CardActionsService.Tests;

public class FakeCardActionStrategy(
    string actionName,
    CardActionRule rules) : ICardActionStrategy
{
    public string ActionName => actionName;

    public Task<bool> IsServiceAvailableAsync(CancellationToken cancellationToken)
        => Task.FromResult(true);

    public Task<bool> IsActionAvailableAsync(CancellationToken cancellationToken)
        => Task.FromResult(true);

    public Task<CardActionRule> GetActionRulesAsync(CancellationToken cancellationToken)
        => Task.FromResult(rules);
}