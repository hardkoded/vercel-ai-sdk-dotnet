// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using static Vercel.AI.Tests.Upstream.ProviderUtils.StreamingToolCallTracker.Collector;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.StreamingToolCallTracker;

/// <summary>Port of <c>streaming-tool-call-tracker.test.ts</c> &gt; <c>StreamingToolCallTracker</c> &gt; <c>metadata</c>.</summary>
public sealed class MetadataTests
{
    private const string Prefix =
        "packages/provider-utils/src/streaming-tool-call-tracker.test.ts::StreamingToolCallTracker > metadata::";

    [Fact]
    [UpstreamTest(
        Prefix + "should extract and include provider metadata in tool-call events",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_extract_and_include_provider_metadata_in_tool_call_events()
    {
        var collector = new Collector(
            extractMetadata: delta =>
            {
                if (
                    delta.Raw is { } rawDelta
                    && rawDelta.TryGetProperty("extra_content", out var extra)
                    && extra.TryGetProperty("google", out var google)
                    && google.TryGetProperty("thought_signature", out var sig)
                    && sig.ValueKind == JsonValueKind.String
                    && sig.GetString() is { Length: > 0 } signature
                )
                {
                    return JsonSerializer.SerializeToElement(new { thoughtSignature = signature });
                }

                return null;
            },
            buildToolCallProviderMetadata: metadata =>
            {
                if (
                    metadata is { } value
                    && value.TryGetProperty("thoughtSignature", out var signature)
                    && signature.GetString() is { Length: > 0 } text
                )
                {
                    return JsonSerializer.SerializeToElement(
                        new { google = new { thoughtSignature = text } }
                    );
                }

                return null;
            }
        );

        using var raw = JsonDocument.Parse(
            """{"index":0,"id":"call_1","type":"function","function":{"name":"fn","arguments":"{}"},"extra_content":{"google":{"thought_signature":"sig123"}}}"""
        );
        collector.ProcessDelta(D(0, "call_1", "fn", "{}", "function", raw.RootElement.Clone()));

        collector.Flush();

        var toolCallEvent = Assert.Single(collector.ToolCalls());
        Assert.Equal(
            Call("call_1", "fn", "{}") with
            {
                ProviderMetadata = """{"google":{"thoughtSignature":"sig123"}}""",
            },
            toolCallEvent
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include provider metadata for unfinished tool calls finalized in flush",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_include_provider_metadata_for_unfinished_tool_calls_finalized_in_flush()
    {
        var collector = new Collector(
            extractMetadata: _ =>
                JsonSerializer.SerializeToElement(new { custom = new { key = "value" } }),
            buildToolCallProviderMetadata: metadata =>
                metadata is { } value
                    ? JsonSerializer.SerializeToElement(new { provider = value })
                    : null
        );

        collector.ProcessDelta(D(0, "call_1", "fn", "{\"incomplete"));

        collector.Parts.Clear();

        collector.Flush();

        var toolCallEvent = Assert.Single(collector.ToolCalls());
        Assert.Equal(
            Call("call_1", "fn", "{\"incomplete") with
            {
                ProviderMetadata = """{"provider":{"custom":{"key":"value"}}}""",
            },
            toolCallEvent
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should not include providerMetadata when buildToolCallProviderMetadata returns undefined",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_not_include_providermetadata_when_buildtoolcallprovidermetadata_returns_undefined()
    {
        var collector = new Collector(
            extractMetadata: _ => null,
            buildToolCallProviderMetadata: _ => null
        );

        collector.ProcessDelta(D(0, "call_1", "fn", "{}"));

        collector.Flush();

        var toolCallEvent = Assert.Single(collector.ToolCalls());
        Assert.Equal(Call("call_1", "fn", "{}"), toolCallEvent);
        Assert.Null(toolCallEvent.ProviderMetadata);
    }
}
