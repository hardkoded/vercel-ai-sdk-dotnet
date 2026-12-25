// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Alibaba;

/// <summary>
/// Alibaba embedding provider options, sent under <c>providerOptions.alibaba</c>. Assign it to <c>ProviderOptions</c> as
/// it is. Maps to <c>AlibabaEmbeddingModelOptions</c>.
/// </summary>
public sealed class AlibabaEmbeddingModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// Differentiates query text from document text for asymmetric retrieval tasks. Defaults to
    /// <see cref="AlibabaEmbeddingTextType.Document"/>.
    /// </summary>
    public AlibabaEmbeddingTextType? TextType { get; set; }

    /// <summary>
    /// The dimension of the output embedding vectors. Defaults to 1024.
    /// <c>text-embedding-v4</c> also supports 1536 and 2048 dimensions.
    /// </summary>
    public int? Dimension { get; set; }

    /// <summary>
    /// The output vector type. Defaults to <see cref="AlibabaEmbeddingOutputType.Dense"/>. Sparse-only output is not
    /// supported by the embedding interface, which requires dense number arrays.
    /// </summary>
    public AlibabaEmbeddingOutputType? OutputType { get; set; }

    /// <summary>Returns the options under <c>alibaba</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (TextType is { } textType)
        {
            json["textType"] = textType.ToWire();
        }

        if (Dimension is { } dimension)
        {
            json["dimension"] = dimension;
        }

        if (OutputType is { } outputType)
        {
            json["outputType"] = outputType.ToWire();
        }

        return new Dictionary<string, JsonElement>
        {
            [AlibabaProvider.ProviderId] = JsonSerializer.SerializeToElement(json),
        };
    }

    /// <summary>Parses <c>providerOptions.alibaba</c>. Maps to <c>parseProviderOptions</c> with <c>alibabaEmbeddingModelOptions</c>.</summary>
    /// <exception cref="InvalidArgumentException">An option has the wrong shape.</exception>
    public static AlibabaEmbeddingModelOptions? Parse(JsonElement? providerOptions)
    {
        if (
            providerOptions is not { ValueKind: JsonValueKind.Object } options
            || !options.TryGetProperty(AlibabaProvider.ProviderId, out var value)
            || value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined
        )
        {
            return null;
        }

        var error = ProviderOptionShape.Validate(value, Shape(), false);
        if (error != null)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                value.GetRawText(),
                "invalid alibaba provider options: " + error
            );
        }

        return new AlibabaEmbeddingModelOptions
        {
            TextType = AlibabaOptionWire.FromWire<AlibabaEmbeddingTextType>(
                Read(value, "textType")?.GetStringValue(),
                AlibabaOptionWire.ToWire
            ),
            Dimension = Read(value, "dimension")?.GetInt32(),
            OutputType = AlibabaOptionWire.FromWire<AlibabaEmbeddingOutputType>(
                Read(value, "outputType")?.GetStringValue(),
                AlibabaOptionWire.ToWire
            ),
        };
    }

    private static Dictionary<string, OptionValidator> Shape()
    {
        return new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
        {
            ["textType"] = ProviderOptionShape.Enum("query", "document"),
            ["dimension"] = ProviderOptionShape.Number(integer: true),
            ["outputType"] = ProviderOptionShape.Enum("dense", "sparse", "dense&sparse"),
        };
    }

    private static JsonElement? Read(JsonElement value, string name)
    {
        return
            value.TryGetProperty(name, out var property)
            && property.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined)
            ? property
            : null;
    }
}
