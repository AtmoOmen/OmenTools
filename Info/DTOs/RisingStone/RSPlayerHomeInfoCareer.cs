using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.RisingStone;

public record RSPlayerHomeInfoCareer
{
    [JsonPropertyName("career")]
    public string? Career { get; set; }

    [JsonPropertyName("character_level")]
    public string? CharacterLevel { get; set; }

    [JsonPropertyName("part_date")]
    public string? PartDate { get; set; }

    [JsonPropertyName("update_date")]
    public string? UpdateDate { get; set; }

    [JsonPropertyName("career_type")]
    public string? CareerType { get; set; }
}
