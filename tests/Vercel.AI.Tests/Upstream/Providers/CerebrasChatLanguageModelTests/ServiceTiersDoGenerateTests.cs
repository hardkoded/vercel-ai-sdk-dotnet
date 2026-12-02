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

/// <summary>Port of <c>cerebras-chat-language-model.test.ts</c> &gt; <c>service tiers</c> &gt; <c>doGenerate</c>.</summary>
public sealed class ServiceTiersDoGenerateTests
{
    [Fact]
    [UpstreamTest(
        Prefix + "doGenerate::sends service_tier in the body and the queue_threshold header",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public async Task Sends_service_tier_in_the_body_and_the_queue_threshold_header()
    {
        var capture = Capture(ResponseBody);
        var options = Options("{\"serviceTier\":\"flex\",\"queueThreshold\":200}");
        await Chat(capture).DoGenerateAsync(options, CancellationToken.None);

        var body = ChatTestSupport.Body(capture);
        Assert.Equal("flex", body["service_tier"]!.GetValue<string>());
        // camelCase passthrough keys must not leak into the body:
        Assert.Null(body["serviceTier"]);
        Assert.Null(body["queueThreshold"]);
        Assert.Equal("200", capture.Requests[0].Headers["queue_threshold"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "doGenerate::omits the queue_threshold header when queueThreshold is not set",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public async Task Omits_the_queue_threshold_header_when_queue_threshold_is_not_set()
    {
        var capture = Capture(ResponseBody);
        await Chat(capture)
            .DoGenerateAsync(Options("{\"serviceTier\":\"auto\"}"), CancellationToken.None);

        Assert.False(capture.Requests[0].Headers.ContainsKey("queue_threshold"));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "doGenerate::gives queueThreshold precedence over header casing without mutating callers",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public async Task Gives_queue_threshold_precedence_over_header_casing_without_mutating_callers()
    {
        var capture = Capture(ResponseBody);
        var providerOptions = new OpenAICompatibleOptions { ApiKey = "secret" };
        providerOptions.Headers["queue_threshold"] = "777";
        var model = (OpenAICompatibleLanguageModel)
            CerebrasProvider.Create(providerOptions, capture).LanguageModel("gpt-oss-120b");
        var headers = new Dictionary<string, string?>
        {
            ["queue_threshold"] = "999",
            ["QUEUE_THRESHOLD"] = "888",
            ["X-Request-ID"] = "request-123",
        };
        var options = Options("{\"queueThreshold\":200}");
        options.Headers = headers;

        await model.DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("200", capture.Requests[0].Headers["queue_threshold"]);
        Assert.Equal("request-123", capture.Requests[0].Headers["x-request-id"]);
        Assert.Equal(3, headers.Count);
        Assert.Equal("999", headers["queue_threshold"]);
        Assert.Equal("888", headers["QUEUE_THRESHOLD"]);
        Assert.Equal("request-123", headers["X-Request-ID"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "doGenerate::exposes the effective service tier from service_tier",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public async Task Exposes_the_effective_service_tier_from_service_tier()
    {
        var capture = Capture(WithTier("\"flex\""));
        var result = await Chat(capture)
            .DoGenerateAsync(Options("{\"serviceTier\":\"auto\"}"), CancellationToken.None);

        Assert.Equal(
            "flex",
            result
                .ProviderMetadata!.Value.GetProperty("cerebras")
                .GetProperty("serviceTier")
                .GetString()
        );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("null")]
    [UpstreamTest(
        Prefix + "doGenerate::does not fabricate missing serviceTier metadata (%s)",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public async Task Does_not_fabricate_missing_service_tier_metadata(string? serviceTier)
    {
        var capture = Capture(serviceTier is null ? ResponseBody : WithTier(serviceTier));
        var result = await Chat(capture)
            .DoGenerateAsync(Options("{\"serviceTier\":\"auto\"}"), CancellationToken.None);

        Assert.False(
            result
                .ProviderMetadata!.Value.GetProperty("cerebras")
                .TryGetProperty("serviceTier", out _)
        );
    }
}
