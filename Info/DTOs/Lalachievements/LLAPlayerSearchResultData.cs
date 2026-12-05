using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.Lalachievements;

public record LLAPlayerSearchResultData
{
    [JsonPropertyName("id")]
    public int CharacterID { get; set; }

    [JsonPropertyName("name")]
    public string CharacterName { get; set; } = null!;

    [JsonPropertyName("iconUrl")]
    public string IconURL { get; set; } = null!;

    [JsonPropertyName("worldId")]
    public uint WorldID { get; set; }
}
