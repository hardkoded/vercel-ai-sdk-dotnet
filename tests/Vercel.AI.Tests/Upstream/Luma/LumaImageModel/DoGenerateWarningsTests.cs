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

/// <summary>Port of <c>luma-image-model.test.ts</c> &gt; <c>LumaImageModel</c> &gt; <c>doGenerate</c> &gt; <c>warnings</c>.</summary>
public sealed class DoGenerateWarningsTests
{
    private const string Prefix =
        "packages/luma/src/luma-image-model.test.ts::LumaImageModel > doGenerate > warnings::";

    [Fact]
    [UpstreamTest(
        Prefix + "should return warnings for unsupported parameters",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_warnings_for_unsupported_parameters()
    {
        var result = await Generate(
            Server(),
            new LumaImageRequest(LumaFixture.Prompt) { Size = "1024x1024", Seed = 123 }
        );
        Assert.Collection(
            result.Warnings,
            warning =>
                AssertUnsupported(
                    warning,
                    "seed",
                    "This model does not support the `seed` option."
                ),
            warning =>
                AssertUnsupported(
                    warning,
                    "size",
                    "This model does not support the `size` option. Use `aspectRatio` instead."
                )
        );
    }
}
