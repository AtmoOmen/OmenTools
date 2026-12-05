using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.RisingStone;

public record RSPlayerHomeInfoFollow
{
    [JsonPropertyName("followNum")]
    public int FollowNum { get; set; }

    [JsonPropertyName("fansNum")]
    public int FansNum { get; set; }
}
