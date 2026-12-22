// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.HuggingFace;

/// <summary>
/// Hugging Face Responses options. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>HuggingFaceLanguageModelResponsesOptions</c> of <c>huggingface-responses-language-model-options.ts</c>.
/// </summary>
public sealed class HuggingFaceLanguageModelResponsesOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries =>
        ProviderOptionsJson.Wrap(HuggingFaceProvider.ProviderId, ToJson());

    /// <summary>Metadata stored with the response.</summary>
    public IReadOnlyDictionary<string, string>? Metadata { get; set; }

    /// <summary>System instructions of the request.</summary>
    public string? Instructions { get; set; }

    /// <summary>Whether to use strict JSON schema validation.</summary>
    public bool? StrictJsonSchema { get; set; }

    /// <summary>Reasoning effort passed to the model.</summary>
    public string? ReasoningEffort { get; set; }

    private JsonObject ToJson()
    {
        var json = new JsonObject();
        if (Metadata is { } metadataValue)
        {
            json["metadata"] = ProviderOptionsJson.StringMap(metadataValue);
        }

        if (Instructions is { } instructionsValue)
        {
            json["instructions"] = instructionsValue;
        }

        if (StrictJsonSchema is { } strictJsonSchemaValue)
        {
            json["strictJsonSchema"] = strictJsonSchemaValue;
        }

        if (ReasoningEffort is { } reasoningEffortValue)
        {
            json["reasoningEffort"] = reasoningEffortValue;
        }

        return json;
    }
}
