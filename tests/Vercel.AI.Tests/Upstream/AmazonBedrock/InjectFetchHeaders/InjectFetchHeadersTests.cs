// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.AmazonBedrock;
using AmazonInjectFetchHeaders = Vercel.AI.AmazonBedrock.InjectFetchHeaders;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.InjectFetchHeaders;

public sealed class InjectFetchHeadersTests
{
    private const string Prefix =
        "packages/amazon-bedrock/src/inject-fetch-headers.test.ts::injectFetchHeaders::";
    private const string UserAgent = "ai-sdk-amazon-bedrock/0.0.0-test testenv";

    private static async Task<IReadOnlyDictionary<string, string>> Run(
        Dictionary<string, string> customHeaders,
        Dictionary<string, string?>? initHeaders
    )
    {
        IReadOnlyDictionary<string, string>? sent = null;
        var enhancedFetch = AmazonInjectFetchHeaders.Create<string>(
            customHeaders,
            (url, headers) =>
            {
                Assert.Equal("https://api.example.com", url);
                sent = headers;
                return Task.FromResult("response");
            },
            "testenv",
            "0.0.0-test"
        );
        await enhancedFetch("https://api.example.com", initHeaders);
        return sent!;
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should inject custom headers into fetch request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_inject_custom_headers_into_fetch_request()
    {
        var headers = await Run(
            new() { ["x-custom-header"] = "custom-value", ["authorization"] = "Bearer token" },
            null
        );
        Assert.Equal("custom-value", headers["x-custom-header"]);
        Assert.Equal("Bearer token", headers["authorization"]);
        Assert.Equal(UserAgent, headers["user-agent"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should merge custom headers with existing headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_merge_custom_headers_with_existing_headers()
    {
        var headers = await Run(
            new() { ["x-custom-header"] = "custom-value" },
            new() { ["Content-Type"] = "application/json" }
        );
        Assert.Equal("application/json", headers["content-type"]);
        Assert.Equal("custom-value", headers["x-custom-header"]);
        Assert.Equal(UserAgent, headers["user-agent"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle undefined headers in init",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_undefined_headers_in_init()
    {
        var headers = await Run(new() { ["x-custom-header"] = "custom-value" }, null);
        Assert.Equal("custom-value", headers["x-custom-header"]);
        Assert.Equal(UserAgent, headers["user-agent"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle Headers instance in init",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_Headers_instance_in_init()
    {
        using var existing = new System.Net.Http.HttpRequestMessage();
        existing.Content = new System.Net.Http.StringContent("{}");
        existing.Content.Headers.ContentType = new("application/json");
        var init = existing.Content.Headers.ToDictionary(
            h => h.Key,
            h => (string?)string.Join(", ", h.Value)
        );
        var headers = await Run(new() { ["x-custom-header"] = "custom-value" }, init);
        Assert.Equal("application/json", headers["content-type"]);
        Assert.Equal("custom-value", headers["x-custom-header"]);
        Assert.Equal(UserAgent, headers["user-agent"]);
    }
}
