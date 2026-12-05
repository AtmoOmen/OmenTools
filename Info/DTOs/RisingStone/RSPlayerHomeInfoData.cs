using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.RisingStone;

public record RSPlayerHomeInfoData
{
    [JsonPropertyName("id")]
    public int ID { get; set; }

    [JsonPropertyName("uuid")]
    public string? UUID { get; set; }

    [JsonPropertyName("character_name")]
    public string? CharacterName { get; set; }

    [JsonPropertyName("area_id")]
    public int AreaID { get; set; }

    [JsonPropertyName("area_name")]
    public string? AreaName { get; set; }

    [JsonPropertyName("group_id")]
    public int GroupID { get; set; }

    [JsonPropertyName("group_name")]
    public string? GroupName { get; set; }

    [JsonPropertyName("avatar")]
    public string? Avatar { get; set; }

    [JsonPropertyName("profile")]
    public string? Profile { get; set; }

    [JsonPropertyName("weekday_time")]
    public string? WeekdayTime { get; set; }

    [JsonPropertyName("weekend_time")]
    public string? WeekendTime { get; set; }

    [JsonPropertyName("qq")]
    public string Qq { get; set; } = null!;

    [JsonPropertyName("career_publish")]
    public int CareerPublish { get; set; }

    [JsonPropertyName("guild_publish")]
    public int GuildPublish { get; set; }

    [JsonPropertyName("create_time_publish")]
    public int CreateTimePublish { get; set; }

    [JsonPropertyName("last_login_time_publish")]
    public int LastLoginTimePublish { get; set; }

    [JsonPropertyName("play_time_publish")]
    public int PlayTimePublish { get; set; }

    [JsonPropertyName("house_info_publish")]
    public int HouseInfoPublish { get; set; }

    [JsonPropertyName("washing_num_publish")]
    public int WashingNumPublish { get; set; }

    [JsonPropertyName("achieve_publish")]
    public int AchievePublish { get; set; }

    [JsonPropertyName("resently_publish")]
    public int ResentlyPublish { get; set; }

    [JsonPropertyName("experience")]
    public string? Experience { get; set; }

    [JsonPropertyName("theme_id")]
    public string? ThemeID { get; set; }

    [JsonPropertyName("test_limited_badge")]
    public int TestLimitedBadge { get; set; }

    [JsonPropertyName("posts2_creator_badge")]
    public int Posts2CreatorBadge { get; set; }

    [JsonPropertyName("admin_tag")]
    public int AdminTag { get; set; }

    [JsonPropertyName("publish_tab")]
    public string? PublishTab { get; set; }

    [JsonPropertyName("achieve_tab")]
    public string? AchieveTab { get; set; }

    [JsonPropertyName("treasure_times_publish")]
    public int TreasureTimesPublish { get; set; }

    [JsonPropertyName("kill_times_publish")]
    public int KillTimesPublish { get; set; }

    [JsonPropertyName("newrank_publish")]
    public int NewrankPublish { get; set; }

    [JsonPropertyName("crystal_rank_publish")]
    public int CrystalRankPublish { get; set; }

    [JsonPropertyName("fish_times_publish")]
    public int FishTimesPublish { get; set; }

    [JsonPropertyName("collapse_badge")]
    public int CollapseBadge { get; set; }

    [JsonPropertyName("achieveInfo")]
    public List<RSPlayerHomeInfoAchievement> AchieveInfo { get; set; } = [];

    [JsonPropertyName("careerLevel")]
    public List<RSPlayerHomeInfoCareer> CareerLevel { get; set; } = [];

    [JsonPropertyName("characterDetail")]
    public List<RSPlayerHomeInfoCharacter> CharacterDetail { get; set; } = [];

    [JsonPropertyName("followFansiNum")]
    public RSPlayerHomeInfoFollow? FollowFansiNum { get; set; }

    [JsonPropertyName("interactNum")]
    public int InteractNum { get; set; }

    [JsonPropertyName("beLikedNum")]
    public string? BeLikedNum { get; set; }

    [JsonPropertyName("relation")]
    public int Relation { get; set; }
}
