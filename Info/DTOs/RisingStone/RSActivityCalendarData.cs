using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.RisingStone;

public record RSActivityCalendarData
{
    [JsonPropertyName("id")]
    public uint ID { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    [JsonPropertyName("url")]
    public string URL { get; set; } = null!;

    [JsonPropertyName("begin_time")]
    public int BeginTime { get; set; }

    [JsonPropertyName("end_time")]
    public int EndTime { get; set; }

    [JsonPropertyName("weight")]
    public uint Weight { get; set; }

    [JsonPropertyName("color")]
    public string Color { get; set; } = null!;

    [JsonPropertyName("type")]
    public int Type { get; set; }

    [JsonPropertyName("daoyu_sw")]
    public int DaoyuSw { get; set; }

    [JsonPropertyName("banner_url")]
    public string? BannerURL { get; set; }
}
