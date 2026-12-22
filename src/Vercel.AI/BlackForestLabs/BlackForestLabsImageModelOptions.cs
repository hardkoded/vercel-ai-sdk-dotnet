// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.BlackForestLabs;

/// <summary>Output resolution of a Black Forest Labs image. Maps to the <c>resolution</c> enum.</summary>
public enum BlackForestLabsImageResolution
{
    /// <summary><c>768sq</c>.</summary>
    Square768,

    /// <summary><c>1k</c>.</summary>
    OneK,

    /// <summary><c>1.5k</c>.</summary>
    OneAndAHalfK,

    /// <summary><c>2k</c>.</summary>
    TwoK,

    /// <summary><c>4k</c>.</summary>
    FourK,

    /// <summary><c>1MP</c>.</summary>
    Megapixels1,

    /// <summary><c>2MP</c>.</summary>
    Megapixels2,

    /// <summary><c>4MP</c>.</summary>
    Megapixels4,

    /// <summary><c>8MP</c>.</summary>
    Megapixels8,

    /// <summary><c>12MP</c>.</summary>
    Megapixels12,

    /// <summary><c>16MP</c>.</summary>
    Megapixels16,

    /// <summary><c>hd</c>.</summary>
    Hd,

    /// <summary><c>fhd</c>.</summary>
    Fhd,

    /// <summary><c>qhd</c>.</summary>
    Qhd,

    /// <summary><c>uhd</c>.</summary>
    Uhd,

    /// <summary><c>match_first_image</c>.</summary>
    MatchFirstImage,

    /// <summary><c>auto</c>.</summary>
    Auto,
}

/// <summary>Speed and quality trade-off of a Black Forest Labs image. Maps to the <c>mode</c> enum.</summary>
public enum BlackForestLabsImageMode
{
    /// <summary><c>fast</c>.</summary>
    Fast,

    /// <summary><c>quality</c>.</summary>
    Quality,
}

/// <summary>The image model version to pin. Maps to the <c>version</c> literal.</summary>
public enum BlackForestLabsImageVersion
{
    /// <summary><c>latest</c>.</summary>
    Latest,
}

/// <summary>Format of a Black Forest Labs image. Maps to the <c>outputFormat</c> enum.</summary>
public enum BlackForestLabsImageOutputFormat
{
    /// <summary><c>jpeg</c>.</summary>
    Jpeg,

    /// <summary><c>png</c>.</summary>
    Png,
}

/// <summary>
/// The <c>blackForestLabs</c> provider options of an image call. Assign it to <c>ProviderOptions</c> as it is. The model
/// validates the values, because the accepted ranges differ per model.
/// Maps to <c>BlackForestLabsImageModelOptions</c> of <c>black-forest-labs-image-model-options.ts</c>.
/// </summary>
public sealed class BlackForestLabsImageModelOptions : SharedProviderOptions
{
    private static readonly string[] s_resolutions =
    [
        "768sq",
        "1k",
        "1.5k",
        "2k",
        "4k",
        "1MP",
        "2MP",
        "4MP",
        "8MP",
        "12MP",
        "16MP",
        "hd",
        "fhd",
        "qhd",
        "uhd",
        "match_first_image",
        "auto",
    ];

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Output resolution. The values a call accepts depend on the model.</summary>
    public BlackForestLabsImageResolution? Resolution { get; set; }

    /// <summary>Grounds the generation in web search.</summary>
    public bool? Grounding { get; set; }

    /// <summary>The model version to pin.</summary>
    public BlackForestLabsImageVersion? Version { get; set; }

    /// <summary>Speed and quality trade-off.</summary>
    public BlackForestLabsImageMode? Mode { get; set; }

    /// <summary>Base64 image used as a visual prompt.</summary>
    public string? ImagePrompt { get; set; }

    /// <summary>Strength of the image prompt, from 0 to 1.</summary>
    public double? ImagePromptStrength { get; set; }

    /// <summary>Reference image 1: a URL or base64 data. Deprecated: use the images of the prompt.</summary>
    [Obsolete("Use the images of the prompt instead.")]
    public string? InputImage { get; set; }

    /// <summary>Reference image 2: a URL or base64 data. Deprecated: use the images of the prompt.</summary>
    [Obsolete("Use the images of the prompt instead.")]
    public string? InputImage2 { get; set; }

    /// <summary>Reference image 3: a URL or base64 data. Deprecated: use the images of the prompt.</summary>
    [Obsolete("Use the images of the prompt instead.")]
    public string? InputImage3 { get; set; }

    /// <summary>Reference image 4: a URL or base64 data. Deprecated: use the images of the prompt.</summary>
    [Obsolete("Use the images of the prompt instead.")]
    public string? InputImage4 { get; set; }

    /// <summary>Reference image 5: a URL or base64 data. Deprecated: use the images of the prompt.</summary>
    [Obsolete("Use the images of the prompt instead.")]
    public string? InputImage5 { get; set; }

    /// <summary>Reference image 6: a URL or base64 data. Deprecated: use the images of the prompt.</summary>
    [Obsolete("Use the images of the prompt instead.")]
    public string? InputImage6 { get; set; }

    /// <summary>Reference image 7: a URL or base64 data. Deprecated: use the images of the prompt.</summary>
    [Obsolete("Use the images of the prompt instead.")]
    public string? InputImage7 { get; set; }

    /// <summary>Reference image 8: a URL or base64 data. Deprecated: use the images of the prompt.</summary>
    [Obsolete("Use the images of the prompt instead.")]
    public string? InputImage8 { get; set; }

    /// <summary>Reference image 9: a URL or base64 data. Deprecated: use the images of the prompt.</summary>
    [Obsolete("Use the images of the prompt instead.")]
    public string? InputImage9 { get; set; }

    /// <summary>Reference image 10: a URL or base64 data. Deprecated: use the images of the prompt.</summary>
    [Obsolete("Use the images of the prompt instead.")]
    public string? InputImage10 { get; set; }

    /// <summary>Number of inference steps.</summary>
    public int? Steps { get; set; }

    /// <summary>Guidance scale, at least 0.</summary>
    public double? Guidance { get; set; }

    /// <summary>Output width in pixels. The range depends on the model.</summary>
    public int? Width { get; set; }

    /// <summary>Output height in pixels. The range depends on the model.</summary>
    public int? Height { get; set; }

    /// <summary>Format of the output image.</summary>
    public BlackForestLabsImageOutputFormat? OutputFormat { get; set; }

    /// <summary>Lets the model rewrite the prompt.</summary>
    public bool? PromptUpsampling { get; set; }

    /// <summary>Less processed, more natural-looking output.</summary>
    public bool? Raw { get; set; }

    /// <summary>Moderation strictness from 0 (strictest). The maximum depends on the model.</summary>
    public int? SafetyTolerance { get; set; }

    /// <summary>Secret sent with the webhook.</summary>
    public string? WebhookSecret { get; set; }

    /// <summary>URL called when the generation ends.</summary>
    public string? WebhookUrl { get; set; }

    /// <summary>Milliseconds between two polls of the result.</summary>
    public int? PollIntervalMillis { get; set; }

    /// <summary>Milliseconds to wait for the result.</summary>
    public int? PollTimeoutMillis { get; set; }

    /// <summary>Builds the <c>blackForestLabs</c> provider options entry. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
#pragma warning disable CS0618 // The deprecated input images are still sent, as upstream does.
        if (Resolution is { } resolution)
        {
            json["resolution"] = s_resolutions[(int)resolution];
        }

        if (Grounding is { } grounding)
        {
            json["grounding"] = grounding;
        }

        if (Version is not null)
        {
            json["version"] = "latest";
        }

        if (Mode is { } mode)
        {
            json["mode"] = ProviderOptionsJson.Lower(mode);
        }

        ProviderOptionsJson.Set(json, "imagePrompt", ImagePrompt);
        if (ImagePromptStrength is { } imagePromptStrength)
        {
            json["imagePromptStrength"] = imagePromptStrength;
        }

        ProviderOptionsJson.Set(json, "inputImage", InputImage);
        ProviderOptionsJson.Set(json, "inputImage2", InputImage2);
        ProviderOptionsJson.Set(json, "inputImage3", InputImage3);
        ProviderOptionsJson.Set(json, "inputImage4", InputImage4);
        ProviderOptionsJson.Set(json, "inputImage5", InputImage5);
        ProviderOptionsJson.Set(json, "inputImage6", InputImage6);
        ProviderOptionsJson.Set(json, "inputImage7", InputImage7);
        ProviderOptionsJson.Set(json, "inputImage8", InputImage8);
        ProviderOptionsJson.Set(json, "inputImage9", InputImage9);
        ProviderOptionsJson.Set(json, "inputImage10", InputImage10);
        if (Steps is { } steps)
        {
            json["steps"] = steps;
        }

        if (Guidance is { } guidance)
        {
            json["guidance"] = guidance;
        }

        if (Width is { } width)
        {
            json["width"] = width;
        }

        if (Height is { } height)
        {
            json["height"] = height;
        }

        if (OutputFormat is { } outputFormat)
        {
            json["outputFormat"] = ProviderOptionsJson.Lower(outputFormat);
        }

        if (PromptUpsampling is { } promptUpsampling)
        {
            json["promptUpsampling"] = promptUpsampling;
        }

        if (Raw is { } raw)
        {
            json["raw"] = raw;
        }

        if (SafetyTolerance is { } safetyTolerance)
        {
            json["safetyTolerance"] = safetyTolerance;
        }

        ProviderOptionsJson.Set(json, "webhookSecret", WebhookSecret);
        ProviderOptionsJson.Set(json, "webhookUrl", WebhookUrl);
        if (PollIntervalMillis is { } pollIntervalMillis)
        {
            json["pollIntervalMillis"] = pollIntervalMillis;
        }

        if (PollTimeoutMillis is { } pollTimeoutMillis)
        {
            json["pollTimeoutMillis"] = pollTimeoutMillis;
        }

#pragma warning restore CS0618
        return ProviderOptionsJson.Wrap("blackForestLabs", json);
    }
}
