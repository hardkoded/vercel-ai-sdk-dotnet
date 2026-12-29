// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.GenerateText;
using Vercel.AI.Provider;
using Accumulator = Vercel.AI.GenerateText.StreamContentAccumulator;

namespace Vercel.AI.Tests.StreamContentAccumulator;

/// <summary>Port of <c>stream-content-accumulator.test.ts</c> &gt; <c>createStreamContentAccumulator</c>.</summary>
public sealed class CreateStreamContentAccumulatorTests
{
    private static readonly List<Citation> Citations =
    [
        new Citation(
            new GeneratedSource("cited", "https://example.com/cited", "Cited reference"),
            startIndex: 0,
            endIndex: 5
        ),
    ];

    private static JsonElement Metadata(string json) =>
        JsonDocument.Parse(json).RootElement.Clone();

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-content-accumulator.test.ts::createStreamContentAccumulator::accumulates text with citations and providerMetadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = "105c6d3453699a4648f75a21cc7d8f65d1fc09d0"
    )]
    public void Accumulates_text_with_citations_and_providerMetadata()
    {
        var accumulator = new Accumulator(collectContent: true);

        Assert.Null(accumulator.AddPart(new TextStartPart("text-1")));
        Assert.Null(accumulator.AddPart(new TextDeltaPart("text-1", "Hello ")));
        Assert.Null(
            accumulator.AddPart(
                new TextDeltaPart("text-1", "world", Metadata("{\"test\":{\"step\":1}}"))
            )
        );
        Assert.Null(
            accumulator.AddPart(
                new TextEndPart("text-1", Citations, Metadata("{\"test\":{\"step\":2}}"))
            )
        );

        var text = Assert.IsType<GeneratedText>(Assert.Single(accumulator.Content));
        Assert.Equal("Hello world", text.Text);
        Assert.Same(Citations, text.Citations);
        Assert.Equal("{\"test\":{\"step\":2}}", text.ProviderMetadata!.Value.GetRawText());
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-content-accumulator.test.ts::createStreamContentAccumulator::upserts orphan text-end with citations when strictPartLifecycle is false",
        Coverage = UpstreamCoverage.Covered,
        Commit = "105c6d3453699a4648f75a21cc7d8f65d1fc09d0"
    )]
    public void Upserts_orphan_text_end_with_citations_when_strictPartLifecycle_is_false()
    {
        var accumulator = new Accumulator(collectContent: true, strictPartLifecycle: false);

        Assert.Null(accumulator.AddPart(new TextEndPart("orphan", Citations)));

        var text = Assert.IsType<GeneratedText>(Assert.Single(accumulator.Content));
        Assert.Equal("", text.Text);
        Assert.Same(Citations, text.Citations);
        Assert.Null(text.ProviderMetadata);
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-content-accumulator.test.ts::createStreamContentAccumulator::returns lifecycle errors when strictPartLifecycle is true",
        Coverage = UpstreamCoverage.Covered,
        Commit = "105c6d3453699a4648f75a21cc7d8f65d1fc09d0"
    )]
    public void Returns_lifecycle_errors_when_strictPartLifecycle_is_true()
    {
        var accumulator = new Accumulator(collectContent: true, strictPartLifecycle: true);

        Assert.Equal(
            "text part missing-text not found",
            accumulator.AddPart(new TextDeltaPart("missing-text", "hi"))
        );
        Assert.Equal(
            "text part missing-text not found",
            accumulator.AddPart(new TextEndPart("missing-text", Citations))
        );
        Assert.Equal(
            "reasoning part missing-reasoning not found",
            accumulator.AddPart(new ReasoningDeltaPart("missing-reasoning", "hmm"))
        );
        Assert.Equal(
            "reasoning part missing-reasoning not found",
            accumulator.AddPart(new ReasoningEndPart("missing-reasoning"))
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-content-accumulator.test.ts::createStreamContentAccumulator::still validates strict lifecycle without retaining content when collectContent is false",
        Coverage = UpstreamCoverage.Covered,
        Commit = "105c6d3453699a4648f75a21cc7d8f65d1fc09d0"
    )]
    public void Still_validates_strict_lifecycle_without_retaining_content_when_collectContent_is_false()
    {
        var accumulator = new Accumulator(collectContent: false, strictPartLifecycle: true);

        Assert.Null(accumulator.AddPart(new TextStartPart("text-1")));
        Assert.Null(accumulator.AddPart(new TextDeltaPart("text-1", "hello")));
        Assert.Null(accumulator.AddPart(new TextEndPart("text-1", Citations)));
        Assert.Equal(
            "text part text-1 not found",
            accumulator.AddPart(new TextDeltaPart("text-1", "after"))
        );

        Assert.Empty(accumulator.Content);
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-content-accumulator.test.ts::createStreamContentAccumulator::respects includePreliminaryToolResults",
        Coverage = UpstreamCoverage.Covered,
        Commit = "105c6d3453699a4648f75a21cc7d8f65d1fc09d0"
    )]
    public void Respects_includePreliminaryToolResults()
    {
        var toolResult = new ToolResultPart(
            new ExecutedTool("call-1", "search", "{\"status\":\"loading\"}", false)
            {
                InputJson = "{\"q\":\"ai\"}",
                Preliminary = true,
                Dynamic = true,
            }
        );

        var excluded = new Accumulator(collectContent: true, includePreliminaryToolResults: false);
        excluded.AddPart(toolResult);
        Assert.Empty(excluded.Content);

        var included = new Accumulator(collectContent: true, includePreliminaryToolResults: true);
        included.AddPart(toolResult);
        var content = Assert.IsType<GeneratedToolResult>(Assert.Single(included.Content));
        Assert.Equal("call-1", content.ToolCallId);
        Assert.Equal("search", content.ToolName);
        Assert.Equal("{\"status\":\"loading\"}", content.ResultJson);
        Assert.Equal("{\"q\":\"ai\"}", content.InputJson);
        Assert.True(content.Preliminary);
        Assert.True(content.Dynamic);
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-content-accumulator.test.ts::createStreamContentAccumulator::replaces the content array on reset without mutating previous snapshots",
        Coverage = UpstreamCoverage.Covered,
        Commit = "105c6d3453699a4648f75a21cc7d8f65d1fc09d0"
    )]
    public void Replaces_the_content_array_on_reset_without_mutating_previous_snapshots()
    {
        var accumulator = new Accumulator(collectContent: true);
        var file = new GeneratedFile([1, 2, 3], "application/octet-stream");

        accumulator.AddPart(new FilePart(file));
        var firstContent = accumulator.Content;

        accumulator.Reset();
        accumulator.AddPart(new TextStartPart("1"));
        accumulator.AddPart(new TextDeltaPart("1", "next"));
        accumulator.AddPart(new TextEndPart("1"));

        var first = Assert.IsType<GeneratedFileContent>(Assert.Single(firstContent));
        Assert.Same(file, first.File);
        Assert.Null(first.ProviderMetadata);
        var next = Assert.IsType<GeneratedText>(Assert.Single(accumulator.Content));
        Assert.Equal("next", next.Text);
    }
}
