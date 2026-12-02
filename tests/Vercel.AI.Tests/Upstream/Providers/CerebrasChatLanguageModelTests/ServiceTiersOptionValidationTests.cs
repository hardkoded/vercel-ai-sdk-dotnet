// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Cerebras;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.CerebrasServiceTiersTestSupport;

namespace Vercel.AI.Tests.CerebrasChatLanguageModelTests;

/// <summary>Port of <c>cerebras-chat-language-model.test.ts</c> &gt; <c>service tiers</c> &gt; <c>option validation</c>.</summary>
public sealed class ServiceTiersOptionValidationTests
{
    [Fact]
    [UpstreamTest(
        Prefix + "option validation::rejects a queueThreshold below the valid range",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public async Task Rejects_a_queue_threshold_below_the_valid_range()
    {
        await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            Chat(Capture(ResponseBody))
                .DoGenerateAsync(Options("{\"queueThreshold\":5}"), CancellationToken.None)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "option validation::rejects a queueThreshold above the valid range",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public async Task Rejects_a_queue_threshold_above_the_valid_range()
    {
        await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            Chat(Capture(ResponseBody))
                .DoGenerateAsync(Options("{\"queueThreshold\":25000}"), CancellationToken.None)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "option validation::rejects a non-integer queueThreshold",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public async Task Rejects_a_non_integer_queue_threshold()
    {
        await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            Chat(Capture(ResponseBody))
                .DoGenerateAsync(Options("{\"queueThreshold\":100.5}"), CancellationToken.None)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "option validation::accepts the inclusive queueThreshold boundaries",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public async Task Accepts_the_inclusive_queue_threshold_boundaries()
    {
        Assert.NotNull(
            await Chat(Capture(ResponseBody))
                .DoGenerateAsync(Options("{\"queueThreshold\":50}"), CancellationToken.None)
        );
        Assert.NotNull(
            await Chat(Capture(ResponseBody))
                .DoGenerateAsync(Options("{\"queueThreshold\":20000}"), CancellationToken.None)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "option validation::preserves the existing runtime option pass-through",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public async Task Preserves_the_existing_runtime_option_pass_through()
    {
        var capture = Capture(ResponseBody);
        var longKey = new string('x', 1025);
        await Chat(capture)
            .DoGenerateAsync(
                Options(
                    "{\"queueThreshold\":200,\"serviceTier\":\"future-tier\",\"reasoningEffort\":null,\"topLogprobs\":21,\"promptCacheKey\":\""
                        + longKey
                        + "\"}"
                ),
                CancellationToken.None
            );

        var body = ChatTestSupport.Body(capture);
        Assert.Equal("future-tier", body["service_tier"]!.GetValue<string>());
        Assert.True(body.ContainsKey("reasoning_effort"));
        Assert.Null(body["reasoning_effort"]);
        Assert.Equal(21, body["top_logprobs"]!.GetValue<int>());
        Assert.Equal(longKey, body["prompt_cache_key"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "option validation::rejects invalid options on the streaming path too",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public async Task Rejects_invalid_options_on_the_streaming_path_too()
    {
        await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            Chat(StreamCapture(null, "\"flex\""))
                .DoStreamAsync(Options("{\"queueThreshold\":5}"), CancellationToken.None)
        );
    }
}
