using System.Collections.Frozen;
using System.Text.Json;
using OmenTools.Localization.Abstractions;

namespace OmenTools.Localization.Parsers;

/// <summary>
///     解析带 <c>string</c> 字段的结构化 JSON 本地化资源。
/// </summary>
/// <param name="keyDelimiter">层级键之间的分隔符。</param>
public sealed class StructuredJSONLocalizationParser
(
    string keyDelimiter = "."
) : ILocalizationParser
{
    /// <summary>
    ///     从 JSON 流中解析本地化资源。
    /// </summary>
    /// <param name="stream">JSON 数据流。</param>
    /// <returns>解析得到的本地化资源。</returns>
    public FrozenDictionary<string, string> Parse
    (
        Stream stream
    )
    {
        ArgumentNullException.ThrowIfNull(stream);

        using var                  document = JsonDocument.Parse(stream);
        Dictionary<string, string> result   = new(StringComparer.Ordinal);

        if (document.RootElement.ValueKind == JsonValueKind.Object)
            VisitObject(document.RootElement, null, result);

        return result.ToFrozenResource();
    }

    private void VisitObject
    (
        JsonElement                element,
        string?                    prefix,
        Dictionary<string, string> result
    )
    {
        foreach (var property in element.EnumerateObject())
        {
            var currentKey = string.IsNullOrEmpty(prefix) ?
                                 property.Name :
                                 $"{prefix}{keyDelimiter}{property.Name}";

            switch (property.Value.ValueKind)
            {
                case JsonValueKind.Object when TryGetStringValue(property.Value, out var value):
                    result[currentKey] = value;

                    break;
                case JsonValueKind.Object:
                    VisitObject(property.Value, currentKey, result);

                    break;
                case JsonValueKind.String:
                    result[currentKey] = property.Value.GetString() ?? string.Empty;

                    break;
            }
        }
    }

    private static bool TryGetStringValue
    (
        JsonElement element,
        out string  value
    )
    {
        value = string.Empty;

        if (element.TryGetProperty("string", out var token) &&
            token.ValueKind == JsonValueKind.String)
        {
            value = token.GetString() ?? string.Empty;

            return true;
        }

        return false;
    }
}
