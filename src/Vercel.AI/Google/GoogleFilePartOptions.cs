// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Google;

/// <summary>How Gemini processes a video file part. Maps to the <c>mediaProcessing</c> enum.</summary>
public enum GoogleMediaProcessing
{
    /// <summary><c>AUTO</c>.</summary>
    Auto,

    /// <summary><c>AGENTIC</c>.</summary>
    Agentic,

    /// <summary><c>STATIC</c>.</summary>
    Static,
}

/// <summary>Content layer of a document. Maps to <c>documentMetadata.contentLayers</c>.</summary>
public enum GoogleDocumentContentLayer
{
    /// <summary><c>PAGE_IMAGE</c>.</summary>
    PageImage,

    /// <summary><c>PAGE_TEXT</c>.</summary>
    PageText,
}

/// <summary>Content layer of a spreadsheet. Maps to <c>spreadsheetMetadata.contentLayers</c>.</summary>
public enum GoogleSpreadsheetContentLayer
{
    /// <summary><c>DATA</c>.</summary>
    Data,

    /// <summary><c>FORMULAS</c>.</summary>
    Formulas,

    /// <summary><c>VISUAL</c>.</summary>
    Visual,
}

/// <summary>Content layer of a video. Maps to <c>videoMetadata.contentLayers</c>.</summary>
public enum GoogleVideoContentLayer
{
    /// <summary><c>FRAMES</c>.</summary>
    Frames,

    /// <summary><c>AUDIO</c>.</summary>
    Audio,

    /// <summary><c>TRANSCRIPT</c>.</summary>
    Transcript,
}

/// <summary>Role of an input image in a mask-constrained edit. Maps to the <c>imageMetadata.referenceType</c> enum.</summary>
public enum GoogleImageReferenceType
{
    /// <summary><c>BASE_IMAGE</c>.</summary>
    BaseImage,

    /// <summary><c>MASK</c>.</summary>
    Mask,
}

/// <summary>Rendering resolution for one file. Maps to <c>mediaResolution</c>.</summary>
public sealed class GoogleMediaResolution
{
    /// <summary>
    /// <see cref="GoogleMediaResolutionLevel.Low"/>, <see cref="GoogleMediaResolutionLevel.Medium"/> or
    /// <see cref="GoogleMediaResolutionLevel.High"/>. A file part does not take <c>Unspecified</c>.
    /// </summary>
    [JsonPropertyName("level")]
    [JsonConverter(typeof(GoogleMediaResolutionConverter))]
    public GoogleMediaResolutionLevel Level { get; set; }
}

/// <summary>Page selection for document file parts. Maps to <c>documentMetadata</c>.</summary>
public sealed class GoogleDocumentMetadata
{
    /// <summary>1-based first page, inclusive.</summary>
    [JsonPropertyName("startPage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? StartPage { get; set; }

    /// <summary>1-based last page, inclusive.</summary>
    [JsonPropertyName("endPage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? EndPage { get; set; }

    /// <summary>The layers to include.</summary>
    [JsonPropertyName("contentLayers")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonConverter(typeof(GoogleUpperSnakeListConverter<GoogleDocumentContentLayer>))]
    public IReadOnlyList<GoogleDocumentContentLayer>? ContentLayers { get; set; }
}

/// <summary>Sheet selection for spreadsheet file parts. Maps to <c>spreadsheetMetadata</c>.</summary>
public sealed class GoogleSpreadsheetMetadata
{
    /// <summary>1-based sheet number, in workbook order.</summary>
    [JsonPropertyName("sheetIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SheetIndex { get; set; }

    /// <summary>An A1 cell or range, such as <c>B5</c> or <c>A1:C5</c>, including <c>VISUAL</c> cropping.</summary>
    [JsonPropertyName("visibleCells")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? VisibleCells { get; set; }

    /// <summary>The layers to include.</summary>
    [JsonPropertyName("contentLayers")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonConverter(typeof(GoogleUpperSnakeListConverter<GoogleSpreadsheetContentLayer>))]
    public IReadOnlyList<GoogleSpreadsheetContentLayer>? ContentLayers { get; set; }
}

/// <summary>Clip selection for audio file parts. Maps to <c>audioMetadata</c>.</summary>
public sealed class GoogleAudioMetadata
{
    /// <summary>Start offset as a duration in seconds.</summary>
    [JsonPropertyName("startOffset")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StartOffset { get; set; }

    /// <summary>End offset as a duration in seconds.</summary>
    [JsonPropertyName("endOffset")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EndOffset { get; set; }
}

/// <summary>Role of an input image in a mask-constrained edit. Maps to <c>imageMetadata</c>.</summary>
public sealed class GoogleImageMetadata
{
    /// <summary>The role of the image. Defaults to <see cref="GoogleImageReferenceType.BaseImage"/>.</summary>
    [JsonPropertyName("referenceType")]
    [JsonConverter(typeof(GoogleUpperSnakeConverter<GoogleImageReferenceType>))]
    public GoogleImageReferenceType ReferenceType { get; set; }
}

/// <summary>Writes an enum member as its <c>UPPER_SNAKE_CASE</c> wire value.</summary>
internal sealed class GoogleUpperSnakeConverter<T> : JsonConverter<T>
    where T : struct, Enum
{
    public override T Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var text = reader.GetString();
        foreach (T value in Enum.GetValues(typeof(T)))
        {
            if (ProviderOptionsJson.Upper(value) == text)
            {
                return value;
            }
        }

        throw new JsonException($"Unknown {typeof(T).Name} value.");
    }

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
        writer.WriteStringValue(ProviderOptionsJson.Upper(value));
}

/// <summary>Writes a level as its <c>MEDIA_RESOLUTION_*</c> wire value.</summary>
internal sealed class GoogleMediaResolutionConverter : JsonConverter<GoogleMediaResolutionLevel>
{
    private const string Prefix = "MEDIA_RESOLUTION_";

    public override GoogleMediaResolutionLevel Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var text = reader.GetString();
        foreach (
            GoogleMediaResolutionLevel value in Enum.GetValues(typeof(GoogleMediaResolutionLevel))
        )
        {
            if (Prefix + ProviderOptionsJson.Upper(value) == text)
            {
                return value;
            }
        }

        throw new JsonException("Unknown GoogleMediaResolutionLevel value.");
    }

    public override void Write(
        Utf8JsonWriter writer,
        GoogleMediaResolutionLevel value,
        JsonSerializerOptions options
    ) => writer.WriteStringValue(Prefix + ProviderOptionsJson.Upper(value));
}

/// <summary>Writes a list of enum members as their <c>UPPER_SNAKE_CASE</c> wire values.</summary>
internal sealed class GoogleUpperSnakeListConverter<T> : JsonConverter<IReadOnlyList<T>>
    where T : struct, Enum
{
    private static readonly GoogleUpperSnakeConverter<T> Item = new();

    public override IReadOnlyList<T> Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var values = new List<T>();
        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
        {
            values.Add(Item.Read(ref reader, typeof(T), options));
        }

        return values;
    }

    public override void Write(
        Utf8JsonWriter writer,
        IReadOnlyList<T> value,
        JsonSerializerOptions options
    )
    {
        writer.WriteStartArray();
        foreach (var item in value)
        {
            Item.Write(writer, item, options);
        }

        writer.WriteEndArray();
    }
}

/// <summary>Per-file options for Gemini GenerateContent, including tool-result files. Maps to <c>GoogleFilePartOptions</c>.</summary>
public sealed class GoogleFilePartOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Rendering resolution for this file, including tool-result files.</summary>
    public GoogleMediaResolution? MediaResolution { get; set; }

    /// <summary>
    /// How Gemini processes a video file part: <c>AUTO</c> uses static processing for short videos and agentic processing for long ones, <c>AGENTIC</c> lets the model navigate the video timeline on demand,
    /// <c>STATIC</c> samples frames at a fixed rate.
    /// </summary>
    public GoogleMediaProcessing? MediaProcessing { get; set; }

    /// <summary>Page selection for documents.</summary>
    public GoogleDocumentMetadata? DocumentMetadata { get; set; }

    /// <summary>Sheet selection for spreadsheets.</summary>
    public GoogleSpreadsheetMetadata? SpreadsheetMetadata { get; set; }

    /// <summary>Clip selection for audio.</summary>
    public GoogleAudioMetadata? AudioMetadata { get; set; }

    /// <summary>Clip selection for video.</summary>
    public GoogleVideoMetadata? VideoMetadata { get; set; }

    /// <summary>
    /// Role of an input image in a mask-constrained edit: the editable <c>BASE_IMAGE</c>, or the binary PNG <c>MASK</c>
    /// whose white pixels may change. Image parts only.
    /// </summary>
    public GoogleImageMetadata? ImageMetadata { get; set; }

    /// <summary>
    /// Validates the options and builds the <c>google</c> provider options entry of a file part. Options that are not set are omitted.
    /// </summary>
    /// <exception cref="InvalidArgumentException">An option does not match the Google file part options schema.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        // The class is itself a dictionary of these entries, so serializing it here would recurse.
        var json = new JsonObject();
        ProviderOptionsJson.Set(json, "mediaResolution", Node(MediaResolution));
        if (MediaProcessing is { } mediaProcessing)
        {
            json["mediaProcessing"] = ProviderOptionsJson.Upper(mediaProcessing);
        }

        ProviderOptionsJson.Set(json, "documentMetadata", Node(DocumentMetadata));
        ProviderOptionsJson.Set(json, "spreadsheetMetadata", Node(SpreadsheetMetadata));
        ProviderOptionsJson.Set(json, "audioMetadata", Node(AudioMetadata));
        ProviderOptionsJson.Set(json, "videoMetadata", Node(VideoMetadata));
        ProviderOptionsJson.Set(json, "imageMetadata", Node(ImageMetadata));
        var element = JsonSerializer.SerializeToElement(json);
        Get(element);
        return new Dictionary<string, JsonElement> { [GoogleProvider.ProviderName] = element };
    }

    /// <summary>
    /// Validates the <c>google</c> provider options of a file part and returns the fields to spread onto the part.
    /// Maps to <c>getGoogleFilePartOptions</c>. Unknown keys are dropped, like the upstream schema.
    /// </summary>
    internal static JsonObject Get(JsonElement options)
    {
        var result = new JsonObject();
        if (options.ValueKind != JsonValueKind.Object)
        {
            return result;
        }

        foreach (var property in options.EnumerateObject())
        {
            if (property.Value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
            {
                continue;
            }

            switch (property.Name)
            {
                case "mediaResolution":
                    result[property.Name] = Obj(
                        property,
                        (
                            "level",
                            Enum(
                                "MEDIA_RESOLUTION_LOW",
                                "MEDIA_RESOLUTION_MEDIUM",
                                "MEDIA_RESOLUTION_HIGH"
                            ),
                            true
                        )
                    );
                    break;
                case "mediaProcessing":
                    try
                    {
                        result[property.Name] = Enum("AUTO", "AGENTIC", "STATIC")(property.Value);
                    }
                    catch (FormatException)
                    {
                        throw new InvalidArgumentException(
                            "providerOptions",
                            property.Value.GetRawText(),
                            "mediaProcessing must be AUTO, AGENTIC or STATIC."
                        );
                    }

                    break;
                case "documentMetadata":
                    result[property.Name] = Obj(
                        property,
                        ("startPage", Int(1), false),
                        ("endPage", Int(1), false),
                        ("contentLayers", EnumArray("PAGE_IMAGE", "PAGE_TEXT"), false)
                    );
                    break;
                case "spreadsheetMetadata":
                    result[property.Name] = Obj(
                        property,
                        ("sheetIndex", Int(1), false),
                        ("visibleCells", Str, false),
                        ("contentLayers", EnumArray("DATA", "FORMULAS", "VISUAL"), false)
                    );
                    break;
                case "audioMetadata":
                    result[property.Name] = Obj(
                        property,
                        ("startOffset", Str, false),
                        ("endOffset", Str, false)
                    );
                    break;
                case "imageMetadata":
                    result[property.Name] = Obj(
                        property,
                        ("referenceType", Enum("BASE_IMAGE", "MASK"), true)
                    );
                    break;
                case "videoMetadata":
                    result[property.Name] = Obj(
                        property,
                        ("startOffset", Str, false),
                        ("endOffset", Str, false),
                        ("fps", Fps, false),
                        ("contentLayers", EnumArray("FRAMES", "AUDIO", "TRANSCRIPT"), false)
                    );
                    break;
            }
        }

        return result;
    }

    private static JsonNode? Node<T>(T? value)
        where T : class => value is null ? null : JsonSerializer.SerializeToNode(value);

    private static JsonNode Str(JsonElement value) =>
        value.ValueKind == JsonValueKind.String
            ? JsonValue.Create(value.GetString())!
            : throw new FormatException();

    private static JsonNode Fps(JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Number)
        {
            throw new FormatException();
        }

        var number = value.GetDouble();
        return number > 0 && number <= 24
            ? JsonNode.Parse(value.GetRawText())!
            : throw new FormatException();
    }

    private static Func<JsonElement, JsonNode> Int(int min) =>
        value =>
        {
            if (
                value.ValueKind != JsonValueKind.Number
                || !value.TryGetDouble(out var number)
                || number != Math.Floor(number)
                || number < min
            )
            {
                throw new FormatException();
            }

            return JsonNode.Parse(value.GetRawText())!;
        };

    private static Func<JsonElement, JsonNode> Enum(params string[] allowed) =>
        value =>
            value.ValueKind == JsonValueKind.String
            && Array.IndexOf(allowed, value.GetString()) >= 0
                ? JsonValue.Create(value.GetString())!
                : throw new FormatException();

    private static Func<JsonElement, JsonNode> EnumArray(params string[] allowed)
    {
        var item = Enum(allowed);
        return value =>
        {
            if (value.ValueKind != JsonValueKind.Array)
            {
                throw new FormatException();
            }

            var array = new JsonArray();
            foreach (var element in value.EnumerateArray())
            {
                array.Add(item(element));
            }

            return array;
        };
    }

    private static JsonObject Obj(
        JsonProperty property,
        params (string Name, Func<JsonElement, JsonNode> Parse, bool Required)[] fields
    )
    {
        try
        {
            if (property.Value.ValueKind != JsonValueKind.Object)
            {
                throw new FormatException();
            }

            var result = new JsonObject();
            foreach (var (name, parse, required) in fields)
            {
                if (property.Value.TryGetProperty(name, out var value))
                {
                    result[name] = parse(value);
                }
                else if (required)
                {
                    throw new FormatException();
                }
            }

            return result;
        }
        catch (FormatException)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                property.Value.GetRawText(),
                property.Name == "videoMetadata"
                    ? "videoMetadata must contain optional string startOffset and endOffset values and an fps number in the range (0, 24]."
                    : $"{property.Name} does not match the Google file part options schema."
            );
        }
    }
}
