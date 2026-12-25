// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Meta;

/// <summary>File type of a generated Meta image. Maps to the <c>outputFormat</c> enum.</summary>
public enum MetaImageOutputFormat
{
    /// <summary><c>png</c>.</summary>
    Png,

    /// <summary><c>jpeg</c>.</summary>
    Jpeg,

    /// <summary><c>webp</c>. The default.</summary>
    Webp,
}

/// <summary>How much the Meta image generator refines its output. Maps to the <c>reasoningStrength</c> enum.</summary>
public enum MetaImageReasoningStrength
{
    /// <summary><c>low</c>: returns after a single pass.</summary>
    Low,

    /// <summary><c>high</c>: refines over several passes. The default.</summary>
    High,
}

/// <summary>Moderation level of a Meta image. Maps to the <c>moderation</c> enum.</summary>
public enum MetaImageModeration
{
    /// <summary><c>auto</c>.</summary>
    Auto,

    /// <summary><c>low</c>.</summary>
    Low,
}

/// <summary>The tools the Meta image generator may use before it renders. Maps to <c>toolEnablement</c>.</summary>
public sealed class MetaImageToolEnablement
{
    /// <summary>Search the web for visual references. Set to <c>false</c> to turn it off.</summary>
    public bool? EnableImageSearch { get; set; }

    /// <summary>Search the web for facts. Set to <c>false</c> to turn it off.</summary>
    public bool? EnableWebSearch { get; set; }

    /// <summary>Run code to build layouts and charts. Set to <c>false</c> to turn it off.</summary>
    public bool? EnableShell { get; set; }
}

/// <summary>
/// The <c>meta</c> provider options of an image call. Assign it to <c>ProviderOptions</c> as it is.
/// Maps to <c>MetaImageModelOptions</c> of <c>meta-image-model-options.ts</c>.
/// </summary>
public sealed class MetaImageModelOptions : SharedProviderOptions
{
    private static readonly string[] s_outputFormats = ["png", "jpeg", "webp"];
    private static readonly string[] s_reasoningStrengths = ["low", "high"];
    private static readonly string[] s_moderations = ["auto", "low"];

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

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>File type of the generated images. Defaults to <c>webp</c>.</summary>
    public MetaImageOutputFormat? OutputFormat { get; set; }

    /// <summary>How much the image generator refines its output. <c>low</c> returns after a single pass, <c>high</c> (the default) refines over several passes.</summary>
    public MetaImageReasoningStrength? ReasoningStrength { get; set; }

    /// <summary>Moderation level. Only supported by models that enable it.</summary>
    public MetaImageModeration? Moderation { get; set; }

    /// <summary>Sampling temperature for the planning step (prompt writing and refinement), between 0 and 2.</summary>
    public double? Temperature { get; set; }

    /// <summary>A stable end-user identifier that helps detect and mitigate abuse.</summary>
    public string? User { get; set; }

    /// <summary>The tools the image generator may use before it renders. All are available by default.</summary>
    public MetaImageToolEnablement? ToolEnablement { get; set; }

    internal string? OutputFormatWire =>
        OutputFormat is { } value ? s_outputFormats[(int)value] : null;

    internal string? ReasoningStrengthWire =>
        ReasoningStrength is { } value ? s_reasoningStrengths[(int)value] : null;

    internal string? ModerationWire => Moderation is { } value ? s_moderations[(int)value] : null;

    /// <summary>
    /// Validates the options and builds the <c>meta</c> provider options entry. Options that are not set are omitted.
    /// </summary>
    /// <exception cref="InvalidArgumentException">An option has a value that Meta does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (OutputFormatWire is { } outputFormat)
        {
            json["outputFormat"] = outputFormat;
        }

        if (ReasoningStrengthWire is { } reasoningStrength)
        {
            json["reasoningStrength"] = reasoningStrength;
        }

        if (ModerationWire is { } moderation)
        {
            json["moderation"] = moderation;
        }

        if (Temperature is { } temperature)
        {
            json["temperature"] = temperature;
        }

        if (User is not null)
        {
            json["user"] = User;
        }

        if (ToolEnablement is { } tools)
        {
            var toolsJson = new JsonObject();
            if (tools.EnableImageSearch is { } imageSearch)
            {
                toolsJson["enableImageSearch"] = imageSearch;
            }

            if (tools.EnableWebSearch is { } webSearch)
            {
                toolsJson["enableWebSearch"] = webSearch;
            }

            if (tools.EnableShell is { } shell)
            {
                toolsJson["enableShell"] = shell;
            }

            json["toolEnablement"] = toolsJson;
        }

        // The parse path is the one validator of the option shape, so the options that are built here are the ones the model reads.
        var result = new Dictionary<string, JsonElement>
        {
            [MetaProvider.ProviderId] = JsonSerializer.SerializeToElement(json),
        };
        Parse(JsonSerializer.SerializeToElement(result));
        return result;
    }

    /// <summary>Reads the <c>meta</c> entry of <paramref name="providerOptions"/>. Unknown keys are ignored. Maps to <c>parseProviderOptions</c> with <c>metaImageModelOptions</c>.</summary>
    /// <exception cref="InvalidArgumentException">A known option has the wrong type or value.</exception>
    internal static MetaImageModelOptions? Parse(JsonElement? providerOptions)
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
            OutputFormat = ReadString(values, "outputFormat") is { } outputFormat
                ? (MetaImageOutputFormat)Array.IndexOf(s_outputFormats, outputFormat)
                : null,
            ReasoningStrength = ReadString(values, "reasoningStrength") is { } strength
                ? (MetaImageReasoningStrength)Array.IndexOf(s_reasoningStrengths, strength)
                : null,
            Moderation = ReadString(values, "moderation") is { } moderation
                ? (MetaImageModeration)Array.IndexOf(s_moderations, moderation)
                : null,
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
            options.ToolEnablement = new MetaImageToolEnablement
            {
                EnableImageSearch = ReadBool(tools, "enableImageSearch"),
                EnableWebSearch = ReadBool(tools, "enableWebSearch"),
                EnableShell = ReadBool(tools, "enableShell"),
            };
        }

        return options;
    }

    private static string? ReadString(JsonElement values, string name) =>
        values.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;

    private static bool? ReadBool(JsonElement values, string name) =>
        values.TryGetProperty(name, out var value)
        && value.ValueKind is JsonValueKind.True or JsonValueKind.False
            ? value.GetBoolean()
            : null;
}
