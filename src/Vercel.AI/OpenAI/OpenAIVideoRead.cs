// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Vercel.AI.GenerateText;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>A crop rectangle of the frames a <c>video_read</c> call requests. Maps to <c>frames.crop</c>.</summary>
public sealed class OpenAIVideoFrameCrop
{
    /// <summary>Left edge.</summary>
    public double X { get; set; }

    /// <summary>Top edge.</summary>
    public double Y { get; set; }

    /// <summary>Width.</summary>
    public double Width { get; set; }

    /// <summary>Height.</summary>
    public double Height { get; set; }
}

/// <summary>The size of the frames a <c>video_read</c> call requests. Maps to <c>frames.size</c>.</summary>
public sealed class OpenAIVideoFrameSize
{
    /// <summary>Width.</summary>
    public double Width { get; set; }

    /// <summary>Height.</summary>
    public double Height { get; set; }
}

/// <summary>The frame options of a <c>video_read</c> call. Maps to <c>frames</c>.</summary>
public sealed class OpenAIVideoFrameOptions
{
    /// <summary>Frames per second.</summary>
    public double Fps { get; set; }

    /// <summary>Optional crop.</summary>
    public OpenAIVideoFrameCrop? Crop { get; set; }

    /// <summary>Optional frame size.</summary>
    public OpenAIVideoFrameSize? Size { get; set; }
}

/// <summary>The input of a <c>video_read</c> call. Maps to <c>OpenAIVideoReadInput</c>: a <c>metadata</c> or a <c>read</c> call.</summary>
public sealed class OpenAIVideoReadInput
{
    /// <summary><c>metadata</c> or <c>read</c>.</summary>
    public string Type { get; set; } = "";

    /// <summary><c>server</c> or <c>client</c>.</summary>
    public string Execution { get; set; } = "";

    /// <summary>Status of a <c>read</c> call. Always <c>completed</c>.</summary>
    public string? Status { get; set; }

    /// <summary>The Files API id of a server video.</summary>
    public string? FileId { get; set; }

    /// <summary>The id of a client video.</summary>
    public string? VideoId { get; set; }

    /// <summary>Start of the requested segment, in seconds. Only for <c>read</c>.</summary>
    public double? StartSeconds { get; set; }

    /// <summary>End of the requested segment, in seconds. Only for <c>read</c>.</summary>
    public double? EndSeconds { get; set; }

    /// <summary>The requested modalities: <c>frames</c> and <c>audio</c>. Only for <c>read</c>.</summary>
    public IReadOnlyList<string>? Modalities { get; set; }

    /// <summary>Frame options of a <c>read</c> call.</summary>
    public OpenAIVideoFrameOptions? Frames { get; set; }

    /// <summary>Compression of a <c>read</c> call.</summary>
    public double? Compression { get; set; }
}

/// <summary>The metadata of a video.</summary>
public sealed class OpenAIVideoMetadata
{
    /// <summary>Duration in seconds.</summary>
    public double DurationSeconds { get; set; }

    /// <summary>Width in pixels.</summary>
    public double Width { get; set; }

    /// <summary>Height in pixels.</summary>
    public double Height { get; set; }

    /// <summary>Source frames per second. Required in a client <c>metadata</c> result, as upstream requires it. A hosted result can omit it.</summary>
    public double? SourceFps { get; set; }

    /// <summary>Whether the video has an audio track.</summary>
    public bool HasAudio { get; set; }
}

/// <summary>A frame of a <c>read</c> result. Maps to the inline <c>frames</c> element of <c>videoReadOutputSchema</c>; typed here because C# has no inline shapes.</summary>
public sealed class OpenAIVideoFrame
{
    /// <summary>Timestamp of the frame in seconds.</summary>
    public double TimestampSeconds { get; set; }

    /// <summary>URL of the frame image.</summary>
    public string? ImageUrl { get; set; }
}

/// <summary>The audio of a <c>read</c> result. Maps to the inline <c>audio</c> object of <c>videoReadOutputSchema</c>; typed here because C# has no inline shapes.</summary>
public sealed class OpenAIVideoAudio
{
    /// <summary>Start of the audio in seconds.</summary>
    public double StartSeconds { get; set; }

    /// <summary>URL of the audio.</summary>
    public string? AudioUrl { get; set; }
}

/// <summary>
/// The <c>output</c> of a <c>video_read</c> result: a text, the metadata of a video, or the frames and audio of a read.
/// Set <see cref="Text"/>, <see cref="Metadata"/>, or <see cref="Frames"/> and <see cref="Audio"/>.
/// </summary>
[JsonConverter(typeof(OpenAIVideoReadOutputValueConverter))]
public sealed class OpenAIVideoReadOutputValue
{
    /// <summary>A text output.</summary>
    public string? Text { get; set; }

    /// <summary>The metadata output of a <c>metadata</c> result.</summary>
    public OpenAIVideoMetadata? Metadata { get; set; }

    /// <summary>The frames of a <c>read</c> result.</summary>
    public IReadOnlyList<OpenAIVideoFrame>? Frames { get; set; }

    /// <summary>The audio of a <c>read</c> result.</summary>
    public OpenAIVideoAudio? Audio { get; set; }
}

/// <summary>The result of a <c>video_read</c> call. Maps to <c>OpenAIVideoReadOutput</c>.</summary>
public sealed class OpenAIVideoReadOutput
{
    /// <summary><c>metadata</c> or <c>read</c>.</summary>
    public string Type { get; set; } = "";

    /// <summary><c>server</c> or <c>client</c>.</summary>
    public string? Execution { get; set; }

    /// <summary>Status of a <c>read</c> result. Always <c>completed</c>.</summary>
    public string? Status { get; set; }

    /// <summary>The output.</summary>
    public OpenAIVideoReadOutputValue? Output { get; set; }
}

/// <summary>Options of <see cref="OpenAITools.VideoRead"/>. Maps to <c>OpenAIVideoReadArgs</c> and the factory options of <c>videoRead</c>; named like the other <c>*ToolOptions</c> of this port, which also carry <c>execute</c>.</summary>
public sealed class OpenAIVideoReadToolOptions
{
    /// <summary>
    /// Where to read the video source. <c>server</c> (default): OpenAI reads an uploaded Files API video. <c>client</c>: the
    /// model emits <c>metadata</c> and <c>read</c> calls that <see cref="Execute"/> fulfills locally.
    /// </summary>
    public string? Execution { get; set; }

    /// <summary>Fulfills the calls of client execution. Maps to <c>execute</c>.</summary>
    public Func<
        OpenAIVideoReadInput,
        ToolExecutionOptions,
        Task<OpenAIVideoReadOutput>
    >? Execute { get; set; }

    /// <summary>
    /// Like <see cref="Execute"/>, but streams its outputs. <c>streamText</c> emits each one as a preliminary tool result, and the
    /// last one is the final result. When it is set, it is used instead of <see cref="Execute"/>. Maps to an async-iterable
    /// <c>execute</c>.
    /// </summary>
    public Func<
        OpenAIVideoReadInput,
        ToolExecutionOptions,
        IAsyncEnumerable<OpenAIVideoReadOutput>
    >? ExecuteStream { get; set; }

    /// <summary>When true, a call needs approval before it runs. Maps to <c>needsApproval: true</c>. Deprecated upstream: set <see cref="Vercel.AI.GenerateTextOptions.ToolApproval"/> instead.</summary>
    public bool NeedsApproval { get; set; }

    /// <summary>Decides for each call whether it needs approval. Used instead of <see cref="NeedsApproval"/>. Deprecated upstream: set <see cref="Vercel.AI.GenerateTextOptions.ToolApproval"/> instead.</summary>
    public Func<
        OpenAIVideoReadInput,
        ToolNeedsApprovalOptions,
        Task<bool>
    >? NeedsApprovalFunction { get; set; }
}

/// <summary>Writes the <c>output</c> of a <c>video_read</c> result as the string or object that the wire shape has.</summary>
internal sealed class OpenAIVideoReadOutputValueConverter
    : JsonConverter<OpenAIVideoReadOutputValue>
{
    public override OpenAIVideoReadOutputValue? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            return new OpenAIVideoReadOutputValue { Text = reader.GetString() };
        }

        var node = JsonNode.Parse(ref reader);
        if (node is not JsonObject obj)
        {
            return null;
        }

        if (obj.ContainsKey("durationSeconds"))
        {
            return new OpenAIVideoReadOutputValue
            {
                Metadata = obj.Deserialize<OpenAIVideoMetadata>(options),
            };
        }

        return new OpenAIVideoReadOutputValue
        {
            Frames = obj["frames"]?.Deserialize<List<OpenAIVideoFrame>>(options),
            Audio = obj["audio"]?.Deserialize<OpenAIVideoAudio>(options),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        OpenAIVideoReadOutputValue value,
        JsonSerializerOptions options
    )
    {
        if (value.Text != null)
        {
            writer.WriteStringKeepingSurrogates(value.Text);
        }
        else if (value.Metadata != null)
        {
            JsonSerializer.Serialize(writer, value.Metadata, options);
        }
        else
        {
            writer.WriteStartObject();
            if (value.Frames != null)
            {
                writer.WritePropertyName("frames");
                JsonSerializer.Serialize(writer, value.Frames, options);
            }

            if (value.Audio != null)
            {
                writer.WritePropertyName("audio");
                JsonSerializer.Serialize(writer, value.Audio, options);
            }

            writer.WriteEndObject();
        }
    }
}

/// <summary>Schemas of the <c>video_read</c> tool. Maps to <c>tool/video-read.ts</c>.</summary>
internal static class OpenAIVideoRead
{
    private const string Execution = "{\"enum\":[\"server\",\"client\"]}";
    private const string Frames =
        "{\"type\":\"object\",\"properties\":{\"fps\":{\"type\":\"number\"},\"crop\":{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"width\":{\"type\":\"number\"},\"height\":{\"type\":\"number\"}},\"required\":[\"x\",\"y\",\"width\",\"height\"]},\"size\":{\"type\":\"object\",\"properties\":{\"width\":{\"type\":\"number\"},\"height\":{\"type\":\"number\"}},\"required\":[\"width\",\"height\"]}},\"required\":[\"fps\"]}";
    private const string Metadata =
        "{\"type\":\"object\",\"properties\":{\"durationSeconds\":{\"type\":\"number\"},\"width\":{\"type\":\"number\"},\"height\":{\"type\":\"number\"},\"sourceFps\":{\"type\":\"number\"},\"hasAudio\":{\"type\":\"boolean\"}},\"required\":[\"durationSeconds\",\"width\",\"height\",\"sourceFps\",\"hasAudio\"]}";

    /// <summary>The input schema: a <c>metadata</c> or a <c>read</c> call. Maps to <c>videoReadInputSchema</c>.</summary>
    internal static readonly string InputSchema =
        "{\"anyOf\":[{\"type\":\"object\",\"properties\":{\"type\":{\"const\":\"metadata\"},\"execution\":"
        + Execution
        + ",\"fileId\":{\"type\":\"string\"},\"videoId\":{\"type\":\"string\"}},\"required\":[\"type\",\"execution\"]},"
        + "{\"type\":\"object\",\"properties\":{\"type\":{\"const\":\"read\"},\"execution\":"
        + Execution
        + ",\"status\":{\"const\":\"completed\"},\"fileId\":{\"type\":\"string\"},\"videoId\":{\"type\":\"string\"},\"startSeconds\":{\"type\":\"number\"},\"endSeconds\":{\"type\":\"number\"},\"modalities\":{\"type\":\"array\",\"items\":{\"enum\":[\"frames\",\"audio\"]}},\"frames\":"
        + Frames
        + ",\"compression\":{\"type\":\"number\"}},\"required\":[\"type\",\"execution\",\"startSeconds\",\"endSeconds\",\"modalities\"]}]}";

    /// <summary>The output schema. Maps to <c>videoReadOutputSchema</c>.</summary>
    internal static readonly string OutputSchema =
        "{\"anyOf\":[{\"type\":\"object\",\"properties\":{\"type\":{\"const\":\"metadata\"},\"execution\":{\"const\":\"client\"},\"output\":"
        + Metadata
        + "},\"required\":[\"type\",\"output\"]},"
        + "{\"type\":\"object\",\"properties\":{\"type\":{\"const\":\"metadata\"},\"execution\":{\"const\":\"server\"},\"output\":{\"anyOf\":[{\"type\":\"string\"},{\"type\":\"object\",\"properties\":{\"durationSeconds\":{\"type\":\"number\"},\"width\":{\"type\":\"number\"},\"height\":{\"type\":\"number\"},\"sourceFps\":{\"type\":\"number\"},\"hasAudio\":{\"type\":\"boolean\"}},\"required\":[\"durationSeconds\",\"width\",\"height\",\"hasAudio\"]}]}},\"required\":[\"type\",\"execution\",\"output\"]},"
        + "{\"type\":\"object\",\"properties\":{\"type\":{\"const\":\"read\"},\"execution\":"
        + Execution
        + ",\"status\":{\"const\":\"completed\"},\"output\":{\"anyOf\":[{\"type\":\"string\"},{\"type\":\"object\",\"properties\":{\"frames\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"timestampSeconds\":{\"type\":\"number\"},\"imageUrl\":{\"type\":\"string\"}},\"required\":[\"timestampSeconds\"]}},\"audio\":{\"type\":\"object\",\"properties\":{\"startSeconds\":{\"type\":\"number\"},\"audioUrl\":{\"type\":\"string\"}},\"required\":[\"startSeconds\"]}}}]}},\"required\":[\"type\"]}]}";

#pragma warning disable RS0030 // An SDK constant.
    private static readonly JsonNode InputSchemaNode = JsonNode.Parse(InputSchema)!;
    private static readonly JsonNode OutputSchemaNode = JsonNode.Parse(OutputSchema)!;
#pragma warning restore RS0030

    /// <summary>Validates a call input. Maps to <c>videoReadInputSchema</c>.</summary>
    /// <exception cref="Vercel.AI.ProviderUtils.TypeValidationException">The input is not a valid video read input.</exception>
    public static JsonObject ParseInput(string json) =>
        (JsonObject)
#pragma warning disable RS0030 // JSON the SDK wrote.
            JsonStrings.ParseNode(
                JsonParsing.ValidateTypes(SecureJson.Parse(json), InputSchemaNode).GetRawText()
            )!;
#pragma warning restore RS0030

    /// <summary>Validates a result. Maps to <c>videoReadOutputSchema</c>.</summary>
    /// <exception cref="Vercel.AI.ProviderUtils.TypeValidationException">The value is not a valid video read output.</exception>
    public static JsonObject ParseOutput(JsonElement value) =>
        (JsonObject)
#pragma warning disable RS0030 // JSON the SDK wrote.
            JsonStrings.ParseNode(JsonParsing.ValidateTypes(value, OutputSchemaNode).GetRawText())!;
#pragma warning restore RS0030
}
