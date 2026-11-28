// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using State = Vercel.AI.ProviderUtils.StreamingToolCallArgumentState;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.StreamingToolCallArgumentState;

/// <summary>Port of <c>streaming-tool-call-argument-state.test.ts</c> &gt; <c>startsWithStructuredValue</c>.</summary>
public sealed class StartsWithStructuredValueTests
{
    private const string Prefix =
        "packages/provider-utils/src/streaming-tool-call-argument-state.test.ts::startsWithStructuredValue::";

    [Theory]
    [InlineData("{}")]
    [InlineData("  {")]
    [InlineData("[]")]
    [InlineData("\n[")]
    [UpstreamTest(Prefix + "returns true for %j", Coverage = UpstreamCoverage.Covered)]
    public void Returns_true_for_value(string value)
    {
        Assert.True(State.StartsWithStructuredValue(value));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1")]
    [InlineData("\"value\"")]
    [UpstreamTest(Prefix + "returns false for %j", Coverage = UpstreamCoverage.Covered)]
    public void Returns_false_for_value(string? value)
    {
        Assert.False(State.StartsWithStructuredValue(value));
    }
}
