using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.RisingStone;

public record RSPlayerAchievementSearchData
{
    [JsonPropertyName("event_type")]
    public string EventType { get; set; } = string.Empty;

    [JsonPropertyName("detail")]
    public string Detail { get; set; } = string.Empty;

    [JsonPropertyName("event_type_id")]
    public uint EventTypeID { get; set; }

    [JsonPropertyName("log_time")]
    public DateTime LogTime { get; set; }

    [JsonPropertyName("part_date")]
    public DateTime PartDate { get; set; }
}
