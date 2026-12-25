// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.AmazonBedrock;

/// <summary>
/// The <c>amazonBedrock</c> provider options of an image call. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>amazonBedrockImageModelOptionsSchema</c>.
/// </summary>
public sealed class AmazonBedrockImageModelOptions : SharedProviderOptions
{
    private static readonly string[] Qualities = { "standard", "premium" };

    private static readonly string[] Styles =
    {
        "3D_ANIMATED_FAMILY_FILM",
        "DESIGN_SKETCH",
        "FLAT_VECTOR_ILLUSTRATION",
        "GRAPHIC_NOVEL_ILLUSTRATION",
        "MAXIMALISM",
        "MIDCENTURY_RETRO",
        "PHOTOREALISM",
        "SOFT_DIGITAL_PAINTING",
    };

    private static readonly string[] TaskTypes =
    {
        "TEXT_IMAGE",
        "IMAGE_VARIATION",
        "INPAINTING",
        "OUTPAINTING",
        "BACKGROUND_REMOVAL",
    };

    private static readonly string[] OutPaintingModes = { "DEFAULT", "PRECISE" };

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries
    {
        get
        {
            var json = new JsonObject();
            ProviderOptionsJson.Set(json, "quality", Quality);
            ProviderOptionsJson.Set(json, "negativeText", NegativeText);
            if (CfgScale is { } cfgScale)
            {
                json["cfgScale"] = cfgScale;
            }

            ProviderOptionsJson.Set(json, "style", Style);
            ProviderOptionsJson.Set(json, "taskType", TaskType);
            ProviderOptionsJson.Set(json, "maskPrompt", MaskPrompt);
            ProviderOptionsJson.Set(json, "outPaintingMode", OutPaintingMode);
            if (SimilarityStrength is { } similarityStrength)
            {
                json["similarityStrength"] = similarityStrength;
            }

            return ProviderOptionsJson.Wrap("amazonBedrock", json);
        }
    }

    /// <summary><c>standard</c> or <c>premium</c>.</summary>
    public string? Quality { get; set; }

    /// <summary>What the image must not show.</summary>
    public string? NegativeText { get; set; }

    /// <summary>How closely the image follows the prompt.</summary>
    public double? CfgScale { get; set; }

    /// <summary>Visual style, such as <c>PHOTOREALISM</c> or <c>DESIGN_SKETCH</c>.</summary>
    public string? Style { get; set; }

    /// <summary><c>TEXT_IMAGE</c>, <c>IMAGE_VARIATION</c>, <c>INPAINTING</c>, <c>OUTPAINTING</c> or <c>BACKGROUND_REMOVAL</c>.</summary>
    public string? TaskType { get; set; }

    /// <summary>Text that describes the area to mask.</summary>
    public string? MaskPrompt { get; set; }

    /// <summary><c>DEFAULT</c> or <c>PRECISE</c>.</summary>
    public string? OutPaintingMode { get; set; }

    /// <summary>How similar a variation is to the input images.</summary>
    public double? SimilarityStrength { get; set; }

    /// <summary>
    /// Reads the <c>amazonBedrock</c> entry of <paramref name="providerOptions"/>, falling back to the legacy
    /// <c>bedrock</c> entry. Unknown keys are ignored.
    /// </summary>
    /// <exception cref="InvalidArgumentException">A known option has the wrong type or value.</exception>
    internal static AmazonBedrockImageModelOptions Parse(JsonElement? providerOptions)
    {
        var options = new AmazonBedrockImageModelOptions();
        foreach (var key in new[] { "amazonBedrock", "bedrock" })
        {
            if (OpenAIJson.Child(providerOptions, key) is not { } child)
            {
                continue;
            }

            if (child.ValueKind != JsonValueKind.Object)
            {
                throw Invalid(key, child, "expected an object");
            }

            options.Quality = ReadString(key, child, "quality", Qualities);
            options.NegativeText = ReadString(key, child, "negativeText", null);
            options.CfgScale = ReadNumber(key, child, "cfgScale");
            options.Style = ReadString(key, child, "style", Styles);
            options.TaskType = ReadString(key, child, "taskType", TaskTypes);
            options.MaskPrompt = ReadString(key, child, "maskPrompt", null);
            options.OutPaintingMode = ReadString(key, child, "outPaintingMode", OutPaintingModes);
            options.SimilarityStrength = ReadNumber(key, child, "similarityStrength");
            return options;
        }

        return options;
    }

    private static string? ReadString(
        string key,
        JsonElement values,
        string name,
        string[]? allowed
    )
    {
        if (!values.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.String)
        {
            throw Invalid(key, values, name + " must be a string");
        }

        var text = value.GetStringValue()!;
        if (allowed != null && Array.IndexOf(allowed, text) < 0)
        {
            throw Invalid(key, values, name + " must be one of " + string.Join(", ", allowed));
        }

        return text;
    }

    private static double? ReadNumber(string key, JsonElement values, string name)
    {
        if (!values.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        return value.ValueKind == JsonValueKind.Number
            ? value.GetDouble()
            : throw Invalid(key, values, name + " must be a number");
    }

    private static InvalidArgumentException Invalid(string key, JsonElement values, string message)
    {
        return new InvalidArgumentException(
            "providerOptions",
            values,
            "invalid " + key + " provider options: " + message
        );
    }
}
