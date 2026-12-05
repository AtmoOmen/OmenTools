using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OmenTools.Info.JSON.Converters;

/// <summary>
///     提供 <see cref="Vector3" /> 与 JSON 对象之间的转换。
/// </summary>
public sealed class Vector3Converter : JsonConverter<Vector3>
{
    /// <summary>
    ///     从 JSON 对象读取三维向量, 属性名大小写不敏感。
    /// </summary>
    /// <param name="reader">JSON 读取器。</param>
    /// <param name="typeToConvert">目标类型。</param>
    /// <param name="options">序列化选项。</param>
    /// <returns>读取到的三维向量。</returns>
    public override Vector3 Read
    (
        ref Utf8JsonReader    reader,
        Type                  typeToConvert,
        JsonSerializerOptions options
    )
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("预期对象的起始符。");

        float x = 0;
        float y = 0;
        float z = 0;

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
                return new(x, y, z);

            if (reader.TokenType != JsonTokenType.PropertyName)
                throw new JsonException("预期属性名。");

            var propertyName = reader.GetString()?.ToLower(CultureInfo.InvariantCulture);
            reader.Read();

            switch (propertyName)
            {
                case "x":
                    x = reader.GetSingle();
                    break;
                case "y":
                    y = reader.GetSingle();
                    break;
                case "z":
                    z = reader.GetSingle();
                    break;
                default:
                    reader.Skip();
                    break;
            }
        }

        throw new JsonException("预期对象的结束符。");
    }

    /// <summary>
    ///     将三维向量写入 JSON 对象, 属性名固定为小写。
    /// </summary>
    /// <param name="writer">JSON 写入器。</param>
    /// <param name="value">待写入的三维向量。</param>
    /// <param name="options">序列化选项。</param>
    public override void Write
    (
        Utf8JsonWriter        writer,
        Vector3               value,
        JsonSerializerOptions options
    )
    {
        writer.WriteStartObject();
        writer.WriteNumber("x", value.X);
        writer.WriteNumber("y", value.Y);
        writer.WriteNumber("z", value.Z);
        writer.WriteEndObject();
    }
}
