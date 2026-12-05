using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.RisingStone;

public record RSActivityCalendar
{
    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("msg")]
    public string Message { get; set; } = null!;

    [JsonPropertyName("data")]
    public List<RSActivityCalendarData> Data { get; set; } = null!;
}
