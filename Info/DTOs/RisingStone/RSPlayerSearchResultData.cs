using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.RisingStone;

public record RSPlayerSearchResultData
{
    [JsonPropertyName("uuid")]
    public uint UUID { get; set; }

    [JsonPropertyName("avatar")]
    public string Avatar { get; set; } = null!;

    [JsonPropertyName("character_name")]
    public string CharacterName { get; set; } = null!;

    [JsonPropertyName("area_name")]
    public string AreaName { get; set; } = null!;

    [JsonPropertyName("group_name")]
    public string GroupName { get; set; } = null!;

    [JsonPropertyName("profile")]
    public string Profile { get; set; } = null!;

    [JsonPropertyName("test_limited_badge")]
    public uint TestLimitedBadge { get; set; }

    [JsonPropertyName("posts2_creator_badge")]
    public uint Posts2CreatorBadge { get; set; }

    [JsonPropertyName("admin_tag")]
    public int AdminTag { get; set; }

    [JsonPropertyName("fansNum")]
    public uint FansNum { get; set; }
}
