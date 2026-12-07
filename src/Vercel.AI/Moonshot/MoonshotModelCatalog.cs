// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Moonshot;

/// <summary>Known options accepted under <c>providerOptions.moonshotai</c>. Upstream <c>moonshotAIProviderOptions</c>.</summary>
public static class MoonshotProviderOptions
{
    /// <summary>Language options (upstream <c>moonshotAIProviderOptions.language</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>
        {
            ["strictJsonSchema"] = new(
                "Whether to use strict JSON schema validation for structured outputs."
            ),
            ["logprobs"] = new("Whether to return log probabilities for generated tokens."),
            ["topLogprobs"] = new(
                "Number of most likely tokens to return at each token position. Setting this option automatically enables `logprobs`."
            ),
            ["reasoningEffort"] = new("Reasoning effort for Kimi K3."),
            ["prediction"] = new(
                "Static predicted content that can accelerate responses when much of the output is known ahead of time."
            ),
            ["thinking"] = new("Controls thinking on Kimi K2.5 and K2.6. K2.7 is always enabled."),
            ["reasoningHistory"] = new(
                "Controls preserved reasoning behavior in multi-turn conversations. `disabled` and `interleaved` are compatibility values that leave the request unchanged. `preserved` maps to `thinking.keep: 'all'` for Kimi K2.6. Kimi K2.7 and K3 preserve reasoning by default."
            ),
            ["promptCacheKey"] = new(
                "Used to cache responses for similar requests to optimize cache hit rates. Typically a session or task id."
            ),
            ["promptCacheOptions"] = new(
                "Context caching options for Kimi K3 models. `ttl` selects the cache write tier (`5m` or `1h`). Moonshot uses `5m` when omitted."
            ),
            ["safetyIdentifier"] = new(
                "A stable identifier used to help Moonshot detect users violating usage policies. Recommended to hash the username or email address."
            ),
        };
}

/// <summary>Input capabilities of a Moonshot AI language model. Maps to the catalog's <c>LanguageCapabilities['inputs']</c>.</summary>
public sealed class MoonshotLanguageInputCapabilities : LanguageInputCapabilities
{
    /// <summary>Upstream <c>video</c>.</summary>
    public ModelCapability Video { get; init; } = ModelCapability.Unknown;
}

/// <summary>Tool capabilities of a Moonshot AI language model. Maps to the catalog's <c>LanguageCapabilities['tools']</c>.</summary>
public sealed class MoonshotLanguageToolCapabilities : LanguageToolCapabilities
{
    /// <summary>Upstream <c>required</c>: whether the model accepts the tool choice <c>required</c>.</summary>
    public ModelCapability Required { get; init; } = ModelCapability.Unknown;
}

/// <summary>Language capabilities of a Moonshot AI model. Maps to the catalog's <c>LanguageCapabilities</c>.</summary>
public sealed class MoonshotLanguageCapabilities : LanguageCapabilities
{
    /// <summary>Creates the capabilities with empty sections.</summary>
    public MoonshotLanguageCapabilities()
    {
        base.Inputs = new MoonshotLanguageInputCapabilities();
        base.Tools = new MoonshotLanguageToolCapabilities();
    }

    /// <summary>Upstream <c>inputs</c>.</summary>
    public new MoonshotLanguageInputCapabilities Inputs
    {
        get =>
            base.Inputs as MoonshotLanguageInputCapabilities
            ?? new MoonshotLanguageInputCapabilities
            {
                Image = base.Inputs.Image,
                Audio = base.Inputs.Audio,
            };
        init => base.Inputs = value;
    }

    /// <summary>Upstream <c>tools</c>.</summary>
    public new MoonshotLanguageToolCapabilities Tools
    {
        get =>
            base.Tools as MoonshotLanguageToolCapabilities
            ?? new MoonshotLanguageToolCapabilities
            {
                Usage = base.Tools.Usage,
                Streaming = base.Tools.Streaming,
            };
        init => base.Tools = value;
    }
}

/// <summary>Moonshot AI model families. Maps to <c>MoonshotAIModelFamily</c>.</summary>
internal enum MoonshotModelFamily
{
    Unknown,
    KimiK25,
    KimiK26,
    KimiK27,
    KimiK3,
    MoonshotV1,
}

/// <summary>Moonshot AI model catalog. Maps to <c>moonshotai-model-catalog.ts</c>.</summary>
internal static class MoonshotModelCatalog
{
    /// <summary>
    /// Whether the model fixes its sampling options. Maps to <c>isMoonshotAIKimiModel</c>
    /// (<c>capabilities.language.sampling.temperature</c> is false for every <c>kimi-*</c> family).
    /// </summary>
    public static bool IsMoonshotKimiModel(string modelId)
    {
        return ResolveModelFamily(modelId)
            is MoonshotModelFamily.KimiK25
                or MoonshotModelFamily.KimiK26
                or MoonshotModelFamily.KimiK27
                or MoonshotModelFamily.KimiK3;
    }

    /// <summary>
    /// Whether the model accepts the tool choice <c>required</c>. Maps to
    /// <c>capabilities.language.tools.required</c> of <c>getMoonshotAILanguageModelEntry</c>.
    /// </summary>
    public static bool SupportsRequiredToolChoice(string modelId)
    {
        return ResolveModelFamily(modelId) switch
        {
            MoonshotModelFamily.KimiK26 or MoonshotModelFamily.KimiK27 => false,
            _ => true,
        };
    }

    /// <summary>
    /// Whether the model loads tools from a system message. Null is <c>'unknown'</c>. Maps to
    /// <c>requestConfig.language.dynamicTools</c> of <c>getMoonshotAILanguageModelEntry</c>.
    /// </summary>
    public static bool? DynamicTools(string modelId)
    {
        return ResolveModelFamily(modelId) switch
        {
            MoonshotModelFamily.KimiK3 => true,
            MoonshotModelFamily.Unknown => null,
            _ => false,
        };
    }

    /// <summary>Resolves the model family of a model id. Maps to <c>resolveModelFamily</c>.</summary>
    public static MoonshotModelFamily ResolveModelFamily(string modelId)
    {
        switch (modelId)
        {
            case "kimi-k2.5":
                return MoonshotModelFamily.KimiK25;
            case "kimi-k2.6":
                return MoonshotModelFamily.KimiK26;
            case "kimi-k2.7-code":
            case "kimi-k2.7-code-highspeed":
                return MoonshotModelFamily.KimiK27;
            case "kimi-k3":
            case "kimi-k3.1-pro":
            case "kimi-k3.1-pro-highspeed":
                return MoonshotModelFamily.KimiK3;
        }

        return modelId.StartsWith("moonshot-v1-", StringComparison.Ordinal)
            ? MoonshotModelFamily.MoonshotV1
            : MoonshotModelFamily.Unknown;
    }

    // Maps to `languageModelDefinitions`: model id, image input, video input, tool choice `required`, sampling,
    // reasoning control.
    private static readonly (
        string Id,
        bool Image,
        bool Video,
        bool Required,
        bool Sampling,
        string Reasoning
    )[] LanguageModelRows =
    [
        ("moonshot-v1-auto", false, false, true, true, "none"),
        ("moonshot-v1-8k", false, false, true, true, "none"),
        ("moonshot-v1-32k", false, false, true, true, "none"),
        ("moonshot-v1-128k", false, false, true, true, "none"),
        ("moonshot-v1-8k-vision-preview", true, false, true, true, "none"),
        ("moonshot-v1-32k-vision-preview", true, false, true, true, "none"),
        ("moonshot-v1-128k-vision-preview", true, false, true, true, "none"),
        ("kimi-k2.5", true, true, true, false, "thinking"),
        ("kimi-k2.6", true, true, false, false, "thinking-with-history"),
        ("kimi-k2.7-code", true, true, false, false, "thinking-always-on"),
        ("kimi-k2.7-code-highspeed", true, true, false, false, "thinking-always-on"),
        ("kimi-k3", true, true, true, false, "effort"),
        ("kimi-k3.1-pro", true, true, true, false, "effort"),
        ("kimi-k3.1-pro-highspeed", true, true, true, false, "effort"),
    ];

    /// <summary>
    /// Entries of every listed language model. Maps to <c>moonshotaiModelCatalog</c>; renamed because C# does not
    /// allow a member named like its class.
    /// </summary>
    public static IReadOnlyDictionary<string, ModelEntry<object>> Entries { get; } =
        CreateEntries();

    private static Dictionary<string, ModelEntry<object>> CreateEntries()
    {
        var entries = new Dictionary<string, ModelEntry<object>>(StringComparer.Ordinal);
        foreach (var (id, image, video, required, sampling, reasoning) in LanguageModelRows)
        {
            entries[id] = CreateLanguageModelEntry(image, video, required, sampling, reasoning);
        }

        return entries;
    }

    /// <summary>Maps to <c>createLanguageModelEntry</c> (capabilities and provider options only).</summary>
    private static ModelEntry<object> CreateLanguageModelEntry(
        bool image,
        bool video,
        bool required,
        bool sampling,
        string reasoning
    )
    {
        var options = MoonshotProviderOptions.Language.Keys.ToDictionary(
            key => key,
            _ => ModelCapability.Supported,
            StringComparer.Ordinal
        );
        options["reasoningEffort"] =
            reasoning == "effort" ? ModelCapability.Supported : ModelCapability.Unsupported;
        options["thinking"] = reasoning is not "none" and not "effort"
            ? ModelCapability.Supported
            : ModelCapability.Unsupported;
        options["reasoningHistory"] = ModelCapability.When(
            "Preserved reasoning is supported by Kimi K2.6, K2.7, and K3."
        );
        options["promptCacheOptions"] = ModelCapability.When("Kimi K3 context caching.");
        var samplingSupport = sampling ? ModelCapability.Supported : ModelCapability.Unsupported;
        return new ModelEntry<object>
        {
            Capabilities = new ModelCapabilities
            {
                Language = new MoonshotLanguageCapabilities
                {
                    Inputs = new MoonshotLanguageInputCapabilities
                    {
                        Image = ModelCapability.From(image),
                        Audio = ModelCapability.Unknown,
                        Video = ModelCapability.From(video),
                    },
                    ObjectGeneration = ModelCapability.Supported,
                    Tools = new MoonshotLanguageToolCapabilities
                    {
                        Usage = ModelCapability.Supported,
                        Streaming = ModelCapability.Supported,
                        Required = ModelCapability.From(required),
                    },
                    Reasoning = new LanguageReasoningCapabilities
                    {
                        Support =
                            reasoning == "none"
                                ? ModelCapability.Unsupported
                                : ModelCapability.Supported,
                        Efforts = reasoning == "effort" ? ["low", "high", "max"] : null,
                    },
                    Sampling = new LanguageSamplingCapabilities
                    {
                        Temperature = samplingSupport,
                        TopP = samplingSupport,
                        Logprobs = ModelCapability.Supported,
                    },
                },
            },
            ProviderOptions = new ModelProviderOptions { Language = options },
        };
    }
}
