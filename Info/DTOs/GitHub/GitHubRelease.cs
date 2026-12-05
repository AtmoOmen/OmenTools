using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.GitHub;

public record GitHubRelease
{
    [JsonPropertyName("id")]
    public int ID { get; set; }

    [JsonPropertyName("tag_name")]
    public string TagName { get; set; } = null!;

    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    [JsonPropertyName("body")]
    public string Body { get; set; } = null!;

    [JsonPropertyName("published_at")]
    public DateTime PublishedAt { get; set; }

    [JsonPropertyName("assets")]
    public List<GitHubAsset> Assets { get; set; } = null!;
}
