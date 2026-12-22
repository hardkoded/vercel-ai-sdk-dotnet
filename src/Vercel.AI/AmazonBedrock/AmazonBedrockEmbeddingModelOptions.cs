// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.AmazonBedrock;

/// <summary>Purpose of a Nova embedding. Maps to the <c>embeddingPurpose</c> enum.</summary>
public enum AmazonBedrockEmbeddingPurpose
{
    /// <summary><c>GENERIC_INDEX</c>.</summary>
    GenericIndex,

    /// <summary><c>TEXT_RETRIEVAL</c>.</summary>
    TextRetrieval,

    /// <summary><c>IMAGE_RETRIEVAL</c>.</summary>
    ImageRetrieval,

    /// <summary><c>VIDEO_RETRIEVAL</c>.</summary>
    VideoRetrieval,

    /// <summary><c>DOCUMENT_RETRIEVAL</c>.</summary>
    DocumentRetrieval,

    /// <summary><c>AUDIO_RETRIEVAL</c>.</summary>
    AudioRetrieval,

    /// <summary><c>GENERIC_RETRIEVAL</c>.</summary>
    GenericRetrieval,

    /// <summary><c>CLASSIFICATION</c>.</summary>
    Classification,

    /// <summary><c>CLUSTERING</c>.</summary>
    Clustering,
}

/// <summary>Input type of a Cohere embedding. Maps to the <c>inputType</c> enum.</summary>
public enum AmazonBedrockEmbeddingInputType
{
    /// <summary><c>search_document</c>.</summary>
    SearchDocument,

    /// <summary><c>search_query</c>.</summary>
    SearchQuery,

    /// <summary><c>classification</c>.</summary>
    Classification,

    /// <summary><c>clustering</c>.</summary>
    Clustering,
}

/// <summary>Truncation of an input that is too long. Maps to the <c>truncate</c> enum.</summary>
public enum AmazonBedrockEmbeddingTruncate
{
    /// <summary><c>NONE</c>.</summary>
    None,

    /// <summary><c>START</c>.</summary>
    Start,

    /// <summary><c>END</c>.</summary>
    End,
}

/// <summary>
/// Amazon Bedrock embedding options. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>AmazonBedrockEmbeddingModelOptions</c>.
/// </summary>
public sealed class AmazonBedrockEmbeddingModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries
    {
        get
        {
            var json = new JsonObject();
            if (Dimensions is { } dimensions)
            {
                json["dimensions"] = dimensions;
            }

            if (Normalize is { } normalize)
            {
                json["normalize"] = normalize;
            }

            if (EmbeddingDimension is { } embeddingDimension)
            {
                json["embeddingDimension"] = embeddingDimension;
            }

            if (EmbeddingPurpose is { } purpose)
            {
                json["embeddingPurpose"] = ProviderOptionsJson.Upper(purpose);
            }

            if (InputType is { } inputType)
            {
                json["inputType"] = ProviderOptionsJson.Lower(inputType);
            }

            if (Truncate is { } truncate)
            {
                json["truncate"] = ProviderOptionsJson.Upper(truncate);
            }

            if (OutputDimension is { } outputDimension)
            {
                json["outputDimension"] = outputDimension;
            }

            return ProviderOptionsJson.Wrap("amazonBedrock", json);
        }
    }

    /// <summary>Titan v2 output dimensions: 1024, 512 or 256.</summary>
    public int? Dimensions { get; set; }

    /// <summary>Normalizes Titan v2 embeddings. Defaults to true.</summary>
    public bool? Normalize { get; set; }

    /// <summary>Nova output dimensions: 256, 384, 1024 or 3072.</summary>
    public int? EmbeddingDimension { get; set; }

    /// <summary>Purpose of a Nova embedding.</summary>
    public AmazonBedrockEmbeddingPurpose? EmbeddingPurpose { get; set; }

    /// <summary>Input type of a Cohere embedding.</summary>
    public AmazonBedrockEmbeddingInputType? InputType { get; set; }

    /// <summary>Truncation of Cohere and Nova embeddings.</summary>
    public AmazonBedrockEmbeddingTruncate? Truncate { get; set; }

    /// <summary>Cohere v4 output dimensions: 256, 512, 1024 or 1536.</summary>
    public int? OutputDimension { get; set; }
}
