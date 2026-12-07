// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.DeepInfra;

/// <summary>Known options accepted under <c>providerOptions.deepinfra</c>. Upstream <c>deepInfraProviderOptions</c>.</summary>
public static class DeepInfraProviderOptions
{
    /// <summary>Embedding options (upstream <c>deepInfraProviderOptions.embedding</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Embedding =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["dimensions"] = new(
                "The number of dimensions the resulting output embeddings should have.\nOnly supported in text-embedding-3 and later models."
            ),
            ["user"] = new(
                "A unique identifier representing your end-user, which can help providers to\nmonitor and detect abuse."
            ),
        };

    /// <summary>Language options (upstream <c>deepInfraProviderOptions.language</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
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

    /// <summary>Image options (upstream <c>deepInfraProviderOptions.image</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Image =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["negative_prompt"] = new("negative_prompt"),
            ["num_inference_steps"] = new("num_inference_steps"),
            ["guidance_scale"] = new("guidance_scale"),
            ["guidance"] = new("guidance"),
            ["response_format"] = new("response_format"),
            ["quality"] = new("quality"),
            ["style"] = new("style"),
            ["user"] = new("user"),
        };
}

/// <summary>Structured output support of a DeepInfra language model. Upstream <c>structuredOutput</c>.</summary>
public sealed class DeepInfraStructuredOutputCapabilities
{
    /// <summary>Whether JSON schemas are forwarded.</summary>
    public bool JsonSchema { get; init; }
}

/// <summary>The language capabilities of a DeepInfra model: the shared <see cref="LanguageCapabilities"/> plus <see cref="StructuredOutput"/>.</summary>
public sealed class DeepInfraLanguageCapabilities : LanguageCapabilities
{
    /// <summary>Upstream <c>structuredOutput</c>.</summary>
    public DeepInfraStructuredOutputCapabilities StructuredOutput { get; init; } = new();
}

/// <summary>Embedding capabilities of a DeepInfra model. Upstream spreads <c>maxTokens</c> into <c>capabilities.embedding</c>.</summary>
public sealed class DeepInfraEmbeddingCapabilities : EmbeddingCapabilities
{
    /// <summary>Upstream <c>maxTokens</c>: maximum input tokens.</summary>
    public int MaxTokens { get; init; }
}

/// <summary>What a DeepInfra language model does with function tools. Upstream <c>FunctionTools</c>.</summary>
internal enum FunctionTools
{
    /// <summary>Upstream <c>'unknown'</c>.</summary>
    Unknown,

    /// <summary>Upstream <c>false</c>.</summary>
    None,

    /// <summary>Upstream <c>[]</c>: calls tools, but not in a streamed response.</summary>
    NonStreaming,

    /// <summary>Upstream <c>['streaming']</c>.</summary>
    Streaming,
}

/// <summary>DeepInfra model catalog. Upstream <c>deepinfra-model-catalog.ts</c>.</summary>
internal static class DeepInfraModelCatalog
{
    // Language model matrix. Upstream languageModelDefinitions: id, image, objectGeneration, function tools.
    private static readonly (
        string ModelId,
        ModelCapability Image,
        ModelCapability ObjectGeneration,
        FunctionTools Tools
    )[] s_languageModelDefinitions =
    [
        (
            "01-ai/Yi-34B-Chat",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "Austism/chronos-hermes-13b-v2",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "bigcode/starcoder2-15b-instruct-v0.1",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "bigcode/starcoder2-15b",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "codellama/CodeLlama-34b-Instruct-hf",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "codellama/CodeLlama-70b-Instruct-hf",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "cognitivecomputations/dolphin-2.6-mixtral-8x7b",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "cognitivecomputations/dolphin-2.9.1-llama-3-70b",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "databricks/dbrx-instruct",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "deepinfra/airoboros-70b",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "deepseek-ai/DeepSeek-V3",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.Streaming
        ),
        (
            "deepseek-ai/DeepSeek-R1",
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            FunctionTools.None
        ),
        (
            "deepseek-ai/DeepSeek-R1-Distill-Llama-70B",
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            FunctionTools.None
        ),
        (
            "deepseek-ai/DeepSeek-R1-Turbo",
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            FunctionTools.None
        ),
        (
            "google/codegemma-7b-it",
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            FunctionTools.None
        ),
        (
            "google/gemma-1.1-7b-it",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "google/gemma-2-27b-it",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "google/gemma-2-9b-it",
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            FunctionTools.None
        ),
        (
            "Gryphe/MythoMax-L2-13b-turbo",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "Gryphe/MythoMax-L2-13b",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "HuggingFaceH4/zephyr-orpo-141b-A35b-v0.1",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "KoboldAI/LLaMA2-13B-Tiefighter",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "lizpreciatior/lzlv_70b_fp16_hf",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "mattshumer/Reflection-Llama-3.1-70B",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "meta-llama/Llama-2-13b-chat-hf",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "meta-llama/Llama-2-70b-chat-hf",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "meta-llama/Llama-2-7b-chat-hf",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "meta-llama/Llama-3.2-11B-Vision-Instruct",
            ModelCapability.Supported,
            ModelCapability.Supported,
            FunctionTools.None
        ),
        (
            "meta-llama/Llama-3.2-1B-Instruct",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "meta-llama/Llama-3.2-3B-Instruct",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "meta-llama/Llama-3.2-90B-Vision-Instruct",
            ModelCapability.Supported,
            ModelCapability.Supported,
            FunctionTools.None
        ),
        (
            "meta-llama/Llama-3.3-70B-Instruct-Turbo",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.Streaming
        ),
        (
            "meta-llama/Llama-3.3-70B-Instruct",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.Streaming
        ),
        (
            "meta-llama/Llama-4-Maverick-17B-128E-Instruct-FP8",
            ModelCapability.Supported,
            ModelCapability.Unsupported,
            FunctionTools.None
        ),
        (
            "meta-llama/Llama-4-Scout-17B-16E-Instruct",
            ModelCapability.Supported,
            ModelCapability.Unsupported,
            FunctionTools.None
        ),
        (
            "meta-llama/Meta-Llama-3-70B-Instruct",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "meta-llama/Meta-Llama-3-8B-Instruct",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "meta-llama/Meta-Llama-3.1-405B-Instruct",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.Streaming
        ),
        (
            "meta-llama/Meta-Llama-3.1-70B-Instruct-Turbo",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.Streaming
        ),
        (
            "meta-llama/Meta-Llama-3.1-70B-Instruct",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.Streaming
        ),
        (
            "meta-llama/Meta-Llama-3.1-8B-Instruct-Turbo",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.NonStreaming
        ),
        (
            "meta-llama/Meta-Llama-3.1-8B-Instruct",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.Streaming
        ),
        (
            "microsoft/Phi-3-medium-4k-instruct",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "microsoft/WizardLM-2-7B",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "microsoft/WizardLM-2-8x22B",
            ModelCapability.Unsupported,
            ModelCapability.Unsupported,
            FunctionTools.None
        ),
        (
            "mistralai/Mistral-7B-Instruct-v0.1",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "mistralai/Mistral-7B-Instruct-v0.2",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "mistralai/Mistral-7B-Instruct-v0.3",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "mistralai/Mistral-Nemo-Instruct-2407",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "mistralai/Mixtral-8x22B-Instruct-v0.1",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "mistralai/Mixtral-8x22B-v0.1",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "mistralai/Mixtral-8x7B-Instruct-v0.1",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.NonStreaming
        ),
        (
            "NousResearch/Hermes-3-Llama-3.1-405B",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "nvidia/Llama-3.1-Nemotron-70B-Instruct",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.NonStreaming
        ),
        (
            "nvidia/Nemotron-4-340B-Instruct",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "openbmb/MiniCPM-Llama3-V-2_5",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "openchat/openchat_3.5",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "openchat/openchat-3.6-8b",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "Phind/Phind-CodeLlama-34B-v2",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "Qwen/Qwen2-72B-Instruct",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "Qwen/Qwen2-7B-Instruct",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.None
        ),
        (
            "Qwen/Qwen2.5-72B-Instruct",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.Streaming
        ),
        (
            "Qwen/Qwen2.5-7B-Instruct",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "Qwen/Qwen2.5-Coder-32B-Instruct",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.None
        ),
        (
            "Qwen/Qwen2.5-Coder-7B",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "Qwen/QwQ-32B-Preview",
            ModelCapability.Unsupported,
            ModelCapability.Supported,
            FunctionTools.None
        ),
        (
            "Sao10K/L3-70B-Euryale-v2.1",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "Sao10K/L3-8B-Lunaris-v1",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
        (
            "Sao10K/L3.1-70B-Euryale-v2.2",
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        ),
    ];

    private static readonly (
        string ModelId,
        bool InModelIdType,
        ModelCapability FileInput,
        ModelCapability MaskInput,
        string? DimensionSpecification,
        string? Notes
    )[] s_imageModelDefinitions =
    [
        (
            "stabilityai/sd3.5",
            true,
            ModelCapability.Supported,
            ModelCapability.Supported,
            "Aspect Ratio",
            "Premium quality base model, 8B parameters"
        ),
        (
            "black-forest-labs/FLUX-1.1-pro",
            true,
            ModelCapability.Supported,
            ModelCapability.Supported,
            "Size",
            "Latest state-of-art model with superior prompt following"
        ),
        (
            "black-forest-labs/FLUX-1-schnell",
            true,
            ModelCapability.Supported,
            ModelCapability.Supported,
            "Size",
            "Fast generation in 1-4 steps"
        ),
        (
            "black-forest-labs/FLUX-1-dev",
            true,
            ModelCapability.Supported,
            ModelCapability.Supported,
            "Size",
            "Optimized for anatomical accuracy"
        ),
        (
            "black-forest-labs/FLUX-pro",
            true,
            ModelCapability.Supported,
            ModelCapability.Supported,
            "Size",
            "Flagship Flux model"
        ),
        (
            "black-forest-labs/FLUX.1-Kontext-dev",
            true,
            ModelCapability.Supported,
            ModelCapability.Supported,
            "Size",
            "Image editing and transformation model"
        ),
        (
            "black-forest-labs/FLUX.1-Kontext-pro",
            true,
            ModelCapability.Supported,
            ModelCapability.Supported,
            "Size",
            "Professional image editing and transformation"
        ),
        (
            "stabilityai/sd3.5-medium",
            true,
            ModelCapability.Supported,
            ModelCapability.Supported,
            "Aspect Ratio",
            "Balanced 2.5B parameter model"
        ),
        (
            "stabilityai/sdxl-turbo",
            true,
            ModelCapability.Supported,
            ModelCapability.Supported,
            "Aspect Ratio",
            "Optimized for fast generation"
        ),
        (
            "Qwen/Qwen-Image-Edit",
            false,
            ModelCapability.Supported,
            ModelCapability.Supported,
            null,
            null
        ),
    ];

    private static readonly (
        string ModelId,
        int DefaultDimensions,
        int MaxTokens
    )[] s_embeddingModelDefinitions =
    [
        ("BAAI/bge-base-en-v1.5", 768, 512),
        ("BAAI/bge-large-en-v1.5", 1024, 512),
        ("BAAI/bge-m3", 1024, 8192),
        ("intfloat/e5-base-v2", 768, 512),
        ("intfloat/e5-large-v2", 1024, 512),
        ("intfloat/multilingual-e5-large", 1024, 512),
        ("sentence-transformers/all-MiniLM-L12-v2", 384, 256),
        ("sentence-transformers/all-MiniLM-L6-v2", 384, 256),
        ("sentence-transformers/all-mpnet-base-v2", 768, 384),
        ("sentence-transformers/clip-ViT-B-32", 512, 77),
        ("sentence-transformers/clip-ViT-B-32-multilingual-v1", 512, 77),
        ("sentence-transformers/multi-qa-mpnet-base-dot-v1", 768, 512),
        ("sentence-transformers/paraphrase-MiniLM-L6-v2", 384, 128),
        ("shibing624/text2vec-base-chinese", 768, 512),
        ("thenlper/gte-base", 768, 512),
        ("thenlper/gte-large", 1024, 512),
    ];

    private static readonly IReadOnlyDictionary<
        string,
        ModelCapability
    > s_embeddingProviderOptions = UnknownOptions(DeepInfraProviderOptions.Embedding);

    /// <summary>Entries of every listed model id. Upstream <c>deepInfraModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, ModelEntry<object>> Entries =
        CreateEntries();

    /// <summary>Returns the entry of a language model. An unlisted id resolves to an entry with unknown support. Upstream <c>getDeepInfraLanguageModelEntry</c>.</summary>
    internal static ModelEntry<object> GetDeepInfraLanguageModelEntry(string modelId)
    {
        foreach (var row in s_languageModelDefinitions)
        {
            if (string.Equals(row.ModelId, modelId, StringComparison.Ordinal))
            {
                return CreateLanguageModelEntry(row.Image, row.ObjectGeneration, row.Tools);
            }
        }

        return CreateLanguageModelEntry(
            ModelCapability.Unknown,
            ModelCapability.Unknown,
            FunctionTools.Unknown
        );
    }

    /// <summary>Returns the entry of an image model. An unlisted id resolves to an entry with unknown support. Upstream <c>getDeepInfraImageModelEntry</c>.</summary>
    internal static ModelEntry<object> GetDeepInfraImageModelEntry(string modelId)
    {
        foreach (var row in s_imageModelDefinitions)
        {
            if (string.Equals(row.ModelId, modelId, StringComparison.Ordinal))
            {
                return CreateImageModelEntry(
                    row.FileInput,
                    row.MaskInput,
                    row.DimensionSpecification,
                    row.Notes
                );
            }
        }

        return CreateImageModelEntry(ModelCapability.Unknown, ModelCapability.Unknown, null, null);
    }

    /// <summary>Returns the entry of an embedding model. An unlisted id declares no embedding capabilities. Upstream <c>getDeepInfraEmbeddingModelEntry</c>.</summary>
    internal static ModelEntry<object> GetDeepInfraEmbeddingModelEntry(string modelId)
    {
        foreach (var row in s_embeddingModelDefinitions)
        {
            if (string.Equals(row.ModelId, modelId, StringComparison.Ordinal))
            {
                return CreateEmbeddingModelEntry(row.DefaultDimensions, row.MaxTokens);
            }
        }

        // Unlisted model IDs declare no embedding capabilities.
        return new ModelEntry<object>
        {
            ProviderOptions = new ModelProviderOptions { Embedding = s_embeddingProviderOptions },
        };
    }

    private static Dictionary<string, ModelEntry<object>> CreateEntries()
    {
        var entries = new Dictionary<string, ModelEntry<object>>(StringComparer.Ordinal);
        foreach (var row in s_languageModelDefinitions)
        {
            entries[row.ModelId] = CreateLanguageModelEntry(
                row.Image,
                row.ObjectGeneration,
                row.Tools
            );
        }

        foreach (var row in s_imageModelDefinitions)
        {
            entries[row.ModelId] = GetDeepInfraImageModelEntry(row.ModelId);
        }

        foreach (var row in s_embeddingModelDefinitions)
        {
            entries[row.ModelId] = GetDeepInfraEmbeddingModelEntry(row.ModelId);
        }

        return entries;
    }

    private static Dictionary<string, ModelCapability> UnknownOptions(
        IReadOnlyDictionary<string, ProviderOptionDefinition> definitions
    ) =>
        definitions.Keys.ToDictionary(
            key => key,
            _ => ModelCapability.Unknown,
            StringComparer.Ordinal
        );

    /// <summary>Maps a matrix row to its entry. Nothing here inspects the model ID.</summary>
    private static ModelEntry<object> CreateLanguageModelEntry(
        ModelCapability image,
        ModelCapability objectGeneration,
        FunctionTools tools
    ) =>
        new()
        {
            Capabilities = new ModelCapabilities
            {
                Language = new DeepInfraLanguageCapabilities
                {
                    Inputs = new LanguageInputCapabilities
                    {
                        Image = image,
                        Audio = ModelCapability.Unknown,
                    },
                    ObjectGeneration = objectGeneration,
                    Tools = new LanguageToolCapabilities
                    {
                        Usage = tools switch
                        {
                            FunctionTools.Unknown => ModelCapability.Unknown,
                            FunctionTools.None => ModelCapability.Unsupported,
                            _ => ModelCapability.Supported,
                        },
                        Streaming = tools switch
                        {
                            FunctionTools.Unknown => ModelCapability.Unknown,
                            FunctionTools.Streaming => ModelCapability.Supported,
                            _ => ModelCapability.Unsupported,
                        },
                    },
                    Reasoning = new LanguageReasoningCapabilities
                    {
                        Support = ModelCapability.Unknown,
                    },
                    Sampling = new LanguageSamplingCapabilities
                    {
                        Temperature = ModelCapability.Unknown,
                        TopP = ModelCapability.Unknown,
                        Logprobs = ModelCapability.Unknown,
                    },
                    StructuredOutput = new DeepInfraStructuredOutputCapabilities
                    {
                        JsonSchema = true,
                    },
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Language = UnknownOptions(DeepInfraProviderOptions.Language),
            },
        };

    /// <summary>Maps a matrix row to its entry. Nothing here inspects the model ID.</summary>
    private static ModelEntry<object> CreateImageModelEntry(
        ModelCapability fileInput,
        ModelCapability maskInput,
        string? dimensionSpecification,
        string? notes
    ) =>
        new()
        {
            Capabilities = new ModelCapabilities
            {
                Image = new ImageCapabilities
                {
                    SizesDescription =
                        "Explicit size or aspect ratio; accepted dimensions depend on the model.",
                    FileInput = fileInput,
                    MaskInput = maskInput,
                    MaxImagesPerCall = 1,
                    DimensionSpecification = dimensionSpecification,
                    Notes = notes,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Image = UnknownOptions(DeepInfraProviderOptions.Image),
            },
        };

    /// <summary>Maps a matrix row to its entry. Nothing here inspects the model ID.</summary>
    private static ModelEntry<object> CreateEmbeddingModelEntry(
        int defaultDimensions,
        int maxTokens
    ) =>
        new()
        {
            Capabilities = new ModelCapabilities
            {
                Embedding = new DeepInfraEmbeddingCapabilities
                {
                    DefaultDimensions = defaultDimensions,
                    MaxTokens = maxTokens,
                    CustomDimensions = ModelCapability.Unknown,
                },
            },
            ProviderOptions = new ModelProviderOptions { Embedding = s_embeddingProviderOptions },
        };
}
