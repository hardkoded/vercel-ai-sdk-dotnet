// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.Luma;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.Luma.LumaFixture;
using LumaImageModelType = Vercel.AI.Luma.LumaImageModel;
using LumaProviderType = Vercel.AI.Luma.LumaProvider;

namespace Vercel.AI.Tests.Upstream.Luma.LumaImageModel;

/// <summary>Port of <c>luma-image-model.test.ts</c> &gt; <c>LumaImageModel</c> &gt; <c>response schema validation</c>.</summary>
public sealed class ResponseSchemaValidationTests
{
    private const string Prefix =
        "packages/luma/src/luma-image-model.test.ts::LumaImageModel > response schema validation::";

    [Fact]
    [UpstreamTest(
        Prefix + "should parse response with image references",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_parse_response_with_image_references()
    {
        await AssertCompletedResponseParses(
            "\"image_ref\":[{\"url\":\"https://example.com/ref1.jpg\",\"weight\":0.85}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should parse response with style references",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_parse_response_with_style_references()
    {
        await AssertCompletedResponseParses(
            "\"style_ref\":[{\"url\":\"https://example.com/style1.jpg\",\"weight\":0.8}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should parse response with character references",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_parse_response_with_character_references()
    {
        await AssertCompletedResponseParses(
            "\"character_ref\":{\"identity0\":{\"images\":[\"https://example.com/character1.jpg\"]}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should parse response with modify image reference",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_parse_response_with_modify_image_reference()
    {
        await AssertCompletedResponseParses(
            "\"modify_image_ref\":{\"url\":\"https://example.com/modify.jpg\",\"weight\":1.0}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should parse response with multiple reference types",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_parse_response_with_multiple_reference_types()
    {
        await AssertCompletedResponseParses(
            "\"image_ref\":[{\"url\":\"https://example.com/ref1.jpg\",\"weight\":0.85}],\"style_ref\":[{\"url\":\"https://example.com/style1.jpg\",\"weight\":0.8}],\"character_ref\":{\"identity0\":{\"images\":[\"https://example.com/character1.jpg\"]}},\"modify_image_ref\":{\"url\":\"https://example.com/modify.jpg\",\"weight\":1.0}"
        );
    }
}
