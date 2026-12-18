// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Gateway;

/// <summary>
/// Options accepted under <c>providerOptions.gateway</c>, grouped by model type. Maps to
/// <c>gatewayProviderOptions</c>.
/// </summary>
public static class GatewayCatalogProviderOptions
{
    private static IReadOnlyDictionary<string, ProviderOptionDefinition> Build(
        IEnumerable<KeyValuePair<string, string>> baseOptions,
        params (string Key, string Description)[] extras
    )
    {
        var result = new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal);
        foreach (var pair in baseOptions)
        {
            result[pair.Key] = new ProviderOptionDefinition(pair.Value);
        }

        foreach (var (key, description) in extras)
        {
            result[key] = new ProviderOptionDefinition(description);
        }

        return result;
    }

    private static readonly KeyValuePair<string, string>[] s_commonHttp =
    [
        new("only", "Array of provider slugs that are the only ones allowed."),
        new("order", "Array of provider slugs specifying provider attempt order."),
        new("models", "Fallback model IDs to try in order."),
        new("sort", "Sort providers by cost, ttft, or tps before routing."),
        new(
            "has",
            "Restrict routing to providers matching capability tags or weight quantization."
        ),
        new("byok", "Request-scoped BYOK credentials keyed by provider slug."),
        new("providerTimeouts", "Per-provider BYOK request timeouts in milliseconds."),
        new("inferenceRegion", "Preferred inference region or per-provider region policy."),
        new("headquarters", "ISO 3166-1 alpha-2 country allowlist or !exclusions."),
        new("zeroDataRetention", "Restrict routing to zero-data-retention providers."),
        new(
            "disallowPromptTraining",
            "Restrict routing to providers that do not train on prompts."
        ),
        new("user", "End-user identifier for spend attribution and reporting."),
        new("tags", "User-specified tags for reporting and filtering usage."),
        new("quotaEntityId", "Entity identifier against which quota is tracked."),
    ];

    private static readonly KeyValuePair<string, string>[] s_realtime =
    [
        new("byok", "Request-scoped BYOK credentials keyed by provider slug."),
        new(
            "disallowPromptTraining",
            "Restrict routing to providers that do not train on prompts."
        ),
        new("headquarters", "ISO 3166-1 alpha-2 country allowlist or !exclusions."),
        new("inferenceRegion", "Preferred inference region or per-provider region policy."),
        new("quotaEntityId", "Entity identifier against which quota is tracked."),
        new("tags", "User-specified tags for reporting and filtering usage."),
        new("user", "End-user identifier for spend attribution and reporting."),
        new("zeroDataRetention", "Restrict routing to zero-data-retention providers."),
    ];

    /// <summary>Maps to <c>gatewayProviderOptions.language</c>.</summary>
    public static IReadOnlyDictionary<string, ProviderOptionDefinition> Language { get; } =
        Build(
            s_commonHttp,
            ("safetyIdentifier", "End-user safety identifier forwarded as an opaque HMAC."),
            ("caching", "Automatic prompt cache breakpoint placement (`auto`)."),
            ("serviceTier", "Unified service tier (`flex`, `priority`, or its alias `fast`)."),
            ("speed", "Request fast-mode routing (`fast`) when supported."),
            ("allowFallbackFromFast", "Allow a fast-mode request to fall back to standard speed."),
            ("sessionAffinity", "Enable or disable sticky provider session affinity."),
            ("sessionId", "Explicit session identifier for provider affinity."),
            ("idempotencyKey", "Idempotency key for `experimental_startBatch`.")
        );

    /// <summary>Maps to <c>gatewayProviderOptions.embedding</c>.</summary>
    public static IReadOnlyDictionary<string, ProviderOptionDefinition> Embedding { get; } =
        Build(s_commonHttp);

    /// <summary>Maps to <c>gatewayProviderOptions.decision</c>.</summary>
    public static IReadOnlyDictionary<string, ProviderOptionDefinition> Decision { get; } =
        Build(
            s_commonHttp,
            (
                "models",
                "Fallback models, with an optional leading conditional `{ model, when }` entry."
            ),
            ("safetyIdentifier", "End-user safety identifier forwarded as an opaque HMAC.")
        );

    /// <summary>Maps to <c>gatewayProviderOptions.extraction</c>.</summary>
    public static IReadOnlyDictionary<string, ProviderOptionDefinition> Extraction { get; } =
        Build(
            s_commonHttp,
            ("safetyIdentifier", "End-user safety identifier forwarded as an opaque HMAC.")
        );

    /// <summary>Maps to <c>gatewayProviderOptions.image</c>.</summary>
    public static IReadOnlyDictionary<string, ProviderOptionDefinition> Image { get; } =
        Build(
            s_commonHttp,
            (
                "experimental_streamingImageDecoding",
                "Client-side streaming base64 decoding for large generated images."
            ),
            (
                "safetyIdentifier",
                "End-user safety identifier forwarded on Meta and Azure MAI image models."
            )
        );

    /// <summary>Maps to <c>gatewayProviderOptions.video</c>.</summary>
    public static IReadOnlyDictionary<string, ProviderOptionDefinition> Video { get; } =
        Build(s_commonHttp);

    /// <summary>Maps to <c>gatewayProviderOptions.realtime</c>.</summary>
    public static IReadOnlyDictionary<string, ProviderOptionDefinition> Realtime { get; } =
        Build(s_realtime);

    /// <summary>Maps to <c>gatewayProviderOptions.reranking</c>.</summary>
    public static IReadOnlyDictionary<string, ProviderOptionDefinition> Reranking { get; } =
        Build(s_commonHttp);

    /// <summary>Maps to <c>gatewayProviderOptions.speech</c>.</summary>
    public static IReadOnlyDictionary<string, ProviderOptionDefinition> Speech { get; } =
        Build(
            s_commonHttp,
            ("safetyIdentifier", "End-user safety identifier forwarded on Azure MAI speech models.")
        );

    /// <summary>Maps to <c>gatewayProviderOptions.transcription</c>.</summary>
    public static IReadOnlyDictionary<string, ProviderOptionDefinition> Transcription { get; } =
        Build(
            s_commonHttp,
            (
                "safetyIdentifier",
                "End-user safety identifier forwarded on Azure MAI transcription models."
            )
        );
}
