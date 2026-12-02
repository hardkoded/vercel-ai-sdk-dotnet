// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.Resolve;

/// <summary>Port of <c>resolve.test.ts</c> &gt; <c>resolve</c>.</summary>
public sealed class ResolveTests
{
    private const string Prefix = "packages/provider-utils/src/resolve.test.ts::resolve::";

    [Fact]
    [UpstreamTest(Prefix + "should resolve raw values", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_resolve_raw_values()
    {
        var value = Resolvable<int>.From(42);
        Assert.Equal(42, await value.ResolveAsync());
    }

    [Fact]
    [UpstreamTest(Prefix + "should resolve raw objects", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_resolve_raw_objects()
    {
        var value = Resolvable<Dictionary<string, string>>.From(
            new Dictionary<string, string> { ["foo"] = "bar" }
        );
        Assert.Equal(
            new Dictionary<string, string> { ["foo"] = "bar" },
            await value.ResolveAsync()
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should resolve promises", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_resolve_promises()
    {
        var value = Resolvable<string>.From(Task.FromResult("hello"));
        Assert.Equal("hello", await value.ResolveAsync());
    }

    [Fact]
    [UpstreamTest(Prefix + "should resolve rejected promises", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_resolve_rejected_promises()
    {
        var value = Resolvable<string>.From(
            Task.FromException<string>(new InvalidOperationException("test error"))
        );
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => value.ResolveAsync());
        Assert.Contains("test error", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should resolve synchronous functions",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_resolve_synchronous_functions()
    {
        var value = Resolvable<int>.From(() => 42);
        Assert.Equal(42, await value.ResolveAsync());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should resolve synchronous functions returning objects",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_resolve_synchronous_functions_returning_objects()
    {
        var value = Resolvable<Dictionary<string, string>>.From(
            (Func<Dictionary<string, string>>)(
                () => new Dictionary<string, string> { ["foo"] = "bar" }
            )
        );
        Assert.Equal(
            new Dictionary<string, string> { ["foo"] = "bar" },
            await value.ResolveAsync()
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should resolve async functions", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_resolve_async_functions()
    {
        var value = Resolvable<string>.From(
            (Func<Task<string>>)(async () => await Task.FromResult("hello"))
        );
        Assert.Equal("hello", await value.ResolveAsync());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should resolve async functions returning promises",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_resolve_async_functions_returning_promises()
    {
        var value = Resolvable<int>.From((Func<Task<int>>)(() => Task.FromResult(42)));
        Assert.Equal(42, await value.ResolveAsync());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle async function rejections",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_async_function_rejections()
    {
        var value = Resolvable<string>.From(
            (Func<Task<string>>)(
                async () =>
                {
                    await Task.Yield();
                    throw new InvalidOperationException("async error");
                }
            )
        );
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => value.ResolveAsync());
        Assert.Contains("async error", error.Message);
    }

    [Fact]
    [UpstreamTest(Prefix + "should handle null", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_handle_null()
    {
        var value = Resolvable<string>.From((string?)null);
        Assert.Null(await value.ResolveAsync());
    }

    [Fact]
    [UpstreamTest(Prefix + "should handle undefined", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_handle_undefined()
    {
        // C# has no undefined; a missing value is null, as in "should handle null".
        var value = Resolvable<string>.From((string?)null);
        Assert.Null(await value.ResolveAsync());
    }

    [Fact]
    [UpstreamTest(Prefix + "should resolve nested objects", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_resolve_nested_objects()
    {
        var value = Resolvable<Dictionary<string, Dictionary<string, int>>>.From(
            new Dictionary<string, Dictionary<string, int>>
            {
                ["nested"] = new() { ["value"] = 42 },
            }
        );
        var result = await value.ResolveAsync();
        Assert.Equal(42, result["nested"]["value"]);
    }

    [Fact]
    [UpstreamTest(Prefix + "should maintain type information", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_maintain_type_information()
    {
        var userPromise = Resolvable<User>.From(Task.FromResult(new User(1, "Test User")));
        var result = await userPromise.ResolveAsync();
        Assert.Equal(1, result.Id);
        Assert.Equal("Test User", result.Name);
    }

    private sealed record User(int Id, string Name);
}
