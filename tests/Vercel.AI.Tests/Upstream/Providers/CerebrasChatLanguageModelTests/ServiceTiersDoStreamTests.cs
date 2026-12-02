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

/// <summary>Port of <c>cerebras-chat-language-model.test.ts</c> &gt; <c>service tiers</c> &gt; <c>doStream</c>.</summary>
public sealed class ServiceTiersDoStreamTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("null")]
    [UpstreamTest(
        Prefix + "doStream::does not fabricate missing streamed tier metadata (%s)",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public async Task Does_not_fabricate_missing_streamed_tier_metadata(string? serviceTier)
    {
        var capture = StreamCapture(null, serviceTier);
        var result = await Chat(capture)
            .DoStreamAsync(Options("{\"serviceTier\":\"auto\"}"), CancellationToken.None);
        var parts = await ChatTestSupport.Read(result.Stream);

        var finish = Assert.Single(parts.OfType<FinishStreamPart>());
        Assert.False(
            finish
                .ProviderMetadata!.Value.GetProperty("cerebras")
                .TryGetProperty("serviceTier", out _)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "doStream::uses the final returned tier while preserving prediction metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public async Task Uses_the_final_returned_tier_while_preserving_prediction_metadata()
    {
        var capture = StreamCapture(
            "auto",
            "\"flex\"",
            "{\"prompt_tokens\":1,\"completion_tokens\":1,\"total_tokens\":2,\"completion_tokens_details\":{\"accepted_prediction_tokens\":1,\"rejected_prediction_tokens\":0}}"
        );
        var result = await Chat(capture)
            .DoStreamAsync(ChatTestSupport.Prompt(), CancellationToken.None);
        var parts = await ChatTestSupport.Read(result.Stream);

        var finish = Assert.Single(parts.OfType<FinishStreamPart>());
        JsonAssert.Equal(
            finish.ProviderMetadata!.Value,
            "{\"cerebras\":{\"serviceTier\":\"flex\",\"acceptedPredictionTokens\":1,\"rejectedPredictionTokens\":0}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "doStream::sends the queue_threshold header and exposes the effective tier",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public async Task Sends_the_queue_threshold_header_and_exposes_the_effective_tier()
    {
        var capture = StreamCapture(null, "\"flex\"");
        var result = await Chat(capture)
            .DoStreamAsync(
                Options("{\"serviceTier\":\"flex\",\"queueThreshold\":150}"),
                CancellationToken.None
            );
        var parts = await ChatTestSupport.Read(result.Stream);

        Assert.Equal("150", capture.Requests[0].Headers["queue_threshold"]);
        var finish = Assert.Single(parts.OfType<FinishStreamPart>());
        Assert.Equal(
            "flex",
            finish
                .ProviderMetadata!.Value.GetProperty("cerebras")
                .GetProperty("serviceTier")
                .GetString()
        );
    }
}
