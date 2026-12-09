// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Tests.Upstream.Gateway.GatewaySpeechModelStream;

/// <summary>Port of <c>gateway-speech-model-stream.test.ts</c> &gt; <c>splitTextDelta</c>.</summary>
public sealed class SplitTextDeltaTests
{
    private const string Prefix =
        "packages/gateway/src/gateway-speech-model-stream.test.ts::splitTextDelta::";

    [Fact]
    [UpstreamTest(
        Prefix + "should return short deltas unchanged",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_return_short_deltas_unchanged()
    {
        Assert.Equal(
            new[] { "Hello" },
            Vercel.AI.Gateway.GatewaySpeechModel.SplitTextDelta("Hello")
        );
        Assert.Empty(Vercel.AI.Gateway.GatewaySpeechModel.SplitTextDelta(string.Empty));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not split a surrogate pair at a piece boundary",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_not_split_a_surrogate_pair_at_a_piece_boundary()
    {
        var delta = new string('a', 8 * 1024 - 1) + "👋b";

        var pieces = Vercel.AI.Gateway.GatewaySpeechModel.SplitTextDelta(delta);

        Assert.Equal(delta, string.Concat(pieces));
        Assert.EndsWith("a", pieces[0]);
        Assert.StartsWith("👋", pieces[1]);
    }
}
