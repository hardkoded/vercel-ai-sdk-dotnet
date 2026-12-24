// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.RegularExpressions;
using Vercel.AI.Provider;

namespace Vercel.AI.Fireworks;

/// <summary>Known options accepted under <c>providerOptions.fireworks</c>. Upstream <c>fireworksProviderOptions</c>.</summary>
public static class FireworksProviderOptions
{
    /// <summary>Language options (upstream <c>fireworksProviderOptions.language</c>), keyed by option name.</summary>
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
            ["promptCacheKey"] = new(
                "A stable key for routing requests with shared prompt prefixes to the same prompt cache."
            ),
            ["serviceTier"] = new(
                "Use Fireworks Priority serving path for higher reliability during peak traffic."
            ),
            ["thinking"] = new("thinking"),
            ["reasoningHistory"] = new("reasoningHistory"),
        };

    /// <summary>Embedding options (upstream <c>fireworksProviderOptions.embedding</c>), keyed by option name.</summary>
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

    /// <summary>Image options (upstream <c>fireworksProviderOptions.image</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Image =
        new Dictionary<string, ProviderOptionDefinition>
        {
            ["guidance_scale"] = new(
                "Classifier-free guidance scale for the image diffusion process."
            ),
            ["num_inference_steps"] = new(
                "Number of denoising steps for the image generation process."
            ),
            ["output_format"] = new("Desired output image format."),
            ["webhook_url"] = new(
                "URL to receive webhook notifications for async Kontext requests."
            ),
            ["webhook_secret"] = new("Secret for webhook signature verification."),
            ["prompt_upsampling"] = new(
                "Whether Fireworks should automatically modify the prompt for more creative generation."
            ),
            ["safety_tolerance"] = new("Moderation tolerance level for inputs and outputs."),
            ["cfg_scale"] = new("Guidance scale for legacy image_generation models."),
            ["steps"] = new("Number of generation steps for legacy image_generation models."),
        };
}

/// <summary>Structured output capabilities of a Fireworks language model. Maps to the catalog's <c>structuredOutput</c>.</summary>
public sealed class FireworksStructuredOutputCapabilities
{
    /// <summary>Upstream <c>jsonSchema</c>.</summary>
    public bool JsonSchema { get; init; }
}

/// <summary>Language capabilities of a Fireworks model. Maps to the catalog's <c>language</c> entry type.</summary>
public sealed class FireworksLanguageCapabilities : LanguageCapabilities
{
    /// <summary>Upstream <c>structuredOutput</c>.</summary>
    public FireworksStructuredOutputCapabilities StructuredOutput { get; init; } = new();
}

/// <summary>Image capabilities of a Fireworks model. Maps to the catalog's <c>image</c> entry type.</summary>
public sealed class FireworksImageCapabilities : ImageCapabilities
{
    /// <summary>Upstream <c>size</c>: true takes an explicit width and height, false takes an aspect ratio.</summary>
    public bool Size { get; init; }
}

/// <summary>Embedding capabilities of a Fireworks model. Maps to the catalog's <c>EmbeddingCapabilities</c>.</summary>
internal sealed class FireworksEmbeddingCapabilities : EmbeddingCapabilities
{
    /// <summary>Upstream <c>maxTokens</c>: maximum input tokens.</summary>
    public int MaxTokens { get; init; }
}

/// <summary>Per-model Fireworks facts. Maps to <c>fireworks-model-catalog.ts</c>.</summary>
internal static class FireworksModelCatalog
{
    // Model families that always reason and reject reasoning effort 'none'.
    private static readonly Regex ModelsWithoutNoneReasoningEffort = new Regex(
        "^(?:gpt-oss|glm-5p3|muse-spark)",
        RegexOptions.None,
        TimeSpan.FromSeconds(1)
    );

    // Model families that reject reasoning effort 'minimal'.
    private static readonly Regex ModelsWithoutMinimalReasoningEffort = new Regex(
        "^(?:nemotron|inkling)",
        RegexOptions.None,
        TimeSpan.FromSeconds(1)
    );

    /// <summary>
    /// Fireworks accepts every reasoning effort for most models, so reasoning values are sent directly,
    /// except to model families known to reject them. Maps to <c>getFireworksReasoningEffortMap</c>.
    /// </summary>
    internal static IReadOnlyDictionary<string, string> GetFireworksReasoningEffortMap(
        string modelId
    )
    {
        var modelName = modelId.Substring(modelId.LastIndexOf('/') + 1);
        var map = new Dictionary<string, string>();
        if (!ModelsWithoutNoneReasoningEffort.IsMatch(modelName))
        {
            map["none"] = "none";
        }

        if (!ModelsWithoutMinimalReasoningEffort.IsMatch(modelName))
        {
            map["minimal"] = "minimal";
        }

        foreach (var effort in new[] { "low", "medium", "high", "xhigh", "max" })
        {
            map[effort] = effort;
        }

        return map;
    }

    // Maps to `languageModelDefinitions`: model id, the APIs whose model id types list it, image input, object
    // generation (null is 'unknown') and function tools ("unknown", "none", "tools" or "streaming"). Every listed
    // model sends every reasoning effort.
    private static readonly (
        string Id,
        string[] Endpoints,
        bool? Image,
        bool? ObjectGeneration,
        string FunctionTools
    )[] LanguageModelDefinitions =
    [
        ("accounts/fireworks/models/deepseek-v3", ["chat"], false, true, "tools"),
        ("accounts/fireworks/models/llama-v3p3-70b-instruct", ["chat"], false, true, "tools"),
        ("accounts/fireworks/models/llama-v3p2-3b-instruct", ["chat"], false, true, "tools"),
        ("accounts/fireworks/models/llama-v3p1-405b-instruct", ["chat"], false, true, "streaming"),
        ("accounts/fireworks/models/llama-v3p1-8b-instruct", ["chat"], false, true, "tools"),
        ("accounts/fireworks/models/mixtral-8x7b-instruct", ["chat"], false, true, "tools"),
        ("accounts/fireworks/models/mixtral-8x22b-instruct", ["chat"], false, true, "tools"),
        ("accounts/fireworks/models/mixtral-8x7b-instruct-hf", ["chat"], false, true, "tools"),
        ("accounts/fireworks/models/qwen2p5-coder-32b-instruct", ["chat"], false, true, "tools"),
        ("accounts/fireworks/models/qwen2p5-72b-instruct", ["chat"], false, true, "tools"),
        ("accounts/fireworks/models/qwen-qwq-32b-preview", ["chat"], false, true, "none"),
        ("accounts/fireworks/models/qwen2-vl-72b-instruct", ["chat"], true, true, "none"),
        ("accounts/fireworks/models/llama-v3p2-11b-vision-instruct", ["chat"], true, true, "tools"),
        ("accounts/fireworks/models/qwq-32b", ["chat"], false, true, "none"),
        ("accounts/fireworks/models/yi-large", ["chat"], false, true, "tools"),
        ("accounts/fireworks/models/kimi-k2-instruct", ["chat"], false, true, "tools"),
        ("accounts/fireworks/models/kimi-k2-thinking", ["chat"], false, true, "tools"),
        ("accounts/fireworks/models/kimi-k2p6", ["chat"], true, true, "tools"),
        ("accounts/fireworks/models/minimax-m2", ["chat"], false, true, "tools"),
        ("accounts/fireworks/models/llama-v3-8b-instruct", ["completion"], null, null, "unknown"),
        ("accounts/fireworks/models/llama-v2-34b-code", ["completion"], null, null, "unknown"),
        ("accounts/fireworks/models/firefunction-v1", [], false, true, "streaming"),
        ("accounts/fireworks/models/deepseek-r1", [], false, true, "none"),
    ];

    // Maps to `imageModelDefinitions`: model id, explicit size (false: aspect ratio), file input.
    private static readonly (string Id, bool Size, bool FileInput)[] ImageModelDefinitions =
    [
        ("accounts/fireworks/models/flux-1-dev-fp8", false, false),
        ("accounts/fireworks/models/flux-1-schnell-fp8", false, false),
        ("accounts/fireworks/models/flux-kontext-pro", false, true),
        ("accounts/fireworks/models/flux-kontext-max", false, true),
        ("accounts/fireworks/models/playground-v2-5-1024px-aesthetic", true, false),
        ("accounts/fireworks/models/japanese-stable-diffusion-xl", true, false),
        ("accounts/fireworks/models/playground-v2-1024px-aesthetic", true, false),
        ("accounts/fireworks/models/SSD-1B", true, false),
        ("accounts/fireworks/models/stable-diffusion-xl-1024-v1-0", true, false),
    ];

    private static readonly string[] StabilityImageModelIds =
    [
        "accounts/stability/models/sd3-turbo",
        "accounts/stability/models/sd3-medium",
        "accounts/stability/models/sd3",
    ];

    /// <summary>Entries of the Stability AI image models. Maps to <c>fireworksStabilityModelCatalog</c>.</summary>
    internal static IReadOnlyDictionary<string, ModelEntry<object>> StabilityEntries =>
        StabilityImageModelIds.ToDictionary(id => id, id => Entries[id], StringComparer.Ordinal);

    /// <summary>
    /// The APIs whose model id types list a language model. Maps to <c>fireworksLanguageModelDefinitions[modelId].endpoints</c>;
    /// empty for a model that is not listed.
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
    /// Entries of every known model id. Maps to <c>fireworksModelCatalog</c> and <c>fireworksStabilityModelCatalog</c>
    /// merged; renamed because C# does not allow a member named like its class.
    /// </summary>
    public static IReadOnlyDictionary<string, ModelEntry<object>> Entries { get; } =
        CreateEntries();

    private static Dictionary<string, ModelEntry<object>> CreateEntries()
    {
        var entries = new Dictionary<string, ModelEntry<object>>(StringComparer.Ordinal);
        foreach (var row in LanguageModelDefinitions)
        {
            entries[row.Id] = CreateLanguageModelEntry(
                row.Image,
                row.ObjectGeneration,
                row.FunctionTools
            );
        }

        foreach (var row in ImageModelDefinitions)
        {
            entries[row.Id] = CreateImageModelEntry(row.Size, row.FileInput);
        }

        foreach (var id in StabilityImageModelIds)
        {
            entries[id] = CreateImageModelEntry(false, null);
        }

        entries["nomic-ai/nomic-embed-text-v1.5"] = CreateEmbeddingModelEntry(768, 8192);
        return entries;
    }

    private static ModelCapability Cap(bool? value) =>
        value is null ? ModelCapability.Unknown
        : value.Value ? ModelCapability.Supported
        : ModelCapability.Unsupported;

    private static ModelEntry<object> CreateLanguageModelEntry(
        bool? image,
        bool? objectGeneration,
        string functionTools
    )
    {
        return new ModelEntry<object>
        {
            Capabilities = new ModelCapabilities
            {
                Language = new FireworksLanguageCapabilities
                {
                    StructuredOutput = new FireworksStructuredOutputCapabilities
                    {
                        JsonSchema = true,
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
                    Reasoning = new LanguageReasoningCapabilities
                    {
                        Support = ModelCapability.Unknown,
                        Efforts = ["none", "minimal", "low", "medium", "high", "xhigh", "max"],
                    },
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Language = FireworksProviderOptions.Language.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
        };
    }

    private static ModelEntry<object> CreateImageModelEntry(bool size, bool? fileInput)
    {
        return new ModelEntry<object>
        {
            Capabilities = new ModelCapabilities
            {
                Image = new FireworksImageCapabilities
                {
                    Size = size,
                    SizesDescription = size
                        ? "Explicit width and height."
                        : "Aspect ratio; explicit sizes are not supported.",
                    FileInput = Cap(fileInput),
                    MaskInput = Cap(fileInput is null ? null : false),
                    MaxImagesPerCall = 1,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Image = FireworksProviderOptions.Image.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
        };
    }

    private static ModelEntry<object> CreateEmbeddingModelEntry(
        int defaultDimensions,
        int maxTokens
    )
    {
        return new ModelEntry<object>
        {
            Capabilities = new ModelCapabilities
            {
                Embedding = new FireworksEmbeddingCapabilities
                {
                    MaxTokens = maxTokens,
                    DefaultDimensions = defaultDimensions,
                    CustomDimensions = ModelCapability.Unknown,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Embedding = FireworksProviderOptions.Embedding.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
        };
    }
}
