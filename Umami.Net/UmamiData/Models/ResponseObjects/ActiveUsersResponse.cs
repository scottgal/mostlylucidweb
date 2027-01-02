using System.Text.Json.Serialization;

namespace Umami.Net.UmamiData.Models.ResponseObjects;

public class ActiveUsersResponse : IJsonOnDeserialized
{
    private int? _count;
    [JsonPropertyName("visitors")]
    public int ActiveUsers { get => _count ?? 0; set => _count = value; }

    void IJsonOnDeserialized.OnDeserialized()
    {
        if (_count is null) throw new System.Text.Json.JsonException("Missing active visitor count.");
    }
    // Read legacy responses without changing the public ActiveUsers property.
    [JsonPropertyName("x"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? LegacyCount { get => null; set { if (value.HasValue) ActiveUsers = value.Value; } }
}