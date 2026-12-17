// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Meta;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;
using static Vercel.AI.Tests.MetaProvider.MetaProviderTestSupport;
using MetaImageModelType = Vercel.AI.Meta.MetaImageModel;
using MetaProviderType = Vercel.AI.Meta.MetaProvider;

namespace Vercel.AI.Tests.MetaProvider;

public sealed class CreateMetaTests
{
    private const string Id = Prefix + "createMeta::";

    [Fact]
    [UpstreamTest(
        Id + "creates Responses API language models",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Creates_Responses_API_language_models()
    {
        var provider = Create(Handler());

        foreach (
            var model in new ILanguageModel[]
            {
                provider.LanguageModel("muse-spark-1.3"),
                provider.Responses("muse-spark-1.3"),
            }
        )
        {
            Assert.IsType<Vercel.AI.Meta.MetaResponsesLanguageModel>(model);
            Assert.Equal("meta.responses", model.Provider);
            Assert.Equal("muse-spark-1.3", model.ModelId);
            Assert.Equal("v4", model.SpecificationVersion);
        }
    }

    [Fact]
    [UpstreamTest(
        Id + "creates image models",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Creates_image_models()
    {
        var provider = Create(Handler());

        foreach (
            var model in new IImageModel[]
            {
                provider.Image("muse-image-1.0"),
                provider.ImageModel("muse-image-1.0"),
            }
        )
        {
            Assert.IsType<MetaImageModelType>(model);
            Assert.Equal("meta.image", model.Provider);
            Assert.Equal("muse-image-1.0", model.ModelId);
        }
    }

    [Fact]
    [UpstreamTest(
        Id + "creates video models",
        Coverage = UpstreamCoverage.Covered,
        Commit = "78da9a2fb30eea0e4d3c01e783bc3500c6faca54"
    )]
    public void Creates_video_models()
    {
        var provider = Create(Handler());

        foreach (
            var model in new IVideoModel[]
            {
                provider.Video("muse-video-2.0"),
                provider.VideoModel("muse-video-2.0"),
            }
        )
        {
            Assert.IsType<Vercel.AI.Meta.MetaVideoModel>(model);
            Assert.Equal("meta.video", model.Provider);
            Assert.Equal("muse-video-2.0", model.ModelId);
            Assert.Equal("v4", model.SpecificationVersion);
        }
    }

    [Fact]
    [UpstreamTest(
        Id + "throws for embedding models",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Throws_for_embedding_models()
    {
        Assert.Throws<NoSuchModelError>(() => Create(Handler()).EmbeddingModel("embedding-model"));
    }

    [Fact]
    [UpstreamTest(
        Id + "exposes the provider specification version and tools",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit,
        Note = "The provider has no tools property: MetaTools.WebSearch is the static equivalent of provider.tools.webSearch."
    )]
    public void Exposes_the_provider_specification_version_and_tools()
    {
        Assert.Equal("v4", Create(Handler()).SpecificationVersion);

        var tool = MetaTools.WebSearch(
            new Vercel.AI.OpenAI.OpenAIWebSearchToolOptions { SearchContextSize = "low" }
        );

        Assert.True(tool.IsProviderDefined);
        Assert.Equal("openai.web_search", tool.ProviderToolId);
        Assert.Equal("low", tool.Args.GetProperty("searchContextSize").GetString());
    }

    [Fact]
    [UpstreamTest(
        Id + "sends the API key and the user agent",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_the_API_key_and_the_user_agent()
    {
        var handler = Handler();
        var call = await GenerateAsync(Create(handler), handler);

        Assert.Equal(ResponsesUrl, call.Uri.AbsoluteUri);
        Assert.Equal("Bearer test-api-key", call.Header("Authorization"));
        Assert.Contains(
            "ai-sdk/meta/" + AiSdkVersion.Version,
            call.Header("User-Agent"),
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "loads the API key from META_API_KEY",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Loads_the_API_key_from_META_API_KEY()
    {
        var previous = Environment.GetEnvironmentVariable("META_API_KEY");
        Environment.SetEnvironmentVariable("META_API_KEY", "env-api-key");
        try
        {
            var handler = Handler();
            var call = await GenerateAsync(Create(handler, new OpenAICompatibleOptions()), handler);

            Assert.Equal("Bearer env-api-key", call.Header("Authorization"));
        }
        finally
        {
            Environment.SetEnvironmentVariable("META_API_KEY", previous);
        }
    }

    [Fact]
    [UpstreamTest(
        Id + "resolves the API key before each request",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Resolves_the_API_key_before_each_request()
    {
        var count = 0;
        var handler = Handler();
        var provider = Create(
            handler,
            new OpenAICompatibleOptions
            {
                ApiKey = Resolvable<string>.From(() =>
                {
                    Interlocked.Increment(ref count);
                    return Task.FromResult("resolved-api-key");
                }),
            }
        );

        var call = await GenerateAsync(provider, handler);
        await GenerateAsync(provider, handler);

        Assert.Equal(2, count);
        Assert.Equal("Bearer resolved-api-key", call.Header("Authorization"));
    }

    [Fact]
    [UpstreamTest(
        Id + "uses the custom base URL and headers",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Uses_the_custom_base_URL_and_headers()
    {
        var options = new OpenAICompatibleOptions
        {
            ApiKey = "test-api-key",
            BaseUrl = "https://proxy.example.com/meta/v1/",
        };
        options.Headers["x-custom-header"] = "custom";
        var handler = Handler();

        var call = await GenerateAsync(Create(handler, options), handler);

        Assert.Equal(ProxyResponsesUrl, call.Uri.AbsoluteUri);
        Assert.Equal("Bearer test-api-key", call.Header("Authorization"));
        Assert.Equal("custom", call.Header("x-custom-header"));
    }

    [Fact]
    [UpstreamTest(
        Id + "uses the custom fetch function",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit,
        Note = "The fetch function is the HttpMessageHandler of the HttpClient that the provider is created with."
    )]
    public async Task Uses_the_custom_fetch_function()
    {
        var handler = Handler();

        await GenerateAsync(Create(handler), handler);

        Assert.Single(handler.Calls);
        Assert.Equal(ResponsesUrl, handler.Calls[0].Uri.AbsoluteUri);
    }

    // .NET-only: upstream's fetch validates redirects itself; the port follows them by hand.
    [Fact]
    public void Create_turns_off_automatic_redirects_of_a_supplied_handler()
    {
        using var handler = new HttpClientHandler { AllowAutoRedirect = true };

        MetaProviderType.Create(new OpenAICompatibleOptions { ApiKey = "test-api-key" }, handler);

        Assert.False(handler.AllowAutoRedirect);
    }
}
