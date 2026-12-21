// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Operations;

/// <summary>A part of decision state as the caller passes it. Maps to <c>DecisionStatePart</c>.</summary>
public abstract class DecisionStatePart
{
    private protected DecisionStatePart(string type)
    {
        Type = type;
    }

    /// <summary><c>text</c>, <c>file</c>, or <c>json</c>.</summary>
    public string Type { get; }
}

/// <summary>A text part of decision state.</summary>
public sealed class DecisionTextPart : DecisionStatePart
{
    /// <summary>Creates a text part.</summary>
    public DecisionTextPart(string text)
        : base("text")
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }

    /// <summary>Text.</summary>
    public string Text { get; }

    /// <summary>Provider-specific options for this part.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; init; }
}

/// <summary>A file part of decision state. A URL is downloaded before the model call.</summary>
public sealed class DecisionFilePart : DecisionStatePart
{
    /// <summary>Creates a file part.</summary>
    public DecisionFilePart(string mediaType, FilePartInput data)
        : base("file")
    {
        MediaType = mediaType ?? throw new ArgumentNullException(nameof(mediaType));
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    /// <summary>Media type. A top-level type such as <c>image</c> is resolved to a full type from the data.</summary>
    public string MediaType { get; }

    /// <summary>File data.</summary>
    public FilePartInput Data { get; }

    /// <summary>Optional file name.</summary>
    public string? FileName { get; init; }

    /// <summary>Provider-specific options for this part.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; init; }
}

/// <summary>A JSON part of decision state.</summary>
public sealed class DecisionJsonPart : DecisionStatePart
{
    private static readonly JsonSerializerOptions s_webOptions = new(JsonSerializerDefaults.Web);

    /// <summary>Creates a JSON part. Any JSON value is valid.</summary>
    public DecisionJsonPart(JsonElement value)
        : base("json")
    {
        if (value.ValueKind == JsonValueKind.Undefined)
        {
            throw new ArgumentException("The JSON value must not be undefined.", nameof(value));
        }

        Value = value.Clone();
    }

    /// <summary>The JSON value.</summary>
    public JsonElement Value { get; }

    /// <summary>
    /// Creates a JSON part from an object, such as an anonymous object or a record, serialized with
    /// <paramref name="options"/>. Without options, property names are camelCase (<c>JsonSerializerDefaults.Web</c>).
    /// </summary>
    public static DecisionJsonPart FromObject<T>(T value, JsonSerializerOptions? options = null)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        return new DecisionJsonPart(
            JsonSerializer.SerializeToElement(value, options ?? s_webOptions)
        );
    }
}

/// <summary>A part of decision state as the model receives it. Maps to <c>DecisionModelV4StatePart</c>.</summary>
public abstract class DecisionModelStatePart
{
    private protected DecisionModelStatePart(string type)
    {
        Type = type;
    }

    /// <summary><c>text</c>, <c>file</c>, or <c>json</c>.</summary>
    public string Type { get; }
}

/// <summary>A text part the model receives.</summary>
public sealed class DecisionModelTextPart : DecisionModelStatePart
{
    /// <summary>Creates a text part.</summary>
    public DecisionModelTextPart(string text)
        : base("text")
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }

    /// <summary>Text.</summary>
    public string Text { get; }

    /// <summary>Provider-specific options for this part.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; init; }
}

/// <summary>A file part the model receives. Maps to <c>LanguageModelV4FilePart</c>.</summary>
public sealed class DecisionModelFilePart : DecisionModelStatePart
{
    /// <summary>Creates a file part.</summary>
    public DecisionModelFilePart(string mediaType, LanguageModelFilePart data)
        : base("file")
    {
        MediaType = mediaType ?? throw new ArgumentNullException(nameof(mediaType));
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    /// <summary>Media type. It is a full type after <see cref="DecisionState.PrepareDecisionStateAsync"/>.</summary>
    public string MediaType { get; }

    /// <summary>File data: inline bytes or base64, a URL, a provider reference, or text.</summary>
    public LanguageModelFilePart Data { get; }

    /// <summary>Optional file name.</summary>
    public string? FileName { get; init; }

    /// <summary>Provider-specific options for this part.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; init; }
}

/// <summary>A JSON part the model receives.</summary>
public sealed class DecisionModelJsonPart : DecisionModelStatePart
{
    /// <summary>Creates a JSON part.</summary>
    public DecisionModelJsonPart(JsonElement value)
        : base("json")
    {
        Value = value.Clone();
    }

    /// <summary>The JSON value.</summary>
    public JsonElement Value { get; }
}

/// <summary>
/// Shared state of a decision: text, a JSON object, or ordered parts. Maps to <c>DecisionState</c>.
/// A JSON array is not valid state. Wrap it in an object or in a <see cref="DecisionJsonPart"/>.
/// <see cref="PrepareDecisionStateAsync"/> maps to <c>prepareDecisionState</c>.
/// </summary>
public sealed class DecisionState
{
    private static readonly JsonSerializerOptions s_webOptions = new(JsonSerializerDefaults.Web);

    private DecisionState(string? text, JsonElement? json, IReadOnlyList<DecisionStatePart>? parts)
    {
        Text = text;
        Json = json;
        Parts = parts;
    }

    /// <summary>The text, when the state is a string.</summary>
    public string? Text { get; }

    /// <summary>The JSON object, when the state is an object.</summary>
    public JsonElement? Json { get; }

    /// <summary>The parts, when the state is a list of parts.</summary>
    public IReadOnlyList<DecisionStatePart>? Parts { get; }

    /// <summary>Creates state from text.</summary>
    public static DecisionState From(string text)
    {
        return new DecisionState(text ?? throw new ArgumentNullException(nameof(text)), null, null);
    }

    /// <summary>Creates state from a JSON object. Any other JSON value throws <see cref="InvalidArgumentException"/>.</summary>
    public static DecisionState FromJson(JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidArgumentException(
                "state",
                value.ValueKind == JsonValueKind.Undefined ? null : value.GetRawText(),
                InvalidMessage
            );
        }

        return new DecisionState(null, value.Clone(), null);
    }

    /// <summary>
    /// Creates state from a value that serializes to a JSON object. The value is serialized with web defaults
    /// (a C# property <c>Message</c> becomes <c>message</c>) unless <paramref name="options"/> is given.
    /// A value that serializes to anything but an object throws <see cref="InvalidArgumentException"/>, as in <see cref="FromJson"/>.
    /// </summary>
    public static DecisionState FromObject<T>(T value, JsonSerializerOptions? options = null)
    {
        return FromJson(JsonSerializer.SerializeToElement(value, options ?? s_webOptions));
    }

    /// <summary>Creates state from ordered parts.</summary>
    public static DecisionState From(IReadOnlyList<DecisionStatePart> parts)
    {
        return new DecisionState(
            null,
            null,
            parts ?? throw new ArgumentNullException(nameof(parts))
        );
    }

    /// <summary>Converts text to state.</summary>
    public static implicit operator DecisionState(string text)
    {
        return From(text);
    }

    /// <summary>Converts an array of parts to state.</summary>
    public static implicit operator DecisionState(DecisionStatePart[] parts)
    {
        return From(parts);
    }

    internal const string InvalidMessage =
        "must be a string, JSON object, or array of text, file, or json parts";

    /// <summary>
    /// Turns public state into the list of parts the model receives.
    /// URL files are downloaded with <paramref name="download"/>, which is required for them. Without it a URL file throws
    /// <see cref="DownloadError"/>. Inline bytes, base64 content, and data URLs do not need it.
    /// File media types are resolved to a full type.
    /// </summary>
    public static async Task<IReadOnlyList<DecisionModelStatePart>> PrepareDecisionStateAsync(
        DecisionState state,
        CancellationToken cancellationToken = default,
        Func<IReadOnlyList<DownloadRequestItem>, Task<IReadOnlyList<DownloadResult>>>? download =
            null
    )
    {
        if (state is null)
        {
            throw new ArgumentNullException(nameof(state));
        }

        if (state.Text is { } text)
        {
            return new DecisionModelStatePart[] { new DecisionModelTextPart(text) };
        }

        if (state.Json is { } json)
        {
            return new DecisionModelStatePart[] { new DecisionModelJsonPart(json) };
        }

        var converted = new List<(DecisionStatePart Part, LanguageModelFilePart? File)>(
            state.Parts!.Count
        );
        var requested = new List<DownloadRequestItem>();
        foreach (var part in state.Parts)
        {
            if (part is DecisionFilePart filePart)
            {
                var file = FileParts.ConvertToLanguageModelV4FilePart(filePart.Data);
                if (file.DataType == "url")
                {
                    requested.Add(
                        new DownloadRequestItem(file.Url!, false)
                        {
                            AbortSignal = cancellationToken,
                        }
                    );
                }

                converted.Add((part, file));
            }
            else
            {
                converted.Add((part, null));
            }
        }

        IReadOnlyList<DownloadResult> downloads = Array.Empty<DownloadResult>();
        if (requested.Count > 0)
        {
            // Do not silently fetch URL state through the runtime's default transport.
            // URL and literal-IP validation alone cannot protect against private DNS answers.
            if (download is null)
            {
                throw new DownloadError(
                    requested[0].Url.ToString(),
                    "URL file state requires Download. For untrusted URLs, use Download.CreateDownload(fetch: ...) with a transport that validates DNS at connection time."
                );
            }

            downloads = await download(requested).ConfigureAwait(false);
            if (
                downloads is null
                || downloads.Count != requested.Count
                || downloads.Any(item => item is null)
            )
            {
                throw new DownloadError(
                    requested[0].Url.ToString(),
                    "The download function must return one result for every requested URL."
                );
            }
        }

        var prepared = new List<DecisionModelStatePart>(converted.Count);
        var next = 0;
        foreach (var (part, file) in converted)
        {
            switch (part)
            {
                case DecisionTextPart textPart:
                    prepared.Add(
                        new DecisionModelTextPart(textPart.Text)
                        {
                            ProviderOptions = textPart.ProviderOptions,
                        }
                    );
                    break;
                case DecisionJsonPart jsonPart:
                    prepared.Add(new DecisionModelJsonPart(jsonPart.Value));
                    break;
                case DecisionFilePart filePart:
                    prepared.Add(
                        ConvertFile(
                            filePart,
                            file!,
                            file!.DataType == "url" ? downloads[next++] : null
                        )
                    );
                    break;
                default:
                    throw new InvalidArgumentException("state", part, InvalidMessage);
            }
        }

        return prepared;
    }

    private static DecisionModelFilePart ConvertFile(
        DecisionFilePart part,
        LanguageModelFilePart converted,
        DownloadResult? downloaded
    )
    {
        var mediaType = converted.MediaType ?? part.MediaType;
        LanguageModelFilePart data;
        switch (converted.DataType)
        {
            case "data":
                mediaType = MediaTypes.ResolveFullMediaType(
                    new LanguageModelFilePart("data", mediaType)
                    {
                        Bytes = converted.Bytes,
                        Base64 = converted.Base64,
                    }
                );
                data = new LanguageModelFilePart("data", mediaType)
                {
                    Bytes = converted.Bytes,
                    Base64 = converted.Bytes == null ? converted.Base64 ?? string.Empty : null,
                };
                break;
            case "url":
                var contentType = downloaded!.MediaType?.Split(';')[0].Trim();
                if (
                    !MediaTypes.IsFullMediaType(mediaType)
                    && contentType != null
                    && MediaTypes.IsFullMediaType(contentType)
                    && MediaTypes.GetTopLevelMediaType(contentType) == mediaType
                )
                {
                    mediaType = contentType;
                }

                mediaType = MediaTypes.ResolveFullMediaType(mediaType, downloaded.Data);
                data = new LanguageModelFilePart("data", mediaType) { Bytes = downloaded.Data };
                break;
            case "reference":
                data = new LanguageModelFilePart("reference", null)
                {
                    Reference = converted.Reference,
                };
                break;
            default:
                data = new LanguageModelFilePart("text", null) { Text = converted.Text };
                break;
        }

        return new DecisionModelFilePart(mediaType, data)
        {
            FileName = part.FileName,
            ProviderOptions = part.ProviderOptions,
        };
    }
}
