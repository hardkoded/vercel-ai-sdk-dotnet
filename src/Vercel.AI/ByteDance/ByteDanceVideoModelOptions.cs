// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.ByteDance;

/// <summary>Service tier of a video task.</summary>
public enum ByteDanceServiceTier
{
    /// <summary><c>default</c>.</summary>
    Default,

    /// <summary><c>flex</c>.</summary>
    Flex,
}

/// <summary>How an omni reference task is interpreted.</summary>
public enum ByteDanceOmniReferenceTaskType
{
    /// <summary><c>auto</c>.</summary>
    Auto,

    /// <summary><c>reference</c>.</summary>
    Reference,

    /// <summary><c>edit</c>.</summary>
    Edit,

    /// <summary><c>extend</c>.</summary>
    Extend,
}

/// <summary>Container of the generated video.</summary>
public enum ByteDanceVideoOutputFormat
{
    /// <summary><c>mp4</c>.</summary>
    Mp4,

    /// <summary><c>mov</c>.</summary>
    Mov,
}

/// <summary>
/// ByteDance video options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>ByteDanceVideoModelOptions</c>.
/// </summary>
public sealed class ByteDanceVideoModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Adds a watermark.</summary>
    public bool? Watermark { get; set; }

    /// <summary>Generates audio. The top-level setting wins.</summary>
    public bool? GenerateAudio { get; set; }

    /// <summary>Keeps the camera fixed.</summary>
    public bool? CameraFixed { get; set; }

    /// <summary>Returns the last frame.</summary>
    public bool? ReturnLastFrame { get; set; }

    /// <summary>Service tier.</summary>
    public ByteDanceServiceTier? ServiceTier { get; set; }

    /// <summary>Generates a draft.</summary>
    public bool? Draft { get; set; }

    /// <summary>Seedance 2.5 and later omni reference task type.</summary>
    public ByteDanceOmniReferenceTaskType? OmniReferenceTaskType { get; set; }

    /// <summary>Container of the generated video.</summary>
    public ByteDanceVideoOutputFormat? OutputFormat { get; set; }

    /// <summary>Image of the last frame.</summary>
    public string? LastFrameImage { get; set; }

    /// <summary>Reference images.</summary>
    public IReadOnlyList<string>? ReferenceImages { get; set; }

    /// <summary>Reference videos.</summary>
    public IReadOnlyList<string>? ReferenceVideos { get; set; }

    /// <summary>Reference audio.</summary>
    public IReadOnlyList<string>? ReferenceAudio { get; set; }

    /// <summary>Deprecated and ignored with a warning.</summary>
    public double? PollIntervalMs { get; set; }

    /// <summary>Deprecated and ignored with a warning.</summary>
    public double? PollTimeoutMs { get; set; }

    /// <summary>Options this class does not model, sent as they are. A typed property wins over the same key.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Returns the options under <c>bytedance</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        if (Watermark is { } watermarkValue)
        {
            json["watermark"] = watermarkValue;
        }

        if (GenerateAudio is { } generateAudioValue)
        {
            json["generateAudio"] = generateAudioValue;
        }

        if (CameraFixed is { } cameraFixedValue)
        {
            json["cameraFixed"] = cameraFixedValue;
        }

        if (ReturnLastFrame is { } returnLastFrameValue)
        {
            json["returnLastFrame"] = returnLastFrameValue;
        }

        if (ServiceTier is { } serviceTierValue)
        {
            json["serviceTier"] = ProviderOptionsJson.Lower(serviceTierValue);
        }

        if (Draft is { } draftValue)
        {
            json["draft"] = draftValue;
        }

        if (OmniReferenceTaskType is { } omniReferenceTaskTypeValue)
        {
            json["omniReferenceTaskType"] = ProviderOptionsJson.Lower(omniReferenceTaskTypeValue);
        }

        if (OutputFormat is { } outputFormatValue)
        {
            json["outputFormat"] = ProviderOptionsJson.Lower(outputFormatValue);
        }

        if (LastFrameImage is { } lastFrameImageValue)
        {
            json["lastFrameImage"] = lastFrameImageValue;
        }

        if (ReferenceImages is { } referenceImagesValue)
        {
            json["referenceImages"] = ProviderOptionsJson.Strings(referenceImagesValue);
        }

        if (ReferenceVideos is { } referenceVideosValue)
        {
            json["referenceVideos"] = ProviderOptionsJson.Strings(referenceVideosValue);
        }

        if (ReferenceAudio is { } referenceAudioValue)
        {
            json["referenceAudio"] = ProviderOptionsJson.Strings(referenceAudioValue);
        }

        if (PollIntervalMs is { } pollIntervalMsValue)
        {
            json["pollIntervalMs"] = pollIntervalMsValue;
        }

        if (PollTimeoutMs is { } pollTimeoutMsValue)
        {
            json["pollTimeoutMs"] = pollTimeoutMsValue;
        }

        return ProviderOptionsJson.Wrap(ByteDanceProvider.ProviderId, json);
    }
}
