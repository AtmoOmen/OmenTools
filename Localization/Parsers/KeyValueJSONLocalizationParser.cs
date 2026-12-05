using System.Collections.Frozen;
using System.Globalization;
using System.Text.Json;
using OmenTools.Localization.Abstractions;

namespace OmenTools.Localization.Parsers;

/// <summary>
///     解析嵌套键值结构的 JSON 本地化资源, 并把层级路径拼接为带分隔符的扁平键。
/// </summary>
/// <param name="keyDelimiter">层级键之间的分隔符。</param>
public sealed class KeyValueJSONLocalizationParser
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
            VisitElement(document.RootElement, null, result);

        return result.ToFrozenResource();
    }

    private void VisitElement
    (
        JsonElement                element,
        string?                    prefix,
        Dictionary<string, string> result
    )
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    var currentKey = string.IsNullOrEmpty(prefix) ?
                                         property.Name :
                                         $"{prefix}{keyDelimiter}{property.Name}";

                    VisitElement(property.Value, currentKey, result);
                }

                break;
            case JsonValueKind.Array:
                var index = 0;

                foreach (var item in element.EnumerateArray())
                {
                    VisitElement(item, $"{prefix}[{index}]", result);
                    index++;
                }

                break;
            default:
                if (prefix != null)
                    result[prefix] = ConvertToString(element);

                break;
        }
    }

    private static string ConvertToString
    (
        JsonElement element
    ) =>
        element.ValueKind switch
        {
            JsonValueKind.Null   => string.Empty,
            JsonValueKind.String => element.GetString() ?? string.Empty,
            JsonValueKind.True   => "true",
            JsonValueKind.False  => "false",
            _                    => ConvertNumberToString(element)
        };

    private static string ConvertNumberToString
    (
        JsonElement element
    ) =>
        element.TryGetInt64(out var integer) ?
            integer.ToString(CultureInfo.InvariantCulture) :
            element.GetDouble().ToString(CultureInfo.InvariantCulture);
}
