// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json;
using Vercel.AI.Operations;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry speech and transcription operations</c>.</summary>
public sealed class SpeechAndTranscriptionOperationsTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry speech and transcription operations::";

    private static JsonElement Json(string json) => JsonDocument.Parse(json).RootElement.Clone();

    // Numbers are compared as doubles: the attribute can hold any numeric type.
    private static object? Normalize(object? value) =>
        value is null or string or bool ? value : Convert.ToDouble(value);

    [Fact]
    [UpstreamTest(
        Test + "honors speech input and output privacy controls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Honors_speech_input_and_output_privacy_controls()
    {
        using var tracer = new MockTracer();
        var integration = LegacyOpenTelemetrySupport.Create(tracer);
        var speechCallId = "speech-call";

        await integration.OnStart!(
            new GenerateSpeechStartEvent(
                speechCallId,
                "openai.speech",
                "gpt-4o-mini-tts",
                "private text",
                "alloy",
                "mp3",
                null,
                null,
                null,
                2,
                null,
                OperationJson.ToDictionary(Json("{}"))
            )
            {
                RecordInputs = false,
                RecordOutputs = false,
                FunctionId = null,
            },
            default
        );
        await integration.OnEnd!(
            new GenerateSpeechEndEvent(
                speechCallId,
                "openai.speech",
                "gpt-4o-mini-tts",
                "private text",
                new GenerateSpeechAudioInfo(1234, "audio/mpeg", "mp3"),
                Json("""{"characters":12}"""),
                [],
                null,
                new ProviderResponse(timestamp: DateTime.UnixEpoch, modelId: "gpt-4o-mini-tts")
            )
            {
                RecordInputs = false,
                RecordOutputs = false,
                FunctionId = null,
            },
            default
        );

        var span = tracer.Spans[0];
        var startAttributes = LegacyOpenTelemetrySupport.GetStartSpanAttributes(tracer, 0);
        var endAttributes = LegacyOpenTelemetrySupport.SetAttributesArg(span);
        Assert.False(startAttributes.ContainsKey("ai.request.text"));
        Assert.False(endAttributes.ContainsKey("ai.response.audio.size"));
        Assert.False(endAttributes.ContainsKey("ai.response.audio.mediaType"));
        Assert.False(endAttributes.ContainsKey("ai.response.audio.format"));
        Assert.Equal(12.0, Normalize(endAttributes["ai.usage.characters"]));
        Assert.Equal("{\"characters\":12}", endAttributes["ai.response.usage"]);
    }

    [Fact]
    [UpstreamTest(
        Test + "records streaming transcription errors on the operation span",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Records_streaming_transcription_errors_on_the_operation_span()
    {
        using var tracer = new MockTracer();
        var integration = LegacyOpenTelemetrySupport.Create(tracer);
        var streamCallId = "stream-call";
        var error = new Exception("stream failed");

        await integration.OnStreamTranscriptionStart!(
            new StreamTranscriptionStartEvent(
                streamCallId,
                "openai.transcription",
                "gpt-realtime-whisper",
                new TranscriptionAudioInfo(null, "audio/pcm"),
                new AudioFormat("audio/pcm", 24000),
                null,
                null,
                OperationJson.ToDictionary(Json("{}"))
            ),
            default
        );
        await integration.OnError!(new TelemetryErrorEvent(streamCallId, error), default);

        var span = tracer.Spans[0];
        var exception = Assert.Single(span.Activity.Events, e => e.Name == "exception");
        Assert.Equal(
            "stream failed",
            exception.Tags.First(tag => tag.Key == "exception.message").Value
        );
        Assert.Equal(ActivityStatusCode.Error, span.Activity.Status);
        Assert.Equal("stream failed", span.Activity.StatusDescription);
        Assert.True(span.Ended);
    }
}
