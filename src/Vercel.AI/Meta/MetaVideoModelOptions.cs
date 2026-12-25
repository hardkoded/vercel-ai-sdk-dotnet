// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Meta;

/// <summary>
/// A reference to an image, a video or an audio clip. Exactly one of the members is set. Maps to
/// <c>MetaVideoImageReference</c>, <c>MetaVideoVideoReference</c> and <c>MetaVideoAudioReference</c>.
/// </summary>
/// <param name="Key">Wire field name: <c>file_id</c>, <c>image_url</c>, <c>video_url</c>, <c>video_id</c> or <c>audio_url</c>.</param>
/// <param name="Value">The id or URL.</param>
public sealed record MetaVideoReference(string Key, string Value)
{
    /// <summary>A file uploaded to Meta. Option key <c>fileId</c>.</summary>
    public static MetaVideoReference FromFileId(string fileId) => new("file_id", fileId);

    /// <summary>An image at a URL. Option key <c>imageUrl</c>.</summary>
    public static MetaVideoReference FromImageUrl(string url) => new("image_url", url);

    /// <summary>A video at a URL. Option key <c>videoUrl</c>.</summary>
    public static MetaVideoReference FromVideoUrl(string url) => new("video_url", url);

    /// <summary>A video that an earlier job generated. Option key <c>videoId</c>.</summary>
    public static MetaVideoReference FromVideoId(string videoId) => new("video_id", videoId);

    /// <summary>An audio clip at a URL. Option key <c>audioUrl</c>.</summary>
    public static MetaVideoReference FromAudioUrl(string url) => new("audio_url", url);

    // Maps Meta's snake_case wire field back to the camelCase option key.
    internal JsonObject ToOption() =>
        new()
        {
            [
                Key switch
                {
                    "file_id" => "fileId",
                    "image_url" => "imageUrl",
                    "video_url" => "videoUrl",
                    "video_id" => "videoId",
                    _ => "audioUrl",
                }
            ] = Value,
        };
}

/// <summary>The <c>meta</c> provider options of a video call. Maps to <c>metaVideoModelOptions</c>.</summary>
public sealed class MetaVideoModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Maps to <c>metaVideoRatios</c>.</summary>
    internal static readonly string[] Ratios = ["16:9", "9:16", "4:3", "3:4", "1:1", "21:9"];

    /// <summary>Maps to <c>metaVideoResolutions</c>.</summary>
    internal static readonly string[] Resolutions = ["720p"];

    private static readonly OptionValidator SafetyIdentifierShape = new(value =>
        value.ValueKind != JsonValueKind.String ? "expected string"
        : value.GetStringValue()!.Length > 64 ? "expected at most 64 character(s)"
        : null
    );

    // Each reference is a strict object that has exactly one of the named keys.
    private static OptionValidator Reference(params string[] keys) =>
        ProviderOptionShape.Union([
            .. keys.Select(name =>
                ProviderOptionShape.ObjectOf(
                    new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                    {
                        [name] = ProviderOptionShape.String(1),
                    },
                    true,
                    name
                )
            ),
        ]);

    private static readonly IReadOnlyDictionary<string, OptionValidator> Shape = new Dictionary<
        string,
        OptionValidator
    >(StringComparer.Ordinal)
    {
        ["referenceImages"] = ProviderOptionShape.ArrayOf(Reference("fileId", "imageUrl")),
        ["referenceVideos"] = ProviderOptionShape.ArrayOf(
            Reference("fileId", "videoUrl", "videoId")
        ),
        ["referenceAudios"] = ProviderOptionShape.ArrayOf(Reference("fileId", "audioUrl")),
        ["previousVideo"] = Reference("fileId", "videoUrl", "videoId"),
        ["ratio"] = ProviderOptionShape.Enum(Ratios),
        ["resolution"] = ProviderOptionShape.Enum(Resolutions),
        ["safetyIdentifier"] = SafetyIdentifierShape,
    };

    /// <summary>Up to 20 reference images, named <c>@Image1</c>, <c>@Image2</c>, ... in the prompt.</summary>
    public IReadOnlyList<MetaVideoReference> ReferenceImages { get; set; } = [];

    /// <summary>Up to 5 reference videos, named <c>@Video1</c>, <c>@Video2</c>, ... in the prompt.</summary>
    public IReadOnlyList<MetaVideoReference> ReferenceVideos { get; set; } = [];

    /// <summary>Up to 5 reference voice or music clips, named <c>@Audio1</c>, <c>@Audio2</c>, ... in the prompt.</summary>
    public IReadOnlyList<MetaVideoReference> ReferenceAudios { get; set; } = [];

    /// <summary>A clip to continue from its final frame.</summary>
    public MetaVideoReference? PreviousVideo { get; set; }

    /// <summary>Output aspect ratio. Takes precedence over the top-level aspect ratio.</summary>
    public string? Ratio { get; set; }

    /// <summary>Output resolution tier. Takes precedence over the top-level resolution.</summary>
    public string? Resolution { get; set; }

    /// <summary>A stable end-user identifier, up to 64 characters, for abuse detection.</summary>
    public string? SafetyIdentifier { get; set; }

    /// <summary>Reads the <c>meta</c> entry of <paramref name="providerOptions"/>. Maps to <c>parseProviderOptions</c> with <c>metaVideoModelOptions</c>.</summary>
    /// <exception cref="InvalidArgumentException">A known option has the wrong type or value.</exception>
    public static MetaVideoModelOptions? Parse(JsonElement? providerOptions)
    {
        if (
            providerOptions is not { ValueKind: JsonValueKind.Object } container
            || !container.TryGetProperty(MetaProvider.ProviderId, out var meta)
            || meta.ValueKind == JsonValueKind.Null
        )
        {
            return null;
        }

        var parsed = ProviderOptionShape.Parse(meta, Shape, false, out var error);
        if (error != null || parsed is not { } values)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                meta,
                "invalid meta provider options: " + error
            );
        }

        return new MetaVideoModelOptions
        {
            ReferenceImages = ReadReferences(values, "referenceImages"),
            ReferenceVideos = ReadReferences(values, "referenceVideos"),
            ReferenceAudios = ReadReferences(values, "referenceAudios"),
            PreviousVideo =
                values.TryGetProperty("previousVideo", out var previous)
                && previous.ValueKind == JsonValueKind.Object
                    ? ReadReference(previous)
                    : null,
            Ratio = ReadString(values, "ratio"),
            Resolution = ReadString(values, "resolution"),
            SafetyIdentifier = ReadString(values, "safetyIdentifier"),
        };
    }

    /// <summary>
    /// Validates the options and builds the <c>meta</c> provider options entry. Options that are not set are omitted.
    /// </summary>
    /// <exception cref="InvalidArgumentException">An option has a value that Meta does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        WriteReferences(json, "referenceImages", ReferenceImages, "file_id", "image_url");
        WriteReferences(
            json,
            "referenceVideos",
            ReferenceVideos,
            "file_id",
            "video_url",
            "video_id"
        );
        WriteReferences(json, "referenceAudios", ReferenceAudios, "file_id", "audio_url");
        if (PreviousVideo is { } previous)
        {
            Check("previousVideo", previous, "file_id", "video_url", "video_id");
            json["previousVideo"] = previous.ToOption();
        }

        if (Ratio is not null)
        {
            json["ratio"] =
                Array.IndexOf(Ratios, Ratio) >= 0 ? Ratio : throw Invalid("ratio", Ratio);
        }

        if (Resolution is not null)
        {
            json["resolution"] =
                Array.IndexOf(Resolutions, Resolution) >= 0
                    ? Resolution
                    : throw Invalid("resolution", Resolution);
        }

        if (SafetyIdentifier is not null)
        {
            json["safetyIdentifier"] =
                SafetyIdentifier.Length <= 64
                    ? SafetyIdentifier
                    : throw Invalid("safetyIdentifier", SafetyIdentifier);
        }

        // The parse path is the one validator of the option shape, so the options that are built here are the ones the model reads.
        var result = new Dictionary<string, JsonElement>
        {
            [MetaProvider.ProviderId] = JsonSerializer.SerializeToElement(json),
        };
        Parse(JsonSerializer.SerializeToElement(result));
        return result;
    }

    private static InvalidArgumentException Invalid(string name, string value) =>
        new(
            "providerOptions.meta." + name,
            value,
            "Invalid meta provider options: " + name + " is not supported."
        );

    private static void Check(string name, MetaVideoReference reference, params string[] keys)
    {
        if (Array.IndexOf(keys, reference.Key) < 0 || string.IsNullOrEmpty(reference.Value))
        {
            throw new InvalidArgumentException(
                "providerOptions.meta." + name,
                reference.Value,
                "Invalid meta provider options: "
                    + name
                    + " does not accept a "
                    + reference.Key
                    + " reference."
            );
        }
    }

    private static void WriteReferences(
        JsonObject json,
        string name,
        IReadOnlyList<MetaVideoReference> references,
        params string[] keys
    )
    {
        if (references.Count == 0)
        {
            return;
        }

        var array = new JsonArray();
        foreach (var reference in references)
        {
            Check(name, reference, keys);
            array.Add(reference.ToOption());
        }

        json[name] = array;
    }

    private static IReadOnlyList<MetaVideoReference> ReadReferences(
        JsonElement values,
        string name
    ) =>
        values.TryGetProperty(name, out var array) && array.ValueKind == JsonValueKind.Array
            ? [.. array.EnumerateArray().Select(ReadReference)]
            : [];

    // Maps the camelCase key of a reference to Meta's snake_case wire field.
    private static MetaVideoReference ReadReference(JsonElement reference)
    {
        var property = reference.EnumerateObject().First();
        var key = property.Name switch
        {
            "fileId" => "file_id",
            "imageUrl" => "image_url",
            "videoUrl" => "video_url",
            "videoId" => "video_id",
            _ => "audio_url",
        };
        return new MetaVideoReference(key, property.Value.GetStringValue()!);
    }

    private static string? ReadString(JsonElement values, string name) =>
        values.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;
}
