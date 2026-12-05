using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.RisingStone;

public record RSPlayerHomeInfoAchievement
{
    [JsonPropertyName("medal_id")]
    public string? MedalID { get; set; }

    [JsonPropertyName("medal_type")]
    public string? MedalType { get; set; }

    [JsonPropertyName("achieve_id")]
    public string? AchieveID { get; set; }

    [JsonPropertyName("achieve_time")]
    public string? AchieveTime { get; set; }

    [JsonPropertyName("group_id")]
    public string? GroupID { get; set; }

    [JsonPropertyName("character_name")]
    public string? CharacterName { get; set; }

    [JsonPropertyName("medal_type_id")]
    public string? MedalTypeID { get; set; }

    [JsonPropertyName("achieve_name")]
    public string? AchieveName { get; set; }

    [JsonPropertyName("area_id")]
    public string? AreaID { get; set; }

    [JsonPropertyName("achieve_detail")]
    public string? AchieveDetail { get; set; }

    [JsonPropertyName("part_date")]
    public string? PartDate { get; set; }
}
