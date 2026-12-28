// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.ProviderUtils;

/// <summary>
/// The client's session start frame. Maps to <c>SpeechStreamStartFrame</c>. Optional keys are omitted when null.
/// </summary>
public sealed class SpeechStreamStartFrame
{
    /// <summary>Creates a start frame.</summary>
    public SpeechStreamStartFrame(
        string? voice = null,
        SpeechAudioFormat? outputFormat = null,
        string? instructions = null,
        double? speed = null,
        string? language = null,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null,
        bool? includeRawChunks = null
    )
    {
        Voice = voice;
        OutputFormat = outputFormat;
        Instructions = instructions;
        Speed = speed;
        Language = language;
        ProviderOptions = providerOptions;
        ProviderOptionsElement = OperationJson.ToElement(providerOptions);
        IncludeRawChunks = includeRawChunks;
    }

    /// <summary>Always <see cref="SpeechStreamEnvelope.SpeechStreamStartFrameType"/>.</summary>
    public string Type => SpeechStreamEnvelope.SpeechStreamStartFrameType;

    /// <summary>Voice to use. Provider-specific.</summary>
    public string? Voice { get; }

    /// <summary>Desired format of the output audio chunks. The provider default applies when null.</summary>
    public SpeechAudioFormat? OutputFormat { get; }

    /// <summary>Speaking instructions.</summary>
    public string? Instructions { get; }

    /// <summary>Playback speed.</summary>
    public double? Speed { get; }

    /// <summary>ISO 639-1 language code or <c>auto</c>.</summary>
    public string? Language { get; }

    /// <summary>Provider-specific options, passed through verbatim.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; }

    internal JsonElement? ProviderOptionsElement { get; }

    /// <summary>When true, the server should include <c>raw</c> parts in the stream.</summary>
    public bool? IncludeRawChunks { get; }

    /// <summary>Serializes the frame. Optional keys are omitted when null.</summary>
    public string ToJson()
    {
        var frame = new JsonObject { ["type"] = Type };
        if (Voice is { } voice)
        {
            frame["voice"] = JsonStrings.Node(voice);
        }

        if (OutputFormat is { } format)
        {
            var formatNode = new JsonObject { ["type"] = JsonStrings.Node(format.Type) };
            if (format.Rate is { } rate)
            {
                formatNode["rate"] = rate;
            }

            frame["outputFormat"] = formatNode;
        }

        if (Instructions is { } instructions)
        {
            frame["instructions"] = JsonStrings.Node(instructions);
        }

        if (Speed is { } speed)
        {
            frame["speed"] = speed;
        }

        if (Language is { } language)
        {
            frame["language"] = JsonStrings.Node(language);
        }

        if (ProviderOptionsElement is { } options)
        {
            frame["providerOptions"] = options.ToNode();
        }

        if (IncludeRawChunks is { } include)
        {
            frame["includeRawChunks"] = include;
        }

        return frame.StringifyJson();
    }
}

/// <summary>Server-side classification of a client text frame. Maps to <c>SpeechStreamClientFrame</c>.</summary>
public sealed class SpeechStreamClientFrame
{
    internal SpeechStreamClientFrame(
        string type,
        SpeechStreamStartFrame? frame = null,
        string? delta = null,
        string? voice = null,
        IReadOnlyDictionary<string, JsonElement>? providerOptions = null,
        string? message = null
    )
    {
        Type = type;
        Frame = frame;
        Delta = delta;
        Voice = voice;
        ProviderOptions = providerOptions;
        ProviderOptionsElement = OperationJson.ToElement(providerOptions);
        Message = message;
    }

    /// <summary><c>start</c>, <c>text-delta</c>, <c>text-done</c>, <c>invalid</c> (malformed JSON or a recognized frame with an invalid shape), or <c>unknown</c> (ignore for forward compatibility).</summary>
    public string Type { get; }

    /// <summary>The start frame, when <see cref="Type"/> is <c>start</c>.</summary>
    public SpeechStreamStartFrame? Frame { get; }

    /// <summary>The text delta, when <see cref="Type"/> is <c>text-delta</c>.</summary>
    public string? Delta { get; }

    /// <summary>Voice that speaks the delta, when <see cref="Type"/> is <c>text-delta</c> and the frame carries one.</summary>
    public string? Voice { get; }

    /// <summary>Provider-specific options for the delta, when <see cref="Type"/> is <c>text-delta</c> and the frame carries any.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; }

    internal JsonElement? ProviderOptionsElement { get; }

    /// <summary>Why the frame is invalid, when <see cref="Type"/> is <c>invalid</c>.</summary>
    public string? Message { get; }
}

/// <summary>
/// Experimental speech-stream WebSocket envelope (v1): the standard serialization of the streaming speech model
/// <c>doStream</c> over a WebSocket. Maps to <c>speech-stream-envelope.ts</c>.
/// </summary>
/// <remarks>
/// Envelope rules:
/// 1. The client sends exactly one <c>speech-stream.start</c> text frame first.
/// 2. Input text rides <c>speech-stream.text-delta</c> text frames, in order. A frame may carry its text part's
/// <c>voice</c> and <c>providerOptions</c>. A long part may span several frames: <c>voice</c> is repeated on each, and
/// <c>providerOptions</c> appear on the first only, so they must describe an event at the start of the part (e.g. a turn
/// break), not a setting. An empty <c>delta</c> is valid and carries only part metadata; it does not end the input.
/// 3. The client signals the end of the input text with the <c>speech-stream.text-done</c> text frame; a plain close
/// without it is an abort.
/// 4. Every server-to-client text frame is one JSON-serialized speech stream part (flattened, no wrapper). <c>audio</c>
/// payloads are base64 strings. <c>Date</c> values (<c>response-metadata.timestamp</c>) serialize to ISO 8601 strings and
/// are revived by <c>parseSpeechStreamPart</c>. <c>Error</c> payloads in <c>error</c> parts serialize as
/// <c>{ name, message }</c>; servers may instead send <c>{ type, message }</c>, where <c>type</c> names an error class the
/// client can map to a typed error (e.g. <c>invalid_request_error</c>).
/// 5. The server closes with code 1000 after the <c>finish</c> part. Over this envelope an <c>error</c> part is terminal:
/// the server sends it on failure and then closes non-1000. A close without a prior <c>finish</c> is an error.
/// 6. Unknown frame and part types are ignored in both directions (forward compatibility).
/// 7. Servers may enforce a maximum frame size (the AI Gateway rejects frames over 256 KiB); clients should keep
/// text-delta frames under 64 KiB.
/// 8. Connection establishment (URL, auth) is transport-specific and out of scope.
/// The envelope validates frame shape only; server policy layers on top. Both parsers reject frames carrying
/// <c>__proto__</c> / <c>constructor.prototype</c> keys.
/// </remarks>
public static class SpeechStreamEnvelope
{
    /// <summary>Type of the first client text frame. Maps to <c>SPEECH_STREAM_START_FRAME_TYPE</c>.</summary>
    public const string SpeechStreamStartFrameType = "speech-stream.start";

    /// <summary>Type of the client text frame that carries one input text delta. Maps to <c>SPEECH_STREAM_TEXT_DELTA_FRAME_TYPE</c>.</summary>
    public const string SpeechStreamTextDeltaFrameType = "speech-stream.text-delta";

    /// <summary>Type of the client text frame that signals the end of the input text. Maps to <c>SPEECH_STREAM_TEXT_DONE_FRAME_TYPE</c>.</summary>
    public const string SpeechStreamTextDoneFrameType = "speech-stream.text-done";

    // Upstream validates these fields in this order, so the first invalid one is the one reported.
    private static readonly (
        string Field,
        JsonValueKind Kind,
        string TypeName
    )[] OptionalStartFrameFields =
    {
        ("instructions", JsonValueKind.String, "string"),
        ("language", JsonValueKind.String, "string"),
        ("speed", JsonValueKind.Number, "number"),
        ("voice", JsonValueKind.String, "string"),
        ("includeRawChunks", JsonValueKind.True, "boolean"),
    };

    /// <summary>
    /// Server-side: parses a client text frame. Validates envelope shape only and rejects prototype-pollution
    /// payloads. Never throws. Maps to <c>parseSpeechStreamClientFrame</c>.
    /// </summary>
    public static SpeechStreamClientFrame ParseSpeechStreamClientFrame(string text)
    {
        JsonElement frame;
        try
        {
            frame = SecureJson.ParseEnvelope(text);
        }
        catch (JsonException)
        {
            return new SpeechStreamClientFrame("invalid", message: "malformed JSON");
        }

        if (frame.ValueKind != JsonValueKind.Object)
        {
            return new SpeechStreamClientFrame("invalid", message: "frame must be a JSON object");
        }

        if (!frame.TryGetProperty("type", out var type) || type.ValueKind != JsonValueKind.String)
        {
            return new SpeechStreamClientFrame("invalid", message: "frame type must be a string");
        }

        switch (type.GetStringValue())
        {
            case SpeechStreamStartFrameType:
            {
                foreach (var (field, kind, typeName) in OptionalStartFrameFields)
                {
                    if (frame.TryGetProperty(field, out var value) && !MatchesKind(value, kind))
                    {
                        return new SpeechStreamClientFrame(
                            "invalid",
                            message: $"{field} must be a {typeName} when present"
                        );
                    }
                }

                if (frame.TryGetProperty("outputFormat", out var outputFormat))
                {
                    if (!TryParseAudioFormat(outputFormat, out _))
                    {
                        return new SpeechStreamClientFrame(
                            "invalid",
                            message: "outputFormat must be an audio format object ({ type, rate? }) when present"
                        );
                    }
                }

                JsonElement? providerOptions = null;
                if (frame.TryGetProperty("providerOptions", out var options))
                {
                    if (!IsProviderOptions(options))
                    {
                        return new SpeechStreamClientFrame(
                            "invalid",
                            message: "providerOptions must be an object of provider objects when present"
                        );
                    }

                    providerOptions = options.Clone();
                }

                // Only known keys are passed on, so servers never see client extras.
                TryParseAudioFormat(
                    frame.TryGetProperty("outputFormat", out var formatValue)
                        ? formatValue
                        : default,
                    out var parsedFormat
                );
                return new SpeechStreamClientFrame(
                    "start",
                    new SpeechStreamStartFrame(
                        voice: GetString(frame, "voice"),
                        outputFormat: parsedFormat,
                        instructions: GetString(frame, "instructions"),
                        speed: GetNumber(frame, "speed"),
                        language: GetString(frame, "language"),
                        providerOptions: OperationJson.ToDictionary(providerOptions),
                        includeRawChunks: frame.TryGetProperty("includeRawChunks", out var include)
                            ? include.GetBoolean()
                            : null
                    )
                );
            }
            case SpeechStreamTextDeltaFrameType:
            {
                if (GetString(frame, "delta") is not { } delta)
                {
                    return new SpeechStreamClientFrame(
                        "invalid",
                        message: "text-delta frame must have a string delta"
                    );
                }

                if (
                    frame.TryGetProperty("voice", out var voiceValue)
                    && voiceValue.ValueKind != JsonValueKind.String
                )
                {
                    return new SpeechStreamClientFrame(
                        "invalid",
                        message: "text-delta voice must be a string when present"
                    );
                }

                JsonElement? providerOptions = null;
                if (frame.TryGetProperty("providerOptions", out var options))
                {
                    if (!IsProviderOptions(options))
                    {
                        return new SpeechStreamClientFrame(
                            "invalid",
                            message: "text-delta providerOptions must be an object of provider objects when present"
                        );
                    }

                    providerOptions = options.Clone();
                }

                return new SpeechStreamClientFrame(
                    "text-delta",
                    delta: delta,
                    voice: GetString(frame, "voice"),
                    providerOptions: OperationJson.ToDictionary(providerOptions)
                );
            }
            case SpeechStreamTextDoneFrameType:
                return new SpeechStreamClientFrame("text-done");
            default:
                return new SpeechStreamClientFrame("unknown");
        }
    }

    /// <summary>
    /// Server-side: serializes a speech stream part as one text frame. Binary audio is base64-encoded and <c>Error</c>
    /// payloads serialize as <c>{ name, message }</c>. Returns null for payloads that are not JSON-serializable and for
    /// a part type the envelope does not carry; callers drop the frame. Maps to <c>serializeSpeechStreamPart</c>.
    /// </summary>
    public static string? SerializeSpeechStreamPart(SpeechModelStreamPart part)
    {
        part = part ?? throw new ArgumentNullException(nameof(part));
        try
        {
            var frame = new JsonObject { ["type"] = part.Type };
            switch (part.Type)
            {
                case "stream-start":
                    frame["warnings"] = new JsonArray(
                        (part.Warnings ?? Array.Empty<OperationWarning>())
                            .Select(WarningToJson)
                            .ToArray()
                    );
                    break;
                case "audio":
                    SetIf(frame, "id", part.Id);
                    frame["audio"] = part.Audio is { } audio
                        ? Convert.ToBase64String(audio)
                        : part.AudioBase64;
                    frame["audioFormat"] = part.AudioFormat is { } audioFormat
                        ? AudioFormatToJson(audioFormat)
                        : null;
                    SetMetadata(frame, part.ProviderMetadata);
                    break;
                case "finish":
                    if (part.Usage is { } usage)
                    {
                        var usageNode = new JsonObject();
                        SetIf(usageNode, "inputCharacters", usage.InputCharacters);
                        SetIf(usageNode, "inputTokens", usage.InputTokens);
                        SetIf(usageNode, "outputTokens", usage.OutputTokens);
                        if (usage.Raw is { } rawUsage)
                        {
                            usageNode["raw"] = rawUsage.ToNode();
                        }

                        frame["usage"] = usageNode;
                    }

                    SetMetadata(frame, part.ProviderMetadata);
                    break;
                case "response-metadata":
                    if (part.Timestamp is { } timestamp)
                    {
                        frame["timestamp"] = timestamp
                            .ToUniversalTime()
                            .ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
                    }

                    SetIf(frame, "modelId", part.ModelId);
                    if (part.Headers is { } headers)
                    {
                        var headersNode = new JsonObject();
                        foreach (var pair in headers)
                        {
                            headersNode[pair.Key] = JsonStrings.Node(pair.Value);
                        }

                        frame["headers"] = headersNode;
                    }

                    if (part.Body is { } body)
                    {
                        frame["body"] = body.ToNode();
                    }

                    break;
                case "raw":
                    frame["rawValue"] = part.RawValue is { } raw ? raw.ToNode() : null;
                    break;
                case "error":
                    // `Error` properties are not serializable as-is, so they travel as { name, message }.
                    frame["error"] = new JsonObject
                    {
                        ["name"] =
                            part.Error is null || part.Error.GetType() == typeof(Exception)
                                ? "Error"
                                : part.Error.GetType().Name,
                        ["message"] = JsonStrings.Node(part.Error?.Message ?? string.Empty),
                    };
                    break;
                default:
                    return null;
            }

            return frame.StringifyJson();
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// Client-side: parses a server text frame into a speech stream part. Returns null for malformed or unsafe
    /// (prototype-polluting) JSON, unknown part types, and known part types whose fields are missing or mistyped.
    /// Revives <c>response-metadata.timestamp</c> to a date. Maps to <c>parseSpeechStreamPart</c>.
    /// </summary>
    public static SpeechModelStreamPart? ParseSpeechStreamPart(string text)
    {
        JsonElement part;
        try
        {
            part = SecureJson.ParseEnvelope(text);
        }
        catch (JsonException)
        {
            return null;
        }

        if (part.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        var result = new SpeechModelStreamPart { Type = GetString(part, "type") ?? string.Empty };
        switch (result.Type)
        {
            case "stream-start":
            {
                if (
                    !part.TryGetProperty("warnings", out var warnings)
                    || warnings.ValueKind != JsonValueKind.Array
                )
                {
                    return null;
                }

                // Unknown warning types are dropped (forward compatibility); a known type with a malformed shape
                // invalidates the part.
                var kept = new List<OperationWarning>();
                foreach (var warning in warnings.EnumerateArray())
                {
                    if (IsUnknownWarningType(warning))
                    {
                        continue;
                    }

                    if (!TryParseWarning(warning, out var parsed))
                    {
                        return null;
                    }

                    kept.Add(parsed);
                }

                result.Warnings = kept;
                return result;
            }
            case "audio":
            {
                if (
                    GetString(part, "audio") is not { } audio
                    || !part.TryGetProperty("audioFormat", out var audioFormatValue)
                    || !TryParseAudioFormat(audioFormatValue, out var audioFormat)
                    || !IsOptional(part, "id", JsonValueKind.String)
                    || !IsOptional(part, "providerMetadata", JsonValueKind.Object)
                )
                {
                    return null;
                }

                result.AudioBase64 = audio;
                result.AudioFormat = audioFormat;
                result.Id = GetString(part, "id");
                SetMetadata(result, part);
                return result;
            }
            case "finish":
            {
                if (
                    !IsOptionalUsage(part)
                    || !IsOptional(part, "providerMetadata", JsonValueKind.Object)
                )
                {
                    return null;
                }

                if (part.TryGetProperty("usage", out var usageValue))
                {
                    var usage = new SpeechStreamUsage
                    {
                        InputCharacters = GetCount(usageValue, "inputCharacters"),
                        InputTokens = GetCount(usageValue, "inputTokens"),
                        OutputTokens = GetCount(usageValue, "outputTokens"),
                    };
                    if (usageValue.TryGetProperty("raw", out var rawUsage))
                    {
                        usage.Raw = rawUsage.Clone();
                    }

                    result.Usage = usage;
                }

                SetMetadata(result, part);
                return result;
            }
            case "response-metadata":
            {
                if (
                    !IsOptional(part, "modelId", JsonValueKind.String)
                    || !IsOptional(part, "headers", JsonValueKind.Object)
                )
                {
                    return null;
                }

                result.ModelId = GetString(part, "modelId");
                if (part.TryGetProperty("headers", out var headers))
                {
                    var map = new Dictionary<string, string>();
                    foreach (var header in headers.EnumerateObject())
                    {
                        map[header.Name] =
                            header.Value.ValueKind == JsonValueKind.String
                                ? header.Value.GetStringValue()!
                                : header.Value.GetRawText();
                    }

                    result.Headers = map;
                }

                if (part.TryGetProperty("body", out var body))
                {
                    result.Body = body.Clone();
                }

                // Envelope rule 4: timestamps ride as ISO 8601 strings.
                if (
                    !part.TryGetProperty("timestamp", out var timestamp)
                    || timestamp.ValueKind == JsonValueKind.Null
                )
                {
                    return result;
                }

                if (
                    timestamp.ValueKind != JsonValueKind.String
                    || !DateTimeOffset.TryParse(
                        timestamp.GetStringValue(),
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.AssumeUniversal,
                        out var revived
                    )
                )
                {
                    return null;
                }

                result.Timestamp = revived.UtcDateTime;
                return result;
            }
            case "raw":
                if (!part.TryGetProperty("rawValue", out var rawValue))
                {
                    return null;
                }

                result.RawValue = rawValue.Clone();
                return result;
            case "error":
            {
                if (!part.TryGetProperty("error", out var error))
                {
                    return null;
                }

                result.Error = new AiSdkException(DescribeError(error));
                return result;
            }
            default:
                return null;
        }
    }

    private static bool MatchesKind(JsonElement value, JsonValueKind kind)
    {
        // `includeRawChunks: 'boolean'` is the only non-JsonValueKind entry in upstream's field map.
        return kind == JsonValueKind.True
            ? value.ValueKind is JsonValueKind.True or JsonValueKind.False
            : value.ValueKind == kind;
    }

    private static bool TryParseAudioFormat(JsonElement value, out SpeechAudioFormat? format)
    {
        format = null;
        if (
            value.ValueKind != JsonValueKind.Object
            || GetString(value, "type") is not { } type
            || type.Length == 0
        )
        {
            return false;
        }

        int? rate = null;
        if (value.TryGetProperty("rate", out var rateValue))
        {
            if (rateValue.ValueKind != JsonValueKind.Number)
            {
                return false;
            }

            var number = rateValue.GetDouble();
            if (double.IsNaN(number) || double.IsInfinity(number) || number <= 0)
            {
                return false;
            }

            rate = GetInt(value, "rate");
        }

        format = new SpeechAudioFormat(type, rate);
        return true;
    }

    private static JsonObject AudioFormatToJson(SpeechAudioFormat format)
    {
        var node = new JsonObject { ["type"] = JsonStrings.Node(format.Type) };
        if (format.Rate is { } rate)
        {
            node["rate"] = rate;
        }

        return node;
    }

    private static bool IsProviderOptions(JsonElement value)
    {
        return value.ValueKind == JsonValueKind.Object
            && value
                .EnumerateObject()
                .All(option => option.Value.ValueKind == JsonValueKind.Object);
    }

    private static bool IsOptionalUsage(JsonElement part)
    {
        return !part.TryGetProperty("usage", out var usage) || IsUsage(usage);
    }

    private static bool IsUsage(JsonElement value)
    {
        return value.ValueKind == JsonValueKind.Object
            && IsOptional(value, "inputCharacters", JsonValueKind.Number)
            && IsOptional(value, "inputTokens", JsonValueKind.Number)
            && IsOptional(value, "outputTokens", JsonValueKind.Number);
    }

    private static readonly string[] KnownWarningTypes =
    {
        "compatibility",
        "deprecated",
        "other",
        "unsupported",
    };

    private static bool IsUnknownWarningType(JsonElement value)
    {
        return value.ValueKind == JsonValueKind.Object
            && GetString(value, "type") is { } type
            && !KnownWarningTypes.Contains(type);
    }

    private static bool TryParseWarning(JsonElement value, out OperationWarning warning)
    {
        warning = null!;
        if (value.ValueKind != JsonValueKind.Object)
        {
            return false;
        }

        switch (GetString(value, "type"))
        {
            case "compatibility":
            case "unsupported":
                if (
                    GetString(value, "feature") is not { } feature
                    || !IsOptional(value, "details", JsonValueKind.String)
                )
                {
                    return false;
                }

                break;
            case "deprecated":
                if (GetString(value, "setting") is null || GetString(value, "message") is null)
                {
                    return false;
                }

                break;
            case "other":
                if (GetString(value, "message") is null)
                {
                    return false;
                }

                break;
            default:
                return false;
        }

        warning = new OperationWarning(
            GetString(value, "type")!,
            message: GetString(value, "message"),
            feature: GetString(value, "feature"),
            details: GetString(value, "details"),
            setting: GetString(value, "setting")
        );
        return true;
    }

    private static string DescribeError(JsonElement error)
    {
        if (error.ValueKind == JsonValueKind.Object && GetString(error, "message") is { } message)
        {
            return message;
        }

        return error.ValueKind == JsonValueKind.String
            ? error.GetStringValue()!
            : error.GetRawText();
    }

    private static void SetMetadata(SpeechModelStreamPart result, JsonElement part)
    {
        if (
            part.TryGetProperty("providerMetadata", out var metadata)
            && metadata.ValueKind == JsonValueKind.Object
        )
        {
            result.ProviderMetadata = metadata.Clone();
        }
    }

    private static void SetMetadata(JsonObject frame, JsonElement? metadata)
    {
        if (metadata is { } value)
        {
            frame["providerMetadata"] = value.ToNode();
        }
    }

    private static string? GetString(JsonElement value, string name)
    {
        return
            value.TryGetProperty(name, out var property)
            && property.ValueKind == JsonValueKind.String
            ? property.GetStringValue()
            : null;
    }

    private static double? GetNumber(JsonElement value, string name)
    {
        return
            value.TryGetProperty(name, out var property)
            && property.ValueKind == JsonValueKind.Number
            ? property.GetDouble()
            : null;
    }

    // A number that is not a 32-bit integer is dropped rather than wrapped or truncated.
    private static int? GetInt(JsonElement value, string name)
    {
        if (
            !value.TryGetProperty(name, out var property)
            || property.ValueKind != JsonValueKind.Number
        )
        {
            return null;
        }

        // Integer-valued numbers written as 1.0 or 3e0 count; fractional and out-of-range values do not.
        var number = property.GetDouble();
        return number == Math.Floor(number) && number >= int.MinValue && number <= int.MaxValue
            ? (int)number
            : null;
    }

    private static double? GetCount(JsonElement value, string name)
    {
        if (
            !value.TryGetProperty(name, out var property)
            || property.ValueKind != JsonValueKind.Number
        )
        {
            return null;
        }

        // Integer-valued numbers written as 1.0 or 3e0 count; fractional and out-of-range values do not.
        var number = property.GetDouble();
        return number == Math.Floor(number) && number >= int.MinValue && number <= int.MaxValue
            ? (int)number
            : null;
    }

    // An absent property is valid. Upstream treats `undefined` as absent, and JSON has no `undefined`, so null counts as mistyped.
    private static bool IsOptional(JsonElement value, string name, JsonValueKind kind)
    {
        return !value.TryGetProperty(name, out var property) || property.ValueKind == kind;
    }

    private static JsonNode WarningToJson(OperationWarning warning)
    {
        var node = new JsonObject { ["type"] = JsonStrings.Node(warning.Type) };
        SetIf(node, "message", warning.Message);
        SetIf(node, "feature", warning.Feature);
        SetIf(node, "details", warning.Details);
        SetIf(node, "setting", warning.Setting);
        return node;
    }

    private static void SetIf(JsonObject frame, string name, string? value)
    {
        if (value is not null)
        {
            frame[name] = JsonStrings.Node(value);
        }
    }

    private static void SetIf(JsonObject frame, string name, double? value)
    {
        if (value is { } number)
        {
            frame[name] = number;
        }
    }
}
