// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.ByteDance;

/// <summary>Format of the generated image file.</summary>
public enum ByteDanceImageOutputFormat
{
    /// <summary><c>png</c>.</summary>
    Png,

    /// <summary><c>jpeg</c>.</summary>
    Jpeg,
}

/// <summary>Whether a batch of related images is generated.</summary>
public enum ByteDanceSequentialImageGeneration
{
    /// <summary><c>auto</c>.</summary>
    Auto,

    /// <summary><c>disabled</c>.</summary>
    Disabled,
}

/// <summary>Prompt optimization mode.</summary>
public enum ByteDanceOptimizePromptMode
{
    /// <summary><c>standard</c>.</summary>
    Standard,

    /// <summary><c>fast</c>.</summary>
    Fast,
}

/// <summary>
/// ByteDance image options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>ByteDanceImageModelOptions</c>.
/// </summary>
public sealed class ByteDanceImageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Adds an "AI generated" watermark.</summary>
    public bool? Watermark { get; set; }

    /// <summary>Format of the generated image file.</summary>
    public ByteDanceImageOutputFormat? OutputFormat { get; set; }

    /// <summary>A resolution level such as <c>2K</c>. It overrides the top-level size.</summary>
    public string? Size { get; set; }

    /// <summary>Generates a batch of related images.</summary>
    public ByteDanceSequentialImageGeneration? SequentialImageGeneration { get; set; }

    /// <summary>Maximum number of images of a sequential generation.</summary>
    public int? MaxImages { get; set; }

    /// <summary>Prompt optimization mode.</summary>
    public ByteDanceOptimizePromptMode? OptimizePromptMode { get; set; }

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

        if (OutputFormat is { } outputFormatValue)
        {
            json["outputFormat"] = ProviderOptionsJson.Lower(outputFormatValue);
        }

        if (Size is { } sizeValue)
        {
            json["size"] = sizeValue;
        }

        if (SequentialImageGeneration is { } sequentialImageGenerationValue)
        {
            json["sequentialImageGeneration"] = ProviderOptionsJson.Lower(
                sequentialImageGenerationValue
            );
        }

        if (MaxImages is { } maxImagesValue)
        {
            json["maxImages"] = maxImagesValue;
        }

        if (OptimizePromptMode is { } optimizePromptModeValue)
        {
            json["optimizePromptMode"] = ProviderOptionsJson.Lower(optimizePromptModeValue);
        }

        return ProviderOptionsJson.Wrap(ByteDanceProvider.ProviderId, json);
    }
}
