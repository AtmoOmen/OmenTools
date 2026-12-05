using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.RisingStone;

public record RSGameNews
{
    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; } = null!;

    [JsonPropertyName("data")]
    public List<RSGameNewsData> Data { get; set; } = null!;
}
