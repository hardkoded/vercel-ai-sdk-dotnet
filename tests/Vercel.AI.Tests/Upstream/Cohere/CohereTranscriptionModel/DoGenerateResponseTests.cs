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

/// <summary>Port of <c>cohere-transcription-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>response</c>.</summary>
public sealed class DoGenerateResponseTests
{
    private const string Suite =
        "packages/cohere/src/transcription/cohere-transcription-model.test.ts::doGenerate > response::";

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
        Suite + "should return the text and the duration",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_return_the_text_and_the_duration()
    {
        var handler = FixtureHandler("cohere-transcription-verbose");

        var result = await TranscriptionModel(handler)
            .DoGenerateAsync(Call(), CancellationToken.None);

        Assert.Equal(
            "Galileo was an American robotic space program that studied the planet Jupiter and its moons, as well as several other solar system bodies. Named after the Italian astronomer Galileo Galilei, the Galileo spacecraft consisted of an orbiter and an atmospheric entry probe. It was delivered into Earth orbit on October 18, 1989, by Space Shuttle Atlantis on the STS-34 mission, and arrived at Jupiter on December 7, 1995, after gravity assist flybys of Venus and Earth. And became the first spacecraft to orbit Jupiter.",
            result.Text
        );
        Assert.Equal(36.7125, result.DurationInSeconds);
        Assert.Empty(result.Segments);
        Assert.Empty(result.Warnings);
        Assert.Null(result.Words);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should not report \"auto\" as the language",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_not_report_auto_as_the_language()
    {
        var handler = FixtureHandler("cohere-transcription-verbose");

        var result = await TranscriptionModel(handler)
            .DoGenerateAsync(Call(), CancellationToken.None);

        Assert.Null(result.Language);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should return the requested language",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_return_the_requested_language()
    {
        var handler = FixtureHandler("cohere-transcription-language");

        var result = await TranscriptionModel(handler)
            .DoGenerateAsync(
                Call(providerOptions: "{\"cohere\":{\"language\":\"en\"}}"),
                CancellationToken.None
            );

        Assert.Equal("en", result.Language);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should return response metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_return_response_metadata()
    {
        var handler = FixtureHandler("cohere-transcription", ("x-debug-trace-id", "test-trace-id"));
        var testDate = DateTimeOffset.UnixEpoch;
        var model = new Vercel.AI.Cohere.CohereTranscriptionModel(
            CohereProviderFor(handler),
            "cohere-transcribe-2.0",
            () => testDate
        );

        var result = await model.DoGenerateAsync(Call(), CancellationToken.None);

        Assert.Equal("test-trace-id", result.Response.Headers!["x-debug-trace-id"]);
        Assert.Equal("application/json", result.Response.Headers["content-type"]);
        Assert.Equal("cohere-transcribe-2.0", result.Response.ModelId);
        Assert.Equal(testDate.UtcDateTime, result.Response.Timestamp);
        JsonAssert.Equal(
            Json(result.Response.Body!.Value.GetRawText()),
            "{\"text\":\"Galileo was an American robotic space program that studied the planet Jupiter and its moons, as well as several other solar system bodies. Named after the Italian astronomer Galileo Galilei, the Galileo spacecraft consisted of an orbiter and an atmospheric entry probe. It was delivered into Earth orbit on October 18, 1989, by Space Shuttle Atlantis on the STS-34 mission, and arrived at Jupiter on December 7, 1995, after gravity assist flybys of Venus and Earth. And became the first spacecraft to orbit Jupiter.\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should throw an API call error with the message from Cohere",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_throw_an_API_call_error_with_the_message_from_Cohere()
    {
        const string message =
            "invalid request: invalid value for 'file': unsupported file extension, supported file types are: flac, mp3, mpeg, mpga, ogg, wav (got: webm)";
        var handler = new ParityHandler(_ =>
        {
            var response = ParityHandler.Json(
                "{\"id\":\"9aae3b0e-5f82-465e-a1ba-3730088ab907\",\"message\":\"" + message + "\"}"
            );
            response.StatusCode = System.Net.HttpStatusCode.BadRequest;
            return response;
        });

        var error = await Assert.ThrowsAsync<ApiException>(() =>
            TranscriptionModel(handler)
                .DoGenerateAsync(Call(mediaType: "audio/webm"), CancellationToken.None)
        );

        Assert.Equal(400, error.StatusCode);
        Assert.Equal(message, error.Message);
    }
}
