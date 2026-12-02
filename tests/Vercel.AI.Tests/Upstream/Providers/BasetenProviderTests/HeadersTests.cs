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

namespace Vercel.AI.Tests.BasetenProviderTests;

/// <summary>Port of <c>baseten-provider.unit.test.ts</c> &gt; <c>BasetenProvider</c> &gt; <c>Headers</c>.</summary>
public sealed class HeadersTests
{
    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider + "Headers::should include Authorization header with API key",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Headers_include_the_bearer_token()
    {
        Assert.Equal(
            "Bearer secret",
            (
                await BasetenProvider
                    .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                    .CreateHeadersAsync(CancellationToken.None)
            )["Authorization"]
        );
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider + "Headers::should include custom headers when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Headers_include_custom_headers()
    {
        var options = new OpenAICompatibleOptions { ApiKey = "secret" };
        options.Headers["Custom-Header"] = "custom-value";
        var headers = await BasetenProvider
            .Create(options)
            .CreateHeadersAsync(CancellationToken.None);
        Assert.Equal("Bearer secret", headers["Authorization"]);
        Assert.Equal("custom-value", headers["custom-header"]);
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider + "Headers::should include user-agent with version",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Headers_include_the_sdk_user_agent()
    {
        Assert.Contains(
            "ai-sdk/baseten/" + AiSdkVersion.Version,
            (
                await BasetenProvider
                    .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                    .CreateHeadersAsync(CancellationToken.None)
            )["User-Agent"],
            StringComparison.Ordinal
        );
    }
}
