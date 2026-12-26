// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Gateway;

/// <summary>Modality of a Gateway catalog model. Maps to <c>GatewayModelType</c>.</summary>
public enum GatewayModelType
{
    /// <summary><c>language</c>.</summary>
    Language,

    /// <summary><c>embedding</c>.</summary>
    Embedding,

    /// <summary><c>decision</c>.</summary>
    Decision,

    /// <summary><c>extraction</c>.</summary>
    Extraction,

    /// <summary><c>image</c>.</summary>
    Image,

    /// <summary><c>video</c>.</summary>
    Video,

    /// <summary><c>realtime</c>.</summary>
    Realtime,

    /// <summary><c>reranking</c>.</summary>
    Reranking,

    /// <summary><c>speech</c>.</summary>
    Speech,

    /// <summary><c>transcription</c>.</summary>
    Transcription,
}

/// <summary>Maps <see cref="GatewayModelType"/> to and from the upstream string literal.</summary>
public static class GatewayModelTypes
{
    /// <summary>Returns the upstream string, such as <c>language</c>.</summary>
    public static string ToWireString(this GatewayModelType type) =>
        type switch
        {
            GatewayModelType.Language => "language",
            GatewayModelType.Embedding => "embedding",
            GatewayModelType.Decision => "decision",
            GatewayModelType.Extraction => "extraction",
            GatewayModelType.Image => "image",
            GatewayModelType.Video => "video",
            GatewayModelType.Realtime => "realtime",
            GatewayModelType.Reranking => "reranking",
            GatewayModelType.Speech => "speech",
            GatewayModelType.Transcription => "transcription",
            _ => throw new ArgumentOutOfRangeException(nameof(type)),
        };

    /// <summary>Parses the upstream string. Returns false for an unknown value.</summary>
    public static bool TryParse(string value, out GatewayModelType type)
    {
        switch (value)
        {
            case "language":
                type = GatewayModelType.Language;
                return true;
            case "embedding":
                type = GatewayModelType.Embedding;
                return true;
            case "decision":
                type = GatewayModelType.Decision;
                return true;
            case "extraction":
                type = GatewayModelType.Extraction;
                return true;
            case "image":
                type = GatewayModelType.Image;
                return true;
            case "video":
                type = GatewayModelType.Video;
                return true;
            case "realtime":
                type = GatewayModelType.Realtime;
                return true;
            case "reranking":
                type = GatewayModelType.Reranking;
                return true;
            case "speech":
                type = GatewayModelType.Speech;
                return true;
            case "transcription":
                type = GatewayModelType.Transcription;
                return true;
            default:
                type = default;
                return false;
        }
    }
}

/// <summary>Priced service tiers a provider offers. Maps to <c>ServiceTierSupport</c>.</summary>
public enum ServiceTierSupport
{
    /// <summary><c>none</c>.</summary>
    None,

    /// <summary><c>flex</c>.</summary>
    Flex,

    /// <summary><c>priority</c>.</summary>
    Priority,

    /// <summary><c>flex+priority</c>.</summary>
    FlexAndPriority,
}

/// <summary>Synthesized variant suffix. Maps to <c>GatewayModelVariant</c>.</summary>
public enum GatewayModelVariant
{
    /// <summary><c>batch</c>.</summary>
    Batch,

    /// <summary><c>fast</c>.</summary>
    Fast,

    /// <summary><c>free</c>.</summary>
    Free,
}

/// <summary>Auto-caching strategy. Maps to <c>AutoCacheKind</c>.</summary>
public enum AutoCacheKind
{
    /// <summary><c>anthropic</c>.</summary>
    Anthropic,

    /// <summary><c>alibaba</c>.</summary>
    Alibaba,

    /// <summary><c>openai</c>.</summary>
    OpenAI,
}

/// <summary>Compact per-model catalog spec without the model type. Maps to <c>GatewayModelRowSpec</c>.</summary>
public class GatewayModelRowSpec
{
    /// <summary>Public upstream provider slugs serving this model in AI Gateway.</summary>
    public IReadOnlyList<string> Providers { get; init; } = [];

    /// <summary>Synthesized variant suffix when applicable.</summary>
    public GatewayModelVariant? Variant { get; init; }

    /// <summary>
    /// True for a router model, which picks a member model per request. The catalog advertises no provider options
    /// for it.
    /// </summary>
    public bool Router { get; init; }

    /// <summary>Whether the model supports reasoning in AI Gateway.</summary>
    public bool? Reasoning { get; init; }

    /// <summary>Whether the model supports fast-mode routing.</summary>
    public bool? Fast { get; init; }

    /// <summary>Configured priced service tiers by provider slug.</summary>
    public IReadOnlyDictionary<string, ServiceTierSupport>? Tiers { get; init; }

    /// <summary>Auto-caching strategy when <c>gateway.caching: 'auto'</c> applies.</summary>
    public AutoCacheKind? AutoCache { get; init; }

    /// <summary>True when the model is served through the Google Interactions API on v3/v4.</summary>
    public bool GeminiInteractions { get; init; }

    /// <summary>True when Bedrock serves this model via Mantle (OpenAI Responses) rather than Converse.</summary>
    public bool BedrockMantle { get; init; }

    /// <summary>True when Bedrock serves this model via Bedrock Anthropic (Claude).</summary>
    public bool BedrockAnthropic { get; init; }

    /// <summary>True when Vertex serves this model via Vertex Anthropic (Claude).</summary>
    public bool VertexAnthropic { get; init; }

    /// <summary>True when Vertex serves this model via Vertex MaaS (OpenAI-compatible).</summary>
    public bool VertexMaas { get; init; }

    /// <summary>True when Vertex serves this model via Vertex xAI.</summary>
    public bool VertexXai { get; init; }

    /// <summary>True when Azure serves this model via <c>azure.deepseek</c>.</summary>
    public bool AzureDeepSeek { get; init; }

    /// <summary>True when Azure serves this model via Azure MAI APIs (image/speech/transcription).</summary>
    public bool AzureMai { get; init; }

    /// <summary>True when an Azure decision model reads the <c>typesafe</c> namespace.</summary>
    public bool AzureTypesafe { get; init; }

    /// <summary>True when OpenAI serves this model via OpenAI Live WebSocket (<c>gpt-live-*</c>).</summary>
    public bool OpenaiLive { get; init; }

    /// <summary>Model-specific per-namespace overrides from upstream provider catalogs and Gateway rules.</summary>
    public IReadOnlyDictionary<
        string,
        IReadOnlyDictionary<string, ModelCapability>
    >? Overrides { get; init; }
}

/// <summary>Compact per-model catalog spec. Maps to <c>GatewayModelSpec</c>.</summary>
public sealed class GatewayModelSpec : GatewayModelRowSpec
{
    /// <summary>The model type.</summary>
    public GatewayModelType Type { get; init; }
}

/// <summary>
/// Catalog entry describing a valid AI Gateway model ID, the public upstream providers serving it, and the
/// <c>providerOptions</c> accepted when called through AI Gateway. Maps to <c>GatewayModelCatalogEntry</c>.
/// </summary>
public sealed class GatewayModelCatalogEntry
{
    /// <summary>Creates the entry.</summary>
    public GatewayModelCatalogEntry(
        GatewayModelType type,
        IReadOnlyList<string> providers,
        IReadOnlyDictionary<string, IReadOnlyDictionary<string, ModelCapability>> providerOptions
    )
    {
        Type = type;
        Providers = providers;
        ProviderOptions = providerOptions;
    }

    /// <summary>The model type.</summary>
    public GatewayModelType Type { get; }

    /// <summary>Public upstream provider slugs serving this model in AI Gateway.</summary>
    public IReadOnlyList<string> Providers { get; }

    /// <summary>
    /// Supported <c>providerOptions</c> grouped by top-level namespace (<c>gateway</c> plus every serving or
    /// reconciled upstream provider namespace).
    /// </summary>
    public IReadOnlyDictionary<
        string,
        IReadOnlyDictionary<string, ModelCapability>
    > ProviderOptions { get; }
}

/// <summary>
/// Public capability metadata projected by <c>gatewayModelCapabilities()</c>. Maps to
/// <c>GatewayPublicModelCapabilities</c>.
/// </summary>
public sealed class GatewayPublicModelCapabilities
{
    /// <summary>Public upstream provider slugs serving this model in AI Gateway.</summary>
    public IReadOnlyList<string> Providers { get; init; } = [];

    /// <summary>Synthesized variant suffix when applicable.</summary>
    public GatewayModelVariant? Variant { get; init; }

    /// <summary>Whether the model supports reasoning in AI Gateway.</summary>
    public bool? Reasoning { get; init; }

    /// <summary>Whether the model supports fast-mode routing.</summary>
    public bool? Fast { get; init; }

    /// <summary>Configured priced service tiers by provider slug.</summary>
    public IReadOnlyDictionary<string, ServiceTierSupport>? Tiers { get; init; }
}
