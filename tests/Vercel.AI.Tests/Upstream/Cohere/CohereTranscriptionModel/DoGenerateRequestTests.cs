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

/// <summary>Port of <c>cohere-transcription-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>request</c>.</summary>
public sealed class DoGenerateRequestTests
{
    private const string Suite =
        "packages/cohere/src/transcription/cohere-transcription-model.test.ts::doGenerate > request::";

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
        Suite + "should detect the language and request the verbose response format by default",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_detect_the_language_and_request_the_verbose_response_format_by_default()
    {
        var handler = FixtureHandler("cohere-transcription-verbose");

        await TranscriptionModel(handler).DoGenerateAsync(Call(), CancellationToken.None);

        AssertFields(
            handler.Calls[0],
            ("language", "auto"),
            ("model", "cohere-transcribe-2.0"),
            ("response_format", "verbose_json")
        );
        var file = Multipart(handler.Calls[0]).Single(part => part.Name == "file");
        Assert.Equal("audio.mp3", file.FileName);
        Assert.Equal("audio/mpeg", file.ContentType);
        Assert.Equal(AudioData, file.Body);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should send the file as the final multipart field",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_send_the_file_as_the_final_multipart_field()
    {
        var handler = FixtureHandler("cohere-transcription-word-timestamps");

        await TranscriptionModel(handler)
            .DoGenerateAsync(
                Call(
                    providerOptions: "{\"cohere\":{\"language\":\"en\",\"temperature\":0.2,\"transcriptMode\":\"clean\"}}",
                    timestampGranularities: ["word"]
                ),
                CancellationToken.None
            );

        Assert.Equal(
            new[]
            {
                "model",
                "language",
                "temperature",
                "transcript_mode",
                "response_format",
                "timestamp_granularities[]",
                "file",
            },
            Multipart(handler.Calls[0]).Select(part => part.Name)
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should decode base64 audio",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_decode_base64_audio()
    {
        var handler = FixtureHandler("cohere-transcription-verbose");

        await TranscriptionModel(handler)
            .DoGenerateAsync(
                new TranscriptionModelCall(
                    "AQIDBA==",
                    "audio/wav",
                    OperationJson.ToDictionary(Json("{}")),
                    new Dictionary<string, string>(),
                    CancellationToken.None
                ),
                CancellationToken.None
            );

        var file = Multipart(handler.Calls[0]).Single(part => part.Name == "file");
        Assert.Equal("audio.wav", file.FileName);
        Assert.Equal(AudioData, file.Body);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should pass provider options",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_pass_provider_options()
    {
        var handler = FixtureHandler("cohere-transcription-language");

        await TranscriptionModel(handler)
            .DoGenerateAsync(
                Call(
                    providerOptions: "{\"cohere\":{\"language\":\"en\",\"temperature\":0.2,\"transcriptMode\":\"clean\"}}"
                ),
                CancellationToken.None
            );

        AssertFields(
            handler.Calls[0],
            ("language", "en"),
            ("model", "cohere-transcribe-2.0"),
            ("response_format", "verbose_json"),
            ("temperature", "0.2"),
            ("transcript_mode", "clean")
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should pass headers and the user agent",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6ea5863234503c0258bcb99eda4619ed3ee27a80"
    )]
    public async Task Should_pass_headers_and_the_user_agent()
    {
        var handler = FixtureHandler("cohere-transcription-verbose");
        var options = new CohereOptions { ApiKey = "test-api-key" };
        options.Headers["Custom-Provider-Header"] = "provider-header-value";

        await (
            (ITranscriptionCaller)
                CohereProviderFor(handler, options).TranscriptionModel("cohere-transcribe-2.0")
        ).DoGenerateAsync(
            Call(
                headers: new Dictionary<string, string>
                {
                    ["Custom-Request-Header"] = "request-header-value",
                }
            ),
            CancellationToken.None
        );

        var call = handler.Calls[0];
        Assert.Equal("Bearer test-api-key", call.Header("Authorization"));
        Assert.StartsWith("multipart/form-data; ", call.Header("Content-Type"));
        Assert.Equal("provider-header-value", call.Header("Custom-Provider-Header"));
        Assert.Equal("request-header-value", call.Header("Custom-Request-Header"));
        Assert.Contains("ai-sdk-cohere/", call.Header("User-Agent"));
    }
}
