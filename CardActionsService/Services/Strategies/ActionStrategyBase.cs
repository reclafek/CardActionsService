using CardActionsService.Dtos;
using CardActionsService.Exceptions;
using CardActionsService.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CardActionsService.Services.Strategies
{
    public abstract class ActionStrategyBase(HttpClient httpClient) : ICardActionStrategy
    {
        public abstract string ActionName { get; }
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public async Task<bool> IsServiceAvailableAsync(
            CancellationToken cancellationToken)
        {
            HttpResponseMessage response;

            try
            {
                response = await httpClient.GetAsync(
                    "health",
                    cancellationToken);
            }
            catch (HttpRequestException ex)
            {
                throw new ExternalServiceException(
                    $"{ActionName.ToUpperInvariant()}_HEALTH_CONNECTION_ERROR",
                    "External service unavailable",
                    "Could not connect to the external service.",
                    502,
                    ex);
            }

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> IsActionAvailableAsync(
            CancellationToken cancellationToken)
        {
            HttpResponseMessage response;
            try
            {
                response = await httpClient.GetAsync(
                    "actions/availability",
                    cancellationToken);
            }
            catch (HttpRequestException ex)
            {
                throw new ExternalServiceException(
                    $"{ActionName.ToUpperInvariant()}_AVAILABILITY_CONNECTION_ERROR",
                    "External service unavailable",
                    "Could not connect to the external service.",
                    502,
                    ex);
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new ExternalServiceException(
                    $"{ActionName.ToUpperInvariant()}_AVAILABILITY_HTTP_ERROR",
                    "External service returned an error",
                    $"Action availability request failed. HTTP status: {(int)response.StatusCode}.",
                    502);
            }

            var result = await response.Content.ReadFromJsonAsync<ActionAvailabilityResponse>(
                cancellationToken);

            return result?.IsAvailable
                ?? throw new ExternalServiceException(
                    $"{ActionName.ToUpperInvariant()}_AVAILABILITY_EMPTY",
                    "Invalid response from external service",
                    "Action availability response is empty.",
                    502);
        }

        public async Task<CardActionRule> GetActionRulesAsync(
            CancellationToken cancellationToken)
        {
            HttpResponseMessage response;

            try
            {
                response = await httpClient.GetAsync(
                    "actions/rules",
                    cancellationToken);
            }
            catch (HttpRequestException ex)
            {
                throw new ExternalServiceException(
                    $"{ActionName.ToUpperInvariant()}_RULES_CONNECTION_ERROR",
                    "External service unavailable",
                    "Could not connect to the external service.",
                    502,
                    ex);
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new ExternalServiceException(
                    $"{ActionName.ToUpperInvariant()}_RULES_HTTP_ERROR",
                    "External service returned an error",
                    $"Action rules request failed. HTTP status: {(int)response.StatusCode}.",
                    502);
            }
            var result =
                await response.Content.ReadFromJsonAsync<CardActionRule>(
                    JsonOptions,
                    cancellationToken);

            return result ?? throw new ExternalServiceException(
                $"{ActionName.ToUpperInvariant()}_RULES_EMPTY",
                "Invalid response from external service",
                "Action rules response is empty.",
                502);
        }
    }
}
