using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.RisingStone;

public record RSPlayerHomeInfo
{
    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("msg")]
    public string? Message { get; set; }

    [JsonPropertyName("data")]
    public RSPlayerHomeInfoData? Data { get; set; }
}
