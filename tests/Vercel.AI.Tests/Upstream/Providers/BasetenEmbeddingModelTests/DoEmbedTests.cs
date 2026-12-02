// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using Vercel.AI.Baseten;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.BasetenTestSupport;

namespace Vercel.AI.Tests.BasetenEmbeddingModelTests;

/// <summary>Port of <c>baseten-embedding-model.test.ts</c> &gt; <c>doEmbed</c>.</summary>
public sealed class DoEmbedTests
{
    [Fact]
    [UpstreamTest(Embedding + "::should extract embeddings", Coverage = UpstreamCoverage.Covered)]
    public async Task Embeddings_are_read_from_the_response()
    {
        var model = Embed(EmbeddingCapture(), SyncUrl, null);
        var result = await model.DoEmbedAsync(TestValues, null, CancellationToken.None);
        Assert.Equal(new[] { 0.1f, 0.2f, 0.3f }, result.Embeddings[0]);
        Assert.Equal(new[] { 0.4f, 0.5f, 0.6f }, result.Embeddings[1]);
    }

    [Fact]
    [UpstreamTest(
        Embedding + "::should extract usage from prompt_tokens",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Embedding_usage_comes_from_prompt_tokens()
    {
        var result = await Embed(EmbeddingCapture(), SyncUrl, null)
            .DoEmbedAsync(TestValues, null, CancellationToken.None);
        Assert.Equal(8, result.Tokens);
    }

    [Fact]
    [UpstreamTest(
        Embedding + "::should send the values and a model field",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Embeddings_send_the_values_and_the_default_model()
    {
        var capture = EmbeddingCapture();
        await Embed(capture, SyncUrl, null).DoEmbedAsync(TestValues, null, CancellationToken.None);
        JsonAssert.Equal(
            ChatTestSupport.Body(capture),
            "{\"input\":[\"sunny day at the beach\",\"rainy day in the city\"],\"model\":\"embeddings\",\"encoding_format\":\"float\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Embedding + "::should pass the api key as a bearer token",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Embeddings_send_a_bearer_token()
    {
        var capture = EmbeddingCapture();
        await Embed(capture, SyncUrl, null).DoEmbedAsync(TestValues, null, CancellationToken.None);
        Assert.Equal("Bearer secret", capture.Requests[0].Headers["Authorization"]);
    }

    [Fact]
    [UpstreamTest(
        Embedding + "::should expose real response headers rather than an empty object",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Embeddings_expose_the_response_headers()
    {
        var capture = EmbeddingCapture();
        capture.ResponseHeaders["x-request-id"] = "abc123";
        var model = Embed(capture, SyncUrl, null);
        var result = await model.DoEmbedAsync(TestValues, null, CancellationToken.None);
        Assert.Equal("abc123", result.Response!.Headers["x-request-id"]);
    }

    [Fact]
    [UpstreamTest(
        Embedding + "::should surface Baseten string-shaped error messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Embeddings_surface_a_string_error()
    {
        var capture = new RequestCaptureHandler
        {
            Status = HttpStatusCode.Forbidden,
            ResponseBody = "{\"error\":\"please check the api-key you provided\"}",
        };
        var error = await Assert.ThrowsAnyAsync<ApiException>(() =>
            Embed(capture, SyncUrl, null).DoEmbedAsync(TestValues, null, CancellationToken.None)
        );
        Assert.Contains(
            "please check the api-key you provided",
            error.Message,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        Embedding + "::should surface object-shaped error messages from a dedicated deployment",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Embeddings_surface_an_object_error()
    {
        var capture = new RequestCaptureHandler
        {
            Status = HttpStatusCode.NotFound,
            ResponseBody =
                "{\"error\":{\"code\":404,\"message\":\"The model `not-a-real-model` does not exist.\",\"param\":\"model\",\"type\":\"NotFoundError\"}}",
        };
        var error = await Assert.ThrowsAnyAsync<ApiException>(() =>
            Embed(capture, SyncUrl, null).DoEmbedAsync(TestValues, null, CancellationToken.None)
        );
        Assert.Contains(
            "The model `not-a-real-model` does not exist.",
            error.Message,
            StringComparison.Ordinal
        );
    }
}
