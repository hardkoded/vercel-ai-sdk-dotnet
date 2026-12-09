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

/// <summary>Port of <c>cohere-transcription-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>model IDs that are not in the catalog</c>.</summary>
public sealed class DoGenerateModelIdsNotInCatalogTests
{
    private const string Suite =
        "packages/cohere/src/transcription/cohere-transcription-model.test.ts::doGenerate > model IDs that are not in the catalog::";

    private const string CustomModel = "custom-transcription-model";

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
        Suite + "should detect the language without requesting a response format",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_detect_the_language_without_requesting_a_response_format()
    {
        var handler = FixtureHandler("cohere-transcription");

        var result = await TranscriptionModel(handler, CustomModel)
            .DoGenerateAsync(Call(), CancellationToken.None);

        AssertFields(
            handler.Calls[0],
            ("language", "auto"),
            ("model", "custom-transcription-model")
        );
        Assert.Null(result.DurationInSeconds);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should request the verbose response format for word timestamps",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_request_the_verbose_response_format_for_word_timestamps()
    {
        var handler = FixtureHandler("cohere-transcription-word-timestamps");

        var result = await TranscriptionModel(handler, CustomModel)
            .DoGenerateAsync(Call(timestampGranularities: ["word"]), CancellationToken.None);

        AssertFields(
            handler.Calls[0],
            ("language", "auto"),
            ("model", "custom-transcription-model"),
            ("response_format", "verbose_json"),
            ("timestamp_granularities[]", "word")
        );
        Assert.Equal(84, result.Words!.Count);
        Assert.Empty(result.Warnings);
    }
}
