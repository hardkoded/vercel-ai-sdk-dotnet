// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.TogetherAI;

/// <summary>Known options accepted under <c>providerOptions.togetherai</c>. Upstream <c>togetherAIProviderOptions</c>.</summary>
public static class TogetherAIProviderOptions
{
    /// <summary>Embedding options (upstream <c>togetherAIProviderOptions.embedding</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Embedding =
        new Dictionary<string, ProviderOptionDefinition>
        {
            ["dimensions"] = new(
                "The number of dimensions the resulting output embeddings should have.\nOnly supported in text-embedding-3 and later models."
            ),
            ["user"] = new(
                "A unique identifier representing your end-user, which can help providers to\nmonitor and detect abuse."
            ),
        };

    /// <summary>Language options (upstream <c>togetherAIProviderOptions.language</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>
        {
            ["user"] = new(
                "A unique identifier representing your end-user, which can help providers to\nmonitor and detect abuse."
            ),
            ["reasoningEffort"] = new(
                "Reasoning effort for reasoning models. Defaults to `medium`.\n\nSet to `null` to send `\"reasoning_effort\": null`, for providers that treat\nan explicit `null` differently from an omitted field."
            ),
            ["textVerbosity"] = new(
                "Controls the verbosity of the generated text. Defaults to `medium`."
            ),
            ["strictJsonSchema"] = new(
                "Whether to use strict JSON schema validation.\nWhen true, the model uses constrained decoding to guarantee schema compliance.\nOnly used when the provider supports structured outputs and a schema is provided."
            ),
            ["echo"] = new("Echo back the prompt in addition to the completion."),
            ["logitBias"] = new(
                "Modify the likelihood of specified tokens appearing in the completion.\n\nAccepts a JSON object that maps tokens (specified by their token ID in\nthe GPT tokenizer) to an associated bias value from -100 to 100."
            ),
            ["suffix"] = new("The suffix that comes after a completion of inserted text."),
        };

    /// <summary>Image options (upstream <c>togetherAIProviderOptions.image</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Image =
        new Dictionary<string, ProviderOptionDefinition>
        {
            ["steps"] = new("Number of generation steps. Higher values can improve quality."),
            ["guidance"] = new("Guidance scale for image generation."),
            ["negative_prompt"] = new("Negative prompt to guide what to avoid."),
            ["disable_safety_checker"] = new(
                "Disable the safety checker for image generation. When true, the API will not reject images flagged as potentially NSFW. Not available for Flux Schnell Free and Flux Pro models."
            ),
        };

    /// <summary>Reranking options (upstream <c>togetherAIProviderOptions.reranking</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Reranking =
        new Dictionary<string, ProviderOptionDefinition>
        {
            ["rankFields"] = new(
                "List of keys in the JSON Object document to rank by. Defaults to use all supplied keys for ranking."
            ),
        };
}

/// <summary>Structured output capabilities of a Together AI language model. Maps to the catalog's <c>structuredOutput</c>.</summary>
public sealed class TogetherAIStructuredOutputCapabilities
{
    /// <summary>Upstream <c>jsonSchema</c>: verified to honor <c>response_format: { type: 'json_schema' }</c>. False means the request uses <c>json_object</c> and drops the schema.</summary>
    public bool JsonSchema { get; init; }
}

/// <summary>Language capabilities of a Together AI model. Maps to the catalog's <c>LanguageCapabilities</c>.</summary>
public sealed class TogetherAILanguageCapabilities : LanguageCapabilities
{
    /// <summary>Upstream <c>structuredOutput</c>.</summary>
    public TogetherAIStructuredOutputCapabilities StructuredOutput { get; init; } = new();
}

/// <summary>Embedding capabilities of a Together AI model. Upstream spreads <c>maxTokens</c> into <c>capabilities.embedding</c>.</summary>
public sealed class TogetherAIEmbeddingCapabilities : EmbeddingCapabilities
{
    /// <summary>Upstream <c>maxTokens</c>: maximum input tokens.</summary>
    public int MaxTokens { get; init; }
}

/// <summary>Image capabilities of a Together AI model. Maps to the catalog's <c>ImageCapabilities</c>.</summary>
public sealed class TogetherAIImageCapabilities : ImageCapabilities
{
    /// <summary>Upstream <c>diffusion</c>: false for models that do not accept the image provider options.</summary>
    public bool Diffusion { get; init; } = true;

    /// <summary>Upstream <c>editingDescription</c>: the editing mode, only on a model that edits images. Null when none.</summary>
    public string? EditingDescription { get; init; }
}

/// <summary>Maps to the image part of the <c>requestConfig</c> of a Together AI model entry. Carries the <c>diffusion</c> flag upstream spreads into <c>capabilities.image</c>.</summary>
internal sealed class TogetherAIRequestConfig
{
    /// <summary>False for models that reject the diffusion options and the seed. Maps to <c>diffusion</c>.</summary>
    public bool Diffusion { get; init; } = true;
}

/// <summary>Maps to <c>togetherai-model-catalog.ts</c>. Only the image entries are ported.</summary>
internal static class TogetherAIModelCatalog
{
    private static readonly HashSet<string> FileInputModels = new(StringComparer.Ordinal)
    {
        "black-forest-labs/FLUX.1-kontext-pro",
        "black-forest-labs/FLUX.1-kontext-max",
        "black-forest-labs/FLUX.1-kontext-dev",
        "black-forest-labs/FLUX.1-canny",
        "black-forest-labs/FLUX.1-depth",
        "black-forest-labs/FLUX.1-redux",
        "black-forest-labs/FLUX.2-pro",
        "black-forest-labs/FLUX.2-flex",
    };

    // The order of the `imageModelDefinitions` rows.
    private static readonly string[] ImageModelIds =
    [
        "stabilityai/stable-diffusion-xl-base-1.0",
        "black-forest-labs/FLUX.1-dev",
        "black-forest-labs/FLUX.1-dev-lora",
        "black-forest-labs/FLUX.1-schnell",
        "black-forest-labs/FLUX.1-canny",
        "black-forest-labs/FLUX.1-depth",
        "black-forest-labs/FLUX.1-redux",
        "black-forest-labs/FLUX.1.1-pro",
        "black-forest-labs/FLUX.1-pro",
        "black-forest-labs/FLUX.1-schnell-Free",
        "black-forest-labs/FLUX.1-kontext-pro",
        "black-forest-labs/FLUX.1-kontext-max",
        "black-forest-labs/FLUX.1-kontext-dev",
        "black-forest-labs/FLUX.2-pro",
        "black-forest-labs/FLUX.2-flex",
        "black-forest-labs/FLUX.2-dev",
        "google/gemini-3-pro-image",
    ];

    // Maps to `editingDescription` of the image rows.
    private static readonly Dictionary<string, string> EditingDescriptions = new(
        StringComparer.Ordinal
    )
    {
        ["black-forest-labs/FLUX.1-kontext-pro"] = "Production quality, balanced speed",
        ["black-forest-labs/FLUX.1-kontext-max"] = "Maximum image fidelity",
        ["black-forest-labs/FLUX.1-kontext-dev"] = "Development and experimentation",
        ["black-forest-labs/FLUX.2-pro"] = "High fidelity single-image editing",
        ["black-forest-labs/FLUX.2-flex"] =
            "Single-image editing with adjustable steps and guidance",
    };

    private static readonly HashSet<string> NoFileInputModels = new(StringComparer.Ordinal)
    {
        "stabilityai/stable-diffusion-xl-base-1.0",
        "black-forest-labs/FLUX.1-dev",
        "black-forest-labs/FLUX.1-dev-lora",
        "black-forest-labs/FLUX.1-schnell",
        "black-forest-labs/FLUX.1.1-pro",
        "black-forest-labs/FLUX.1-pro",
        "black-forest-labs/FLUX.1-schnell-Free",
        "black-forest-labs/FLUX.2-dev",
        "google/gemini-3-pro-image",
    };

    /// <summary>Returns the entry of an image model. Maps to <c>getTogetherAIImageModelEntry</c>.</summary>
    internal static ModelEntry<TogetherAIRequestConfig> GetTogetherAIImageModelEntry(string modelId)
    {
        var fileInput =
            FileInputModels.Contains(modelId) ? ModelCapability.Supported
            : NoFileInputModels.Contains(modelId) ? ModelCapability.Unsupported
            : ModelCapability.Unknown;
        return new ModelEntry<TogetherAIRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Image = new TogetherAIImageCapabilities
                {
                    Diffusion = modelId != "google/gemini-3-pro-image",
                    EditingDescription = EditingDescriptions.TryGetValue(modelId, out var editing)
                        ? editing
                        : null,
                    SizesDescription =
                        "Explicit width and height; accepted dimensions depend on the model.",
                    FileInput = fileInput,
                    MaskInput = fileInput.IsUnknown
                        ? ModelCapability.Unknown
                        : ModelCapability.Unsupported,
                    MaxImagesPerCall = 1,
                },
            },
            RequestConfig = new TogetherAIRequestConfig
            {
                Diffusion = modelId != "google/gemini-3-pro-image",
            },
        };
    }

    // Maps to `languageModelDefinitions`: model id, the APIs whose model id types list it, whether it is in the
    // exported catalog, image input, object generation (null is 'unknown'), function tools ("unknown", "none",
    // "tools" or "streaming") and verified json_schema support (not part of the shared public capability types).
    private static readonly (
        string Id,
        string[] Endpoints,
        bool InCatalog,
        bool? Image,
        bool? ObjectGeneration,
        string FunctionTools,
        bool JsonSchema
    )[] LanguageModelDefinitions =
    [
        ("moonshotai/Kimi-K2.5", ["chat"], true, true, true, "streaming", false),
        ("Qwen/Qwen3.5-397B-A17B", ["chat"], true, true, true, "streaming", false),
        ("MiniMaxAI/MiniMax-M2.5", ["chat"], true, false, true, "streaming", false),
        ("zai-org/GLM-5", ["chat"], true, false, true, "streaming", false),
        ("deepseek-ai/DeepSeek-V3.1", ["chat"], true, false, true, "streaming", false),
        ("openai/gpt-oss-120b", ["chat"], true, false, true, "streaming", true),
        ("openai/gpt-oss-20b", ["chat"], true, false, true, "streaming", false),
        (
            "meta-llama/Llama-4-Maverick-17B-128E-Instruct-FP8",
            ["chat"],
            true,
            true,
            true,
            "streaming",
            false
        ),
        ("meta-llama/Llama-3.3-70B-Instruct-Turbo", ["chat"], true, null, null, "unknown", false),
        (
            "meta-llama/Meta-Llama-3.1-8B-Instruct-Turbo",
            ["chat"],
            true,
            null,
            null,
            "unknown",
            false
        ),
        (
            "meta-llama/Meta-Llama-3.1-70B-Instruct-Turbo",
            ["chat"],
            true,
            null,
            null,
            "unknown",
            false
        ),
        (
            "meta-llama/Meta-Llama-3.1-405B-Instruct-Turbo",
            ["chat"],
            true,
            null,
            null,
            "unknown",
            false
        ),
        ("meta-llama/Meta-Llama-3-8B-Instruct-Turbo", ["chat"], true, null, null, "unknown", false),
        (
            "meta-llama/Meta-Llama-3-70B-Instruct-Turbo",
            ["chat"],
            true,
            null,
            null,
            "unknown",
            false
        ),
        ("meta-llama/Llama-3.2-3B-Instruct-Turbo", ["chat"], true, null, null, "unknown", false),
        ("meta-llama/Meta-Llama-3-8B-Instruct-Lite", ["chat"], true, null, null, "unknown", false),
        ("meta-llama/Meta-Llama-3-70B-Instruct-Lite", ["chat"], true, null, null, "unknown", false),
        ("meta-llama/Llama-3-8b-chat-hf", ["chat"], true, null, null, "unknown", false),
        ("meta-llama/Llama-3-70b-chat-hf", ["chat"], true, null, null, "unknown", false),
        ("nvidia/Llama-3.1-Nemotron-70B-Instruct-HF", ["chat"], true, null, null, "unknown", false),
        (
            "Qwen/Qwen2.5-Coder-32B-Instruct",
            ["chat", "completion"],
            true,
            null,
            null,
            "unknown",
            false
        ),
        ("Qwen/QwQ-32B-Preview", ["chat"], true, null, null, "unknown", false),
        ("microsoft/WizardLM-2-8x22B", ["chat"], true, null, null, "unknown", false),
        ("google/gemma-2-27b-it", ["chat"], true, null, null, "unknown", false),
        ("google/gemma-2-9b-it", ["chat"], true, null, null, "unknown", false),
        ("databricks/dbrx-instruct", ["chat"], true, null, null, "unknown", false),
        ("deepseek-ai/deepseek-llm-67b-chat", ["chat"], true, null, null, "unknown", false),
        ("deepseek-ai/DeepSeek-V3", ["chat"], true, null, null, "unknown", false),
        ("deepseek-ai/DeepSeek-V4-Flash-0731", ["chat"], true, null, null, "unknown", true),
        ("google/gemma-2b-it", ["chat"], true, null, null, "unknown", false),
        ("Gryphe/MythoMax-L2-13b", ["chat"], true, null, null, "unknown", false),
        ("meta-llama/Llama-2-13b-chat-hf", ["chat"], true, null, null, "unknown", false),
        ("mistralai/Mistral-7B-Instruct-v0.1", ["chat"], true, null, null, "unknown", false),
        ("mistralai/Mistral-7B-Instruct-v0.2", ["chat"], true, null, null, "unknown", false),
        ("mistralai/Mistral-7B-Instruct-v0.3", ["chat"], true, null, null, "unknown", false),
        ("mistralai/Mixtral-8x7B-Instruct-v0.1", ["chat"], true, null, null, "unknown", false),
        ("mistralai/Mixtral-8x22B-Instruct-v0.1", ["chat"], true, null, null, "unknown", false),
        (
            "NousResearch/Nous-Hermes-2-Mixtral-8x7B-DPO",
            ["chat"],
            true,
            null,
            null,
            "unknown",
            false
        ),
        ("Qwen/Qwen2.5-7B-Instruct-Turbo", ["chat"], true, null, null, "unknown", false),
        ("Qwen/Qwen2.5-72B-Instruct-Turbo", ["chat"], true, null, null, "unknown", false),
        ("Qwen/Qwen2-72B-Instruct", ["chat"], true, null, null, "unknown", false),
        ("upstage/SOLAR-10.7B-Instruct-v1.0", ["chat"], true, null, null, "unknown", false),
        ("meta-llama/Llama-2-70b-hf", ["completion"], true, null, null, "unknown", false),
        ("mistralai/Mistral-7B-v0.1", ["completion"], true, null, null, "unknown", false),
        ("mistralai/Mixtral-8x7B-v0.1", ["completion"], true, null, null, "unknown", false),
        ("Meta-Llama/Llama-Guard-7b", ["completion"], true, null, null, "unknown", false),
        ("codellama/CodeLlama-34b-Instruct-hf", ["completion"], true, null, null, "unknown", false),
        ("deepseek-ai/DeepSeek-V4.1-Flash", [], false, null, null, "unknown", true),
        ("deepseek-ai/DeepSeek-V4.1-Flash-1017", [], false, null, null, "unknown", true),
        ("zai-org/GLM-5.2", [], false, null, null, "unknown", true),
        ("zai-org/GLM-5.3-Flash", [], false, null, null, "unknown", true),
        ("moonshotai/Kimi-K3", [], false, null, null, "unknown", true),
        ("MiniMaxAI/MiniMax-M3.1-Flash", [], false, null, null, "unknown", true),
    ];

    // Maps to `embeddingModelDefinitions`: model id, default dimensions and max tokens (null: not documented).
    private static readonly (
        string Id,
        int? DefaultDimensions,
        int? MaxTokens
    )[] EmbeddingModelDefinitions =
    [
        ("togethercomputer/m2-bert-80M-2k-retrieval", null, null),
        ("togethercomputer/m2-bert-80M-32k-retrieval", null, null),
        ("togethercomputer/m2-bert-80M-8k-retrieval", null, null),
        ("WhereIsAI/UAE-Large-V1", null, null),
        ("BAAI/bge-large-en-v1.5", 1024, 512),
        ("Alibaba-NLP/gte-modernbert-base", 768, 8192),
        ("intfloat/multilingual-e5-large-instruct", 1024, 514),
        ("BAAI/bge-base-en-v1.5", null, null),
        ("sentence-transformers/msmarco-bert-base-dot-v5", null, null),
        ("bert-base-uncased", null, null),
    ];

    private static readonly string[] RerankingModelIds =
    [
        "Salesforce/Llama-Rank-v1",
        "mixedbread-ai/Mxbai-Rerank-Large-V2",
    ];

    /// <summary>
    /// The APIs whose model id types list a language model. Maps to
    /// <c>togetherAILanguageModelDefinitions[modelId].endpoints</c>; empty for a model that is not listed.
    /// </summary>
    internal static IReadOnlyList<string> GetLanguageModelEndpoints(string modelId)
    {
        foreach (var row in LanguageModelDefinitions)
        {
            if (row.Id == modelId)
            {
                return row.Endpoints;
            }
        }

        return [];
    }

    /// <summary>
    /// Entries of every model in the exported catalog. Maps to <c>togetheraiModelCatalog</c>; renamed because C# does
    /// not allow a member named like its class.
    /// </summary>
    public static IReadOnlyDictionary<string, ModelEntry<object>> Entries { get; } =
        CreateEntries();

    private static Dictionary<string, ModelEntry<object>> CreateEntries()
    {
        var entries = new Dictionary<string, ModelEntry<object>>(StringComparer.Ordinal);
        foreach (var row in LanguageModelDefinitions)
        {
            if (row.InCatalog)
            {
                entries[row.Id] = CreateLanguageModelEntry(
                    row.Image,
                    row.ObjectGeneration,
                    row.FunctionTools,
                    row.JsonSchema
                );
            }
        }

        foreach (var id in ImageModelIds)
        {
            var image = GetTogetherAIImageModelEntry(id);
            var diffusion = image.RequestConfig!.Diffusion;
            entries[id] = new ModelEntry<object>
            {
                Capabilities = image.Capabilities,
                ProviderOptions = new ModelProviderOptions
                {
                    Image = TogetherAIProviderOptions.Image.Keys.ToDictionary(
                        key => key,
                        _ => diffusion ? ModelCapability.Supported : ModelCapability.Unsupported,
                        StringComparer.Ordinal
                    ),
                },
            };
        }

        foreach (var (id, defaultDimensions, maxTokens) in EmbeddingModelDefinitions)
        {
            entries[id] = CreateEmbeddingModelEntry(defaultDimensions, maxTokens);
        }

        foreach (var id in RerankingModelIds)
        {
            entries[id] = GetTogetherAIRerankingModelEntry();
        }

        return entries;
    }

    private static ModelCapability Cap(bool? value) =>
        value is null ? ModelCapability.Unknown
        : value.Value ? ModelCapability.Supported
        : ModelCapability.Unsupported;

    private static ModelEntry<object> CreateLanguageModelEntry(
        bool? image,
        bool? objectGeneration,
        string functionTools,
        bool jsonSchema
    )
    {
        return new ModelEntry<object>
        {
            Capabilities = new ModelCapabilities
            {
                Language = new TogetherAILanguageCapabilities
                {
                    StructuredOutput = new TogetherAIStructuredOutputCapabilities
                    {
                        JsonSchema = jsonSchema,
                    },
                    Inputs = new LanguageInputCapabilities
                    {
                        Image = Cap(image),
                        Audio = ModelCapability.Unknown,
                    },
                    ObjectGeneration = Cap(objectGeneration),
                    Tools = new LanguageToolCapabilities
                    {
                        Usage =
                            functionTools == "unknown"
                                ? ModelCapability.Unknown
                                : Cap(functionTools != "none"),
                        Streaming =
                            functionTools == "unknown"
                                ? ModelCapability.Unknown
                                : Cap(functionTools == "streaming"),
                    },
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Language = TogetherAIProviderOptions.Language.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
        };
    }

    private static ModelEntry<object> CreateEmbeddingModelEntry(
        int? defaultDimensions,
        int? maxTokens
    )
    {
        return new ModelEntry<object>
        {
            Capabilities = new ModelCapabilities
            {
                Embedding =
                    defaultDimensions is null || maxTokens is null
                        ? null
                        : new TogetherAIEmbeddingCapabilities
                        {
                            DefaultDimensions = defaultDimensions,
                            CustomDimensions = ModelCapability.Unknown,
                            MaxTokens = maxTokens.Value,
                        },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Embedding = TogetherAIProviderOptions.Embedding.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
        };
    }

    /// <summary>Maps to <c>getTogetherAIRerankingModelEntry</c>.</summary>
    private static ModelEntry<object> GetTogetherAIRerankingModelEntry()
    {
        return new ModelEntry<object>
        {
            Capabilities = new ModelCapabilities
            {
                Reranking = new RerankingCapabilities
                {
                    Documents = new RerankingDocumentCapabilities
                    {
                        Text = ModelCapability.Supported,
                        Object = ModelCapability.Supported,
                    },
                    TopN = ModelCapability.Supported,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Reranking = TogetherAIProviderOptions.Reranking.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Supported,
                    StringComparer.Ordinal
                ),
            },
        };
    }
}
