using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.RisingStone;

// 石之家玩家主页成就搜索结果
public record RSPlayerAchievementSearch
{
    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("msg")]
    public string Message { get; set; } = null!;

    [JsonPropertyName("data")]
    public List<RSPlayerAchievementSearchData> Data { get; set; } = null!;
}
