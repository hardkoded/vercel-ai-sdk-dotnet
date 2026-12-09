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

/// <summary>Port of <c>cohere-transcription-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>models without language detection and the verbose response format</c>.</summary>
public sealed class DoGenerateModelsWithoutLanguageDetectionTests
{
    private const string Suite =
        "packages/cohere/src/transcription/cohere-transcription-model.test.ts::doGenerate > models without language detection and the verbose response format::";

    private const string LegacyModel = "cohere-transcribe-03-2026";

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
        Suite + "should require the language",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_require_the_language()
    {
        var handler = FixtureHandler("cohere-transcription");

        var error = await Assert.ThrowsAsync<InvalidArgumentError>(() =>
            TranscriptionModel(handler, LegacyModel).DoGenerateAsync(Call(), CancellationToken.None)
        );

        Assert.EndsWith(
            "providerOptions.cohere.language is required for cohere-transcribe-03-2026, which does not detect the language of the audio.",
            error.Message
        );
        Assert.Empty(handler.Calls);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should send the language without a response format",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_send_the_language_without_a_response_format()
    {
        var handler = FixtureHandler("cohere-transcription");

        var result = await TranscriptionModel(handler, LegacyModel)
            .DoGenerateAsync(
                Call(providerOptions: "{\"cohere\":{\"language\":\"en\"}}"),
                CancellationToken.None
            );

        AssertFields(handler.Calls[0], ("language", "en"), ("model", "cohere-transcribe-03-2026"));
        Assert.Contains("Galileo was an American robotic space", result.Text);
        Assert.Null(result.DurationInSeconds);
        Assert.Null(result.Language);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should warn that word timestamps are not supported",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_warn_that_word_timestamps_are_not_supported()
    {
        var handler = FixtureHandler("cohere-transcription");

        var result = await TranscriptionModel(handler, LegacyModel)
            .DoGenerateAsync(
                Call(
                    providerOptions: "{\"cohere\":{\"language\":\"en\"}}",
                    timestampGranularities: ["word"]
                ),
                CancellationToken.None
            );

        AssertFields(handler.Calls[0], ("language", "en"), ("model", "cohere-transcribe-03-2026"));
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("timestampGranularities", warning.Feature);
        Assert.Equal(
            "cohere-transcribe-03-2026 does not support word timestamps.",
            warning.Details
        );
    }
}
