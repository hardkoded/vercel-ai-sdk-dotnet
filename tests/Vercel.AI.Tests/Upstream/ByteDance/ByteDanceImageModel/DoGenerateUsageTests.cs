// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceFixture;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceImageModel.ByteDanceImageModelFixture;

namespace Vercel.AI.Tests.Upstream.ByteDance.ByteDanceImageModel;

/// <summary>Port of <c>bytedance-image-model.test.ts</c> &gt; <c>ByteDanceImageModel</c> &gt; <c>doGenerate</c> &gt; <c>usage</c>.</summary>
public sealed class DoGenerateUsageTests
{
    private const string Prefix =
        "packages/bytedance/src/bytedance-image-model.test.ts::ByteDanceImageModel > doGenerate > usage::";

    [Fact]
    [UpstreamTest(
        Prefix + "should map Ark token usage, leaving inputTokens undefined",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_Ark_token_usage__leaving_inputTokens_undefined()
    {
        var handler = ImageHandler(
            "{\"data\":[{\"b64_json\":\"test1234\"}],\"usage\":{\"generated_images\":1,\"output_tokens\":4096,\"total_tokens\":4096}}"
        );
        var usage = (
            await ImageModel(handler)
                .DoGenerateAsync(ImageCall(), CancellationToken.None)
                .ConfigureAwait(false)
        ).Usage!;
        AssertImageUsage(usage, 4096, 4096);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not map generated_images into usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_map_generated_images_into_usage()
    {
        var handler = ImageHandler(
            "{\"data\":[{\"b64_json\":\"test1234\"},{\"b64_json\":\"test5678\"}],\"usage\":{\"generated_images\":2,\"output_tokens\":8192,\"total_tokens\":8192}}"
        );
        var result = await ImageModel(handler)
            .DoGenerateAsync(ImageCall(), CancellationToken.None)
            .ConfigureAwait(false);
        AssertImageUsage(result.Usage!, 8192, 8192);
        Assert.Equal(2, result.Images.Count);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return undefined usage when Ark omits it",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_undefined_usage_when_Ark_omits_it()
    {
        Assert.Null(
            (
                await ImageModel(ImageHandler())
                    .DoGenerateAsync(ImageCall(), CancellationToken.None)
                    .ConfigureAwait(false)
            ).Usage
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map null token fields to undefined",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_null_token_fields_to_undefined()
    {
        var handler = ImageHandler(
            "{\"data\":[{\"b64_json\":\"test1234\"}],\"usage\":{\"generated_images\":1,\"output_tokens\":null,\"total_tokens\":null}}"
        );
        var usage = (
            await ImageModel(handler)
                .DoGenerateAsync(ImageCall(), CancellationToken.None)
                .ConfigureAwait(false)
        ).Usage!;
        AssertImageUsage(usage, null, null);
    }
}
