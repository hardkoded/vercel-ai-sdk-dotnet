// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Meta;

/// <summary>The <c>meta</c> provider options of an image call. Maps to <c>metaImageModelOptions</c>.</summary>
internal sealed class MetaImageModelOptions
{
    private static readonly IReadOnlyDictionary<string, OptionValidator> ToolEnablementShape =
        new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
        {
            ["enableImageSearch"] = ProviderOptionShape.Boolean(),
            ["enableWebSearch"] = ProviderOptionShape.Boolean(),
            ["enableShell"] = ProviderOptionShape.Boolean(),
        };

    private static readonly IReadOnlyDictionary<string, OptionValidator> Shape = new Dictionary<
        string,
        OptionValidator
    >(StringComparer.Ordinal)
    {
        ["outputFormat"] = ProviderOptionShape.Enum("png", "jpeg", "webp"),
        ["reasoningStrength"] = ProviderOptionShape.Enum("low", "high"),
        ["moderation"] = ProviderOptionShape.Enum("auto", "low"),
        ["temperature"] = ProviderOptionShape.Number(0, 2),
        ["user"] = ProviderOptionShape.String(),
        ["toolEnablement"] = ProviderOptionShape.ObjectOf(ToolEnablementShape),
    };

    /// <summary>File type of the generated images. Defaults to <c>webp</c>.</summary>
    public string? OutputFormat { get; private set; }

    /// <summary>How much the image generator refines its output. <c>low</c> returns after a single pass, <c>high</c> (the default) refines over several passes.</summary>
    public string? ReasoningStrength { get; private set; }

    /// <summary>Moderation level. Only supported by models that enable it.</summary>
    public string? Moderation { get; private set; }

    /// <summary>Sampling temperature for the planning step (prompt writing and refinement), between 0 and 2.</summary>
    public double? Temperature { get; private set; }

    /// <summary>A stable end-user identifier that helps detect and mitigate abuse.</summary>
    public string? User { get; private set; }

    /// <summary>Search the web for visual references. Set to <c>false</c> to turn it off.</summary>
    public bool? EnableImageSearch { get; private set; }

    /// <summary>Search the web for facts. Set to <c>false</c> to turn it off.</summary>
    public bool? EnableWebSearch { get; private set; }

    /// <summary>Run code to build layouts and charts. Set to <c>false</c> to turn it off.</summary>
    public bool? EnableShell { get; private set; }

    /// <summary>Whether <c>toolEnablement</c> was given.</summary>
    public bool HasToolEnablement { get; private set; }

    /// <summary>Reads the <c>meta</c> entry of <paramref name="providerOptions"/>. Unknown keys are ignored. Maps to <c>parseProviderOptions</c> with <c>metaImageModelOptions</c>.</summary>
    /// <exception cref="InvalidArgumentException">A known option has the wrong type or value.</exception>
    public static MetaImageModelOptions? Parse(JsonElement? providerOptions)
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

        var options = new MetaImageModelOptions
        {
            OutputFormat = ReadString(values, "outputFormat"),
            ReasoningStrength = ReadString(values, "reasoningStrength"),
            Moderation = ReadString(values, "moderation"),
            User = ReadString(values, "user"),
            Temperature =
                values.TryGetProperty("temperature", out var temperature)
                && temperature.ValueKind == JsonValueKind.Number
                    ? temperature.GetDouble()
                    : null,
        };

        if (
            values.TryGetProperty("toolEnablement", out var tools)
            && tools.ValueKind == JsonValueKind.Object
        )
        {
            options.HasToolEnablement = true;
            options.EnableImageSearch = ReadBool(tools, "enableImageSearch");
            options.EnableWebSearch = ReadBool(tools, "enableWebSearch");
            options.EnableShell = ReadBool(tools, "enableShell");
        }

        return options;
    }

    private static string? ReadString(JsonElement values, string name) =>
        values.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static bool? ReadBool(JsonElement values, string name) =>
        values.TryGetProperty(name, out var value)
        && value.ValueKind is JsonValueKind.True or JsonValueKind.False
            ? value.GetBoolean()
            : null;
}
