// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.Resolve;

/// <summary>Port of <c>resolve.test.ts</c> &gt; <c>resolve > resolve headers</c>.</summary>
public sealed class ResolveHeadersTests
{
    private const string Prefix =
        "packages/provider-utils/src/resolve.test.ts::resolve > resolve headers::";

    [Fact]
    [UpstreamTest(Prefix + "should resolve header objects", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_resolve_header_objects()
    {
        var headers = new Dictionary<string, string> { ["Content-Type"] = "application/json" };
        Assert.Equal(
            headers,
            await Resolvable<Dictionary<string, string>>.From(headers).ResolveAsync()
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should resolve header functions", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_resolve_header_functions()
    {
        var headers = Resolvable<Dictionary<string, string>>.From(
            (Func<Dictionary<string, string>>)(
                () => new Dictionary<string, string> { ["Authorization"] = "Bearer token" }
            )
        );
        Assert.Equal(
            new Dictionary<string, string> { ["Authorization"] = "Bearer token" },
            await headers.ResolveAsync()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should resolve async header functions",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_resolve_async_header_functions()
    {
        var headers = Resolvable<Dictionary<string, string>>.From(
            (Func<Task<Dictionary<string, string>>>)(
                async () =>
                    await Task.FromResult(new Dictionary<string, string> { ["X-Custom"] = "value" })
            )
        );
        Assert.Equal(
            new Dictionary<string, string> { ["X-Custom"] = "value" },
            await headers.ResolveAsync()
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should resolve header promises", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_resolve_header_promises()
    {
        var headers = Resolvable<Dictionary<string, string>>.From(
            Task.FromResult(new Dictionary<string, string> { ["Accept"] = "application/json" })
        );
        Assert.Equal(
            new Dictionary<string, string> { ["Accept"] = "application/json" },
            await headers.ResolveAsync()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should call async header functions each time when resolved multiple times",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_call_async_header_functions_each_time_when_resolved_multiple_times()
    {
        var counter = 0;
        var headers = Resolvable<Dictionary<string, string>>.From(
            (Func<Task<Dictionary<string, string>>>)(
                async () =>
                {
                    await Task.Yield();
                    return new Dictionary<string, string>
                    {
                        ["X-Request-Number"] = (++counter).ToString(),
                    };
                }
            )
        );

        Assert.Equal(
            new Dictionary<string, string> { ["X-Request-Number"] = "1" },
            await headers.ResolveAsync()
        );
        Assert.Equal(
            new Dictionary<string, string> { ["X-Request-Number"] = "2" },
            await headers.ResolveAsync()
        );
        Assert.Equal(
            new Dictionary<string, string> { ["X-Request-Number"] = "3" },
            await headers.ResolveAsync()
        );
    }
}
