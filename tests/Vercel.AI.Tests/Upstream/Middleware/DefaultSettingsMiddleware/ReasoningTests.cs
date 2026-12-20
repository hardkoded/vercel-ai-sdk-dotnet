// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using static Vercel.AI.Tests.Upstream.Middleware.DefaultSettingsMiddleware.Support;

namespace Vercel.AI.Tests.Upstream.Middleware.DefaultSettingsMiddleware;

/// <summary>Port of <c>default-settings-middleware.test.ts</c> &gt; <c>defaultSettingsMiddleware &gt; reasoning</c>.</summary>
public sealed class ReasoningTests
{
    private const string Id = FileId + "reasoning::";

    [Fact]
    [UpstreamTest(
        Id + "should apply default reasoning when omitted from params",
        Coverage = UpstreamCoverage.Covered,
        Commit = "94bffe07b2a3de442ad262d1e245940f1172fe86"
    )]
    public async Task Should_apply_default_reasoning_when_omitted_from_params()
    {
        var parameters = Params();
        parameters.Reasoning = null;

        var result = await Transform(new() { Reasoning = "medium" }, parameters);

        Assert.Equal("medium", result.Reasoning);
    }

    [Fact]
    [UpstreamTest(
        Id + "should use default reasoning when param reasoning is undefined",
        Coverage = UpstreamCoverage.Covered,
        Commit = "94bffe07b2a3de442ad262d1e245940f1172fe86"
    )]
    public async Task Should_use_default_reasoning_when_param_reasoning_is_undefined()
    {
        var parameters = Params();
        parameters.Reasoning = null;

        var result = await Transform(new() { Reasoning = "medium" }, parameters);

        Assert.Equal("medium", result.Reasoning);
    }

    [Fact]
    [UpstreamTest(
        Id + "should prioritize param reasoning over default",
        Coverage = UpstreamCoverage.Covered,
        Commit = "94bffe07b2a3de442ad262d1e245940f1172fe86"
    )]
    public async Task Should_prioritize_param_reasoning_over_default()
    {
        var parameters = Params();
        parameters.Reasoning = "low";

        var result = await Transform(new() { Reasoning = "medium" }, parameters);

        Assert.Equal("low", result.Reasoning);
    }

    [Fact]
    [UpstreamTest(
        Id + "should prioritize provider-default param reasoning over default",
        Coverage = UpstreamCoverage.Covered,
        Commit = "94bffe07b2a3de442ad262d1e245940f1172fe86"
    )]
    public async Task Should_prioritize_provider_default_param_reasoning_over_default()
    {
        var parameters = Params();
        parameters.Reasoning = "provider-default";

        var result = await Transform(new() { Reasoning = "medium" }, parameters);

        Assert.Equal("provider-default", result.Reasoning);
    }
}
