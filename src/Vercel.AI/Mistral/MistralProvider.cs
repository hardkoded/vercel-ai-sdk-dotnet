// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Microsoft.Extensions.DependencyInjection;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Mistral;

/// <summary>Mistral settings. Maps to <c>MistralProviderSettings</c>.</summary>
public class MistralOptions : OpenAICompatibleOptions
{
    /// <summary>
    /// Custom WebSocket implementation. Required in runtimes whose default WebSocket does not support headers for
    /// realtime transcription. Maps to <c>webSocket</c>.
    /// </summary>
    public WebSocketFactory? WebSocket { get; set; }
}

/// <summary>Mistral provider. OpenAI Chat Completions compatible at <c>https://api.mistral.ai/v1</c>.</summary>
public sealed class MistralProvider : ProviderBase
{
    private readonly OpenAICompatibleProvider _core;

    /// <summary>Provider id.</summary>
    public const string ProviderId = "mistral";

    /// <summary>Default API origin.</summary>
    public const string DefaultBaseUrl = "https://api.mistral.ai/v1";

    /// <summary>Environment variable for the API key.</summary>
    public const string ApiKeyVariable = "MISTRAL_API_KEY";

    /// <summary>Creates a provider.</summary>
    public MistralProvider(HttpClient httpClient, OpenAICompatibleOptions? options = null)
        : this(new OpenAICompatibleProvider(Prepare(options), httpClient)) { }

    private MistralProvider(OpenAICompatibleProvider core)
        : base(core.Name)
    {
        _core = core;
        ExperimentalRealtime = new MistralRealtimeFactory(core);
    }

    internal OpenAICompatibleProvider Core => _core;

    /// <summary>Options used to build requests.</summary>
    public OpenAICompatibleOptions Options => _core.Options;

    /// <summary>Creates Mistral voice agent models and manages their sessions. Maps to <c>experimental_realtime</c>.</summary>
    public MistralRealtimeFactory ExperimentalRealtime { get; }

    /// <summary>Creates a provider. Pass a handler from tests.</summary>
    public static MistralProvider Create(
        OpenAICompatibleOptions? options = null,
        HttpMessageHandler? handler = null
    )
    {
        var client = handler is null
            ? new HttpClient()
            : new HttpClient(handler, disposeHandler: false);
        return new MistralProvider(client, options);
    }

    /// <inheritdoc />
    public override ILanguageModel LanguageModel(string modelId) => Chat(modelId);

    /// <summary>Creates a Chat Completions model. Maps to <c>chat</c>.</summary>
    public MistralChatLanguageModel Chat(string modelId)
    {
        return new MistralChatLanguageModel(_core, modelId);
    }

    /// <summary>Creates a model that uses the Conversations API, with support for web search. Maps to <c>conversation</c>.</summary>
    public MistralConversationLanguageModel Conversation(string modelId)
    {
        return new MistralConversationLanguageModel(_core, modelId);
    }

    /// <inheritdoc />
    public override IEmbeddingModel EmbeddingModel(string modelId) =>
        new MistralEmbeddingModel(_core, modelId);

    /// <inheritdoc />
    public override ISpeechModel SpeechModel(string modelId) =>
        new MistralSpeechModel(_core, modelId);

    /// <inheritdoc />
    public override ITranscriptionModel TranscriptionModel(string modelId) =>
        new MistralTranscriptionModel(_core, modelId);

    /// <inheritdoc />
    public override IRealtimeModel RealtimeModel(string modelId) =>
        ExperimentalRealtime.Model(modelId);

    private static string? ResolveReasoningEffort(
        string modelId,
        string? reasoning,
        string? providerEffort,
        IList<CallWarning> warnings
    )
    {
        var reasoningCapabilities = MistralModelCatalog
            .GetMistralLanguageModelEntry(modelId)
            .Language.Reasoning;
        if (!reasoningCapabilities.Support)
        {
            if (ReasoningMap.IsCustomReasoning(reasoning))
            {
                warnings.Add(
                    new CallWarning(
                        "unsupported",
                        "reasoning",
                        "This model does not support reasoning configuration."
                    )
                );
            }

            return null;
        }

        if (providerEffort != null)
        {
            return providerEffort;
        }

        if (!ReasoningMap.IsCustomReasoning(reasoning))
        {
            return null;
        }

        var mappingWarnings = new List<ModelWarning>();
        var effort = ReasoningMap.MapReasoningToProviderEffort(
            reasoning!,
            reasoningCapabilities.Efforts.ToDictionary(e => e, e => e),
            mappingWarnings
        );
        foreach (var warning in mappingWarnings)
        {
            if (ReasoningMap.ToCallWarning(warning) is { } callWarning)
            {
                warnings.Add(callWarning);
            }
        }

        return effort;
    }

    private static OpenAICompatibleOptions Prepare(OpenAICompatibleOptions? options)
    {
        options = options?.Copy() ?? new OpenAICompatibleOptions();
        options.SupportedUrls ??= new Dictionary<string, string>
        {
            ["application/pdf"] = "^https://.*\\z",
        };

        if (
            string.IsNullOrEmpty(options.ProviderName)
            || options.ProviderName == "openai-compatible"
        )
        {
            options.ProviderName = ProviderId;
        }

        if (options.BaseUrl == "https://api.openai.com/v1")
        {
            options.BaseUrl = DefaultBaseUrl;
        }

        if (options.ApiKeyEnvironmentVariable == "OPENAI_API_KEY")
        {
            options.ApiKeyEnvironmentVariable = ApiKeyVariable;
        }

        options.ResolveReasoningEffort ??= ResolveReasoningEffort;
        options.SupportsEmbeddings = true;
        options.SupportsImages = false;
        options.InterruptedWithoutFinish = true;
        options.RequireApiKey = true;
        if (string.IsNullOrEmpty(options.UserAgent))
        {
            options.UserAgent = OpenAICompatibleInfo.UserAgent(ProviderId);
        }
        return options;
    }
}

/// <summary>Registers <see cref="MistralProvider"/>.</summary>
public static class MistralServiceCollectionExtensions
{
    /// <summary>Adds the provider.</summary>
    public static IServiceCollection AddMistral(
        this IServiceCollection services,
        Action<MistralOptions>? configure = null
    )
    {
        services.AddHttpClient(MistralProvider.ProviderId);
        services.AddSingleton(sp =>
        {
            var options = new MistralOptions();
            configure?.Invoke(options);
            return new MistralProvider(
                sp.GetRequiredService<IHttpClientFactory>()
                    .CreateClient(MistralProvider.ProviderId),
                options
            );
        });
        return services;
    }
}
