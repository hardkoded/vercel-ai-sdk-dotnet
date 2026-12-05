// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Google.GoogleProviderTests.GoogleProviderTestSupport;

namespace Vercel.AI.Tests.Upstream.Google.GoogleProviderTests;

/// <summary>Port of <c>google-provider.test.ts</c> &gt; <c>google-provider</c>.</summary>
public sealed class GoogleProviderTests
{
    private const string Prefix = "packages/google/src/google-provider.test.ts::google-provider::";

    [Fact]
    [UpstreamTest(
        Prefix + "should create a language model with default settings",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_create_a_language_model_with_default_settings()
    {
        var (provider, handler) = Create();

        var model = provider.LanguageModel("gemini-pro");

        Assert.IsType<global::Vercel.AI.Google.GoogleLanguageModel>(model);
        Assert.Equal("gemini-pro", model.ModelId);
        Assert.Equal("google.generative-ai", model.Provider);
        Assert.StartsWith(DefaultBaseUrl + "/", await RequestUrlAsync(model, handler));
        Assert.Equal("test-api-key", handler.RequestHeaders["x-goog-api-key"]);
        Assert.NotEmpty(((global::Vercel.AI.Google.GoogleLanguageModel)model).SupportedUrls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should create an embedding model with correct settings",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_create_an_embedding_model_with_correct_settings()
    {
        var (provider, handler) = Create();
        handler.ResponseText = "{\"embedding\":{\"values\":[0.1]}}";

        var model = provider.EmbeddingModel("embedding-001");
        await model.DoEmbedAsync(["hello"], null, CancellationToken.None);

        Assert.IsType<global::Vercel.AI.Google.GoogleEmbeddingModel>(model);
        Assert.Equal("embedding-001", model.ModelId);
        Assert.Equal("google.generative-ai", model.Provider);
        Assert.StartsWith(DefaultBaseUrl + "/", handler.Uris[0]);
        Assert.Equal("test-api-key", handler.RequestHeaders["x-goog-api-key"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass custom headers to the model constructor",
        Coverage = UpstreamCoverage.Partial,
        Note = "Checks the x-goog-api-key and custom headers and the User-Agent prefix at the wire. Does not compare the full header map or the exact User-Agent of upstream's unit-level headers() assertion."
    )]
    public async Task Should_pass_custom_headers_to_the_model_constructor()
    {
        var (provider, handler) = Create(options =>
            options.Headers["Custom-Header"] = "custom-value"
        );

        await RequestUrlAsync(provider.LanguageModel("gemini-pro"), handler);

        Assert.Equal("test-api-key", handler.RequestHeaders["x-goog-api-key"]);
        Assert.Equal("custom-value", handler.RequestHeaders["custom-header"]);
        Assert.Contains(
            "ai-sdk-google/" + AiSdkVersion.Version,
            handler.RequestHeaders["user-agent"]
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass custom generateId function to the model constructor",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_custom_generateId_function_to_the_model_constructor()
    {
        var (provider, handler) = Create(options => options.GenerateId = () => "custom-id");
        handler.ResponseText =
            "{\"candidates\":[{\"content\":{\"parts\":[{\"functionCall\":{\"name\":\"lookup\",\"args\":{}}}]},\"finishReason\":\"STOP\"}]}";

        var result = await provider
            .LanguageModel("gemini-pro")
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);

        var call = Assert.Single(result.Content.OfType<GeneratedToolCall>());
        Assert.Equal("custom-id", call.ToolCallId);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use chat method to create a model",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_chat_method_to_create_a_model()
    {
        var (provider, _) = Create();

        var model = provider.Chat("gemini-pro");

        Assert.IsType<global::Vercel.AI.Google.GoogleLanguageModel>(model);
        Assert.Equal("gemini-pro", model.ModelId);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use custom baseURL when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_custom_baseURL_when_provided()
    {
        const string customBaseUrl = "https://custom-endpoint.example.com";
        var (provider, handler) = Create(options => options.BaseUrl = customBaseUrl);

        var url = await RequestUrlAsync(provider.LanguageModel("gemini-pro"), handler);

        Assert.StartsWith(customBaseUrl + "/", url);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should create an image model with default settings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_an_image_model_with_default_settings()
    {
        var (provider, _) = Create();

        var model = provider.Image("gemini-2.5-flash-image");

        Assert.IsType<global::Vercel.AI.Google.GoogleImageModel>(model);
        Assert.Equal("gemini-2.5-flash-image", model.ModelId);
        Assert.Equal("google.generative-ai", model.Provider);
        Assert.Equal(1, ((global::Vercel.AI.Google.GoogleImageModel)model).MaxImagesPerCall);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should create an image model with custom maxImagesPerCall",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_an_image_model_with_custom_maxImagesPerCall()
    {
        var (provider, _) = Create();

        var model = provider.Image(
            "gemini-2.5-flash-image",
            new GoogleImageSettings { MaxImagesPerCall = 3 }
        );

        Assert.Equal(3, ((global::Vercel.AI.Google.GoogleImageModel)model).MaxImagesPerCall);
        Assert.Equal("google.generative-ai", model.Provider);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should support deprecated methods",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_support_deprecated_methods()
    {
        var (provider, _) = Create();

#pragma warning disable CS0618 // Type or member is obsolete
        var language = provider.GenerativeAI("gemini-pro");
        var embedding = provider.Embedding("embedding-001");
        var embeddingModel = provider.EmbeddingModel("embedding-001");
        var textEmbedding = provider.TextEmbedding("embedding-001");
        var textEmbeddingModel = provider.TextEmbeddingModel("embedding-001");
#pragma warning restore CS0618

        Assert.IsType<global::Vercel.AI.Google.GoogleLanguageModel>(language);
        Assert.IsType<global::Vercel.AI.Google.GoogleEmbeddingModel>(embedding);
        Assert.IsType<global::Vercel.AI.Google.GoogleEmbeddingModel>(embeddingModel);
        Assert.IsType<global::Vercel.AI.Google.GoogleEmbeddingModel>(textEmbedding);
        Assert.IsType<global::Vercel.AI.Google.GoogleEmbeddingModel>(textEmbeddingModel);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include YouTube URLs in supportedUrls",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_include_YouTube_URLs_in_supportedUrls()
    {
        var supportedUrls = SupportedUrls("gemini-pro", DefaultBaseUrl);

        Assert.True(supportedUrls.ContainsKey("*"));
        foreach (
            var url in new[]
            {
                "https://generativelanguage.googleapis.com/v1beta/files/test123",
                "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
                "https://youtube.com/watch?v=dQw4w9WgXcQ",
                "https://youtu.be/dQw4w9WgXcQ",
            }
        )
        {
            Assert.True(IsSupported(supportedUrls, url, "video/mp4"), url);
        }

        foreach (
            var url in new[]
            {
                "https://example.com",
                "https://vimeo.com/123456789",
                "https://youtube.com/channel/UCdQw4w9WgXcQ",
            }
        )
        {
            Assert.False(IsSupported(supportedUrls, url, "*"), url);
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should support default and configured Google file URLs with a custom baseURL",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_support_default_and_configured_Google_file_URLs_with_a_custom_baseURL()
    {
        var supportedUrls = SupportedUrls(
            "gemini-2.0-flash",
            "https://custom-endpoint.example.com/v1beta"
        );

        foreach (
            var url in new[]
            {
                "https://generativelanguage.googleapis.com/v1beta/files/google-file",
                "https://custom-endpoint.example.com/v1beta/files/custom-file",
            }
        )
        {
            Assert.True(IsSupported(supportedUrls, url, "text/markdown"), url);
        }

        Assert.False(
            IsSupported(
                supportedUrls,
                "https://example.com/files/unsupported-file",
                "text/markdown"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should support documented external HTTPS URLs for Gemini models that accept external URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_support_documented_external_HTTPS_URLs_for_Gemini_models_that_accept_external_URLs()
    {
        var supportedUrls = SupportedUrls("gemini-3.5-flash", DefaultBaseUrl);

        foreach (
            var mediaType in new[]
            {
                "text/html",
                "text/css",
                "text/plain",
                "text/xml",
                "text/csv",
                "text/rtf",
                "text/javascript",
                "application/json",
                "application/pdf",
                "image/bmp",
                "image/jpeg",
                "image/png",
                "image/webp",
                "video/mp4",
                "video/mpeg",
                "video/quicktime",
                "video/avi",
                "video/x-flv",
                "video/mpg",
                "video/webm",
                "video/wmv",
                "video/3gpp",
            }
        )
        {
            Assert.True(
                IsSupported(supportedUrls, "https://example.com/file", mediaType),
                mediaType
            );
        }

        Assert.False(IsSupported(supportedUrls, "http://example.com/file.txt", "text/plain"));
        Assert.False(IsSupported(supportedUrls, "https://example.com/file.md", "text/markdown"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not support external HTTPS URLs for Gemini 2.0 models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_not_support_external_HTTPS_URLs_for_Gemini_2_0_models()
    {
        var supportedUrls = SupportedUrls("gemini-2.0-flash", DefaultBaseUrl);

        Assert.False(IsSupported(supportedUrls, "https://example.com/file.txt", "text/plain"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should only advertise URL support shared by all batch models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_only_advertise_URL_support_shared_by_all_batch_models()
    {
        var (provider, _) = Create();

        var batch = provider.ExperimentalBatch()!;

        Assert.False(
            IsSupported(batch.SupportedUrls, "https://example.com/file.txt", "text/plain")
        );
        Assert.True(
            IsSupported(
                batch.SupportedUrls,
                "https://generativelanguage.googleapis.com/v1beta/files/file-1",
                "text/plain"
            )
        );
    }
}
