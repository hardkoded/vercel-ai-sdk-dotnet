// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.ToTextStream;

/// <summary>Port of <c>to-text-stream.test.ts</c> &gt; <c>toTextStream</c>.</summary>
public sealed class ToTextStreamTests
{
    private const string Prefix =
        "packages/ai/src/text-stream/to-text-stream.test.ts::toTextStream::";
    private const string Commit = "c3e7b1f5833d72e39493e5acd38c077b9a153af2";

    [Fact]
    [UpstreamTest(
        Prefix + "keeps only text deltas",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keeps_only_text_deltas()
    {
        var chunks = await Convert([
            new StartPart(),
            new TextStartPart("t1"),
            new TextDeltaPart("t1", "Hello"),
            new TextDeltaPart("t1", ", world!"),
            new TextEndPart("t1"),
        ]);

        Assert.Equal(["Hello", ", world!"], chunks);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "skips replayed surviving text deltas after reset-step",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Skips_replayed_surviving_text_deltas_after_reset_step()
    {
        var chunks = await Convert([
            new StartPart(),
            new StartStepPart(),
            new TextStartPart("kept"),
            new TextDeltaPart("kept", "Kept"),
            new TextEndPart("kept"),
            new TextStartPart("cut"),
            new TextDeltaPart("cut", "Cut off"),
            new ResetStepPart(),
            new TextStartPart("kept"),
            new TextDeltaPart("kept", "Kept"),
            new TextEndPart("kept"),
            new TextStartPart("retry"),
            new TextDeltaPart("retry", " Retried"),
            new TextEndPart("retry"),
        ]);

        Assert.Equal(["Kept", "Cut off", " Retried"], chunks);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves fresh retry text when the retry reuses the same text part ID",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Preserves_fresh_retry_text_when_the_retry_reuses_the_same_text_part_ID()
    {
        var chunks = await Convert([
            new StartPart(),
            new StartStepPart(),
            new TextStartPart("0"),
            new TextDeltaPart("0", "Failed attempt"),
            new ResetStepPart(),
            new TextStartPart("0"),
            new TextDeltaPart("0", "OK"),
            new TextEndPart("0"),
        ]);

        Assert.Equal(["Failed attempt", "OK"], chunks);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "flushes buffered prefix when a reused-ID retry diverges after matching initial characters",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Flushes_buffered_prefix_when_a_reused_ID_retry_diverges_after_matching_initial_characters()
    {
        var chunks = await Convert([
            new StartPart(),
            new StartStepPart(),
            new TextStartPart("0"),
            new TextDeltaPart("0", "Failed"),
            new ResetStepPart(),
            new TextStartPart("0"),
            new TextDeltaPart("0", "F"),
            new TextDeltaPart("0", "ine"),
            new TextEndPart("0"),
        ]);

        Assert.Equal(["Failed", "F", "ine"], chunks);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves same-length fresh retry text with different content when ID is reused",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Preserves_same_length_fresh_retry_text_with_different_content_when_ID_is_reused()
    {
        var chunks = await Convert([
            new StartPart(),
            new StartStepPart(),
            new TextStartPart("0"),
            new TextDeltaPart("0", "Fail"),
            new ResetStepPart(),
            new TextStartPart("0"),
            new TextDeltaPart("0", "Pass"),
            new TextEndPart("0"),
        ]);

        Assert.Equal(["Fail", "Pass"], chunks);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "flushes buffered prefix on text-end when a reused-ID retry is a strict prefix of the failed text",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Flushes_buffered_prefix_on_text_end_when_a_reused_ID_retry_is_a_strict_prefix_of_the_failed_text()
    {
        var chunks = await Convert([
            new StartPart(),
            new StartStepPart(),
            new TextStartPart("0"),
            new TextDeltaPart("0", "Failed"),
            new ResetStepPart(),
            new TextStartPart("0"),
            new TextDeltaPart("0", "Fail"),
            new TextEndPart("0"),
        ]);

        Assert.Equal(["Failed", "Fail"], chunks);
    }

    // Upstream passes a stream. The port also takes the async sequence that StreamTextResult.Stream() returns.
    private static async Task<IReadOnlyList<string>> Convert(TextStreamPart[] parts)
    {
        var chunks = await TextStreams
            .ToTextStream(ReadableStream<TextStreamPart>.FromArray(parts))
            .ToArrayAsync();
        var fromSequence = await TextStreams
            .ToTextStream(
                new AsyncIterableStream<TextStreamPart>(
                    ReadableStream<TextStreamPart>.FromArray(parts)
                )
            )
            .ToArrayAsync();
        Assert.Equal(chunks, fromSequence);
        return chunks;
    }
}
