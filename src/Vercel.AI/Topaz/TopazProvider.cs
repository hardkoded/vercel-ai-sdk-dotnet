// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Microsoft.Extensions.DependencyInjection;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace Vercel.AI.Topaz;

/// <summary>
/// Topaz provider settings. Maps to <c>TopazProviderSettings</c>: upstream <c>apiKey</c> is
/// <see cref="OpenAICompatibleOptions.ApiKey"/>, <c>baseURL</c> is <see cref="OpenAICompatibleOptions.BaseUrl"/>,
/// <c>headers</c> is <see cref="OpenAICompatibleOptions.Headers"/>, and <c>fetch</c> is the handler passed to
/// <see cref="TopazProvider.Create(TopazProviderSettings?, HttpMessageHandler?, int?, int?)"/>.
/// </summary>
public sealed class TopazProviderSettings : OpenAICompatibleOptions { }

/// <summary>Topaz provider.</summary>
public sealed class TopazProvider : OpenAICompatibleProvider
{
    /// <summary>Provider id.</summary>
    public const string ProviderId = "topaz";

    /// <summary>Default API origin.</summary>
    public const string DefaultBaseUrl = "https://api.topazlabs.com";

    /// <summary>Package version. Maps to the upstream <c>VERSION</c> export.</summary>
    public static readonly string Version = AiSdkVersion.Version;

    private static readonly Lazy<TopazProvider> DefaultProvider = new(() =>
        Create(new TopazProviderSettings())
    );

    /// <summary>Provider that reads <c>TOPAZ_API_KEY</c> when a request is made. Maps to <c>topaz</c>.</summary>
    public static TopazProvider Default => DefaultProvider.Value;

    /// <summary>Creates a provider. The poll settings apply to every image model it creates.</summary>
    public TopazProvider(
        HttpClient httpClient,
        OpenAICompatibleOptions? options = null,
        int? pollIntervalMillis = null,
        int? pollTimeoutMillis = null
    )
        : base(Prepare(options), httpClient)
    {
        HttpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        PollIntervalMillis = pollIntervalMillis;
        PollTimeoutMillis = pollTimeoutMillis;
    }

    /// <summary>HTTP client used for submit, poll, cancel, and download requests.</summary>
    public HttpClient HttpClient { get; }

    /// <summary>Poll interval in milliseconds between status checks. Null uses 2000ms.</summary>
    public int? PollIntervalMillis { get; }

    /// <summary>Overall timeout in milliseconds for polling before giving up. Null uses 600000ms (10 minutes).</summary>
    public int? PollTimeoutMillis { get; }

    /// <inheritdoc />
    public override ILanguageModel LanguageModel(string modelId)
    {
        throw new NoSuchModelError(modelId, "languageModel");
    }

    /// <inheritdoc />
    public override IEmbeddingModel EmbeddingModel(string modelId)
    {
        throw new NoSuchModelError(modelId, "embeddingModel");
    }

    /// <summary>Creates a provider from <see cref="TopazProviderSettings"/>. Maps to <c>createTopaz</c>.</summary>
    /// <param name="settings">Provider settings.</param>
    /// <param name="handler">Optional message handler, as on the <c>OpenAICompatibleOptions</c> overload.</param>
    /// <param name="pollIntervalMillis">Poll interval in milliseconds between status checks.</param>
    /// <param name="pollTimeoutMillis">Overall polling timeout in milliseconds.</param>
    public static TopazProvider Create(
        TopazProviderSettings? settings,
        HttpMessageHandler? handler = null,
        int? pollIntervalMillis = null,
        int? pollTimeoutMillis = null
    ) => Create((OpenAICompatibleOptions?)settings, handler, pollIntervalMillis, pollTimeoutMillis);

    /// <summary>Creates a provider.</summary>
    /// <param name="options">Provider options.</param>
    /// <param name="handler">
    /// Optional message handler. The provider follows redirects by hand so a download cannot send the API key to another host.
    /// For that reason it sets <c>AllowAutoRedirect = false</c> on a supplied <see cref="HttpClientHandler"/> or (on .NET 5 and later) <c>SocketsHttpHandler</c>,
    /// including one wrapped in <see cref="DelegatingHandler"/>s. This changes the handler you pass, and it throws if the handler has already sent a request.
    /// Any other handler type that exposes a public settable <c>bool AllowAutoRedirect</c> property is changed by reflection. Any remaining handler is left as is. It must not follow redirects on its own.
    /// </param>
    /// <param name="pollIntervalMillis">Poll interval in milliseconds between status checks.</param>
    /// <param name="pollTimeoutMillis">Overall polling timeout in milliseconds.</param>
    public static TopazProvider Create(
        OpenAICompatibleOptions? options = null,
        HttpMessageHandler? handler = null,
        int? pollIntervalMillis = null,
        int? pollTimeoutMillis = null
    )
    {
        // Redirects are followed by hand so a download cannot send the API key to another host.
        var client = handler is null
            ? new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
            : new HttpClient(handler, disposeHandler: false);
        if (handler is not null)
        {
            DisableAutoRedirect(handler);
            options = options?.Copy() ?? new OpenAICompatibleOptions();
            options.DownloadHttpClient ??= client;
        }

        return new TopazProvider(client, options, pollIntervalMillis, pollTimeoutMillis);
    }

    private static void DisableAutoRedirect(HttpMessageHandler? handler)
    {
        while (handler is not null)
        {
            switch (handler)
            {
                case HttpClientHandler clientHandler:
                    clientHandler.AllowAutoRedirect = false;
                    return;
#if NET5_0_OR_GREATER
                case SocketsHttpHandler socketsHandler:
                    socketsHandler.AllowAutoRedirect = false;
                    return;
#endif
                case DelegatingHandler delegating:
                    // A wrapper can expose the property itself, so set it before moving to the inner handler.
                    SetAllowAutoRedirectByReflection(delegating);
                    handler = delegating.InnerHandler;
                    break;
                default:
                    // Covers SocketsHttpHandler on netstandard2.0 (a .NET runtime can still supply one) and custom handlers that expose the same property.
                    SetAllowAutoRedirectByReflection(handler);
                    return;
            }
        }
    }

    private static void SetAllowAutoRedirectByReflection(HttpMessageHandler handler)
    {
        var property = handler.GetType().GetProperty("AllowAutoRedirect", typeof(bool));
        if (property?.CanWrite == true && property.SetMethod!.IsPublic)
        {
            property.SetValue(handler, false);
        }
    }

    private static OpenAICompatibleOptions Prepare(OpenAICompatibleOptions? options)
    {
        options = options?.Copy() ?? new OpenAICompatibleOptions();
        options.ProviderName = ProviderId;
        options.BaseUrl = (
            string.IsNullOrEmpty(options.BaseUrl) || options.BaseUrl == "https://api.openai.com/v1"
                ? DefaultBaseUrl
                : options.BaseUrl
        ).TrimEnd('/');
        options.ApiKeyEnvironmentVariable = "TOPAZ_API_KEY";
        options.ApiKeyDescription = "Topaz Labs";
        options.RequireApiKey = true;
        options.SupportsEmbeddings = false;
        options.SupportsImages = false;
        options.ApiKeyStyle = ApiKeyStyle.CustomHeader;
        options.ApiKeyHeaderName = "X-API-Key";
        options.UserAgent = ProviderExchange.UserAgent("topaz");
        if (!options.Headers.ContainsKey("accept"))
        {
            options.Headers["accept"] = "application/json";
        }

        return options;
    }

    /// <inheritdoc />
    public override IImageModel ImageModel(string modelId) => new TopazImageModel(this, modelId);

    /// <summary>Creates an image model. Same as <see cref="ImageModel"/>.</summary>
    public IImageModel Image(string modelId) => ImageModel(modelId);

    /// <inheritdoc />
    public override IVideoModel VideoModel(string modelId) => new TopazVideoModel(this, modelId);

    /// <summary>Creates a video model. Same as <see cref="VideoModel"/>.</summary>
    public IVideoModel Video(string modelId) => VideoModel(modelId);
}

/// <summary>Registers Topaz.</summary>
public static class TopazServiceCollectionExtensions
{
    /// <summary>Adds the provider.</summary>
    public static IServiceCollection AddTopaz(
        this IServiceCollection services,
        Action<OpenAICompatibleOptions>? configure = null
    )
    {
        services
            .AddHttpClient(TopazProvider.ProviderId)
            .ConfigurePrimaryHttpMessageHandler(() =>
                new HttpClientHandler { AllowAutoRedirect = false }
            );
        services.AddSingleton(sp =>
        {
            var options = new OpenAICompatibleOptions();
            configure?.Invoke(options);
            return new TopazProvider(
                sp.GetRequiredService<IHttpClientFactory>().CreateClient(TopazProvider.ProviderId),
                options
            );
        });
        return services;
    }
}
