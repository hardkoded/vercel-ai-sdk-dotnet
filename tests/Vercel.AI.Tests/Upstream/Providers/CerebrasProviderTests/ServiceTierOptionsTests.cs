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

namespace Vercel.AI.Tests.CerebrasProviderTests;

/// <summary>Port of <c>cerebras-provider.test.ts</c> &gt; <c>CerebrasProvider</c> &gt; <c>service tier options</c>.</summary>
public sealed class ServiceTierOptionsTests
{
    [Fact]
    [UpstreamTest(
        ProviderPrefix + "maps serviceTier to service_tier in the request body",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public void Maps_service_tier_to_service_tier_in_the_request_body()
    {
        var body = TransformBody(
            "{\"model\":\"model-id\",\"messages\":[{\"role\":\"user\",\"content\":\"hi\"}],\"serviceTier\":\"flex\"}"
        );

        Assert.Equal("flex", body["service_tier"]!.GetValue<string>());
        Assert.False(body.ContainsKey("serviceTier"));
    }

    [Fact]
    [UpstreamTest(
        ProviderPrefix + "strips queueThreshold from the request body",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public void Strips_queue_threshold_from_the_request_body()
    {
        var body = TransformBody(
            "{\"model\":\"model-id\",\"messages\":[{\"role\":\"user\",\"content\":\"hi\"}],\"serviceTier\":\"auto\",\"queueThreshold\":200}"
        );

        Assert.Equal("auto", body["service_tier"]!.GetValue<string>());
        Assert.False(body.ContainsKey("queueThreshold"));
        Assert.False(body.ContainsKey("queue_threshold"));
    }

    [Fact]
    [UpstreamTest(
        ProviderPrefix + "does not add service_tier when serviceTier is absent",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public void Does_not_add_service_tier_when_service_tier_is_absent()
    {
        var body = TransformBody(
            "{\"model\":\"model-id\",\"messages\":[{\"role\":\"user\",\"content\":\"hi\"}]}"
        );

        Assert.False(body.ContainsKey("service_tier"));
    }

    [Fact]
    [UpstreamTest(
        ProviderPrefix + "wires a metadata extractor that surfaces the effective tier",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public void Wires_a_metadata_extractor_that_surfaces_the_effective_tier()
    {
        var extractor = CerebrasProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
            .Options.MetadataExtractor;

        Assert.NotNull(extractor);
        Assert.Equal(
            "{\"cerebras\":{\"serviceTier\":\"flex\"}}",
            extractor!
                .ExtractMetadata(ChatTestSupport.Json("{\"service_tier\":\"flex\"}"))!
                .ToJsonString()
        );
        Assert.Null(extractor.ExtractMetadata(ChatTestSupport.Json("{}")));
    }

    [Fact]
    [UpstreamTest(
        ProviderPrefix + "builds streamed metadata only when the tier is returned",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4a4e854fa66633dd7ce3f709d1d7aa7ecc693047"
    )]
    public void Builds_streamed_metadata_only_when_the_tier_is_returned()
    {
        var extractor = CerebrasProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
            .Options.MetadataExtractor!;

        var withTier = extractor.CreateStreamExtractor();
        withTier.ProcessChunk(
            ChatTestSupport.Json("{\"choices\":[{\"delta\":{\"content\":\"blue\"}}]}")
        );
        withTier.ProcessChunk(ChatTestSupport.Json("{\"service_tier\":\"flex\"}"));
        Assert.Equal(
            "{\"cerebras\":{\"serviceTier\":\"flex\"}}",
            withTier.BuildMetadata()!.ToJsonString()
        );

        var withoutTier = extractor.CreateStreamExtractor();
        withoutTier.ProcessChunk(
            ChatTestSupport.Json("{\"choices\":[{\"delta\":{\"content\":\"blue\"}}]}")
        );
        Assert.Null(withoutTier.BuildMetadata());
    }
}
