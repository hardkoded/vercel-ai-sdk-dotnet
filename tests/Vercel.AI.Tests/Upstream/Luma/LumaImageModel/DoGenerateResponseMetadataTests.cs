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

/// <summary>Port of <c>luma-image-model.test.ts</c> &gt; <c>LumaImageModel</c> &gt; <c>doGenerate</c> &gt; <c>response metadata</c>.</summary>
public sealed class DoGenerateResponseMetadataTests
{
    private const string Prefix =
        "packages/luma/src/luma-image-model.test.ts::LumaImageModel > doGenerate > response metadata::";

    [Fact]
    [UpstreamTest(
        Prefix + "should include timestamp, headers and modelId in response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_timestamp__headers_and_modelId_in_response()
    {
        var date = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var handler = Server();
        var model = new LumaImageModelType(
            LumaProviderType.Create(
                new OpenAICompatibleOptions
                {
                    BaseUrl = "https://api.example.com",
                    ApiKey = "test-key",
                },
                handler
            ),
            "test-model",
            () => date
        );
        var result = await model.GenerateAsync(
            new LumaImageRequest(LumaFixture.Prompt),
            CancellationToken.None
        );
        Assert.Equal(date, result.Timestamp);
        Assert.Equal("test-model", result.ModelId);
        Assert.Equal("application/json", result.Headers["Content-Type"]);
        Assert.Equal(ImageBytes, Assert.Single(result.Images).Data);
    }
}
