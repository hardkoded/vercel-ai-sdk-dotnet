// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.RegularExpressions;

namespace Vercel.AI.Google;

/// <summary>The Interactions-only features of a Google model. Maps to the return type of <c>getGoogleInteractionsModelCapabilities</c>.</summary>
public sealed class GoogleInteractionsModelCapabilities
{
    /// <summary>Whether the model accepts <c>system_input</c> steps.</summary>
    public bool SystemInput { get; init; }
}

/// <summary>Options accepted under <c>providerOptions.google</c> (or <c>googleVertex</c> on Vertex). Maps to <c>googleProviderOptions</c>.</summary>
internal static class GoogleProviderOptions
{
    /// <summary>Language options (<c>googleProviderOptions.language</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["responseModalities"] = new("Response modalities to generate."),
            ["thinkingConfig"] = new("Thinking budget, level, and thought output."),
            ["cachedContent"] = new("Cached content to use as request context."),
            ["cacheControl"] = new("Request-level context caching control."),
            ["structuredOutputs"] = new("Whether to send the JSON response schema."),
            ["safetySettings"] = new("Safety settings for the request."),
            ["threshold"] = new("Default threshold for configurable safety categories."),
            ["audioTimestamp"] = new("Enable timestamp understanding for audio."),
            ["labels"] = new("Billing labels. Vertex AI only."),
            ["mediaResolution"] = new("Resolution used to process media inputs."),
            ["imageConfig"] = new("Image generation configuration."),
            ["retrievalConfig"] = new("Retrieval configuration for tools."),
            ["streamFunctionCallArguments"] = new("Stream function arguments. Vertex AI only."),
            ["serviceTier"] = new("Service tier. Gemini API only."),
            ["continuationToken"] = new("Resume a response using its continuation token."),
            ["sharedRequestType"] = new("Shared PayGo tier. Vertex AI only."),
            ["requestType"] = new("Request routing type. Vertex AI only."),
        };
}

/// <summary>Conditional cell values of the matrix. Maps to the condition constants of <c>google-model-catalog.ts</c>.</summary>
internal static class GoogleCap
{
    public static readonly ModelCapability Yes = ModelCapability.Supported;
    public static readonly ModelCapability No = ModelCapability.Unsupported;
    public static readonly ModelCapability Unknown = ModelCapability.Unknown;

    /// <summary>Upstream <c>vertexOnly</c>.</summary>
    public static readonly ModelCapability VertexOnly = ModelCapability.When(
        "Only supported on the Vertex AI API."
    );

    // The 2026-12-02 audit exercised the Gemini API. Keep existing Vertex support conditional where the Gemini API
    // rejected a setting, without claiming that these runs verified Vertex. Blocked and inconclusive probes are not
    // failures.
    /// <summary>Upstream <c>imageSizeOnly</c>.</summary>
    public static readonly ModelCapability ImageSizeOnly = ModelCapability.When(
        "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified."
    );

    /// <summary>Upstream <c>textAndImageOutput</c>.</summary>
    public static readonly ModelCapability TextAndImageOutput = ModelCapability.When(
        "Supports TEXT, IMAGE, or TEXT and IMAGE together. AUDIO output is not supported."
    );
}

/// <summary>What a model accepts together with function tools. Maps to <c>GoogleFunctionToolFeature</c>.</summary>
internal enum GoogleFunctionToolFeature
{
    /// <summary>Upstream <c>'streaming'</c>: streams function tool calls.</summary>
    Streaming,

    /// <summary>Upstream <c>'with-provider-tools'</c>: function tools and provider-defined tools in one request.</summary>
    WithProviderTools,

    /// <summary>Upstream <c>'multimodal-responses'</c>: images and files in function responses.</summary>
    MultimodalResponses,

    /// <summary>Upstream <c>'thought-signatures'</c>: replayed function calls must carry a thought signature.</summary>
    ThoughtSignatures,

    /// <summary>Upstream <c>'with-response-schema'</c>: a JSON response schema in the same request.</summary>
    WithResponseSchema,

    /// <summary>
    /// Upstream <c>'json-response-tool'</c>: the JSON response schema is sent as a function tool when it cannot be
    /// combined with the request's function tools.
    /// </summary>
    JsonResponseTool,
}

/// <summary>Provider-defined tools of a row. Maps to <c>providerTools</c>.</summary>
internal enum GoogleProviderTools
{
    /// <summary>Upstream <c>false</c>.</summary>
    None,

    /// <summary>Upstream <c>'without-file-search'</c>.</summary>
    WithoutFileSearch,

    /// <summary>Upstream <c>'with-file-search'</c>.</summary>
    WithFileSearch,
}

/// <summary>How thinking is encoded in the request. Maps to <c>thinkingFormat</c>.</summary>
internal enum GoogleThinkingFormat
{
    /// <summary>Upstream <c>'level'</c>.</summary>
    Level,

    /// <summary>Upstream <c>'budget'</c>.</summary>
    Budget,
}

/// <summary>Where the system prompt is sent. Maps to <c>systemInstruction</c>.</summary>
internal enum GoogleSystemInstruction
{
    /// <summary>Upstream <c>'system'</c>.</summary>
    System,

    /// <summary>Upstream <c>'user'</c>.</summary>
    User,
}

/// <summary>
/// One row of the language model matrix. Maps to <c>GoogleLanguageModelRow</c>. Every capability that differs between
/// models is one flat cell, and every listed language model fills in every cell. Nothing is derived from the model id.
/// </summary>
internal sealed record GoogleLanguageModelRow
{
    /// <summary>False keeps a known id out of the exported catalog; its function tool support and provider options are then unknown.</summary>
    public bool Documented { get; init; }

    /// <summary>Upstream <c>discontinued</c>.</summary>
    public bool Discontinued { get; init; }

    /// <summary>Image input.</summary>
    public ModelCapability Image { get; init; } = ModelCapability.Unknown;

    /// <summary>Audio input.</summary>
    public ModelCapability Audio { get; init; } = ModelCapability.Unknown;

    /// <summary>Accepts public HTTPS URLs for file inputs.</summary>
    public bool ExternalFileUrls { get; init; }

    /// <summary>Object generation.</summary>
    public ModelCapability ObjectGeneration { get; init; } = ModelCapability.Unknown;

    /// <summary>Google Search tool.</summary>
    public ModelCapability GoogleSearch { get; init; } = ModelCapability.Unknown;

    /// <summary>URL context tool.</summary>
    public ModelCapability UrlContext { get; init; } = ModelCapability.Unknown;

    /// <summary>Null: no function tools. Otherwise the features the model accepts together with function tools.</summary>
    public IReadOnlyList<GoogleFunctionToolFeature>? FunctionTools { get; init; }

    /// <summary>Provider-defined tools, such as Google Search, URL context, and code execution.</summary>
    public GoogleProviderTools ProviderTools { get; init; }

    /// <summary>Code execution tool.</summary>
    public ModelCapability CodeExecution { get; init; } = ModelCapability.Unknown;

    /// <summary>Whether thought content was observed, rather than just accepted.</summary>
    public ModelCapability Reasoning { get; init; } = ModelCapability.Unknown;

    /// <summary>Thinking levels the model accepts. Null: no exhaustive list is declared.</summary>
    public IReadOnlyList<string>? ThinkingLevels { get; init; }

    /// <summary>Request encoding of thinking.</summary>
    public GoogleThinkingFormat ThinkingFormat { get; init; }

    /// <summary>Null when the audit did not establish a minimum.</summary>
    public int? MinThinkingBudget { get; init; }

    /// <summary>Maximum thinking budget.</summary>
    public int MaxThinkingBudget { get; init; }

    /// <summary>Temperature, top-p, and top-k request support.</summary>
    public ModelCapability Sampling { get; init; } = ModelCapability.Unknown;

    /// <summary>Presence and frequency penalties.</summary>
    public ModelCapability Penalties { get; init; } = ModelCapability.Unknown;

    /// <summary>Where the system prompt is sent.</summary>
    public GoogleSystemInstruction SystemInstruction { get; init; }

    /// <summary>Per-option overrides of the default support. Upstream <c>providerOptions</c>.</summary>
    public IReadOnlyDictionary<string, ModelCapability> ProviderOptions { get; init; } =
        new Dictionary<string, ModelCapability>();
}

/// <summary>One model id of the matrix. Maps to <c>GoogleModelDefinition</c>.</summary>
internal sealed record GoogleModelDefinition
{
    /// <summary>Suggested model types.</summary>
    public IReadOnlyList<string> Types { get; init; } = [];

    /// <summary>Upstream <c>interactions.systemInput</c>.</summary>
    public bool InteractionsSystemInput { get; init; }

    /// <summary>Declared by every listed model id whose <see cref="Types"/> include <c>language</c>.</summary>
    public GoogleLanguageModelRow? Language { get; init; }
}

/// <summary>Request configuration of a language model entry. Maps to <c>GoogleLanguageRequestConfig</c>.</summary>
internal sealed class GoogleLanguageRequestConfig
{
    /// <summary>Upstream <c>systemInstruction</c>.</summary>
    public GoogleSystemInstruction SystemInstruction { get; init; }

    /// <summary>Upstream <c>thinkingFormat</c>.</summary>
    public GoogleThinkingFormat ThinkingFormat { get; init; }

    /// <summary>Upstream <c>reasoningMaxOutputTokens</c>.</summary>
    public int ReasoningMaxOutputTokens { get; init; }

    /// <summary>Upstream <c>jsonResponseTool</c>.</summary>
    public bool JsonResponseTool { get; init; }
}

/// <summary>Language model entry of the Google catalog. Maps to <c>GoogleLanguageModelEntry</c>.</summary>
internal sealed class GoogleLanguageModelEntry
{
    /// <summary>Upstream <c>discontinued</c>.</summary>
    public bool Discontinued { get; init; }

    /// <summary>Upstream <c>capabilities.language</c>.</summary>
    public GoogleLanguageCapabilities Capabilities { get; init; } = new();

    /// <summary>Upstream <c>providerOptions.language</c>: support of each option in <see cref="GoogleProviderOptions.Language"/>.</summary>
    public IReadOnlyDictionary<string, ModelCapability> ProviderOptions { get; init; } =
        new Dictionary<string, ModelCapability>();

    /// <summary>Upstream <c>requestConfig.language</c>.</summary>
    public GoogleLanguageRequestConfig RequestConfig { get; init; } = new();
}

/// <summary>Maps to <c>GoogleLanguageCapabilities</c>.</summary>
public sealed class GoogleLanguageCapabilities : LanguageCapabilities
{
    /// <summary>Creates the capabilities with empty sections.</summary>
    public GoogleLanguageCapabilities()
    {
        base.Inputs = new GoogleInputCapabilities();
        base.Tools = new GoogleToolCapabilities();
        base.Reasoning = new GoogleReasoningCapabilities();
        base.Sampling = new GoogleSamplingCapabilities();
    }

    /// <summary>Upstream <c>inputs</c>.</summary>
    public new GoogleInputCapabilities Inputs
    {
        get =>
            base.Inputs as GoogleInputCapabilities
            ?? new GoogleInputCapabilities { Image = base.Inputs.Image, Audio = base.Inputs.Audio };
        init => base.Inputs = value;
    }

    /// <summary>Upstream <c>tools</c>.</summary>
    public new GoogleToolCapabilities Tools
    {
        get =>
            base.Tools as GoogleToolCapabilities
            ?? new GoogleToolCapabilities
            {
                Usage = base.Tools.Usage,
                Streaming = base.Tools.Streaming,
            };
        init => base.Tools = value;
    }

    /// <summary>Upstream <c>reasoning</c>.</summary>
    public new GoogleReasoningCapabilities Reasoning
    {
        get =>
            base.Reasoning as GoogleReasoningCapabilities
            ?? new GoogleReasoningCapabilities
            {
                Support = base.Reasoning.Support,
                Efforts = base.Reasoning.Efforts,
            };
        init => base.Reasoning = value;
    }

    /// <summary>Upstream <c>sampling</c>.</summary>
    public new GoogleSamplingCapabilities Sampling
    {
        get =>
            base.Sampling as GoogleSamplingCapabilities
            ?? new GoogleSamplingCapabilities
            {
                Temperature = base.Sampling.Temperature,
                TopP = base.Sampling.TopP,
                Logprobs = base.Sampling.Logprobs,
            };
        init => base.Sampling = value;
    }

    /// <summary>Upstream <c>systemInput</c>. The generateContent endpoint does not accept system_input steps.</summary>
    public bool SystemInput { get; init; }

    /// <summary>Upstream <c>structuredOutput.withFunctionTools</c>.</summary>
    public bool StructuredOutputWithFunctionTools { get; init; }
}

/// <summary>Maps to the <c>inputs</c> section of <c>GoogleLanguageCapabilities</c>.</summary>
public sealed class GoogleInputCapabilities : LanguageInputCapabilities
{
    /// <summary>Upstream <c>externalFileUrls</c>: accepts public HTTPS URLs for file inputs.</summary>
    public bool ExternalFileUrls { get; init; }
}

/// <summary>Maps to the <c>tools</c> section of <c>GoogleLanguageCapabilities</c>.</summary>
public sealed class GoogleToolCapabilities : LanguageToolCapabilities
{
    /// <summary>Upstream <c>providerTools</c>: accepts provider-defined tools.</summary>
    public bool ProviderTools { get; init; }

    /// <summary>Upstream <c>codeExecution</c>.</summary>
    public ModelCapability CodeExecution { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>googleSearch</c>.</summary>
    public ModelCapability GoogleSearch { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>urlContext</c>.</summary>
    public ModelCapability UrlContext { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>fileSearch</c>.</summary>
    public bool FileSearch { get; init; }

    /// <summary>Upstream <c>mixed</c>: accepts function tools and provider-defined tools in one request.</summary>
    public bool Mixed { get; init; }

    /// <summary>Upstream <c>functionResponseParts</c>: accepts images and files in function responses.</summary>
    public bool FunctionResponseParts { get; init; }

    /// <summary>Upstream <c>thoughtSignatures</c>: requires a thought signature on replayed function calls.</summary>
    public bool ThoughtSignatures { get; init; }
}

/// <summary>Maps to the <c>reasoning</c> section of <c>GoogleLanguageCapabilities</c>.</summary>
public sealed class GoogleReasoningCapabilities : LanguageReasoningCapabilities
{
    /// <summary>Upstream <c>minBudget</c>. Null when the audit did not establish a minimum.</summary>
    public int? MinBudget { get; init; }

    /// <summary>Upstream <c>maxBudget</c>.</summary>
    public int MaxBudget { get; init; }
}

/// <summary>Maps to the <c>sampling</c> section of <c>GoogleLanguageCapabilities</c>.</summary>
public sealed class GoogleSamplingCapabilities : LanguageSamplingCapabilities
{
    /// <summary>Upstream <c>topK</c>.</summary>
    public ModelCapability TopK { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>penalties</c>.</summary>
    public ModelCapability Penalties { get; init; } = ModelCapability.Unknown;
}

/// <summary>Model ids and what they support. Maps to <c>google-model-catalog.ts</c>.</summary>
public static class GoogleModelCatalog
{
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(100);

    private static readonly Regex Gemini1ModelPattern = new(
        @"(^|[/.])gemini-1(?:[.-]|\z)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        RegexTimeout
    );
    private static readonly Regex Gemini2ModelPattern = new(
        @"(^|[/.])gemini-2(?:[.-]|\z)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        RegexTimeout
    );
    private static readonly Regex Gemini25ModelPattern = new(
        @"(^|[/.])gemini-2\.5(?:[.-]|\z)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        RegexTimeout
    );
    private static readonly Regex GeminiModelPattern = new(
        @"(^|[/.])gemini-",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        RegexTimeout
    );

    // Model ids by suggested model type. Language model ids also declare their language model row; to add one, add a
    // row and fill in every column. Maps to `modelDefinitions`.
    private static readonly Dictionary<string, GoogleModelDefinition> ModelDefinitions = new(
        StringComparer.Ordinal
    )
    {
        ["gemini-nano-banana-3"] = new()
        {
            Types = ["language", "interactions", "image"],
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.No,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.No,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.No,
                FunctionTools = null,
                ProviderTools = GoogleProviderTools.WithoutFileSearch,
                CodeExecution = GoogleCap.No,
                Reasoning = GoogleCap.Yes,
                ThinkingLevels = ["minimal", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = null,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Unknown,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["responseModalities"] = ModelCapability.When(
                        "Supports IMAGE or TEXT and IMAGE together. TEXT-only output was not confirmed; AUDIO output is not supported."
                    ),
                },
            },
        },
        ["gemini-nano-banana-2.1"] = new()
        {
            Types = ["language", "interactions", "image"],
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.No,
                FunctionTools = [GoogleFunctionToolFeature.Streaming],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.No,
                Reasoning = GoogleCap.Yes,
                ThinkingLevels = ["minimal", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["responseModalities"] = ModelCapability.When(
                        "Supports IMAGE or TEXT and IMAGE together. TEXT-only output was not confirmed; AUDIO output is not supported."
                    ),
                },
            },
        },
        ["gemini-4-argon"] = new()
        {
            Types = ["language", "interactions"],
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Yes,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Yes,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = ["low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["imageConfig"] = GoogleCap.ImageSizeOnly,
                },
            },
        },
        ["gemini-4-carbon"] = new()
        {
            Types = ["language", "interactions"],
            InteractionsSystemInput = true,
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Yes,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Yes,
                Reasoning = GoogleCap.Yes,
                ThinkingLevels = ["low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["imageConfig"] = GoogleCap.ImageSizeOnly,
                },
            },
        },
        ["gemini-4-hydrogen"] = new()
        {
            Types = ["language", "interactions"],
            InteractionsSystemInput = true,
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Yes,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Yes,
                Reasoning = GoogleCap.Yes,
                ThinkingLevels = ["low", "medium", "high", "xhigh"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["imageConfig"] = GoogleCap.ImageSizeOnly,
                },
            },
        },
        ["gemini-helium"] = new()
        {
            Types = ["language", "interactions"],
            InteractionsSystemInput = true,
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Yes,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Yes,
                Reasoning = GoogleCap.Yes,
                ThinkingLevels = ["minimal", "low", "medium", "high", "xhigh"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["imageConfig"] = GoogleCap.ImageSizeOnly,
                },
            },
        },
        ["gemini-4-neon"] = new()
        {
            Types = ["language", "interactions"],
            InteractionsSystemInput = true,
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Yes,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Yes,
                Reasoning = GoogleCap.Yes,
                ThinkingLevels = ["low", "medium", "high", "xhigh"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["imageConfig"] = GoogleCap.ImageSizeOnly,
                },
            },
        },
        ["gemini-3.8-flash"] = new()
        {
            Types = ["language", "interactions"],
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Yes,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Yes,
                Reasoning = GoogleCap.Yes,
                ThinkingLevels = ["low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["imageConfig"] = GoogleCap.ImageSizeOnly,
                },
            },
        },
        ["gemini-3.7-flash"] = new()
        {
            Types = ["language", "interactions"],
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Yes,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Yes,
                Reasoning = GoogleCap.Yes,
                ThinkingLevels = ["low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["imageConfig"] = GoogleCap.ImageSizeOnly,
                },
            },
        },
        ["gemini-3.6-flash"] = new()
        {
            Types = ["language", "interactions"],
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Yes,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Yes,
                Reasoning = GoogleCap.Yes,
                ThinkingLevels = ["minimal", "low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["imageConfig"] = GoogleCap.ImageSizeOnly,
                },
            },
        },
        ["gemini-3.5-flash"] = new()
        {
            Types = ["language", "interactions"],
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Yes,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Yes,
                Reasoning = GoogleCap.Yes,
                ThinkingLevels = ["minimal", "low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["imageConfig"] = GoogleCap.ImageSizeOnly,
                },
            },
        },
        ["gemini-3.5-flash-lite"] = new()
        {
            Types = ["language", "interactions"],
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Yes,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Yes,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = ["minimal", "low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = null,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["imageConfig"] = GoogleCap.ImageSizeOnly,
                    ["thinkingConfig"] = ModelCapability.When(
                        "Supports thinking levels and positive budgets. A thinkingBudget of 0 is not supported."
                    ),
                },
            },
        },
        ["gemini-3.1-pro-preview"] = new()
        {
            Types = ["language", "interactions"],
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Yes,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Yes,
                Reasoning = GoogleCap.Yes,
                ThinkingLevels = ["low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = null,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["imageConfig"] = GoogleCap.ImageSizeOnly,
                    ["thinkingConfig"] = ModelCapability.When(
                        "Supports thinking levels and positive budgets. A thinkingBudget of 0 is not supported."
                    ),
                },
            },
        },
        ["gemini-3.1-flash-image-preview"] = new()
        {
            Types = ["language", "interactions", "image"],
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Yes,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.No,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.No,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = ["minimal", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["responseModalities"] = GoogleCap.TextAndImageOutput,
                },
            },
        },
        ["gemini-3.1-flash-lite-preview"] = new()
        {
            Types = ["language", "interactions"],
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Yes,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Yes,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = ["minimal", "low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["imageConfig"] = GoogleCap.ImageSizeOnly,
                },
            },
        },
        ["gemini-3-pro-preview"] = new()
        {
            Types = ["language", "interactions"],
            Language = new()
            {
                Documented = false,
                Discontinued = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = ["low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-3-pro-image-preview"] = new()
        {
            Types = ["language", "interactions", "image"],
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.No,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.No,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.No,
                Reasoning = GoogleCap.Yes,
                ThinkingLevels = ["minimal", "low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 32768,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["responseModalities"] = GoogleCap.TextAndImageOutput,
                    ["mediaResolution"] = GoogleCap.No,
                },
            },
        },
        ["gemini-3-flash-preview"] = new()
        {
            Types = ["language", "interactions"],
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Yes,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Yes,
                Reasoning = GoogleCap.Yes,
                ThinkingLevels = ["minimal", "low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["imageConfig"] = GoogleCap.ImageSizeOnly,
                },
            },
        },
        ["gemini-2.5-pro"] = new()
        {
            Types = ["language", "interactions"],
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Yes,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Yes,
                Reasoning = GoogleCap.Yes,
                ThinkingLevels = ["low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 128,
                MaxThinkingBudget = 32768,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["imageConfig"] = GoogleCap.ImageSizeOnly,
                },
            },
        },
        ["gemini-2.5-flash"] = new()
        {
            Types = ["language", "interactions"],
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Yes,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Yes,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = ["minimal", "low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["imageConfig"] = GoogleCap.ImageSizeOnly,
                },
            },
        },
        ["gemini-2.5-flash-lite"] = new()
        {
            Types = ["language", "interactions"],
            Language = new()
            {
                Documented = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Yes,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Yes,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = [],
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Yes,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
                ProviderOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["audioTimestamp"] = GoogleCap.VertexOnly,
                    ["responseModalities"] = ModelCapability.When("Only TEXT output is supported."),
                    ["thinkingConfig"] = ModelCapability.When(
                        "Supports thinkingBudget and includeThoughts, but not thinkingLevel."
                    ),
                    ["imageConfig"] = GoogleCap.No,
                },
            },
        },
        ["gemini-2.5-flash-lite-preview-06-17"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-2.0-flash"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Discontinued = true,
                Image = GoogleCap.Yes,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = false,
                ObjectGeneration = GoogleCap.Yes,
                GoogleSearch = GoogleCap.Yes,
                UrlContext = GoogleCap.Yes,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithoutFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["aqa"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = false,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools = [GoogleFunctionToolFeature.Streaming],
                ProviderTools = GoogleProviderTools.None,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["deep-research-max-preview-04-2026"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = false,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools = [GoogleFunctionToolFeature.Streaming],
                ProviderTools = GoogleProviderTools.None,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["deep-research-preview-04-2026"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = false,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools = [GoogleFunctionToolFeature.Streaming],
                ProviderTools = GoogleProviderTools.None,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["deep-research-pro-preview-12-2025"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = false,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools = [GoogleFunctionToolFeature.Streaming],
                ProviderTools = GoogleProviderTools.None,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-2.0-flash-001"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = false,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithoutFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-2.0-flash-lite"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = false,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithoutFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-2.0-flash-lite-001"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = false,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithoutFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-2.5-computer-use-preview-10-2025"] = new()
        {
            Types = ["language", "interactions"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-2.5-flash-image"] = new()
        {
            Types = ["language", "interactions", "image"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-2.5-flash-native-audio-latest"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-2.5-flash-native-audio-preview-09-2025"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-2.5-flash-native-audio-preview-12-2025"] = new()
        {
            Types = ["language", "interactions"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-2.5-flash-preview-tts"] = new()
        {
            Types = ["language", "interactions", "speech"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-2.5-pro-preview-tts"] = new()
        {
            Types = ["language", "interactions", "speech"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 128,
                MaxThinkingBudget = 32768,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.VertexOnly,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-3.1-flash-tts-preview"] = new()
        {
            Types = ["language", "interactions", "speech"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = ["minimal", "low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-3.1-pro-preview-customtools"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = ["low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-flash-latest"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = ["low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-flash-lite-latest"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = ["minimal", "low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-pro-latest"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.WithProviderTools,
                    GoogleFunctionToolFeature.MultimodalResponses,
                    GoogleFunctionToolFeature.ThoughtSignatures,
                    GoogleFunctionToolFeature.WithResponseSchema,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.WithFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = ["minimal", "low", "medium", "high"],
                ThinkingFormat = GoogleThinkingFormat.Level,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-robotics-er-1.5-preview"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = true,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools =
                [
                    GoogleFunctionToolFeature.Streaming,
                    GoogleFunctionToolFeature.JsonResponseTool,
                ],
                ProviderTools = GoogleProviderTools.None,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemma-3-12b-it"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = false,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools = [GoogleFunctionToolFeature.Streaming],
                ProviderTools = GoogleProviderTools.None,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.User,
            },
        },
        ["gemma-3-1b-it"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = false,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools = [GoogleFunctionToolFeature.Streaming],
                ProviderTools = GoogleProviderTools.None,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.User,
            },
        },
        ["gemma-3-27b-it"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = false,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools = [GoogleFunctionToolFeature.Streaming],
                ProviderTools = GoogleProviderTools.None,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.User,
            },
        },
        ["gemma-3-4b-it"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = false,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools = [GoogleFunctionToolFeature.Streaming],
                ProviderTools = GoogleProviderTools.None,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.User,
            },
        },
        ["gemma-3n-e2b-it"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = false,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools = [GoogleFunctionToolFeature.Streaming],
                ProviderTools = GoogleProviderTools.None,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.User,
            },
        },
        ["gemma-3n-e4b-it"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = false,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools = [GoogleFunctionToolFeature.Streaming],
                ProviderTools = GoogleProviderTools.None,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.User,
            },
        },
        ["nano-banana-pro-preview"] = new()
        {
            Types = ["language"],
            Language = new()
            {
                Documented = false,
                Image = GoogleCap.Unknown,
                Audio = GoogleCap.Unknown,
                ExternalFileUrls = false,
                ObjectGeneration = GoogleCap.Unknown,
                GoogleSearch = GoogleCap.Unknown,
                UrlContext = GoogleCap.Unknown,
                FunctionTools = [GoogleFunctionToolFeature.Streaming],
                ProviderTools = GoogleProviderTools.WithoutFileSearch,
                CodeExecution = GoogleCap.Unknown,
                Reasoning = GoogleCap.Unknown,
                ThinkingLevels = null,
                ThinkingFormat = GoogleThinkingFormat.Budget,
                MinThinkingBudget = 0,
                MaxThinkingBudget = 24576,
                Sampling = GoogleCap.Unknown,
                Penalties = GoogleCap.Yes,
                SystemInstruction = GoogleSystemInstruction.System,
            },
        },
        ["gemini-2.5-flash-lite-preview-09-2025"] = new() { Types = ["interactions"] },
        ["gemini-2.5-flash-preview-09-2025"] = new() { Types = ["interactions"] },
        ["lyria-3-clip-preview"] = new() { Types = ["interactions"] },
        ["lyria-3-pro-preview"] = new() { Types = ["interactions"] },
        ["gemini-3.8-flash-tts"] = new() { Types = ["speech"] },
        ["gemini-3.8-flash-lite-tts"] = new() { Types = ["speech"] },
        ["gemini-embedding-001"] = new() { Types = ["embedding"] },
        ["gemini-embedding-2"] = new() { Types = ["embedding"] },
        ["gemini-embedding-2-preview"] = new() { Types = ["embedding"] },
        ["veo-3.1-fast-generate-preview"] = new() { Types = ["video"] },
        ["veo-3.1-generate-preview"] = new() { Types = ["video"] },
        ["veo-3.1-generate"] = new() { Types = ["video"] },
        ["veo-3.1-lite-generate-preview"] = new() { Types = ["video"] },
        ["veo-3.0-generate-001"] = new() { Types = ["video"] },
        ["veo-3.0-fast-generate-001"] = new() { Types = ["video"] },
        ["veo-2.0-generate-001"] = new() { Types = ["video"] },
        ["gemini-3.5-transcribe"] = new() { Types = ["transcription"] },
        ["gemini-3.5-transcribe-live"] = new() { Types = ["transcription"] },
        ["gemini-3.5-live-translate-preview"] = new() { Types = ["speechTranslation"] },
        ["gemini-decision-1"] = new() { Types = ["decision"] },
        ["gemini-decision-2"] = new() { Types = ["decision"] },
    };

    /// <summary>Entries for every listed language model id, documented or not.</summary>
    private static readonly Dictionary<
        string,
        GoogleLanguageModelEntry
    > ListedLanguageModelEntries = ModelDefinitions
        .Where(pair => pair.Value.Language is not null)
        .ToDictionary(
            pair => pair.Key,
            pair => CreateGoogleLanguageModelEntry(pair.Value.Language!),
            StringComparer.Ordinal
        );

    /// <summary>Known model definitions keyed by id. Maps to <c>googleModelDefinitions</c>.</summary>
    internal static IReadOnlyDictionary<string, GoogleModelDefinition> GoogleModelDefinitions =>
        ModelDefinitions;

    /// <summary>Entries of the documented language models. Maps to <c>googleModelCatalog</c>.</summary>
    internal static IReadOnlyDictionary<
        string,
        GoogleLanguageModelEntry
    > GoogleModelCatalogEntries { get; } =
        ModelDefinitions
            .Where(pair => pair.Value.Language is { Documented: true })
            .ToDictionary(
                pair => pair.Key,
                pair => ListedLanguageModelEntries[pair.Key],
                StringComparer.Ordinal
            );

    /// <summary>Only the models documented to accept <c>system_input</c> enable this preview. Maps to <c>getGoogleInteractionsModelCapabilities</c>.</summary>
    public static GoogleInteractionsModelCapabilities GetGoogleInteractionsModelCapabilities(
        string modelId
    )
    {
        return new GoogleInteractionsModelCapabilities
        {
            SystemInput =
                modelId != null
                && ModelDefinitions.TryGetValue(modelId, out var definition)
                && definition.InteractionsSystemInput,
        };
    }

    /// <summary>
    /// Returns the entry of a listed language model id from its row. Every other model id uses the fallback for
    /// unlisted ids. Maps to <c>getGoogleLanguageModelEntry</c>.
    /// </summary>
    internal static GoogleLanguageModelEntry GetGoogleLanguageModelEntry(string modelId)
    {
        return ListedLanguageModelEntries.TryGetValue(modelId ?? string.Empty, out var entry)
            ? entry
            : CreateGoogleLanguageModelEntry(
                ResolveUnlistedLanguageModelRow(modelId ?? string.Empty)
            );
    }

    /// <summary>Maps a matrix row to its entry. Nothing here inspects the model id. Maps to <c>createGoogleLanguageModelEntry</c>.</summary>
    private static GoogleLanguageModelEntry CreateGoogleLanguageModelEntry(
        GoogleLanguageModelRow row
    )
    {
        IReadOnlyList<GoogleFunctionToolFeature> functionTools = row.FunctionTools ?? [];
        var language = new GoogleLanguageCapabilities
        {
            SystemInput = false,
            Inputs = new GoogleInputCapabilities
            {
                Image = row.Image,
                Audio = row.Audio,
                ExternalFileUrls = row.ExternalFileUrls,
            },
            ObjectGeneration = row.ObjectGeneration,
            Tools = new GoogleToolCapabilities
            {
                Usage = row.Documented
                    ? ModelCapability.From(row.FunctionTools is not null)
                    : ModelCapability.Unknown,
                Streaming = row.Documented
                    ? ModelCapability.From(
                        functionTools.Contains(GoogleFunctionToolFeature.Streaming)
                    )
                    : ModelCapability.Unknown,
                ProviderTools = row.ProviderTools != GoogleProviderTools.None,
                CodeExecution = row.CodeExecution,
                GoogleSearch = row.GoogleSearch,
                UrlContext = row.UrlContext,
                FileSearch = row.ProviderTools == GoogleProviderTools.WithFileSearch,
                Mixed = functionTools.Contains(GoogleFunctionToolFeature.WithProviderTools),
                FunctionResponseParts = functionTools.Contains(
                    GoogleFunctionToolFeature.MultimodalResponses
                ),
                ThoughtSignatures = functionTools.Contains(
                    GoogleFunctionToolFeature.ThoughtSignatures
                ),
            },
            Reasoning = new GoogleReasoningCapabilities
            {
                Support = row.Reasoning,
                Efforts = row.ThinkingLevels,
                MinBudget = row.MinThinkingBudget,
                MaxBudget = row.MaxThinkingBudget,
            },
            Sampling = new GoogleSamplingCapabilities
            {
                Temperature = row.Sampling,
                TopP = row.Sampling,
                TopK = row.Sampling,
                Logprobs = ModelCapability.Unsupported,
                Penalties = row.Penalties,
            },
            StructuredOutputWithFunctionTools = functionTools.Contains(
                GoogleFunctionToolFeature.WithResponseSchema
            ),
        };

        var exceptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
        {
            ["labels"] = GoogleCap.VertexOnly,
            ["sharedRequestType"] = GoogleCap.VertexOnly,
            ["requestType"] = GoogleCap.VertexOnly,
            ["serviceTier"] = ModelCapability.When("Only supported on the Gemini API."),
            ["streamFunctionCallArguments"] = ModelCapability.When(
                "Only supported for streaming requests on the Vertex AI API with Gemini 3 or newer."
            ),
        };
        foreach (var option in row.ProviderOptions)
        {
            exceptions[option.Key] = option.Value;
        }

        return new GoogleLanguageModelEntry
        {
            Discontinued = row.Discontinued,
            Capabilities = language,
            ProviderOptions = DeclareProviderOptions(
                row.Documented ? ModelCapability.Supported : ModelCapability.Unknown,
                exceptions
            ),
            RequestConfig = new GoogleLanguageRequestConfig
            {
                SystemInstruction = row.SystemInstruction,
                ThinkingFormat = row.ThinkingFormat,
                ReasoningMaxOutputTokens = 65536,
                JsonResponseTool = functionTools.Contains(
                    GoogleFunctionToolFeature.JsonResponseTool
                ),
            },
        };
    }

    /// <summary>
    /// Fallback for model ids that are not listed in the matrix above (including prefixed ids, Vertex AI paths, case
    /// variants, and listed ids without a language row). It is the only place that derives capabilities from the
    /// model id, using Gemini family and version rules so new models keep working before they are listed. Maps to
    /// <c>resolveUnlistedLanguageModelRow</c>.
    /// </summary>
    private static GoogleLanguageModelRow ResolveUnlistedLanguageModelRow(string modelId)
    {
        var runtime = ResolveRuntimeDefinition(modelId);
        var id = modelId.ToLowerInvariant();
        // Preserve the original case-sensitive exception in the thinking resolver.
        var thinkingFormat =
            runtime.UsesGemini3Features
            && modelId.IndexOf("gemini-3-pro-image", StringComparison.Ordinal) < 0
                ? GoogleThinkingFormat.Level
                : GoogleThinkingFormat.Budget;
        // Hydrogen and Neon add `xhigh` and have no `minimal` thinking level.
        var supportsXhighThinking = HydrogenOrNeon.IsMatch(modelId);
        var minLevel = supportsXhighThinking
            ? "low"
            : GetMinimumThinkingLevelForGemini3Model(modelId);

        var functionTools = new List<GoogleFunctionToolFeature>
        {
            GoogleFunctionToolFeature.Streaming,
        };
        if (runtime.UsesGemini3Features)
        {
            functionTools.Add(GoogleFunctionToolFeature.WithProviderTools);
            functionTools.Add(GoogleFunctionToolFeature.MultimodalResponses);
            functionTools.Add(GoogleFunctionToolFeature.ThoughtSignatures);
            functionTools.Add(GoogleFunctionToolFeature.WithResponseSchema);
        }

        if (GeminiPrefixIgnoreCase.IsMatch(modelId))
        {
            functionTools.Add(GoogleFunctionToolFeature.JsonResponseTool);
        }

        List<string>? thinkingLevels = null;
        if (thinkingFormat == GoogleThinkingFormat.Level)
        {
            thinkingLevels = [];
            if (minLevel == "minimal")
            {
                thinkingLevels.Add("minimal");
            }

            thinkingLevels.AddRange(["low", "medium", "high"]);
            if (supportsXhighThinking)
            {
                thinkingLevels.Add("xhigh");
            }
        }

        return new GoogleLanguageModelRow
        {
            Documented = false,
            Image = GoogleCap.Unknown,
            Audio = GoogleCap.Unknown,
            ExternalFileUrls = GeminiPrefix.IsMatch(modelId) && !Gemini20Prefix.IsMatch(modelId),
            ObjectGeneration = GoogleCap.Unknown,
            GoogleSearch = GoogleCap.Unknown,
            UrlContext = GoogleCap.Unknown,
            FunctionTools = functionTools,
            ProviderTools =
                !runtime.SupportsGemini2Tools ? GoogleProviderTools.None
                : runtime.SupportsFileSearch ? GoogleProviderTools.WithFileSearch
                : GoogleProviderTools.WithoutFileSearch,
            CodeExecution = GoogleCap.Unknown,
            Reasoning = GoogleCap.Unknown,
            ThinkingLevels = thinkingLevels,
            ThinkingFormat = thinkingFormat,
            MinThinkingBudget = id.Contains("2.5-pro", StringComparison.Ordinal) ? 128 : 0,
            MaxThinkingBudget =
                id.Contains("2.5-pro", StringComparison.Ordinal)
                || id.Contains("gemini-3-pro-image", StringComparison.Ordinal)
                    ? 32768
                    : 24576,
            Sampling = GoogleCap.Unknown,
            Penalties = Gemini25ModelPattern.IsMatch(modelId)
                ? GoogleCap.VertexOnly
                : GoogleCap.Yes,
            SystemInstruction = id.StartsWith("gemma-", StringComparison.Ordinal)
                ? GoogleSystemInstruction.User
                : GoogleSystemInstruction.System,
        };
    }

    private static readonly Regex HydrogenOrNeon = new(
        @"(^|[/.])gemini-4-(?:hydrogen|neon)(?:-|\z)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        RegexTimeout
    );
    private static readonly Regex GeminiPrefix = new(
        @"(^|/)gemini-",
        RegexOptions.CultureInvariant,
        RegexTimeout
    );
    private static readonly Regex GeminiPrefixIgnoreCase = new(
        @"(^|/)gemini-",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        RegexTimeout
    );
    private static readonly Regex Gemini20Prefix = new(
        @"(^|/)gemini-2\.0",
        RegexOptions.CultureInvariant,
        RegexTimeout
    );
    private static readonly Regex ModelNameInId = new(
        @"(?:^|[/.])(gemini-[^/]*)\z",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        RegexTimeout
    );
    private static readonly Regex ProVersion = new(
        @"^gemini-([0-9]+)(?:\.[0-9]+)?-pro(?:\z|-)",
        RegexOptions.CultureInvariant,
        RegexTimeout
    );
    private static readonly Regex FlashVersion = new(
        @"^gemini-([0-9]+)\.([0-9]+)-flash(?:\z|-(?!lite(?:-|\z)))",
        RegexOptions.CultureInvariant,
        RegexTimeout
    );

    /// <summary>Maps to <c>declareProviderOptions</c>.</summary>
    private static Dictionary<string, ModelCapability> DeclareProviderOptions(
        ModelCapability support,
        IReadOnlyDictionary<string, ModelCapability> exceptions
    )
    {
        var result = new Dictionary<string, ModelCapability>(StringComparer.Ordinal);
        foreach (var option in GoogleProviderOptions.Language.Keys)
        {
            result[option] = exceptions.TryGetValue(option, out var exception)
                ? exception
                : support;
        }

        return result;
    }

    /// <summary>Maps to <c>isKnownPreGemini2Model</c>.</summary>
    private static bool IsKnownPreGemini2Model(string modelId)
    {
        return Gemini1ModelPattern.IsMatch(modelId)
            || GeminiProPattern.IsMatch(modelId)
            || RoboticsPattern.IsMatch(modelId);
    }

    private static readonly Regex GeminiProPattern = new(
        @"(^|[/.])gemini-pro(?:-vision)?\z",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        RegexTimeout
    );
    private static readonly Regex RoboticsPattern = new(
        @"(^|[/.])gemini-robotics-er-1\.5(?:[.-]|\z)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        RegexTimeout
    );

    /// <summary>
    /// Classifies Gemini capabilities by excluding known older generations. Google model ids are open-ended, so
    /// unrecognized Gemini ids and aliases intentionally inherit the newest supported behavior. Maps to
    /// <c>resolveRuntimeDefinition</c>.
    /// </summary>
    private static (
        bool SupportsGemini2Tools,
        bool SupportsFileSearch,
        bool UsesGemini3Features
    ) ResolveRuntimeDefinition(string modelId)
    {
        var isGeminiModel = GeminiModelPattern.IsMatch(modelId);
        var isGemini2Model = Gemini2ModelPattern.IsMatch(modelId);
        var isKnownPreGemini2 = IsKnownPreGemini2Model(modelId);
        var isKnownOlderModel = isKnownPreGemini2 || isGemini2Model;
        var usesGemini3Features = isGeminiModel && !isKnownOlderModel;

        return (
            (isGeminiModel && !isKnownPreGemini2)
                || modelId.Contains("nano-banana", StringComparison.OrdinalIgnoreCase),
            Gemini25ModelPattern.IsMatch(modelId) || usesGemini3Features,
            usesGemini3Features
        );
    }

    /// <summary>Maps to <c>getMinimumThinkingLevelForGemini3Model</c>.</summary>
    private static string GetMinimumThinkingLevelForGemini3Model(string modelId)
    {
        var nameMatch = ModelNameInId.Match(modelId);
        var modelName = nameMatch.Success ? nameMatch.Groups[1].Value.ToLowerInvariant() : null;

        if (modelName == "gemini-flash-latest")
        {
            return "low";
        }

        var proMatch = ProVersion.Match(modelName ?? string.Empty);
        if (
            proMatch.Success
            && int.TryParse(
                proMatch.Groups[1].Value,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var proMajor
            )
            && proMajor >= 3
        )
        {
            return "low";
        }

        var versionMatch = FlashVersion.Match(modelName ?? string.Empty);
        if (!versionMatch.Success)
        {
            return "minimal";
        }

        if (
            !int.TryParse(
                versionMatch.Groups[1].Value,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var major
            )
            || !int.TryParse(
                versionMatch.Groups[2].Value,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var minor
            )
        )
        {
            return "minimal";
        }

        return major > 3 || (major == 3 && minor >= 7) ? "low" : "minimal";
    }
}
