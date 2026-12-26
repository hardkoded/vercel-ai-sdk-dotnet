// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.BlackForestLabs;

/// <summary>
/// Output resolution tier of a Black Forest Labs video. Maps to <c>blackForestLabsLatestVideoResolutions</c>.
/// <see cref="Qhd"/> and <see cref="Uhd"/> need FLUX 3.1 video.
/// </summary>
public enum BlackForestLabsVideoResolution
{
    /// <summary><c>hd</c>.</summary>
    Hd,

    /// <summary><c>fhd</c>.</summary>
    Fhd,

    /// <summary><c>qhd</c>. FLUX 3.1 video only.</summary>
    Qhd,

    /// <summary><c>uhd</c>. FLUX 3.1 video only.</summary>
    Uhd,
}

/// <summary>
/// Aspect ratio of a Black Forest Labs video. Maps to <c>blackForestLabsLatestVideoAspectRatios</c>.
/// <see cref="Ratio9x21"/> needs FLUX 3.1 video.
/// </summary>
public enum BlackForestLabsVideoAspectRatio
{
    /// <summary><c>21:9</c>.</summary>
    Ratio21x9,

    /// <summary><c>2:1</c>.</summary>
    Ratio2x1,

    /// <summary><c>16:9</c>.</summary>
    Ratio16x9,

    /// <summary><c>4:3</c>.</summary>
    Ratio4x3,

    /// <summary><c>1:1</c>.</summary>
    Ratio1x1,

    /// <summary><c>3:4</c>.</summary>
    Ratio3x4,

    /// <summary><c>9:16</c>.</summary>
    Ratio9x16,

    /// <summary><c>auto</c>.</summary>
    Auto,

    /// <summary><c>9:21</c>. FLUX 3.1 video only.</summary>
    Ratio9x21,
}

/// <summary>Speed and quality trade-off of FLUX 3.1 video. Maps to the <c>mode</c> enum.</summary>
public enum BlackForestLabsVideoMode
{
    /// <summary><c>fast</c>: returns sooner.</summary>
    Fast,

    /// <summary><c>quality</c>: the highest fidelity. The default.</summary>
    Quality,
}

/// <summary>The model version to pin. Maps to the <c>version</c> literal.</summary>
public enum BlackForestLabsVideoVersion
{
    /// <summary><c>latest</c>. The only version available today.</summary>
    Latest,
}

/// <summary>
/// A keyframe of an image-to-video call. Maps to an item of <c>keyframes</c>: an image, or a <c>[seconds, image]</c> pair
/// when <see cref="Seconds"/> is set. A call uses either only plain or only timed keyframes.
/// </summary>
public sealed class BlackForestLabsVideoKeyframe
{
    /// <summary>The image: a URL or base64 data.</summary>
    public string Image { get; set; } = string.Empty;

    /// <summary>The second of the clip that the image is pinned to, from 0 to 20. Timed keyframes must be in chronological order.</summary>
    public double? Seconds { get; set; }
}

/// <summary>
/// The <c>blackForestLabs</c> provider options of a video call. Assign it to <c>ProviderOptions</c> as it is.
/// Maps to <c>BlackForestLabsVideoModelOptions</c> of <c>black-forest-labs-video-model-options.ts</c>.
/// </summary>
public sealed class BlackForestLabsVideoModelOptions : SharedProviderOptions
{
    private const string ProviderKey = "blackForestLabs";

    private static readonly string[] s_resolutions = ["hd", "fhd", "qhd", "uhd"];

    private static readonly string[] s_aspectRatios =
    [
        "21:9",
        "2:1",
        "16:9",
        "4:3",
        "1:1",
        "3:4",
        "9:16",
        "auto",
        "9:21",
    ];

    private static readonly string[] s_modes = ["fast", "quality"];

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// Output resolution tier: <c>hd</c> or <c>fhd</c>, plus <c>qhd</c> and <c>uhd</c> on FLUX 3.1 video. Takes precedence
    /// over the top-level resolution.
    /// </summary>
    public BlackForestLabsVideoResolution? Resolution { get; set; }

    /// <summary>
    /// Aspect ratio of the generated video. Takes precedence over the top-level aspect ratio, and unlike it can be
    /// <c>auto</c>. <c>9:21</c> needs FLUX 3.1 video.
    /// </summary>
    public BlackForestLabsVideoAspectRatio? AspectRatio { get; set; }

    /// <summary>
    /// Keyframes for image-to-video generation, for the shapes the top-level image and frame images cannot express: more
    /// than two images, or images pinned to a specific second. One to ten. They take precedence over both. One image opens
    /// the clip, two open and close it, and with more the extras are spaced evenly in between. Three or more plain images
    /// need an explicit duration. <c>flux-3-video</c> only.
    /// </summary>
    public IReadOnlyList<BlackForestLabsVideoKeyframe>? Keyframes { get; set; }

    /// <summary>
    /// Moderation strictness from 0 (strictest). Defaults to 2. FLUX 3 video accepts up to 4. FLUX 3.1 video accepts up
    /// to 6 with an approved organization moderation policy, and up to 4 otherwise.
    /// </summary>
    public int? SafetyTolerance { get; set; }

    /// <summary>Renders a fast, lower-quality preview instead of the finished video. Defaults to false. <c>flux-3-video</c> only.</summary>
    public bool? Draft { get; set; }

    /// <summary>
    /// Encrypted draft-cache bundle from a prior draft generation, which switches the request to draft-enhance mode: either
    /// the base64-encoded <c>.bin</c> from the draft's <c>draftCache</c> URL, or that URL itself while it is valid.
    /// <c>flux-3-video</c> only.
    /// </summary>
    public string? DraftCache { get; set; }

    /// <summary>The model version to pin. Only <see cref="BlackForestLabsVideoVersion.Latest"/> is available today.</summary>
    public BlackForestLabsVideoVersion? Version { get; set; }

    /// <summary>Speed and quality trade-off of FLUX 3.1 video. Not supported by <c>flux-3-video</c>.</summary>
    public BlackForestLabsVideoMode? Mode { get; set; }

    /// <summary>
    /// Validates the options and builds the <c>blackForestLabs</c> provider options entry. Options that are not set are
    /// omitted. A value that only the older <c>flux-3-video</c> model rejects is checked when the model reads it.
    /// </summary>
    /// <exception cref="InvalidArgumentException">An option has a value that Black Forest Labs does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (Resolution is { } resolution)
        {
            json["resolution"] = s_resolutions[(int)resolution];
        }

        if (AspectRatio is { } aspectRatio)
        {
            json["aspectRatio"] = s_aspectRatios[(int)aspectRatio];
        }

        if (Keyframes is not null)
        {
            var timed = Keyframes.Count > 0 && Keyframes[0].Seconds is not null;
            var keyframes = new JsonArray();
            foreach (var keyframe in Keyframes)
            {
                if ((keyframe.Seconds is not null) != timed)
                {
                    throw new InvalidArgumentException(
                        "providerOptions",
                        null,
                        "invalid blackForestLabs provider options: keyframes must be all images or all [seconds, image] pairs."
                    );
                }

                keyframes.Add(
                    timed
                        ? new JsonArray(keyframe.Seconds!.Value, keyframe.Image)
                        : JsonValue.Create(keyframe.Image)
                );
            }

            json["keyframes"] = keyframes;
        }

        if (SafetyTolerance is { } safetyTolerance)
        {
            json["safetyTolerance"] = safetyTolerance;
        }

        if (Draft is { } draft)
        {
            json["draft"] = draft;
        }

        if (DraftCache is not null)
        {
            json["draftCache"] = DraftCache;
        }

        if (Version is not null)
        {
            json["version"] = "latest";
        }

        if (Mode is { } mode)
        {
            json["mode"] = s_modes[(int)mode];
        }

        // The model's own parse is the one validator of the option shape. It checks against the schema of the newest model.
        BlackForestLabsVideoModel.VideoOptions.Parse(
            JsonStrings.SerializeToElement(new JsonObject { [ProviderKey] = json.DeepClone() }),
            true
        );
        return new Dictionary<string, JsonElement>
        {
            [ProviderKey] = JsonStrings.SerializeToElement(json),
        };
    }
}
