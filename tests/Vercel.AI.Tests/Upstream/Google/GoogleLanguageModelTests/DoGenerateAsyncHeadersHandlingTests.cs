// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GoogleLanguageModelTests;

/// <summary>Port of <c>google-language-model.test.ts</c> &gt; <c>doGenerate &gt; async headers handling</c>.</summary>
public sealed class DoGenerateAsyncHeadersHandlingTests
{
    private const string Prefix =
        "packages/google/src/google-language-model.test.ts::doGenerate > async headers handling::";

    private const string EmptyResponse =
        "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"\"}],\"role\":\"model\"},\"finishReason\":\"STOP\",\"index\":0}],\"usageMetadata\":{\"promptTokenCount\":1,\"candidatesTokenCount\":2,\"totalTokenCount\":3}}";

    private static GoogleLanguageModel Create(
        SequencedHandler handler,
        Dictionary<string, string?> headers
    )
    {
        var provider = GoogleProvider.Create(
            new GoogleOptions { ApiKey = "test-api-key", GenerateId = () => "test-id" },
            handler
        );
        return new GoogleLanguageModel(
            provider,
            "gemini-pro",
            new GoogleLanguageModelConfig(
                "google.generative-ai",
                "https://generativelanguage.googleapis.com/v1beta",
                async cancellationToken =>
                {
                    await Task.Yield();
                    cancellationToken.ThrowIfCancellationRequested();
                    return headers;
                }
            )
        );
    }

    private static HashSet<string> Names(SequencedHandler handler)
    {
        return new HashSet<string>(
            handler.RequestHeaders[0].Keys,
            StringComparer.OrdinalIgnoreCase
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "merges async config headers with sync request headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Merges_async_config_headers_with_sync_request_headers()
    {
        var handler = new SequencedHandler().Json(EmptyResponse);
        var model = Create(
            handler,
            new Dictionary<string, string?>
            {
                ["X-Async-Config"] = "async-config-value",
                ["X-Common"] = "config-value",
            }
        );

        var options = GoogleTestSupport.Hello();
        options.Headers = new Dictionary<string, string?>
        {
            ["X-Sync-Request"] = "sync-request-value",
            ["X-Common"] = "request-value",
        };
        await model.DoGenerateAsync(options, CancellationToken.None);

        var headers = handler.RequestHeaders[0];
        Assert.Equal("async-config-value", headers["x-async-config"]);
        Assert.Equal("request-value", headers["x-common"]);
        Assert.Equal("sync-request-value", headers["x-sync-request"]);
        Assert.DoesNotContain("x-goog-api-key", Names(handler));
    }

    [Fact]
    [UpstreamTest(Prefix + "handles Promise-based headers", Coverage = UpstreamCoverage.Covered)]
    public async Task Handles_Promise_based_headers()
    {
        var handler = new SequencedHandler().Json(EmptyResponse);
        var model = Create(
            handler,
            new Dictionary<string, string?> { ["X-Promise-Header"] = "promise-value" }
        );

        await model.DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);

        Assert.Equal("promise-value", handler.RequestHeaders[0]["x-promise-header"]);
        Assert.DoesNotContain("x-goog-api-key", Names(handler));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "handles async function headers from config",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Handles_async_function_headers_from_config()
    {
        var handler = new SequencedHandler().Json(GoogleTestSupport.Fixture("google-text"));
        var model = Create(
            handler,
            new Dictionary<string, string?> { ["X-Async-Header"] = "async-value" }
        );

        await model.DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);

        Assert.Equal("async-value", handler.RequestHeaders[0]["x-async-header"]);
        Assert.DoesNotContain("x-goog-api-key", Names(handler));
    }
}
