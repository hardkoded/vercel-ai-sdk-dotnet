// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAICompatible;

/// <summary>
/// OpenAI-compatible image options, sent under the camel-case provider name. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>OpenAICompatibleImageModelOptions</c>.
/// </summary>
public sealed class OpenAICompatibleImageModelOptions : SharedProviderOptions
{
    private readonly string _providerName;

    /// <summary>Creates the options of the provider named <paramref name="providerName"/>.</summary>
    public OpenAICompatibleImageModelOptions(string providerName)
    {
        _providerName = providerName ?? throw new ArgumentNullException(nameof(providerName));
    }

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Dimensions of the generated image.</summary>
    public string? Size { get; set; }

    /// <summary>Quality of the generated image.</summary>
    public string? Quality { get; set; }

    /// <summary>File format of the image. Sent as <c>output_format</c>.</summary>
    public string? OutputFormat { get; set; }

    /// <summary>Compression level for JPEG and WebP, from 0 to 100. Sent as <c>output_compression</c>.</summary>
    public int? OutputCompression { get; set; }

    /// <summary>Background behavior of the image.</summary>
    public string? Background { get; set; }

    /// <summary>Other options, passed to the API as they are.</summary>
    public Dictionary<string, JsonElement> AdditionalProperties { get; } =
        new(StringComparer.Ordinal);

    /// <summary>Builds the provider options entry. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        foreach (var pair in AdditionalProperties)
        {
            json[pair.Key] = pair.Value.ToNode();
        }

        if (OutputCompression is < 0 or > 100)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                OutputCompression,
                "output_compression must be between 0 and 100."
            );
        }

        ProviderOptionsJson.Set(json, "size", Size);
        ProviderOptionsJson.Set(json, "quality", Quality);
        ProviderOptionsJson.Set(json, "output_format", OutputFormat);
        ProviderOptionsJson.Set(json, "output_compression", OutputCompression);
        ProviderOptionsJson.Set(json, "background", Background);

        return ProviderOptionsJson.Wrap(OpenAICompatibleChat.ToCamelCase(_providerName), json);
    }
}
