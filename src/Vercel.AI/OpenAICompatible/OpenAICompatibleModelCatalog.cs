// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.OpenAICompatible;

/// <summary>
/// Options are declared by the adapter; support depends on the configured backend. Maps to <c>openaiCompatibleProviderOptions</c> in
/// <c>openai-compatible-model-catalog.ts</c>.
/// </summary>
internal static class OpenAICompatibleProviderOptions
{
    /// <summary>Upstream <c>openaiCompatibleProviderOptions.language</c>.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["user"] = new(
                "A unique identifier representing your end-user, which can help providers to monitor and detect abuse."
            ),
            ["reasoningEffort"] = new(
                "Reasoning effort for reasoning models. Defaults to `medium`. Set to `null` to send `\"reasoning_effort\": null`, for providers that treat an explicit `null` differently from an omitted field."
            ),
            ["textVerbosity"] = new(
                "Controls the verbosity of the generated text. Defaults to `medium`."
            ),
            ["strictJsonSchema"] = new(
                "Whether to use strict JSON schema validation. When true, the model uses constrained decoding to guarantee schema compliance. Only used when the provider supports structured outputs and a schema is provided."
            ),
            ["echo"] = new("Echo back the prompt in addition to the completion."),
            ["logitBias"] = new(
                "Modify the likelihood of specified tokens appearing in the completion. Accepts a JSON object that maps tokens (specified by their token ID in the GPT tokenizer) to an associated bias value from -100 to 100."
            ),
            ["suffix"] = new("The suffix that comes after a completion of inserted text."),
        };

    /// <summary>Upstream <c>openaiCompatibleProviderOptions.embedding</c>.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Embedding =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["dimensions"] = new(
                "The number of dimensions the resulting output embeddings should have. Only supported in text-embedding-3 and later models."
            ),
            ["user"] = new(
                "A unique identifier representing your end-user, which can help providers to monitor and detect abuse."
            ),
        };

    /// <summary>Upstream <c>openaiCompatibleProviderOptions.image</c>.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Image =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["size"] = new(
                "Dimensions of the generated image. Supported values depend on the provider and model."
            ),
            ["quality"] = new(
                "Quality of the generated image. Supported values depend on the provider and model."
            ),
            ["output_format"] = new(
                "File format of the generated image. Supported values depend on the provider and model."
            ),
            ["output_compression"] = new("Compression level for JPEG and WebP images."),
            ["background"] = new(
                "Background behavior for the generated image. Supported values depend on the provider and model."
            ),
        };
}

/// <summary>The adapter's request defaults. Maps to <c>openaiCompatibleRequestDefaults</c>.</summary>
internal static class OpenAICompatibleRequestDefaults
{
    /// <summary>Upstream <c>embedding.maxEmbeddingsPerCall</c>.</summary>
    public const int MaxEmbeddingsPerCall = 2048;

    /// <summary>Upstream <c>image.maxImagesPerCall</c>.</summary>
    public const int MaxImagesPerCall = 10;
}

/// <summary>
/// The model catalog of the adapter. This protocol accepts arbitrary model ids, so undeclared backend capabilities
/// remain unknown. Maps to <c>openai-compatible-model-catalog.ts</c>.
/// </summary>
internal static class OpenAICompatibleModelCatalog
{
    /// <summary>
    /// An arbitrary configured model; this adapter does not own a hosted inventory. Maps to
    /// <c>openaiCompatibleModelCatalog</c>.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, ModelEntry<object>> Entries = new Dictionary<
        string,
        ModelEntry<object>
    >(StringComparer.Ordinal)
    {
        ["*"] = GetOpenAICompatibleModelEntry("*"),
    };

    /// <summary>Returns the entry of any model id. Maps to <c>getOpenAICompatibleModelEntry</c>.</summary>
    public static ModelEntry<object> GetOpenAICompatibleModelEntry(string modelId) =>
        new()
        {
            Capabilities = new ModelCapabilities
            {
                Language = new LanguageCapabilities(),
                Image = new ImageCapabilities
                {
                    SizesDescription = "Depends on the configured backend and model.",
                    FileInput = ModelCapability.Unknown,
                    MaskInput = ModelCapability.Unknown,
                    MaxImagesPerCall = OpenAICompatibleRequestDefaults.MaxImagesPerCall,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Language = Unknown(OpenAICompatibleProviderOptions.Language),
                Embedding = Unknown(OpenAICompatibleProviderOptions.Embedding),
                Image = Unknown(OpenAICompatibleProviderOptions.Image),
            },
        };

    private static Dictionary<string, ModelCapability> Unknown(
        IReadOnlyDictionary<string, ProviderOptionDefinition> options
    ) =>
        options.Keys.ToDictionary(key => key, _ => ModelCapability.Unknown, StringComparer.Ordinal);
}
