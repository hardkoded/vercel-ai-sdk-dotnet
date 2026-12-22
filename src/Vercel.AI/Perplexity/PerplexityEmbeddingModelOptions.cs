// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Perplexity;

/// <summary>Encoding format of Perplexity embeddings.</summary>
public enum PerplexityEncodingFormat
{
    /// <summary><c>base64_int8</c>: signed int8 values, compared by cosine similarity.</summary>
    Base64Int8,

    /// <summary><c>base64_binary</c>: packed bits, compared by Hamming distance.</summary>
    Base64Binary,
}

/// <summary>
/// Perplexity embedding options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>PerplexityEmbeddingModelOptions</c>
/// of <c>perplexity-embedding-model-options.ts</c>.
/// </summary>
public sealed class PerplexityEmbeddingModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries =>
        ProviderOptionsJson.Wrap(PerplexityProvider.ProviderId, ToJson());

    /// <summary>Number of dimensions of the output embeddings.</summary>
    public int? Dimensions { get; set; }

    /// <summary>Encoding format returned by the API.</summary>
    public PerplexityEncodingFormat? EncodingFormat { get; set; }

    private JsonObject ToJson()
    {
        var json = new JsonObject();
        if (Dimensions is { } dimensionsValue)
        {
            json["dimensions"] = dimensionsValue;
        }

        if (EncodingFormat is { } encodingFormatValue)
        {
            json["encodingFormat"] =
                encodingFormatValue == PerplexityEncodingFormat.Base64Binary
                    ? "base64_binary"
                    : "base64_int8";
        }

        return json;
    }
}
