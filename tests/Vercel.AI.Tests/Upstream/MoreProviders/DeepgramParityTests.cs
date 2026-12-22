// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using System.Web;
using Vercel.AI.Deepgram;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;

namespace Vercel.AI.Tests;

public sealed class DeepgramParityTests
{
    private const string Speech =
        "packages/deepgram/src/deepgram-speech-model.test.ts::doGenerate::";
    private const string Transcription =
        "packages/deepgram/src/deepgram-transcription-model.test.ts::doGenerate > ";
    private const string Hello = "Hello, welcome to Deepgram!";

    [Fact]
    [UpstreamTest(
        "packages/deepgram/src/deepgram-error.test.ts::deepgramErrorDataSchema::should parse the err_code/err_msg error shape",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Error_parser_reads_code_message_and_request_id()
    {
        var result = DeepgramError.Parse(
            "{\"err_code\":\"INVALID_QUERY_PARAMETER\",\"err_msg\":\"Invalid 'model' value of 'aura-2-not-a-real-voice-en'.\",\"request_id\":\"01a00450-5a52-70f0-9253-2fc492123595\"}"
        );
        Assert.True(result.Success);
        Assert.Equal("INVALID_QUERY_PARAMETER", result.Value!.ErrCode);
        Assert.Equal("Invalid 'model' value of 'aura-2-not-a-real-voice-en'.", result.Value.ErrMsg);
        Assert.Equal("01a00450-5a52-70f0-9253-2fc492123595", result.Value.RequestId);
        Assert.Same(result.Value, result.RawValue);
    }

    [Fact]
    [UpstreamTest(
        "packages/deepgram/src/deepgram-error.test.ts::deepgramErrorDataSchema::should parse an auth error without relying on optional fields",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Error_parser_accepts_a_missing_request_id()
    {
        var result = DeepgramError.Parse(
            "{\"err_code\":\"INVALID_AUTH\",\"err_msg\":\"Invalid credentials.\"}"
        );
        Assert.True(result.Success);
        Assert.Equal("INVALID_AUTH", result.Value!.ErrCode);
        Assert.Equal("Invalid credentials.", result.Value.ErrMsg);
        Assert.Null(result.Value.RequestId);
    }

    [Fact]
    [UpstreamTest(
        Transcription + "transcription::should extract the transcription text",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Transcription_returns_the_first_channel_transcript()
    {
        var result = await Transcribe(TranscriptHandler(), null);
        Assert.Equal(
            "galileo was an american robotic space program that studied the planet jupiter and its moons as well as several other solar system bodies named after the italian astronomer galileo galilei the galileo spacecraft consisted of an orbiter and an atmospheric entry probe it was delivered into earth orbit on october eighteen nineteen eighty nine by space shuttle atlantis on the sts-thirty four mission and arrived at jupiter on december seven nineteen ninety five after gravity assist flybys of venus and earth and became the first spacecraft to orbit jupiter",
            result.Text
        );
    }

    [Fact]
    [UpstreamTest(
        Transcription
            + "transcription::should pass detectLanguage as detect_language query parameter",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Detect_language_is_a_query_parameter()
    {
        var handler = TranscriptHandler();
        await Transcribe(handler, "{\"detectLanguage\":true}");
        Assert.Contains(
            "detect_language=true",
            handler.Calls[0].Uri.Query,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        Transcription + "transcription::should return detected language from response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Detected_language_is_returned()
    {
        var result = await Transcribe(TranscriptHandler(), "{\"detectLanguage\":true}");
        Assert.Equal("en", result.Language);
    }

    [Fact]
    [UpstreamTest(
        Transcription + "transcription::should not send diarize by default",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Diarize_is_off_by_default()
    {
        var handler = TranscriptHandler();
        await Transcribe(handler, null);
        Assert.DoesNotContain("diarize", handler.Calls[0].Uri.Query, StringComparison.Ordinal);
    }

    [Fact]
    [UpstreamTest(
        Transcription + "transcription::should pass diarize when explicitly enabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Diarize_can_be_enabled()
    {
        var handler = TranscriptHandler();
        await Transcribe(handler, "{\"diarize\":true}");
        Assert.Contains("diarize=true", handler.Calls[0].Uri.Query, StringComparison.Ordinal);
    }

    [Fact]
    [UpstreamTest(
        Transcription
            + "transcription::should pass keyterm, paragraphs, intents, sentiment, and replace as query parameters",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Analysis_options_are_query_parameters()
    {
        var handler = TranscriptHandler();
        await Transcribe(
            handler,
            "{\"keyterm\":\"galileo\",\"paragraphs\":true,\"intents\":true,\"sentiment\":true,\"redact\":\"numbers\",\"replace\":\"[redacted]\"}"
        );
        var query = Query(handler);
        Assert.Equal("galileo", query["keyterm"]);
        Assert.Equal("true", query["paragraphs"]);
        Assert.Equal("true", query["intents"]);
        Assert.Equal("true", query["sentiment"]);
        Assert.Equal("numbers", query["redact"]);
        Assert.Equal("[redacted]", query["replace"]);
    }

    [Fact]
    [UpstreamTest(
        Transcription
            + "response headers::should include response data with timestamp, modelId and headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Transcription_response_has_timestamp_model_headers_and_body()
    {
        var result = await Transcribe(
            TranscriptHandler(
                ("x-request-id", "test-request-id"),
                ("x-ratelimit-remaining", "123")
            ),
            null
        );
        Assert.Equal(DateTimeOffset.UnixEpoch, result.Response.Timestamp);
        Assert.Equal("nova-3", result.Response.ModelId);
        Assert.Equal("test-request-id", result.Response.Headers["x-request-id"]);
        Assert.Equal("123", result.Response.Headers["x-ratelimit-remaining"]);
        Assert.Equal("application/json", result.Response.Headers["content-type"]);
        using var expected = JsonDocument.Parse(File.ReadAllText(Fixture()));
        Assert.True(JsonElement.DeepEquals(expected.RootElement, result.Response.Body!.Value));
    }

    [Fact]
    [UpstreamTest(
        Transcription
            + "response metadata::should use real date when no custom date provider is specified",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Transcription_uses_the_configured_clock()
    {
        var result = await Transcribe(TranscriptHandler(), null);
        Assert.Equal(DateTimeOffset.UnixEpoch, result.Response.Timestamp);
        Assert.Equal("nova-3", result.Response.ModelId);
    }

    [Fact]
    [UpstreamTest(
        Transcription + "language detection::should return detected language from inline response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Inline_detected_language_is_returned()
    {
        var handler = new ParityHandler(_ =>
            ParityHandler.Json(
                "{\"metadata\":{\"duration\":1.0},\"results\":{\"channels\":[{\"detected_language\":\"sv\",\"alternatives\":[{\"transcript\":\"hej\",\"words\":[]}]}]}}"
            )
        );
        var result = await Transcribe(handler, "{\"detectLanguage\":true}");
        Assert.Equal("sv", result.Language);
    }

    [Fact]
    [UpstreamTest(
        Transcription + "language detection::should return undefined language when not detected",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Language_is_null_when_not_detected()
    {
        var handler = new ParityHandler(_ =>
            ParityHandler.Json(
                "{\"metadata\":{\"duration\":1.0},\"results\":{\"channels\":[{\"alternatives\":[{\"transcript\":\"hello\",\"words\":[]}]}]}}"
            )
        );
        var result = await Transcribe(handler, null);
        Assert.Null(result.Language);
        Assert.Equal(1.0, result.DurationInSeconds);
    }

    private static Task<DeepgramTranscriptionResult> Transcribe(
        ParityHandler handler,
        string? deepgram
    )
    {
        var options = new DeepgramOptions
        {
            ApiKey = "test-api-key",
            Clock = () => DateTimeOffset.UnixEpoch,
        };
        var request = new DeepgramTranscriptionRequest
        {
            ProviderOptions =
                deepgram == null ? null : OperationJson.ToDictionary(Options(deepgram)),
        };
        return DeepgramProvider
            .Create(options, handler)
            .TranscribeAsync(
                "nova-3",
                new AudioInput(new byte[] { 1, 2, 3 }, "audio/wav", null),
                request,
                CancellationToken.None
            );
    }

    private static ParityHandler TranscriptHandler(params (string Name, string Value)[] headers)
    {
        var json = File.ReadAllText(Fixture());
        return new ParityHandler(_ => ParityHandler.Json(json, headers));
    }

    private static string Fixture()
    {
        return Path.Combine(AppContext.BaseDirectory, "Fixtures", "deepgram-transcription.json");
    }

    private static JsonElement Options(string deepgram)
    {
        return JsonDocument.Parse("{\"deepgram\":" + deepgram + "}").RootElement.Clone();
    }

    private static System.Collections.Specialized.NameValueCollection Query(
        ParityHandler handler,
        int index = 0
    )
    {
        return HttpUtility.ParseQueryString(handler.Calls[index].Uri.Query);
    }
}
