// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.HeyGen;

/// <summary>How a HeyGen video is generated. Maps to the <c>mode</c> enum. When it is not set, it is inferred from the image and references.</summary>
public enum HeyGenVideoMode
{
    /// <summary><c>text_to_video</c>.</summary>
    TextToVideo,

    /// <summary><c>image_to_video</c>.</summary>
    ImageToVideo,

    /// <summary><c>reference_to_video</c>.</summary>
    ReferenceToVideo,
}

/// <summary>Output size class of a HeyGen video. Maps to the <c>resolution</c> enum.</summary>
public enum HeyGenVideoResolution
{
    /// <summary><c>480p</c>.</summary>
    P480,

    /// <summary><c>768p</c>.</summary>
    P768,

    /// <summary><c>1080p</c>.</summary>
    P1080,

    /// <summary><c>2k</c>.</summary>
    K2,
}

/// <summary>How HeyGen enhances the prompt. Maps to the <c>promptEnhancement</c> enum.</summary>
public enum HeyGenPromptEnhancement
{
    /// <summary><c>turbo</c>.</summary>
    Turbo,

    /// <summary><c>quality</c>. The default.</summary>
    Quality,

    /// <summary><c>ultraquality</c>.</summary>
    Ultraquality,

    /// <summary><c>disabled</c>: keeps the original prompt.</summary>
    Disabled,
}

/// <summary>An image, video or audio input of a HeyGen video. Maps to <c>HeyGenVideoAsset</c>.</summary>
public sealed class HeyGenVideoAsset
{
    private HeyGenVideoAsset() { }

    /// <summary>The kind of asset: <c>url</c>, <c>asset_id</c> or <c>base64</c>.</summary>
    internal string Type { get; private init; } = "url";

    /// <summary>The HTTPS URL of a URL asset.</summary>
    public string? Url { get; private init; }

    /// <summary>The id of an existing HeyGen asset.</summary>
    public string? AssetId { get; private init; }

    /// <summary>The media type of a base64 asset.</summary>
    public string? MediaType { get; private init; }

    /// <summary>The base64 data of a base64 asset.</summary>
    public string? Data { get; private init; }

    /// <summary>An asset at an HTTPS URL.</summary>
    public static HeyGenVideoAsset FromUrl(string url) => new() { Type = "url", Url = url };

    /// <summary>An existing HeyGen asset.</summary>
    public static HeyGenVideoAsset FromAssetId(string assetId) =>
        new() { Type = "asset_id", AssetId = assetId };

    /// <summary>An asset given as base64 data.</summary>
    public static HeyGenVideoAsset FromBase64(string mediaType, string data) =>
        new()
        {
            Type = "base64",
            MediaType = mediaType,
            Data = data,
        };

    internal JsonObject ToJson() =>
        Type switch
        {
            "url" => new JsonObject { ["type"] = "url", ["url"] = Url },
            "asset_id" => new JsonObject { ["type"] = "asset_id", ["assetId"] = AssetId },
            _ => new JsonObject
            {
                ["type"] = "base64",
                ["mediaType"] = MediaType,
                ["data"] = Data,
            },
        };
}

/// <summary>
/// The <c>heygen</c> provider options of a video call. Assign it to <c>ProviderOptions</c> as it is.
/// Maps to <c>HeyGenVideoModelOptions</c> of <c>heygen-video-model-options.ts</c>.
/// </summary>
public sealed class HeyGenVideoModelOptions : SharedProviderOptions
{
    private static readonly string[] s_modes =
    [
        "text_to_video",
        "image_to_video",
        "reference_to_video",
    ];
    private static readonly string[] s_resolutions = ["480p", "768p", "1080p", "2k"];
    private static readonly string[] s_promptEnhancements =
    [
        "turbo",
        "quality",
        "ultraquality",
        "disabled",
    ];

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>How the video is generated. Inferred from the supplied image and references when not set.</summary>
    public HeyGenVideoMode? Mode { get; set; }

    /// <summary>Output size class. Takes precedence over the standard resolution option.</summary>
    public HeyGenVideoResolution? Resolution { get; set; }

    /// <summary>How the prompt is enhanced. Defaults to quality. Use disabled to preserve the original prompt.</summary>
    public HeyGenPromptEnhancement? PromptEnhancement { get; set; }

    /// <summary>First frame, including an existing HeyGen asset. It cannot be combined with a standard image.</summary>
    public HeyGenVideoAsset? Image { get; set; }

    /// <summary>Additional reference images, up to 9, appended after the standard input references of the same kind.</summary>
    public IReadOnlyList<HeyGenVideoAsset>? ReferenceImages { get; set; }

    /// <summary>Additional reference videos, up to 3.</summary>
    public IReadOnlyList<HeyGenVideoAsset>? ReferenceVideos { get; set; }

    /// <summary>Additional reference audio, up to 3.</summary>
    public IReadOnlyList<HeyGenVideoAsset>? ReferenceAudio { get; set; }

    /// <summary>
    /// Validates the options and builds the <c>heygen</c> provider options entry. Options that are not set are omitted.
    /// </summary>
    /// <exception cref="InvalidArgumentException">An option has a value that HeyGen does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (Mode is { } mode)
        {
            json["mode"] = s_modes[(int)mode];
        }

        if (Resolution is { } resolution)
        {
            json["resolution"] = s_resolutions[(int)resolution];
        }

        if (PromptEnhancement is { } promptEnhancement)
        {
            json["promptEnhancement"] = s_promptEnhancements[(int)promptEnhancement];
        }

        if (Image is { } image)
        {
            json["image"] = image.ToJson();
        }

        Set(json, "referenceImages", ReferenceImages);
        Set(json, "referenceVideos", ReferenceVideos);
        Set(json, "referenceAudio", ReferenceAudio);

        // The model's own parse is the one validator of the option shape, so the options that are built here are the ones it reads.
        var result = new Dictionary<string, JsonElement>
        {
            [HeyGenProvider.ProviderId] = JsonStrings.SerializeToElement(json),
        };
        HeyGenVideoModel.ValidateOptions(JsonStrings.SerializeToElement(result));
        return result;
    }

    private static void Set(JsonObject json, string name, IReadOnlyList<HeyGenVideoAsset>? assets)
    {
        if (assets is null)
        {
            return;
        }

        var array = new JsonArray();
        foreach (var asset in assets)
        {
            array.Add(asset.ToJson());
        }

        json[name] = array;
    }
}
