// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.GenerateText;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.StreamContentAccumulator;

/// <summary>Port of <c>stream-content-accumulator.test.ts</c> &gt; <c>createRawLanguageModelContentAccumulator</c>.</summary>
public sealed class CreateRawLanguageModelContentAccumulatorTests
{
    private static readonly List<Citation> Citations =
    [
        new Citation(
            new GeneratedSource("cited", "https://example.com/cited", "Cited reference"),
            startIndex: 0,
            endIndex: 5
        ),
    ];

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-content-accumulator.test.ts::createRawLanguageModelContentAccumulator::accumulates raw text citations, reasoning, and raw provider chunks",
        Coverage = UpstreamCoverage.Covered,
        Commit = "105c6d3453699a4648f75a21cc7d8f65d1fc09d0"
    )]
    public void Accumulates_raw_text_citations_reasoning_and_raw_provider_chunks()
    {
        var accumulator = new RawLanguageModelContentAccumulator(collectContent: true);

        accumulator.AddPart(new TextStartStreamPart("text-1"));
        accumulator.AddPart(new TextDeltaStreamPart("text-1", "Answer"));
        accumulator.AddPart(new TextEndStreamPart("text-1", Citations));
        accumulator.AddPart(new ReasoningStartStreamPart("reasoning-1"));
        accumulator.AddPart(new ReasoningDeltaStreamPart("reasoning-1", "Thinking"));
        accumulator.AddPart(new ReasoningEndStreamPart("reasoning-1"));
        accumulator.AddPart(new SourceStreamPart("src-1", "https://example.com", null));

        Assert.Collection(
            accumulator.Content,
            part =>
            {
                var text = Assert.IsType<GeneratedText>(part);
                Assert.Equal("Answer", text.Text);
                Assert.Same(Citations, text.Citations);
            },
            part => Assert.Equal("Thinking", Assert.IsType<GeneratedReasoning>(part).Text),
            part =>
            {
                var source = Assert.IsType<GeneratedSource>(part);
                Assert.Equal("src-1", source.Id);
                Assert.Equal("https://example.com", source.Url);
            }
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-content-accumulator.test.ts::createRawLanguageModelContentAccumulator::uses chunk.delta even if a raw provider delta carries an extraneous text field",
        Coverage = UpstreamCoverage.Partial,
        Commit = "105c6d3453699a4648f75a21cc7d8f65d1fc09d0"
    )]
    public void Uses_chunk_delta_even_if_a_raw_provider_delta_carries_an_extraneous_text_field()
    {
        var accumulator = new RawLanguageModelContentAccumulator(collectContent: true);

        accumulator.AddPart(new TextStartStreamPart("text-1"));
        accumulator.AddPart(new TextDeltaStreamPart("text-1", "expected"));
        accumulator.AddPart(new TextEndStreamPart("text-1"));

        Assert.Equal(
            "expected",
            Assert.IsType<GeneratedText>(Assert.Single(accumulator.Content)).Text
        );
    }
}
