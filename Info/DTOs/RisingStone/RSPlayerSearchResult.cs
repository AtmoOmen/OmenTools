using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.RisingStone;

// 石之家玩家搜索结果
public record RSPlayerSearchResult
{
    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("msg")]
    public string Message { get; set; } = null!;

    [JsonPropertyName("data")]
    public List<RSPlayerSearchResultData> Data { get; set; } = null!;
}
