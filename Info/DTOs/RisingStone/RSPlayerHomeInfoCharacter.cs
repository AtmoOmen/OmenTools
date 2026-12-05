using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.RisingStone;

public record RSPlayerHomeInfoCharacter
{
    [JsonPropertyName("create_time")]
    public string? CreateTime { get; set; }

    [JsonPropertyName("gender")]
    public string? Gender { get; set; }

    [JsonPropertyName("last_login_time")]
    public string? LastLoginTime { get; set; }

    [JsonPropertyName("race")]
    public string? Race { get; set; }

    [JsonPropertyName("character_name")]
    public string? CharacterName { get; set; }

    [JsonPropertyName("area_id")]
    public int AreaID { get; set; }

    [JsonPropertyName("play_time")]
    public string? PlayTime { get; set; }

    [JsonPropertyName("house_info")]
    public string? HouseInfo { get; set; }

    [JsonPropertyName("house_remain_day")]
    public string? HouseRemainDay { get; set; }

    [JsonPropertyName("group_id")]
    public int GroupID { get; set; }

    [JsonPropertyName("guild_name")]
    public string? GuildName { get; set; }

    [JsonPropertyName("fc_id")]
    public string? FcID { get; set; }

    [JsonPropertyName("tribe")]
    public string? Tribe { get; set; }

    [JsonPropertyName("guild_tag")]
    public string? GuildTag { get; set; }

    [JsonPropertyName("washing_num")]
    public int WashingNum { get; set; }

    [JsonPropertyName("treasure_times")]
    public string? TreasureTimes { get; set; }

    [JsonPropertyName("kill_times")]
    public string? KillTimes { get; set; }

    [JsonPropertyName("newrank")]
    public string? Newrank { get; set; }

    [JsonPropertyName("crystal_rank")]
    public string? CrystalRank { get; set; }

    [JsonPropertyName("fish_times")]
    public string? FishTimes { get; set; }
}
