// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Util;
using UtilTextPart = Vercel.AI.Util.TextStreamPart;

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
            new("start"),
            new("text-start", "t1"),
            new("text-delta", "t1", "Hello"),
            new("text-delta", "t1", ", world!"),
            new("text-end", "t1"),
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
            new("start"),
            new("start-step"),
            new("text-start", "kept"),
            new("text-delta", "kept", "Kept"),
            new("text-end", "kept"),
            new("text-start", "cut"),
            new("text-delta", "cut", "Cut off"),
            new("reset-step"),
            new("text-start", "kept"),
            new("text-delta", "kept", "Kept"),
            new("text-end", "kept"),
            new("text-start", "retry"),
            new("text-delta", "retry", " Retried"),
            new("text-end", "retry"),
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
            new("start"),
            new("start-step"),
            new("text-start", "0"),
            new("text-delta", "0", "Failed attempt"),
            new("reset-step"),
            new("text-start", "0"),
            new("text-delta", "0", "OK"),
            new("text-end", "0"),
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
            new("start"),
            new("start-step"),
            new("text-start", "0"),
            new("text-delta", "0", "Failed"),
            new("reset-step"),
            new("text-start", "0"),
            new("text-delta", "0", "F"),
            new("text-delta", "0", "ine"),
            new("text-end", "0"),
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
            new("start"),
            new("start-step"),
            new("text-start", "0"),
            new("text-delta", "0", "Fail"),
            new("reset-step"),
            new("text-start", "0"),
            new("text-delta", "0", "Pass"),
            new("text-end", "0"),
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
            new("start"),
            new("start-step"),
            new("text-start", "0"),
            new("text-delta", "0", "Failed"),
            new("reset-step"),
            new("text-start", "0"),
            new("text-delta", "0", "Fail"),
            new("text-end", "0"),
        ]);

        Assert.Equal(["Failed", "Fail"], chunks);
    }

    private static async Task<IReadOnlyList<string>> Convert(UtilTextPart[] parts) =>
        await TextStreams
            .ToTextStream(ReadableStream<UtilTextPart>.FromArray(parts))
            .ToArrayAsync();
}
