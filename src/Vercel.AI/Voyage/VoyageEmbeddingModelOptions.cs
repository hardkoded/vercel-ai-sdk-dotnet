// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Voyage;

/// <summary>Type of the embedded input.</summary>
public enum VoyageInputType
{
    /// <summary><c>query</c>.</summary>
    Query,

    /// <summary><c>document</c>.</summary>
    Document,
}

/// <summary>Data type of the returned embeddings.</summary>
public enum VoyageOutputDtype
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

/// <summary>
/// Voyage embedding options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>VoyageEmbeddingModelOptions</c> of
/// <c>voyage-embedding-model-options.ts</c>.
/// </summary>
public sealed class VoyageEmbeddingModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries =>
        ProviderOptionsJson.Wrap(VoyageProvider.ProviderId, ToJson());

    /// <summary>Type of the input.</summary>
    public VoyageInputType? InputType { get; set; }

    /// <summary>Whether over-length inputs are truncated.</summary>
    public bool? Truncation { get; set; }

    /// <summary>Number of dimensions of the output embeddings.</summary>
    public int? OutputDimension { get; set; }

    /// <summary>Data type of the returned embeddings.</summary>
    public VoyageOutputDtype? OutputDtype { get; set; }

    private JsonObject ToJson()
    {
        var json = new JsonObject();
        if (InputType is { } inputTypeValue)
        {
            json["inputType"] = ProviderOptionsJson.Lower(inputTypeValue);
        }

        if (Truncation is { } truncationValue)
        {
            json["truncation"] = truncationValue;
        }

        if (OutputDimension is { } outputDimensionValue)
        {
            json["outputDimension"] = outputDimensionValue;
        }

        if (OutputDtype is { } outputDtypeValue)
        {
            json["outputDtype"] = ProviderOptionsJson.Lower(outputDtypeValue);
        }

        return json;
    }
}
