// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using static Vercel.AI.Tests.Upstream.ProviderUtils.StreamingToolCallTracker.Collector;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.StreamingToolCallTracker;

/// <summary>Port of <c>streaming-tool-call-tracker.test.ts</c> &gt; <c>StreamingToolCallTracker</c> &gt; <c>generateId</c>.</summary>
public sealed class GenerateIdTests
{
    private const string Prefix =
        "packages/provider-utils/src/streaming-tool-call-tracker.test.ts::StreamingToolCallTracker > generateId::";

    [Fact]
    [UpstreamTest(
        Prefix + "should use custom generateId for tool call IDs when id is missing in fallback",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_custom_generateid_for_tool_call_ids_when_id_is_missing_in_fallback()
    {
        var collector = new Collector(generateId: () => "custom-id");

        // Start a tool call
        collector.ProcessDelta(D(0, "call_1", "fn", "{\"key\": \"val"));

        collector.Parts.Clear();

        // Flush to finalize
        collector.Flush();

        // The toolCallId should use the original id since it's present
        var toolCallEvent = Assert.Single(collector.ToolCalls());
        Assert.Equal("call_1", toolCallEvent.Id);
    }
}
