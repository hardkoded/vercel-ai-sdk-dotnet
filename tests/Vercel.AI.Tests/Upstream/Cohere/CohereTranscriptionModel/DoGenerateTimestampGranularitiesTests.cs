// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Cohere;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.Cohere.CohereTestSupport;
using static Vercel.AI.Tests.Upstream.Cohere.CohereTranscriptionModel.CohereTranscriptionTestSupport;

namespace Vercel.AI.Tests.Upstream.Cohere.CohereTranscriptionModel;

/// <summary>Port of <c>cohere-transcription-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>timestamp granularities</c>.</summary>
public sealed class DoGenerateTimestampGranularitiesTests
{
    private const string Suite =
        "packages/cohere/src/transcription/cohere-transcription-model.test.ts::doGenerate > timestamp granularities::";

    private static void AssertFields(
        ParityCall call,
        params (string Name, string Value)[] expected
    ) =>
        Assert.Equal(
            expected.OrderBy(pair => pair.Name, StringComparer.Ordinal).ToList(),
            Fields(call)
                .OrderBy(pair => pair.Key, StringComparer.Ordinal)
                .Select(pair => (pair.Key, pair.Value))
                .ToList()
        );

    [Fact]
    [UpstreamTest(
        Suite + "should request and return word timestamps",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_request_and_return_word_timestamps()
    {
        var handler = FixtureHandler("cohere-transcription-word-timestamps");

        var result = await TranscriptionModel(handler)
            .DoGenerateAsync(Call(timestampGranularities: ["word"]), CancellationToken.None);

        AssertFields(
            handler.Calls[0],
            ("language", "auto"),
            ("model", "cohere-transcribe-2.0"),
            ("response_format", "verbose_json"),
            ("timestamp_granularities[]", "word")
        );
        Assert.Equal(84, result.Words!.Count);
        Assert.Equal(
            new[] { ("Galileo", 0.16, 0.72), ("was", 0.72, 0.88), ("an", 0.88, 0.96) },
            result.Words.Take(3).Select(word => (word.Text, word.StartSecond, word.EndSecond))
        );
        Assert.Empty(result.Segments);
        Assert.Equal(36.7125, result.DurationInSeconds);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should warn that segment timestamps are not supported",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_warn_that_segment_timestamps_are_not_supported()
    {
        var handler = FixtureHandler("cohere-transcription-word-timestamps");

        var result = await TranscriptionModel(handler)
            .DoGenerateAsync(
                Call(timestampGranularities: ["word", "segment"]),
                CancellationToken.None
            );

        Assert.Equal("word", Fields(handler.Calls[0])["timestamp_granularities[]"]);
        Assert.Equal(84, result.Words!.Count);
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("timestampGranularities", warning.Feature);
        Assert.Equal("Cohere transcription does not provide segment timestamps.", warning.Details);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should not request timestamps for an empty list",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_not_request_timestamps_for_an_empty_list()
    {
        var handler = FixtureHandler("cohere-transcription-verbose");

        var result = await TranscriptionModel(handler)
            .DoGenerateAsync(Call(timestampGranularities: []), CancellationToken.None);

        Assert.DoesNotContain("timestamp_granularities[]", Fields(handler.Calls[0]).Keys);
        Assert.Empty(result.Warnings);
    }
}
