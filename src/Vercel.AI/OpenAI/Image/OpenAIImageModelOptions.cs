// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>The <c>svg</c> reasoning settings of <see cref="OpenAIImageSvgOptions"/>.</summary>
public sealed class OpenAIImageSvgReasoningOptions
{
    /// <summary><c>none</c>, <c>minimal</c>, <c>low</c>, <c>medium</c>, <c>high</c>, <c>xhigh</c> or <c>max</c>. The author model's default when not set.</summary>
    public string? Effort { get; set; }
}

/// <summary>Selects the model and reasoning effort that author SVG output. Requires <c>outputFormat: "svg"</c>.</summary>
public sealed class OpenAIImageSvgOptions
{
    /// <summary>Model used to author the SVG. Required when SVG model selection is enabled.</summary>
    public string? Model { get; set; }

    /// <summary>Reasoning settings for the SVG author, independent of <see cref="OpenAIImageModelOptions.Complexity"/>.</summary>
    public OpenAIImageSvgReasoningOptions? Reasoning { get; set; }
}

/// <summary>
/// Provider options of the OpenAI image API, set under <c>providerOptions.openai</c>. Routers that also call the OpenAI image
/// API (Azure) accept these options under their own provider options key. Maps to <c>OpenAIImageModelOptions</c> and to
/// <c>openaiImageModelGenerationOptionsShape</c> and <c>openaiImageModelEditOptionsShape</c> in <c>openai-image-model-options.ts</c>.
/// </summary>
public class OpenAIImageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    // Shared by generations and edits: the base object of the upstream shape.
    private static readonly string[] BaseKeys =
    [
        "quality",
        "background",
        "outputFormat",
        "complexity",
        "svg",
        "outputCompression",
        "user",
        "safetyIdentifier",
    ];

    private static readonly string[] GenerationKeys =
    [
        .. BaseKeys,
        "style",
        "frameCount",
        "frameDurationMs",
        "moderation",
    ];

    private static readonly string[] EditKeys =
    [
        .. BaseKeys,
        "inputFidelity",
        "markup",
        "moderation",
    ];

    /// <summary><c>standard</c>, <c>hd</c>, <c>low</c>, <c>medium</c>, <c>high</c>, <c>xhigh</c>, <c>max</c> or <c>auto</c>. <c>xhigh</c> and <c>max</c> need GPT Image 2.5 models.</summary>
    public string? Quality { get; set; }

    /// <summary><c>transparent</c>, <c>opaque</c> or <c>auto</c>. <c>transparent</c> needs an output format that supports it (<c>png</c> or <c>webp</c>).</summary>
    public string? Background { get; set; }

    /// <summary><c>png</c>, <c>jpeg</c>, <c>webp</c> or <c>svg</c>. <c>svg</c> needs GPT Image 2.6 models. <see cref="OpenAIImageModelGenerationOptions"/> also accepts <c>gif</c>.</summary>
    public string? OutputFormat { get; set; }

    /// <summary>Selects the model and reasoning effort that author SVG output. Requires <c>outputFormat: "svg"</c>.</summary>
    public OpenAIImageSvgOptions? Svg { get; set; }

    /// <summary>How much detail the model puts into the image: <c>low</c>, <c>medium</c> or <c>high</c>. The API defaults to <c>high</c>.</summary>
    public string? Complexity { get; set; }

    /// <summary>Compression level, 0 to 100, for the <c>jpeg</c> and <c>webp</c> output formats.</summary>
    public int? OutputCompression { get; set; }

    /// <summary>A unique identifier for your end-user, which helps OpenAI detect abuse.</summary>
    public string? User { get; set; }

    /// <summary>A stable identifier, up to 128 characters, such as a hashed username or email address, that helps detect users who violate OpenAI's usage policies.</summary>
    public string? SafetyIdentifier { get; set; }

    /// <summary>Keys of the image generation options. Maps to <c>openaiImageModelGenerationOptionsShape</c>.</summary>
    internal static IReadOnlyList<string> GenerationOptionsShape()
    {
        return GenerationKeys;
    }

    /// <summary>Keys of the image edit options. Maps to <c>openaiImageModelEditOptionsShape</c>.</summary>
    internal static IReadOnlyList<string> EditOptionsShape()
    {
        return EditKeys;
    }

    /// <summary>
    /// Validates the options and builds the <c>openai</c> provider options entry. Options that are not set are omitted.
    /// </summary>
    /// <exception cref="InvalidArgumentException">An option has a value the OpenAI image API does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        Write(json);
        return new Dictionary<string, JsonElement>
        {
            [OpenAIProvider.ProviderId] = JsonStrings.SerializeToElement(json),
        };
    }

    /// <summary>Writes the validated options into <paramref name="json"/>.</summary>
    private protected virtual void Write(JsonObject json)
    {
        Set(
            json,
            "quality",
            Quality,
            "standard",
            "hd",
            "low",
            "medium",
            "high",
            "xhigh",
            "max",
            "auto"
        );
        Set(json, "background", Background, "transparent", "opaque", "auto");
        Set(json, "outputFormat", OutputFormat, OutputFormats);
        Set(json, "complexity", Complexity, "low", "medium", "high");
        if (OutputCompression is { } compression)
        {
            json["outputCompression"] = Range("outputCompression", compression, 0, 100);
        }

        if (User is not null)
        {
            json["user"] = User;
        }

        if (SafetyIdentifier is not null)
        {
            json["safetyIdentifier"] =
                SafetyIdentifier.Length <= 128
                    ? SafetyIdentifier
                    : throw Invalid(
                        "safetyIdentifier",
                        SafetyIdentifier,
                        "expected at most 128 character(s)."
                    );
        }

        if (Svg is { } svg)
        {
            var svgJson = new JsonObject();
            if (svg.Model is not null)
            {
                svgJson["model"] =
                    svg.Model.Length > 0
                        ? svg.Model
                        : throw Invalid(
                            "svg.model",
                            svg.Model,
                            "expected at least 1 character(s)."
                        );
            }

            if (svg.Reasoning is { } reasoning)
            {
                var reasoningJson = new JsonObject();
                Set(
                    reasoningJson,
                    "effort",
                    reasoning.Effort,
                    "none",
                    "minimal",
                    "low",
                    "medium",
                    "high",
                    "xhigh",
                    "max"
                );
                svgJson["reasoning"] = reasoningJson;
            }

            json["svg"] = svgJson;
        }
    }

    private protected virtual string[] OutputFormats => ["png", "jpeg", "webp", "svg"];

    private protected static void Set(
        JsonObject json,
        string name,
        string? value,
        params string[] allowed
    )
    {
        if (value is null)
        {
            return;
        }

        json[name] =
            Array.IndexOf(allowed, value) >= 0
                ? value
                : throw Invalid(name, value, "expected one of " + string.Join(", ", allowed) + ".");
    }

    private protected static int Range(string name, int value, int min, int max) =>
        value >= min && value <= max
            ? value
            : throw Invalid(name, value, $"expected an integer from {min} to {max}.");

    private protected static InvalidArgumentException Invalid(
        string name,
        object? value,
        string message
    ) =>
        new(
            "providerOptions.openai." + name,
            value,
            "Invalid OpenAI image provider options: " + message
        );
}

/// <summary>Options of an OpenAI image generation. Maps to <c>OpenAIImageModelGenerationOptions</c>.</summary>
public sealed class OpenAIImageModelGenerationOptions : OpenAIImageModelOptions
{
    /// <summary><c>vivid</c> (hyper-real and dramatic) or <c>natural</c> (more subdued).</summary>
    public string? Style { get; set; }

    /// <summary>Number of frames, 2 to 64, of an animated GIF. Only applies to the <c>gif</c> output format. The API defaults to 9.</summary>
    public int? FrameCount { get; set; }

    /// <summary>Duration of each frame, 20 to 2000 milliseconds, of an animated GIF. Only applies to the <c>gif</c> output format. The API defaults to 200.</summary>
    public int? FrameDurationMs { get; set; }

    /// <summary>Content moderation level: <c>auto</c> or <c>low</c>, which applies less restrictive filtering.</summary>
    public string? Moderation { get; set; }

    private protected override string[] OutputFormats => ["png", "jpeg", "webp", "gif", "svg"];

    private protected override void Write(JsonObject json)
    {
        base.Write(json);
        Set(json, "style", Style, "vivid", "natural");
        if (FrameCount is { } frameCount)
        {
            json["frameCount"] = Range("frameCount", frameCount, 2, 64);
        }

        if (FrameDurationMs is { } frameDurationMs)
        {
            json["frameDurationMs"] = Range("frameDurationMs", frameDurationMs, 20, 2000);
        }

        Set(json, "moderation", Moderation, "auto", "low");
    }
}

/// <summary>Options of an OpenAI image edit. Maps to <c>OpenAIImageModelEditOptions</c>.</summary>
public sealed class OpenAIImageModelEditOptions : OpenAIImageModelOptions
{
    /// <summary>Fidelity of the output image(s) to the input image(s): <c>high</c> or <c>low</c>.</summary>
    public string? InputFidelity { get; set; }

    /// <summary>
    /// A transparent PNG overlaid on the first input image to mark up the regions to change, as an HTTPS URL or a base64 data
    /// URL. It must match the dimensions of the first image. Cannot be combined with a mask.
    /// </summary>
    public string? Markup { get; set; }

    /// <summary>Content moderation level: <c>auto</c> or <c>low</c>, which applies less restrictive filtering.</summary>
    public string? Moderation { get; set; }

    private protected override void Write(JsonObject json)
    {
        base.Write(json);
        Set(json, "inputFidelity", InputFidelity, "high", "low");
        if (Markup is not null)
        {
            json["markup"] = Markup;
        }

        Set(json, "moderation", Moderation, "auto", "low");
    }
}
