using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.Lalachievements;

// Lalachievements 玩家搜索结果
public record LLAPlayerSearchResult
{
    [JsonPropertyName("deployTime")]
    public long DeployTime { get; set; }

    [JsonPropertyName("results")]
    public List<LLAPlayerSearchResultData> Data { get; set; } = null!;
}
