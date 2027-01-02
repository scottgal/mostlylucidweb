using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Umami.Net.UmamiData.Helpers;
using Umami.Net.UmamiData.Models;
using Umami.Net.UmamiData.Models.RequestObjects;
using Umami.Net.UmamiData.Models.ResponseObjects;

namespace Umami.Net.UmamiData;

public partial class UmamiDataService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private string Query(BaseRequest request)
    {
        request.Validate();
        return request.ToQueryString(analyticsSettings.ApiVersion);
    }

    private string WebsitePath(string resource) => $"{(analyticsSettings.UseCloudApi ? "" : "api/")}websites/{Uri.EscapeDataString(WebsiteId)}/{resource}";

    private async Task<UmamiResult<T>> RequestAsync<T>(HttpMethod method, string path, object? body = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await authService.SendAsync(() => new HttpRequestMessage(method, path)
            {
                Content = body == null ? null : JsonContent.Create(body, options: JsonOptions)
            }, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Umami data request failed with {StatusCode}", response.StatusCode);
                return new(response.StatusCode, response.ReasonPhrase ?? "Request failed", default);
            }
            if (response.StatusCode == HttpStatusCode.NoContent || typeof(T) == typeof(bool))
                return new(response.StatusCode, "Success", typeof(T) == typeof(bool) ? (T)(object)true : default);
            var content = await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
            // Validate known contracts independently of the extensible raw resource API.
            var invalid = content switch
            {
                null => true,
                MetricsResponseModels[] rows => rows.Any(row => row is null),
                ExpandedMetricsResponseModel[] rows => rows.Any(row => row is null),
                EventsSeriesResponseModel[] rows => rows.Any(row => row?.x is null || row.t is null),
                PageViewsResponseModel series => series.pageviews is null || series.sessions is null ||
                    series.pageviews.Any(row => row?.x is null) || series.sessions.Any(row => row?.x is null),
                _ => false
            };
            if (invalid) throw new JsonException("Missing response data.");
            return new(response.StatusCode, "Success", content);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (OperationCanceledException) { return new(HttpStatusCode.GatewayTimeout, "Umami request timed out", default); }
        catch (HttpRequestException) { return new(HttpStatusCode.ServiceUnavailable, "Cannot connect to Umami", default); }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException or FormatException or KeyNotFoundException)
        {
            logger.LogWarning("Unexpected Umami response for {ResponseType}", typeof(T).Name);
            return new(HttpStatusCode.BadGateway, "Invalid response from Umami", default);
        }
    }
}
