// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Cohere;

/// <summary>Intended use of the embeddings. Maps to the <c>inputType</c> enum.</summary>
public enum CohereInputType
{
    /// <summary><c>search_document</c>.</summary>
    SearchDocument,

    /// <summary><c>search_query</c> (the default).</summary>
    SearchQuery,

    /// <summary><c>classification</c>.</summary>
    Classification,

    /// <summary><c>clustering</c>.</summary>
    Clustering,

    /// <summary><c>image</c>.</summary>
    Image,
}

/// <summary>How inputs that exceed the token limit are truncated. Maps to the <c>truncate</c> enum.</summary>
public enum CohereTruncate
{
    /// <summary><c>NONE</c>.</summary>
    None,

    /// <summary><c>START</c>.</summary>
    Start,

    /// <summary><c>END</c>.</summary>
    End,
}

/// <summary>The format of the returned embeddings. Maps to the <c>embeddingType</c> enum.</summary>
public enum CohereEmbeddingType
{
    /// <summary><c>float</c>.</summary>
    Float,

    /// <summary><c>int8</c>.</summary>
    Int8,

    /// <summary><c>uint8</c>.</summary>
    Uint8,

    /// <summary><c>binary</c>.</summary>
    Binary,

    /// <summary><c>ubinary</c>.</summary>
    Ubinary,
}

/// <summary>A part of the content of one embedding value: an image or text.</summary>
public sealed class CohereEmbeddingContentPart
{
    private CohereEmbeddingContentPart(JsonObject json) => Json = json;

    internal JsonObject Json { get; }

    /// <summary>An image given as a base64 data URI in <c>image/jpeg</c>, <c>image/png</c>, <c>image/webp</c> or <c>image/gif</c> format.</summary>
    public static CohereEmbeddingContentPart FromImageUrl(string url) =>
        new(
            new JsonObject
            {
                ["type"] = "image_url",
                ["image_url"] = new JsonObject { ["url"] = url },
            }
        );

    /// <summary>A text part.</summary>
    public static CohereEmbeddingContentPart FromText(string text) =>
        new(new JsonObject { ["type"] = "text", ["text"] = text });
}

/// <summary>
/// Cohere embedding options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>CohereEmbeddingModelOptions</c> of
/// <c>cohere-embedding-options.ts</c>.
/// </summary>
public sealed class CohereEmbeddingModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Intended use of the embeddings.</summary>
    public CohereInputType? InputType { get; set; }

    /// <summary>How inputs that exceed the token limit are truncated.</summary>
    public CohereTruncate? Truncate { get; set; }

    /// <summary>The format of the returned embeddings.</summary>
    public CohereEmbeddingType? EmbeddingType { get; set; }

    /// <summary>The output dimension: 256, 512, 768, 1024, 1536 or 2048.</summary>
    public int? OutputDimension { get; set; }

    /// <summary>
    /// One entry per value: the parts that are sent after the text of the value at the same index, or null for a
    /// text-only value.
    /// </summary>
    public IReadOnlyList<IReadOnlyList<CohereEmbeddingContentPart>?>? Content { get; set; }

    /// <summary>Returns the options under <c>cohere</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (InputType is { } inputType)
        {
            json["inputType"] = inputType switch
            {
                CohereInputType.SearchDocument => "search_document",
                CohereInputType.SearchQuery => "search_query",
                _ => inputType.ToString().ToLowerInvariant(),
            };
        }

        if (Truncate is { } truncate)
        {
            json["truncate"] = truncate.ToString().ToUpperInvariant();
        }

        if (EmbeddingType is { } embeddingType)
        {
            json["embeddingType"] = embeddingType.ToString().ToLowerInvariant();
        }

        if (OutputDimension is { } outputDimension)
        {
            json["outputDimension"] = outputDimension;
        }

        if (Content is { } content)
        {
            var entries = new JsonArray();
            foreach (var entry in content)
            {
                if (entry is null)
                {
                    entries.Add(null);
                    continue;
                }

                var parts = new JsonArray();
                foreach (var part in entry)
                {
                    parts.Add(part.Json.DeepClone());
                }

                entries.Add(parts);
            }

            json["content"] = entries;
        }

        return new Dictionary<string, JsonElement>
        {
            [CohereProvider.ProviderName] = JsonStrings.SerializeToElement(json),
        };
    }
}
