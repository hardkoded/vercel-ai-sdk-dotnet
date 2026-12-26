// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Microsoft.Extensions.DependencyInjection;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Meta;

/// <summary>
/// Meta Model API provider at <c>https://api.meta.ai/v1</c>. <see cref="LanguageModel(string)"/> returns the Responses
/// API model and <see cref="ImageModel(string)"/> the image model. Maps to <c>createMeta</c> in <c>meta-provider.ts</c>.
/// </summary>
public sealed class MetaProvider : OpenAICompatibleProvider
{
    /// <summary>Provider id.</summary>
    public const string ProviderId = "meta";

    /// <summary>Default API origin.</summary>
    public const string DefaultBaseUrl = "https://api.meta.ai/v1";

    /// <summary>Environment variable for the API key.</summary>
    public const string ApiKeyVariable = "META_API_KEY";

    private readonly HttpClient _httpClient;

    /// <summary>Creates a provider.</summary>
    public MetaProvider(HttpClient httpClient, OpenAICompatibleOptions? options = null)
        : base(Prepare(options), httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        Http.ErrorToMessage = MetaError.ErrorToMessage;
    }

    // The HTTP client that the Responses model sends through.
    internal HttpClient HttpClient => _httpClient;

    // Maps to `getAuthHeaders`: the key and the configured headers, without the user-agent suffix.
    internal async Task<Dictionary<string, string?>> CreateAuthHeadersAsync(
        CancellationToken cancellationToken
    )
    {
        var headers = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
        {
            ["Authorization"] =
                "Bearer " + await ResolveApiKeyAsync(cancellationToken).ConfigureAwait(false),
        };
        foreach (var pair in Options.Headers)
        {
            headers[pair.Key] = pair.Value;
        }

        return headers;
    }

    /// <summary>Creates a Meta model for text generation using the Responses API. The provider id is <c>meta.responses</c>.</summary>
    public override ILanguageModel LanguageModel(string modelId) => Responses(modelId);

    /// <summary>Creates a Meta model for text generation using the Responses API. The provider id is <c>meta.responses</c>.</summary>
    public MetaResponsesLanguageModel Responses(string modelId) => new(this, modelId);

    /// <summary>Creates a Meta model for image generation and editing. The provider id is <c>meta.image</c>.</summary>
    public override IImageModel ImageModel(string modelId) => Image(modelId);

    /// <summary>Creates a Meta model for image generation and editing. Same as <see cref="ImageModel(string)"/>.</summary>
    public MetaImageModel Image(string modelId) =>
        new(
            modelId,
            new MetaImageModelConfig(
                ProviderId + ".image",
                Options.BaseUrl,
                async ct => await CreateHeadersAsync(ct).ConfigureAwait(false),
                _httpClient
            )
        );

    /// <summary>Creates a Meta model for video generation. The provider id is <c>meta.video</c>.</summary>
    public override IVideoModel VideoModel(string modelId) => Video(modelId);

    /// <summary>Creates a Meta model for video generation. Same as <see cref="VideoModel(string)"/>.</summary>
    public MetaVideoModel Video(string modelId) =>
        new(
            modelId,
            new MetaVideoModelConfig(
                ProviderId + ".video",
                Options.BaseUrl,
                async ct => await CreateHeadersAsync(ct).ConfigureAwait(false),
                _httpClient
            )
            {
                DownloadHttpClient = Options.DownloadHttpClient,
            }
        );

    /// <summary>
    /// Creates a Meta speech-to-speech model for realtime voice conversations over a server-owned WebSocket. Maps to
    /// <c>experimental_realtime</c>. The provider id is <c>meta.realtime</c>.
    /// </summary>
    public MetaRealtimeModel ExperimentalRealtime(string modelId) =>
        new(
            modelId,
            // Muse Realtime Voice authenticates in the session handshake, not a header.
            new MetaRealtimeModelConfig(
                ProviderId + ".realtime",
                Options.BaseUrl,
                async ct => await ResolveApiKeyAsync(ct).ConfigureAwait(false) ?? string.Empty,
                _ => Task.FromResult(CreateRealtimeHeaders())
            )
        );

    /// <inheritdoc />
    public override IRealtimeModel RealtimeModel(string modelId) => ExperimentalRealtime(modelId);

    /// <summary>Meta does not provide embedding models.</summary>
    /// <exception cref="NoSuchModelError">Always.</exception>
    public override IEmbeddingModel EmbeddingModel(string modelId) =>
        throw new NoSuchModelError(modelId, "embeddingModel");

    /// <summary>Creates a provider. Pass a handler from tests.</summary>
    public static new MetaProvider Create(
        OpenAICompatibleOptions? options = null,
        HttpMessageHandler? handler = null
    )
    {
        // Redirects are followed by hand so a content download never sends headers to another host.
        RedirectGuard.DisableAutoRedirect(handler);
        var client = handler is null
            ? new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
            : new HttpClient(handler, disposeHandler: false);
        return new MetaProvider(client, options);
    }

    // The realtime headers never carry the key: custom headers plus the user-agent suffix.
    private IReadOnlyDictionary<string, string?> CreateRealtimeHeaders()
    {
        var headers = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in Options.Headers)
        {
            headers[pair.Key] = pair.Value;
        }

        var suffix = Options.UserAgent ?? ProviderExchange.UserAgent(ProviderId);
        headers.TryGetValue("user-agent", out var current);
        headers["user-agent"] = string.IsNullOrEmpty(current) ? suffix : current + " " + suffix;
        return headers;
    }

    private static OpenAICompatibleOptions Prepare(OpenAICompatibleOptions? options)
    {
        options = options?.Copy() ?? new OpenAICompatibleOptions();
        options.ProviderName = ProviderId;
        options.BaseUrl =
            string.IsNullOrEmpty(options.BaseUrl) || options.BaseUrl == "https://api.openai.com/v1"
                ? DefaultBaseUrl
                : options.BaseUrl;
        options.ApiKeyEnvironmentVariable = ApiKeyVariable;
        options.ApiKeyDescription = "Meta Model";
        options.RequireApiKey = true;
        options.SupportsEmbeddings = false;
        options.SupportsImages = true;
        if (string.IsNullOrEmpty(options.UserAgent))
        {
            options.UserAgent = ProviderExchange.UserAgent(ProviderId);
        }

        return options;
    }
}

/// <summary>Registers <see cref="MetaProvider"/>.</summary>
public static class MetaServiceCollectionExtensions
{
    /// <summary>Adds the provider.</summary>
    public static IServiceCollection AddMeta(
        this IServiceCollection services,
        Action<OpenAICompatibleOptions>? configure = null
    )
    {
        // Redirects are followed by hand so a content download never sends headers to another host.
        services
            .AddHttpClient(MetaProvider.ProviderId)
            .ConfigurePrimaryHttpMessageHandler(() =>
                new HttpClientHandler { AllowAutoRedirect = false }
            );
        services.AddSingleton(sp =>
        {
            var options = new OpenAICompatibleOptions();
            configure?.Invoke(options);
            return new MetaProvider(
                sp.GetRequiredService<IHttpClientFactory>().CreateClient(MetaProvider.ProviderId),
                options
            );
        });
        return services;
    }
}
