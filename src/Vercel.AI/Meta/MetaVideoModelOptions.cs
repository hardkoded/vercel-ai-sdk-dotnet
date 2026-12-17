// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Meta;

/// <summary>
/// A reference to an image, a video or an audio clip. Exactly one of the members is set. Maps to
/// <c>MetaVideoImageReference</c>, <c>MetaVideoVideoReference</c> and <c>MetaVideoAudioReference</c>.
/// </summary>
/// <param name="Key">Wire field name: <c>file_id</c>, <c>image_url</c>, <c>video_url</c>, <c>video_id</c> or <c>audio_url</c>.</param>
/// <param name="Value">The id or URL.</param>
internal sealed record MetaVideoReference(string Key, string Value);

/// <summary>The <c>meta</c> provider options of a video call. Maps to <c>metaVideoModelOptions</c>.</summary>
internal sealed class MetaVideoModelOptions
{
    /// <summary>Maps to <c>metaVideoRatios</c>.</summary>
    internal static readonly string[] Ratios = ["16:9", "9:16", "4:3", "3:4", "1:1", "21:9"];

    /// <summary>Maps to <c>metaVideoResolutions</c>.</summary>
    internal static readonly string[] Resolutions = ["720p"];

    private static readonly OptionValidator SafetyIdentifierShape = new(value =>
        value.ValueKind != JsonValueKind.String ? "expected string"
        : value.GetString()!.Length > 64 ? "expected at most 64 character(s)"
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
    public IReadOnlyList<MetaVideoReference> ReferenceImages { get; private set; } = [];

    /// <summary>Up to 5 reference videos, named <c>@Video1</c>, <c>@Video2</c>, ... in the prompt.</summary>
    public IReadOnlyList<MetaVideoReference> ReferenceVideos { get; private set; } = [];

    /// <summary>Up to 5 reference voice or music clips, named <c>@Audio1</c>, <c>@Audio2</c>, ... in the prompt.</summary>
    public IReadOnlyList<MetaVideoReference> ReferenceAudios { get; private set; } = [];

    /// <summary>A clip to continue from its final frame.</summary>
    public MetaVideoReference? PreviousVideo { get; private set; }

    /// <summary>Output aspect ratio. Takes precedence over the top-level aspect ratio.</summary>
    public string? Ratio { get; private set; }

    /// <summary>Output resolution tier. Takes precedence over the top-level resolution.</summary>
    public string? Resolution { get; private set; }

    /// <summary>A stable end-user identifier, up to 64 characters, for abuse detection.</summary>
    public string? SafetyIdentifierValue { get; private set; }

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
            SafetyIdentifierValue = ReadString(values, "safetyIdentifier"),
        };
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
        return new MetaVideoReference(key, property.Value.GetString()!);
    }

    private static string? ReadString(JsonElement values, string name) =>
        values.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
}
