// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using static Vercel.AI.Tests.Upstream.ProviderUtils.StreamingToolCallTracker.Collector;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.StreamingToolCallTracker;

/// <summary>Port of <c>streaming-tool-call-tracker.test.ts</c> &gt; <c>StreamingToolCallTracker</c> &gt; <c>flush</c>.</summary>
public sealed class FlushTests
{
    private const string Prefix =
        "packages/provider-utils/src/streaming-tool-call-tracker.test.ts::StreamingToolCallTracker > flush::";

    [Fact]
    [UpstreamTest(
        Prefix + "should finalize unfinished tool calls on flush",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_finalize_unfinished_tool_calls_on_flush()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "fn", "{\"key\": \"val"));

        collector.Parts.Clear();

        // Flush should finalize
        collector.Flush();

        Assert.Equal(
            new[] {
                new Part("tool-input-end", "call_1"),
                Call("call_1", "fn", "{\"key\": \"val"),
            },
            collector.Parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not re-finalize already finished tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_not_re_finalize_already_finished_tool_calls()
    {
        var collector = new Collector();
        collector.ProcessDelta(D(0, "call_1", "fn", "{}"));

        // First flush finalizes the tool call
        collector.Flush();

        collector.Parts.Clear();

        collector.Flush();

        // No events should be emitted since tool call was already finished
        Assert.Empty(collector.Parts);
    }
}
