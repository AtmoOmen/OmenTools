using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using OmenTools.Info.JSON.Converters;

namespace OmenTools.Extensions;

/// <summary>
///     提供全局共享的 <see cref="JsonSerializerOptions" />, 并按可回收程序集加载上下文隔离模块专用选项。
/// </summary>
public static class JsonSerializerOptionsExtension
{
    private static readonly ConditionalWeakTable<AssemblyLoadContext, OptionsPair> CollectibleOptions = new();

    private static JsonSerializerOptions Shared { get; } = CreateOptions(false);

    private static JsonSerializerOptions SharedIndented { get; } = CreateOptions(true);

    extension
    (
        JsonSerializerOptions
    )
    {
        /// <summary>
        ///     获取供主程序集使用的共享序列化选项, 输出为紧凑格式。
        /// </summary>
        /// <returns>共享序列化选项。</returns>
        public static JsonSerializerOptions GetShared() =>
            Shared;

        /// <summary>
        ///     获取供主程序集使用的共享序列化选项, 输出为缩进格式。
        /// </summary>
        /// <returns>共享序列化选项。</returns>
        public static JsonSerializerOptions GetSharedIndented() =>
            SharedIndented;

        /// <summary>
        ///     获取与指定类型所属加载上下文匹配的序列化选项。
        /// </summary>
        /// <param name="type">参与序列化的类型。</param>
        /// <param name="indented">是否输出缩进格式。</param>
        /// <returns>
        ///     非可回收程序集的类型返回全局共享选项; 可回收程序集的类型返回随其加载上下文一同回收的专属选项。
        /// </returns>
        public static JsonSerializerOptions GetSharedForType
        (
            Type type,
            bool indented = false
        )
        {
            var fallback = indented ?
                               SharedIndented :
                               Shared;

            if (!type.IsCollectible)
                return fallback;

            var context = AssemblyLoadContext.GetLoadContext(type.Assembly);

            if (context is null)
                return fallback;

            var pair = CollectibleOptions.GetValue
            (
                context,
                static _ => new
                (
                    CreateOptions(false),
                    CreateOptions(true)
                )
            );

            return indented ?
                       pair.Indented :
                       pair.Compact;
        }
    }

    private static JsonSerializerOptions CreateOptions
    (
        bool indented
    ) =>
        new()
        {
            IncludeFields               = true,
            PropertyNameCaseInsensitive = true,
            AllowTrailingCommas         = true,
            ReadCommentHandling         = JsonCommentHandling.Skip,
            Encoder                     = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            NumberHandling              = JsonNumberHandling.AllowNamedFloatingPointLiterals,
            WriteIndented               = indented,
            Converters =
            {
                new Vector2Converter(),
                new Vector3Converter(),
                new Vector4Converter()
            }
        };

    private sealed class OptionsPair
    (
        JsonSerializerOptions compact,
        JsonSerializerOptions indented
    )
    {
        public JsonSerializerOptions Compact { get; } = compact;

        public JsonSerializerOptions Indented { get; } = indented;
    }
}
