using System.Text.Json.Serialization;

namespace Umami.Net.UmamiData.Models.ResponseObjects;

public class MetricsResponseModels
{
    [JsonRequired]
    public string x { get; set; }
    [JsonRequired]
    public int y { get; set; }
}