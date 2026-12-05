using System.Collections.Frozen;
using System.Text.Json;
using OmenTools.Localization.Abstractions;

namespace OmenTools.Localization.Parsers;

/// <summary>
///     解析扁平键值结构的 JSON 本地化资源。
/// </summary>
public sealed class JSONDictionaryLocalizationParser : ILocalizationParser
{
    private static readonly FrozenDictionary<string, string> EmptyResource =
        new Dictionary<string, string>(StringComparer.Ordinal).ToFrozenDictionary(StringComparer.Ordinal);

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

        var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(stream) ?? [];

        return dict.Count == 0 ?
                   EmptyResource :
                   dict.ToFrozenDictionary(StringComparer.Ordinal);
    }
}
