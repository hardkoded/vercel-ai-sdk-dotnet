// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.ProviderUtils;

/// <summary>
/// A provider option with its description and the support of one model. Upstream
/// <c>ProviderOptionDefinition &amp; { support: ModelCapability }</c>.
/// </summary>
public sealed class ModelProviderOptionSupport
{
    /// <summary>Creates the option.</summary>
    public ModelProviderOptionSupport(string description, ModelCapability support)
    {
        Description = description;
        Support = support;
    }

    /// <summary>What the option does.</summary>
    public string Description { get; }

    /// <summary>Whether the model supports the option.</summary>
    public ModelCapability Support { get; }
}

/// <summary>
/// Metadata of one endpoint of a model. Upstream <c>ModelCapabilitiesResult['endpoints'][endpoint]</c>.
/// </summary>
public sealed class ModelEndpointCapabilities
{
    /// <summary>Creates the endpoint metadata.</summary>
    public ModelEndpointCapabilities(
        string operation,
        ModelCapabilities capabilities,
        IReadOnlyDictionary<string, ModelProviderOptionSupport>? providerOptions = null
    )
    {
        Operation = operation;
        Capabilities = capabilities;
        ProviderOptions = providerOptions;
    }

    /// <summary>The operation the endpoint serves: <c>language</c>, <c>image</c>, <c>video</c>, and so on.</summary>
    public string Operation { get; }

    /// <summary>
    /// Capabilities of the model for the operation. Only the section named by <see cref="Operation"/> is set.
    /// </summary>
    public ModelCapabilities Capabilities { get; }

    /// <summary>
    /// Provider options with their description and support. Null when the provider declares no options for the
    /// operation.
    /// </summary>
    public IReadOnlyDictionary<string, ModelProviderOptionSupport>? ProviderOptions { get; }
}

/// <summary>Public metadata of a catalog model, grouped by endpoint. Upstream <c>ModelCapabilitiesResult</c>.</summary>
public sealed class ModelCapabilitiesResult
{
    /// <summary>Creates the result.</summary>
    public ModelCapabilitiesResult(
        string provider,
        string modelId,
        IReadOnlyDictionary<string, ModelEndpointCapabilities> endpoints
    )
    {
        Provider = provider;
        ModelId = modelId;
        Endpoints = endpoints;
    }

    /// <summary>Provider id, such as <c>groq</c>.</summary>
    public string Provider { get; }

    /// <summary>The model id that was looked up.</summary>
    public string ModelId { get; }

    /// <summary>Endpoint metadata keyed by endpoint name.</summary>
    public IReadOnlyDictionary<string, ModelEndpointCapabilities> Endpoints { get; }
}

/// <summary>Projects a provider's catalog into public metadata. Upstream <c>getModelCapabilities</c>.</summary>
public static class GetModelCapabilities
{
    private static readonly string[] s_operations =
    [
        "language",
        "embedding",
        "image",
        "video",
        "reranking",
        "decision",
        "transcription",
        "speechTranslation",
        "speech",
        "realtime",
    ];

    /// <summary>
    /// Looks up a model by id. A catalog may hold a <c>*</c> entry that matches any other id. Returns null when
    /// neither the id nor <c>*</c> is in the catalog.
    /// </summary>
    /// <param name="provider">Provider id.</param>
    /// <param name="modelId">Model id.</param>
    /// <param name="catalog">Catalog entries keyed by model id.</param>
    /// <param name="providerOptions">Provider option definitions of the provider.</param>
    /// <param name="endpoints">
    /// Endpoint names of each operation. An operation not listed here uses its own name as the endpoint name.
    /// </param>
    public static ModelCapabilitiesResult? Invoke<TRequestConfig>(
        string provider,
        string modelId,
        IReadOnlyDictionary<string, ModelEntry<TRequestConfig>> catalog,
        ProviderOptionDefinitions? providerOptions = null,
        IReadOnlyDictionary<string, IReadOnlyList<string>>? endpoints = null
    )
        where TRequestConfig : class
    {
        if (
            !catalog.TryGetValue(modelId, out var entry) && !catalog.TryGetValue("*", out entry)
            || entry is null
        )
        {
            return null;
        }

        var result = new Dictionary<string, ModelEndpointCapabilities>(StringComparer.Ordinal);
        foreach (var operation in s_operations)
        {
            var capabilities = Section(entry.Capabilities, operation);
            var supports = Section(entry.ProviderOptions, operation);
            if (capabilities is null && supports is null)
            {
                continue;
            }

            var definitions = providerOptions is null ? null : Section(providerOptions, operation);
            var metadata = new ModelEndpointCapabilities(
                operation,
                IsolateSection(entry.Capabilities, operation),
                definitions?.ToDictionary(
                    pair => pair.Key,
                    pair => new ModelProviderOptionSupport(
                        pair.Value.Description,
                        supports is not null && supports.TryGetValue(pair.Key, out var support)
                            ? support
                            : ModelCapability.Unknown
                    ),
                    StringComparer.Ordinal
                )
            );
            var names =
                endpoints is not null && endpoints.TryGetValue(operation, out var mapped)
                    ? mapped
                    : [operation];
            foreach (var name in names)
            {
                result[name] = metadata;
            }
        }

        return new ModelCapabilitiesResult(provider, modelId, result);
    }

    private static object? Section(ModelCapabilities capabilities, string operation) =>
        operation switch
        {
            "language" => capabilities.Language,
            "embedding" => capabilities.Embedding,
            "image" => capabilities.Image,
            "video" => capabilities.Video,
            "reranking" => capabilities.Reranking,
            "decision" => capabilities.Decision,
            "transcription" => capabilities.Transcription,
            "speechTranslation" => capabilities.SpeechTranslation,
            "speech" => capabilities.Speech,
            "realtime" => capabilities.Realtime,
            _ => null,
        };

    private static IReadOnlyDictionary<string, ModelCapability>? Section(
        ModelProviderOptions? options,
        string operation
    ) =>
        options is null
            ? null
            : operation switch
            {
                "language" => options.Language,
                "embedding" => options.Embedding,
                "image" => options.Image,
                "video" => options.Video,
                "reranking" => options.Reranking,
                "decision" => options.Decision,
                "transcription" => options.Transcription,
                "speechTranslation" => options.SpeechTranslation,
                "speech" => options.Speech,
                "realtime" => options.Realtime,
                _ => null,
            };

    private static IReadOnlyDictionary<string, ProviderOptionDefinition>? Section(
        ProviderOptionDefinitions options,
        string operation
    ) =>
        operation switch
        {
            "language" => options.Language,
            "embedding" => options.Embedding,
            "image" => options.Image,
            "video" => options.Video,
            "reranking" => options.Reranking,
            "decision" => options.Decision,
            "transcription" => options.Transcription,
            "speechTranslation" => options.SpeechTranslation,
            "speech" => options.Speech,
            "realtime" => options.Realtime,
            _ => null,
        };

    private static ModelCapabilities IsolateSection(ModelCapabilities source, string operation) =>
        operation switch
        {
            "language" => new ModelCapabilities { Language = source.Language },
            "embedding" => new ModelCapabilities { Embedding = source.Embedding },
            "image" => new ModelCapabilities { Image = source.Image },
            "video" => new ModelCapabilities { Video = source.Video },
            "reranking" => new ModelCapabilities { Reranking = source.Reranking },
            "decision" => new ModelCapabilities { Decision = source.Decision },
            "transcription" => new ModelCapabilities { Transcription = source.Transcription },
            "speechTranslation" => new ModelCapabilities
            {
                SpeechTranslation = source.SpeechTranslation,
            },
            "speech" => new ModelCapabilities { Speech = source.Speech },
            "realtime" => new ModelCapabilities { Realtime = source.Realtime },
            _ => new ModelCapabilities(),
        };
}
