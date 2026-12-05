using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.GitHub;

public record GitHubAsset
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    [JsonPropertyName("download_count")]
    public int DownloadCount { get; set; }
}
