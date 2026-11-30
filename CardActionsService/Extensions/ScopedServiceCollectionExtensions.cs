using CardActionsService.Services;

namespace CardActionsService.Extensions;

public static class ScopedServiceCollectionExtensions
{
    public static IServiceCollection AddScopedServices(
        this IServiceCollection services)
    {
        services.AddScoped<ICardService, CardService>();

        return services;
    }
}