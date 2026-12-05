using System.Text.Json.Serialization;

namespace OmenTools.Info.DTOs.RisingStone;

public record RSGameNewsData
{
    [JsonPropertyName("id")]
    public uint ID { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = null!;

    [JsonPropertyName("author")]
    public string Author { get; set; } = null!;

    [JsonPropertyName("home_image_path")]
    public string HomeImagePath { get; set; } = null!;

    [JsonPropertyName("publish_date")]
    public string PublishDate { get; set; } = null!;

    [JsonPropertyName("summary")]
    public string Summary { get; set; } = null!;

    [JsonPropertyName("sort_index")]
    public int SortIndex { get; set; }
}
