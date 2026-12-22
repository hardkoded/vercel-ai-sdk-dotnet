// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;
using TopazProviderType = Vercel.AI.Topaz.TopazProvider;
using TopazSettings = Vercel.AI.Topaz.TopazProviderSettings;

namespace Vercel.AI.Tests.TopazProvider;

/// <summary>Port of <c>topaz-provider.test.ts</c> &gt; <c>createTopaz</c>.</summary>
public sealed class TopazProviderTests
{
    private const string Id = "packages/topaz/src/topaz-provider.test.ts::createTopaz::";

    private static TopazProviderType CreateProvider(
        OpenAICompatibleOptions? options = null,
        HttpMessageHandler? handler = null
    )
    {
        return TopazProviderType.Create(options, handler);
    }

    private static ImageModelCall ImageCall()
    {
        return new ImageModelCall(
            null,
            new[] { ImageModelFile.FromUrl("https://example.com/input.png") },
            null,
            1,
            null,
            null,
            null,
            OperationJson.ToDictionary(JsonDocument.Parse("{}").RootElement.Clone()),
            new Dictionary<string, string>(),
            CancellationToken.None
        );
    }

    private static VideoModelCall StatusCall(string operationJson)
    {
        return new VideoModelCall(
            null,
            1,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            OperationJson.ToDictionary(JsonDocument.Parse("{}").RootElement.Clone()),
            new Dictionary<string, string>(),
            CancellationToken.None,
            operation: JsonDocument.Parse(operationJson).RootElement.Clone()
        );
    }

    [Fact]
    [UpstreamTest(Id + "creates image models", Coverage = UpstreamCoverage.Covered)]
    public void CreatesImageModels()
    {
        var provider = CreateProvider(new OpenAICompatibleOptions { ApiKey = "test-key" });

        var model = provider.ImageModel("wonder-3.5");

        Assert.Equal("topaz.image", model.Provider);
        Assert.Equal("wonder-3.5", model.ModelId);
        Assert.Equal(
            "V4",
            Assert.IsType<Vercel.AI.Topaz.TopazImageModel>(model).SpecificationVersion
        );
    }

    [Fact]
    [UpstreamTest(Id + "creates video models", Coverage = UpstreamCoverage.Covered)]
    public void CreatesVideoModels()
    {
        var provider = CreateProvider(new OpenAICompatibleOptions { ApiKey = "test-key" });

        var model = provider.VideoModel("starlight-precise-2.6");

        Assert.Equal("topaz.video", model.Provider);
        Assert.Equal("starlight-precise-2.6", model.ModelId);
        Assert.Equal(
            "v4",
            Assert.IsType<Vercel.AI.Topaz.TopazVideoModel>(model).SpecificationVersion
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "exposes short aliases for both model types",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ExposesShortAliasesForBothModelTypes()
    {
        var provider = CreateProvider(new OpenAICompatibleOptions { ApiKey = "test-key" });

        Assert.IsType<Vercel.AI.Topaz.TopazImageModel>(provider.Image("wonder-3.5"));
        Assert.Equal("wonder-3.5", provider.Image("wonder-3.5").ModelId);
        Assert.IsType<Vercel.AI.Topaz.TopazVideoModel>(provider.Video("proteus"));
        Assert.Equal("proteus", provider.Video("proteus").ModelId);
    }

    [Fact]
    [UpstreamTest(Id + "reports specification version v4", Coverage = UpstreamCoverage.Covered)]
    public void ReportsSpecificationVersionV4()
    {
        var provider = TopazProviderType.Create();

        Assert.Equal("v4", provider.SpecificationVersion);

        // The default instance upstream (`topaz = createTopaz()`) carries the default settings.
        Assert.Equal("topaz", provider.Name);
        Assert.Equal(TopazProviderType.DefaultBaseUrl, provider.Options.BaseUrl);
        Assert.Equal("https://api.topazlabs.com", provider.Options.BaseUrl);
        Assert.Equal("TOPAZ_API_KEY", provider.Options.ApiKeyEnvironmentVariable);
    }

    [Fact]
    [UpstreamTest(
        Id + "throws NoSuchModelError for unsupported model types",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ThrowsNoSuchModelErrorForUnsupportedModelTypes()
    {
        var provider = CreateProvider(new OpenAICompatibleOptions { ApiKey = "test-key" });

        var languageError = Assert.Throws<NoSuchModelError>(() =>
            provider.LanguageModel("anything")
        );
        Assert.Contains("No such languageModel", languageError.Message);
        var embeddingError = Assert.Throws<NoSuchModelError>(() =>
            provider.EmbeddingModel("anything")
        );
        Assert.Contains("No such embeddingModel", embeddingError.Message);
    }

    [Fact]
    [UpstreamTest(
        Id + "sends the API key, custom headers and user agent to a custom base URL",
        Coverage = UpstreamCoverage.Covered,
        Note = "The port's user agent is ai-sdk/topaz/{version}, not ai-sdk-topaz/{version}. Upstream `fetch` maps to the handler passed to Create."
    )]
    public async Task SendsTheApiKeyCustomHeadersAndUserAgentToACustomBaseUrl()
    {
        var server = new TopazServer();
        var options = new OpenAICompatibleOptions
        {
            ApiKey = "test-key",
            BaseUrl = "https://proxy.example.com/topaz/",
        };
        options.Headers["X-Custom"] = "custom-value";
        var provider = CreateProvider(options, server);

        var caller = Assert.IsAssignableFrom<IVideoModel>(provider.VideoModel("proteus"));
        var result = await caller.DoStatusAsync(
            StatusCall("{\"requestId\":\"req-1\"}"),
            CancellationToken.None
        );

        Assert.Equal("pending", result.Status);
        var call = Assert.Single(server.Calls);
        Assert.Equal("https://proxy.example.com/topaz/video/req-1/status", call.Url);
        Assert.Equal("test-key", call.Headers["x-api-key"]);
        Assert.Equal("custom-value", call.Headers["x-custom"]);
        Assert.Equal("application/json", call.Headers["accept"]);
        Assert.Contains("ai-sdk/topaz/", call.Headers["user-agent"]);
    }

    [Fact]
    [UpstreamTest(Id + "throws when no API key is configured", Coverage = UpstreamCoverage.Covered)]
    public async Task ThrowsWhenNoApiKeyIsConfigured()
    {
        var saved = Environment.GetEnvironmentVariable("TOPAZ_API_KEY");
        try
        {
            Environment.SetEnvironmentVariable("TOPAZ_API_KEY", null);
            var server = new TopazServer();
            var provider = CreateProvider(null, server);
            var caller = Assert.IsAssignableFrom<IImageModel>(provider.ImageModel("wonder-3.5"));

            // The key is loaded lazily, when headers are first resolved.
            var exception = await Assert.ThrowsAsync<LoadAPIKeyError>(() =>
                caller.DoGenerateAsync(ImageCall(), CancellationToken.None)
            );

            Assert.Contains("TOPAZ_API_KEY", exception.Message);
            Assert.Empty(server.Calls);
        }
        finally
        {
            Environment.SetEnvironmentVariable("TOPAZ_API_KEY", saved);
        }
    }

    [Fact]
    public void ProviderSettingsCanBePassedToCreate()
    {
        var settings = new TopazSettings
        {
            ApiKey = "test-key",
            BaseUrl = "https://proxy.example.com/topaz/",
        };
        settings.Headers["X-Custom"] = "custom-value";

        var provider = TopazProviderType.Create(
            settings,
            pollIntervalMillis: 123,
            pollTimeoutMillis: 456
        );

        Assert.IsType<TopazSettings>(provider.Options);
        Assert.Equal(
            TopazProviderType.DefaultBaseUrl,
            TopazProviderType.Create(new TopazSettings { ApiKey = "test-key" }).Options.BaseUrl
        );
        Assert.Equal("https://proxy.example.com/topaz", provider.Options.BaseUrl);
        Assert.Equal("custom-value", provider.Options.Headers["X-Custom"]);
        Assert.Equal(123, provider.PollIntervalMillis);
        Assert.Equal(456, provider.PollTimeoutMillis);

        var image = provider.ImageModel("wonder-3.5");
        Assert.IsType<Vercel.AI.Topaz.TopazImageModel>(image);
        Assert.Equal("topaz.image", image.Provider);
        Assert.Equal("wonder-3.5", image.ModelId);

        var video = provider.VideoModel("proteus");
        Assert.IsType<Vercel.AI.Topaz.TopazVideoModel>(video);
        Assert.Equal("topaz.video", video.Provider);
        Assert.Equal("proteus", video.ModelId);
    }

    [Fact]
    public void DefaultReturnsTheSameInstanceWithoutResolvingAnApiKey()
    {
        var saved = Environment.GetEnvironmentVariable("TOPAZ_API_KEY");
        try
        {
            Environment.SetEnvironmentVariable("TOPAZ_API_KEY", null);

            var first = TopazProviderType.Default;
            var second = TopazProviderType.Default;

            Assert.Same(first, second);
            Assert.Equal(TopazProviderType.DefaultBaseUrl, first.Options.BaseUrl);
        }
        finally
        {
            Environment.SetEnvironmentVariable("TOPAZ_API_KEY", saved);
        }
    }

    [Fact]
    public void VersionMatchesThePackageVersion()
    {
        Assert.Equal(AiSdkVersion.Version, TopazProviderType.Version);
        Assert.False(string.IsNullOrEmpty(TopazProviderType.Version));
    }

    [Fact]
    public async Task DefaultProviderReadsTopazApiKeyFromEnvironment()
    {
        var saved = Environment.GetEnvironmentVariable("TOPAZ_API_KEY");
        try
        {
            Environment.SetEnvironmentVariable("TOPAZ_API_KEY", "env-key");
            var provider = TopazProviderType.Create();

            var headers = await provider.CreateHeadersAsync(CancellationToken.None);

            Assert.Equal("env-key", headers["X-API-Key"]);
            Assert.Equal("application/json", headers["accept"]);
            Assert.Contains("ai-sdk/topaz/", headers["User-Agent"]!);
        }
        finally
        {
            Environment.SetEnvironmentVariable("TOPAZ_API_KEY", saved);
        }
    }

    /// <summary>Captures requests and answers every one as a processing Topaz status.</summary>
    private sealed class TopazServer : HttpMessageHandler
    {
        public List<TopazCall> Calls { get; } = new List<TopazCall>();

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var header in request.Headers)
            {
                headers[header.Key] = string.Join(",", header.Value);
            }

            if (request.Content != null)
            {
                foreach (var header in request.Content.Headers)
                {
                    headers[header.Key] = string.Join(",", header.Value);
                }
            }

            Calls.Add(new TopazCall(request.Method, request.RequestUri!.ToString(), headers));
            return Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "{\"status\":\"processing\"}",
                        Encoding.UTF8,
                        "application/json"
                    ),
                }
            );
        }
    }

    private sealed class TopazCall
    {
        public TopazCall(HttpMethod method, string url, IReadOnlyDictionary<string, string> headers)
        {
            Method = method;
            Url = url;
            Headers = headers;
        }

        public HttpMethod Method { get; }

        public string Url { get; }

        public IReadOnlyDictionary<string, string> Headers { get; }
    }
}
