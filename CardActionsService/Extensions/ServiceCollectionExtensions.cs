using CardActionsService.Services;
using CardActionsService.Services.Strategies;

namespace CardActionsService.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCardActionStrategies(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHttpClient<Action1Strategy>(httpClient =>
        {
            var baseUrl = configuration["ExternalServices:Action1:BaseUrl"];

            httpClient.BaseAddress = new Uri(baseUrl!);
        });
        services.AddScoped<ICardActionStrategy>(
            sp => sp.GetRequiredService<Action1Strategy>());

        services.AddHttpClient<Action2Strategy>(httpClient =>
        {
            var baseUrl = configuration["ExternalServices:Action2:BaseUrl"];

            httpClient.BaseAddress = new Uri(baseUrl!);
        });
        services.AddScoped<ICardActionStrategy>(
            sp => sp.GetRequiredService<Action2Strategy>());

        services.AddHttpClient<Action3Strategy>(httpClient =>
        {
            var baseUrl = configuration["ExternalServices:Action3:BaseUrl"];

            httpClient.BaseAddress = new Uri(baseUrl!);
        });
        services.AddScoped<ICardActionStrategy>(
            sp => sp.GetRequiredService<Action3Strategy>());        

        return services;
    }
}