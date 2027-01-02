using System.Text.Json.Serialization;

namespace Umami.Net.UmamiData.Models.ResponseObjects;

public class PageViewsResponseModel
{
    [JsonRequired]
    public Pageviews[] pageviews { get; set; }
    [JsonRequired]
    public Sessions[] sessions { get; set; }

    public class Pageviews
    {
        [JsonRequired]
        public string x { get; set; }
        [JsonRequired]
        public int y { get; set; }
    }

    public class Sessions
    {
        [JsonRequired]
        public string x { get; set; }
        [JsonRequired]
        public int y { get; set; }
    }
}