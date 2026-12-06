// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Groq;

/// <summary>Known options accepted under <c>providerOptions.groq</c>. Maps to <c>groqProviderOptions</c>.</summary>
internal static class GroqProviderOptions
{
    /// <summary>Language options (<c>groqProviderOptions.language</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>
        {
            ["reasoningFormat"] = new("How to expose reasoning in the response."),
            ["reasoningEffort"] = new("Reasoning effort for supported models."),
            ["parallelToolCalls"] = new("Allow parallel function calls."),
            ["user"] = new("End-user identifier for monitoring and abuse detection."),
            ["structuredOutputs"] = new("Use JSON schema response formatting."),
            ["strictJsonSchema"] = new("Use strict JSON schema validation."),
            ["serviceTier"] = new("Service tier for the request."),
        };

    /// <summary>Transcription options (<c>groqProviderOptions.transcription</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Transcription =
        new Dictionary<string, ProviderOptionDefinition>
        {
            ["language"] = new("Input audio language in ISO-639-1 format."),
            ["prompt"] = new("Text to guide the transcription."),
            ["responseFormat"] = new("Transcription response format."),
            ["temperature"] = new("Sampling temperature, between zero and one."),
            ["timestampGranularities"] = new("Segment or word timestamp granularities."),
        };
}

/// <summary>Tool capabilities of a Groq language model. Maps to the catalog's <c>LanguageCapabilities['tools']</c>.</summary>
public sealed class GroqToolCapabilities : LanguageToolCapabilities
{
    /// <summary>Upstream <c>browserSearch</c>.</summary>
    public ModelCapability BrowserSearch { get; init; } = ModelCapability.Unknown;
}

/// <summary>Reasoning capabilities of a Groq language model. Maps to the catalog's <c>LanguageCapabilities['reasoning']</c>.</summary>
public sealed class GroqReasoningCapabilities : LanguageReasoningCapabilities
{
    /// <summary>Upstream <c>disable</c>: whether reasoning <c>none</c> turns reasoning off.</summary>
    public bool Disable { get; init; }

    /// <summary>Upstream <c>always</c>: whether the model always reasons.</summary>
    public bool Always { get; init; }
}

/// <summary>Sampling capabilities of a Groq language model. Maps to the catalog's <c>LanguageCapabilities['sampling']</c>.</summary>
public sealed class GroqSamplingCapabilities : LanguageSamplingCapabilities
{
    /// <summary>Upstream <c>topK</c>. Always false: Groq has no <c>top_k</c>.</summary>
    public bool TopK { get; init; }
}

/// <summary>Structured output capabilities of a Groq language model. Maps to the catalog's <c>structuredOutput</c>.</summary>
public sealed class GroqStructuredOutputCapabilities
{
    /// <summary>Upstream <c>jsonSchema</c>.</summary>
    public ModelCapability JsonSchema { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>withFunctionTools</c>. Always false: Groq rejects JSON formatting with function tools.</summary>
    public bool WithFunctionTools { get; init; }
}

/// <summary>Language capabilities of a Groq model. Maps to the catalog's <c>LanguageCapabilities</c>.</summary>
public sealed class GroqLanguageCapabilities : LanguageCapabilities
{
    /// <summary>Creates the capabilities with empty sections.</summary>
    public GroqLanguageCapabilities()
    {
        base.Tools = new GroqToolCapabilities();
        base.Reasoning = new GroqReasoningCapabilities();
        base.Sampling = new GroqSamplingCapabilities();
    }

    /// <summary>Upstream <c>tools</c>.</summary>
    public new GroqToolCapabilities Tools
    {
        get =>
            base.Tools as GroqToolCapabilities
            ?? new GroqToolCapabilities
            {
                Usage = base.Tools.Usage,
                Streaming = base.Tools.Streaming,
            };
        init => base.Tools = value;
    }

    /// <summary>Upstream <c>reasoning</c>.</summary>
    public new GroqReasoningCapabilities Reasoning
    {
        get =>
            base.Reasoning as GroqReasoningCapabilities
            ?? new GroqReasoningCapabilities
            {
                Support = base.Reasoning.Support,
                Efforts = base.Reasoning.Efforts,
            };
        init => base.Reasoning = value;
    }

    /// <summary>Upstream <c>sampling</c>.</summary>
    public new GroqSamplingCapabilities Sampling
    {
        get =>
            base.Sampling as GroqSamplingCapabilities
            ?? new GroqSamplingCapabilities
            {
                Temperature = base.Sampling.Temperature,
                TopP = base.Sampling.TopP,
                Logprobs = base.Sampling.Logprobs,
            };
        init => base.Sampling = value;
    }

    /// <summary>Upstream <c>structuredOutput</c>.</summary>
    public GroqStructuredOutputCapabilities StructuredOutput { get; init; } = new();
}

/// <summary>Defaults sent when the call sets no option. Maps to the catalog's <c>LanguageRequestConfig</c>.</summary>
internal sealed class GroqLanguageRequestConfig
{
    /// <summary>Upstream <c>structuredOutputs</c>.</summary>
    public bool StructuredOutputs { get; init; }

    /// <summary>Upstream <c>strictJsonSchema</c>.</summary>
    public bool StrictJsonSchema { get; init; }
}

/// <summary>Language model entry of the Groq catalog. Maps to <c>GroqLanguageModelEntry</c>.</summary>
internal sealed class GroqLanguageModelEntry
{
    /// <summary>Upstream <c>capabilities.language</c>.</summary>
    public GroqLanguageCapabilities Capabilities { get; init; } = new();

    /// <summary>Upstream <c>providerOptions.language</c>: support of each option in <see cref="GroqProviderOptions.Language"/>.</summary>
    public IReadOnlyDictionary<string, ModelCapability> ProviderOptions { get; init; } =
        new Dictionary<string, ModelCapability>();

    /// <summary>Upstream <c>requestConfig.language</c>.</summary>
    public GroqLanguageRequestConfig RequestConfig { get; init; } = new();
}

/// <summary>Transcription model entry of the Groq catalog. Maps to <c>GroqTranscriptionModelEntry</c>.</summary>
internal sealed class GroqTranscriptionModelEntry
{
    /// <summary>Upstream <c>capabilities.transcription</c>.</summary>
    public TranscriptionCapabilities Capabilities { get; init; } = new();

    /// <summary>Upstream <c>providerOptions.transcription</c>: support of each option in <see cref="GroqProviderOptions.Transcription"/>.</summary>
    public IReadOnlyDictionary<string, ModelCapability> ProviderOptions { get; init; } =
        new Dictionary<string, ModelCapability>();
}

/// <summary>Groq model catalog. Maps to <c>groq-model-catalog.ts</c>.</summary>
internal static class GroqModelCatalog
{
    // Preserve the provider page's model set and per-model support declarations. Maps to `documentedLanguageModels`.
    // Image, Tools, and JsonSchema (null when the model does not declare it).
    private static readonly Dictionary<
        string,
        (bool Image, bool Tools, bool? JsonSchema)
    > DocumentedLanguageModels = new(StringComparer.Ordinal)
    {
        ["gemma2-9b-it"] = (false, true, null),
        ["llama-3.1-8b-instant"] = (false, true, false),
        ["llama-3.3-70b-versatile"] = (false, true, null),
        ["meta-llama/llama-guard-4-12b"] = (true, false, null),
        ["deepseek-r1-distill-llama-70b"] = (false, true, null),
        ["meta-llama/llama-4-maverick-17b-128e-instruct"] = (true, true, null),
        ["meta-llama/llama-4-scout-17b-16e-instruct"] = (true, true, null),
        ["meta-llama/llama-prompt-guard-2-22m"] = (false, false, null),
        ["meta-llama/llama-prompt-guard-2-86m"] = (false, false, null),
        ["moonshotai/kimi-k2-instruct-0905"] = (false, true, true),
        ["qwen/qwen3.6-27b"] = (false, true, null),
        ["llama-guard-3-8b"] = (false, true, null),
        ["llama3-70b-8192"] = (false, true, null),
        ["llama3-8b-8192"] = (false, true, null),
        ["mixtral-8x7b-32768"] = (false, true, null),
        ["qwen-qwq-32b"] = (false, true, null),
        ["qwen-2.5-32b"] = (false, true, null),
        ["deepseek-r1-distill-qwen-32b"] = (false, true, null),
        ["openai/gpt-oss-20b"] = (false, true, null),
        ["openai/gpt-oss-120b"] = (false, true, null),
    };

    private static readonly string[] TranscriptionModelIds =
    [
        "whisper-large-v3",
        "whisper-large-v3-turbo",
    ];

    private static readonly Dictionary<string, GroqLanguageModelEntry> LanguageEntries =
        BuildLanguageEntries();

    /// <summary>Entries of the declared language models. Maps to <c>groqModelCatalog</c>.</summary>
    internal static IReadOnlyDictionary<string, GroqLanguageModelEntry> LanguageModelEntries =>
        LanguageEntries;

    /// <summary>Declared transcription model ids.</summary>
    internal static IReadOnlyList<string> DeclaredTranscriptionModelIds => TranscriptionModelIds;

    /// <summary>
    /// Returns the entry of a language model. A model id the catalog does not declare resolves to an entry with unknown
    /// support. Maps to <c>getGroqLanguageModelEntry</c>.
    /// </summary>
    public static GroqLanguageModelEntry GetGroqLanguageModelEntry(string modelId)
    {
        return LanguageEntries.TryGetValue(modelId, out var entry)
            ? entry
            : CreateLanguageModelEntry(modelId, null);
    }

    /// <summary>
    /// Returns the entry of a transcription model. A model id the catalog does not declare resolves to an entry with
    /// unknown support. Maps to <c>getGroqTranscriptionModelEntry</c>.
    /// </summary>
    public static GroqTranscriptionModelEntry GetGroqTranscriptionModelEntry(string modelId)
    {
        return Array.IndexOf(TranscriptionModelIds, modelId) >= 0
            ? CreateTranscriptionModelEntry(true)
            : CreateTranscriptionModelEntry(false);
    }

    private static Dictionary<string, GroqLanguageModelEntry> BuildLanguageEntries()
    {
        var entries = new Dictionary<string, GroqLanguageModelEntry>(StringComparer.Ordinal);
        foreach (var pair in DocumentedLanguageModels)
        {
            entries[pair.Key] = CreateLanguageModelEntry(pair.Key, pair.Value);
        }

        return entries;
    }

    /// <summary>Maps to <c>createLanguageModelEntry</c>.</summary>
    private static GroqLanguageModelEntry CreateLanguageModelEntry(
        string modelId,
        (bool Image, bool Tools, bool? JsonSchema)? definition
    )
    {
        var support = definition != null ? ModelCapability.Supported : ModelCapability.Unknown;
        var disable = modelId == "qwen/qwen3.6-27b";

        // Preserve prefix matching for future/custom GPT-OSS model IDs.
        var always = modelId.StartsWith("openai/gpt-oss", StringComparison.Ordinal);
        var reasoningSupport =
            disable || always ? ModelCapability.Supported : ModelCapability.Unknown;
        var jsonSchema = definition?.JsonSchema is { } declared
            ? ModelCapability.From(declared)
            : ModelCapability.Unknown;
        var toolSupport = definition is { } known
            ? ModelCapability.From(known.Tools)
            : ModelCapability.Unknown;

        return new GroqLanguageModelEntry
        {
            Capabilities = new GroqLanguageCapabilities
            {
                Inputs = new LanguageInputCapabilities
                {
                    Image = definition is { } image
                        ? ModelCapability.From(image.Image)
                        : ModelCapability.Unknown,
                    Audio = ModelCapability.Unsupported,
                },
                ObjectGeneration = support,
                Tools = new GroqToolCapabilities
                {
                    Usage = toolSupport,
                    Streaming = toolSupport,

                    // Only the two documented GPT-OSS IDs are known to support this. Unknown IDs remain
                    // undeclared and continue to forward the tool.
                    BrowserSearch =
                        definition != null ? ModelCapability.From(always) : ModelCapability.Unknown,
                },
                Reasoning = new GroqReasoningCapabilities
                {
                    Support = reasoningSupport,
                    Efforts =
                        disable ? ["none", "default"]
                        : always ? ["low", "medium", "high"]
                        : null,
                    Disable = disable,
                    Always = always,
                },
                Sampling = new GroqSamplingCapabilities
                {
                    Temperature = ModelCapability.Unknown,
                    TopP = ModelCapability.Unknown,
                    Logprobs = ModelCapability.Unsupported,
                    TopK = false,
                },
                StructuredOutput = new GroqStructuredOutputCapabilities
                {
                    JsonSchema = jsonSchema,
                    WithFunctionTools = false,
                },
            },
            ProviderOptions = new Dictionary<string, ModelCapability>
            {
                ["reasoningFormat"] = reasoningSupport,
                ["reasoningEffort"] = reasoningSupport,
                ["structuredOutputs"] = jsonSchema,
                ["strictJsonSchema"] =
                    definition?.JsonSchema == false
                        ? ModelCapability.Unsupported
                        : ModelCapability.When(
                            "Requires a JSON schema response with structuredOutputs enabled."
                        ),
                ["parallelToolCalls"] =
                    definition?.Tools == false
                        ? ModelCapability.Unsupported
                        : ModelCapability.When(
                            "Disabled when JSON schema output is combined with function tools."
                        ),
                ["user"] = support,
                ["serviceTier"] = support,
            },
            RequestConfig = new GroqLanguageRequestConfig
            {
                StructuredOutputs = true,
                StrictJsonSchema = true,
            },
        };
    }

    /// <summary>Maps to <c>createTranscriptionModelEntry</c>.</summary>
    private static GroqTranscriptionModelEntry CreateTranscriptionModelEntry(bool declared)
    {
        var support = declared ? ModelCapability.Supported : ModelCapability.Unknown;
        var verbose = declared
            ? ModelCapability.When("Returned when responseFormat is 'verbose_json'.")
            : ModelCapability.Unknown;
        return new GroqTranscriptionModelEntry
        {
            Capabilities = new TranscriptionCapabilities
            {
                Transcription = support,
                Streaming = ModelCapability.Unsupported,
                Duration = verbose,
                Segments = verbose,
                Language = verbose,
            },
            ProviderOptions = new Dictionary<string, ModelCapability>
            {
                ["language"] = support,
                ["prompt"] = support,
                ["responseFormat"] = support,
                ["temperature"] = support,
                ["timestampGranularities"] = ModelCapability.When(
                    "Requires responseFormat: 'verbose_json'."
                ),
            },
        };
    }
}
