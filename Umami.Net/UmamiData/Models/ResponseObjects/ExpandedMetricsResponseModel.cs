using System.Text.Json.Serialization;

namespace Umami.Net.UmamiData.Models.ResponseObjects;

/// <summary>
/// Response model for the /api/websites/:websiteId/metrics/expanded endpoint
/// Provides detailed metrics with comprehensive engagement metrics
/// </summary>
public class ExpandedMetricsResponseModel
{
    /// <summary>
    /// Dimension value (e.g., "Mac OS", "/blog/post-1", etc.)
    /// </summary>
    [JsonRequired]
    public string name { get; set; } = string.Empty;

    /// <summary>
    /// Page hits count
    /// </summary>
    [JsonRequired]
    public int pageviews { get; set; }

    /// <summary>
    /// Unique visitor count
    /// </summary>
    [JsonRequired]
    public int visitors { get; set; }

    /// <summary>
    /// Unique visit count
    /// </summary>
    [JsonRequired]
    public int visits { get; set; }

    /// <summary>
    /// Single-page visit count (bounces)
    /// </summary>
    [JsonRequired]
    public int bounces { get; set; }

    /// <summary>
    /// Aggregate time on site in milliseconds
    /// </summary>
    [JsonRequired]
    public long totaltime { get; set; }
}
