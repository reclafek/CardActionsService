using CardActionsService.Models;

namespace CardActionsService.Services
{
    public interface ICardActionStrategy
    {
        string ActionName { get; }
        Task<bool> IsServiceAvailableAsync(CancellationToken cancellationToken);
        Task<bool> IsActionAvailableAsync(CancellationToken cancellationToken);
        Task<CardActionRule> GetActionRulesAsync(CancellationToken cancellationToken);
    }
}
