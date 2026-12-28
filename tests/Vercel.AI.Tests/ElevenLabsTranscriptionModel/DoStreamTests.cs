// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ElevenLabs;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.Upstream.GenerateText;
using Vercel.AI.Tests.Upstream.ProviderUtils;
using static Vercel.AI.Tests.ElevenLabsTranscriptionModel.ElevenLabsTranscriptionTestSupport;

namespace Vercel.AI.Tests.ElevenLabsTranscriptionModel;

/// <summary>Port of <c>elevenlabs-transcription-model.test.ts</c> &gt; <c>doStream</c>.</summary>
[Collection(Upstream.GenerateText.FakeClock.Collection)]
public sealed class DoStreamTests
{
    private const string Prefix =
        "packages/elevenlabs/src/elevenlabs-transcription-model.test.ts::doStream::";

    private const string TimestampsOptions =
        """{"elevenlabs":{"streaming":{"includeTimestamps":true}}}""";

    private static void AssertParts(string expected, IEnumerable<ModelStreamPart> parts) =>
        AssertJson(expected, Describe(parts));

    private static void AssertPart(string expected, ModelStreamPart part) =>
        AssertJson(expected, Describe([part])[0]!);

    private static void AssertJson(string expected, JsonNode actual) =>
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), actual), actual.ToJsonString());

    /// <summary>Asserts the <c>providerMetadata.elevenlabs</c> object of the last part.</summary>
    private static void AssertFinishMetadata(string expected, IReadOnlyList<ModelStreamPart> parts)
    {
        var finish = parts[parts.Count - 1];
        Assert.Equal("finish", finish.Type);
        AssertJson(
            expected,
            JsonNode.Parse(finish.ProviderMetadata!.Value.GetProperty("elevenlabs").GetRawText())!
        );
    }

    /// <summary>A realtime session that has sent its audio and its final commit. <c>Clock</c> stands in for <c>vi.useFakeTimers()</c>.</summary>
    private sealed record Session(
        TranscriptionStreamStart Start,
        MockWebSocket Socket,
        Task<List<ModelStreamPart>> Parts,
        FakeClock Clock,
        Func<int> Timers
    )
    {
        // Finish closes the socket synchronously, so a socket without a close has not finished.
        public bool Settled => Socket.Closes.Count > 0;

        public void Receive(string json) => Socket.Receive(json);

        public Task AdvanceAsync(int milliseconds) => Clock.AdvanceAsync(milliseconds);

        public void Committed(string text) =>
            Receive(
                new JsonObject
                {
                    ["message_type"] = "committed_transcript",
                    ["text"] = text,
                }.ToJsonString()
            );
    }

    private static async Task<Session> Open(
        string providerOptions = "{}",
        string modelId = "scribe_v3_live",
        AudioChunkStream? audio = null,
        int sends = 2
    )
    {
        MockWebSocket.Reset();
        var clock = new FakeClock();
        var timers = 0;
        var model = Transcription(modelId, options =>
        {
            options.ScheduleTimeout = (fire, milliseconds) =>
            {
                Interlocked.Increment(ref timers);
                clock.Schedule(fire, milliseconds);
            };
            options.MonotonicMilliseconds = () => clock.Now;
        });
        var result = await DoStream(
            model,
            audio ?? Audio(new byte[] { 1 }),
            providerOptions: providerOptions
        );
        var parts = Collect(result!);
        var ws = Socket();
        await StartSessionAsync(ws, sends);
        return new Session(result!, ws, parts, clock, () => Volatile.Read(ref timers));
    }

    private static string Streaming(string streaming) =>
        "{\"elevenlabs\":{\"streaming\":" + streaming + "}}";

    [Fact]
    [UpstreamTest(
        Prefix + "streams Scribe v2 Realtime and maps partial, committed, and timestamped output",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Streams_Scribe_v2_Realtime_and_maps_partial_committed_and_timestamped_output()
    {
        MockWebSocket.Reset();
        var testDate = new DateTimeOffset(DateTime.UnixEpoch, TimeSpan.Zero);
        var model = Transcription(configure: options =>
        {
            options.Clock = () => testDate;
            options.Headers["Custom-Provider-Header"] = "provider-value";
        });

        var result = await DoStream(
            model,
            Audio(new byte[] { 1, 2, 3 }, new byte[] { 4, 5, 6 }),
            new AudioFormat("audio/pcm", 16000),
            """
            {"elevenlabs":{"languageCode":"en","streaming":{"commitStrategy":"manual","enableLogging":false,"includeLanguageDetection":true,"includeTimestamps":true,"keyterms":["Vercel","AI SDK"],"minSilenceDurationMs":200,"minSpeechDurationMs":150,"noVerbatim":true,"previousText":"Earlier context","secondaryLanguages":["es","fr"],"vadSilenceThresholdSecs":1.2,"vadThreshold":0.5}}}
            """,
            new Dictionary<string, string?> { ["Custom-Request-Header"] = "request-value" }
        );

        var parts = Collect(result!);
        var ws = Socket();
        Assert.Equal(
            "wss://api.elevenlabs.io/v1/speech-to-text/realtime",
            ws.Url.GetLeftPart(UriPartial.Path)
        );
        var query = Query(ws.Url);
        Assert.Equal("pcm_16000", query["audio_format"]);
        Assert.Equal("manual", query["commit_strategy"]);
        Assert.Equal("false", query["enable_logging"]);
        Assert.Equal("true", query["include_language_detection"]);
        Assert.Equal("true", query["include_timestamps"]);
        Assert.Equal("en", query["language_code"]);
        Assert.Equal("200", query["min_silence_duration_ms"]);
        Assert.Equal("150", query["min_speech_duration_ms"]);
        Assert.Equal("scribe_v2_realtime", query["model_id"]);
        Assert.Equal("true", query["no_verbatim"]);
        Assert.Equal("1.2", query["vad_silence_threshold_secs"]);
        Assert.Equal("0.5", query["vad_threshold"]);
        Assert.Equal(new[] { "Vercel", "AI SDK" }, QueryAll(ws.Url, "keyterms"));
        Assert.Equal(new[] { "es", "fr" }, QueryAll(ws.Url, "secondary_languages"));
        Assert.Equal("test-api-key", ws.Headers!["xi-api-key"]);
        Assert.Equal("provider-value", ws.Headers["Custom-Provider-Header"]);
        Assert.Equal("request-value", ws.Headers["Custom-Request-Header"]);

        await StartSessionAsync(ws, 3);

        Assert.Equal(
            new[]
            {
                """{"message_type":"input_audio_chunk","audio_base_64":"AQID","commit":false,"sample_rate":16000,"previous_text":"Earlier context"}""",
                """{"message_type":"input_audio_chunk","audio_base_64":"BAUG","commit":false,"sample_rate":16000}""",
                """{"message_type":"input_audio_chunk","audio_base_64":"","commit":true,"sample_rate":16000}""",
            },
            ws.Sent.Select(sent => JsonNode.Parse((string)sent)!.ToJsonString())
        );

        ws.Receive("""{"message_type":"partial_transcript","text":"Hello wor"}""");
        ws.Receive("""{"message_type":"committed_transcript","text":"Hello world."}""");
        ws.Receive(
            """{"message_type":"committed_transcript_with_timestamps","text":"Hello world.","language_code":"en","words":[{"text":"Hello","start":0,"end":0.4,"type":"word"},{"text":" ","start":0.4,"end":0.45,"type":"spacing"},{"text":"world.","start":0.45,"end":0.9,"type":"word"}]}"""
        );

        AssertParts(
            """
            [
              {"type":"stream-start","warnings":[]},
              {"type":"transcript-partial","id":"session-1:0","text":"Hello wor"},
              {"type":"transcript-final","id":"session-1:0","text":"Hello world."},
              {"type":"finish","text":"Hello world.","segments":[{"text":"Hello","startSecond":0,"endSecond":0.4},{"text":" ","startSecond":0.4,"endSecond":0.45},{"text":"world.","startSecond":0.45,"endSecond":0.9}],"language":"en","durationInSeconds":0.9,"providerMetadata":{"elevenlabs":{"sessionId":"session-1","committedTranscriptsWithTimestamps":[{"text":"Hello world.","language_code":"en"}]}}}
            ]
            """,
            await parts
        );
        Assert.Equal(testDate.UtcDateTime, result!.Response!.Timestamp);
        Assert.Equal("scribe_v2_realtime", result.Response.ModelId);
        Assert.Contains(1000, ws.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "detects language without returning timestamps unless requested",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Detects_language_without_returning_timestamps_unless_requested()
    {
        MockWebSocket.Reset();
        var result = await DoStream(
            Transcription(),
            Audio(new byte[] { 1 }),
            providerOptions: """{"elevenlabs":{"streaming":{"includeLanguageDetection":true,"includeTimestamps":false}}}"""
        );

        var parts = Collect(result!);
        var ws = Socket();
        Assert.Equal("true", Query(ws.Url)["include_language_detection"]);
        Assert.Equal("true", Query(ws.Url)["include_timestamps"]);

        await StartSessionAsync(ws, 2);
        ws.Receive("""{"message_type":"committed_transcript","text":"Hola"}""");
        ws.Receive(
            """{"message_type":"committed_transcript_with_timestamps","text":"Hola","language_code":"es","words":[{"text":"Hola","start":0,"end":0.4,"type":"word"}]}"""
        );

        AssertParts(
            """
            [
              {"type":"stream-start","warnings":[]},
              {"type":"transcript-final","id":"session-1:0","text":"Hola"},
              {"type":"finish","text":"Hola","segments":[],"language":"es","providerMetadata":{"elevenlabs":{"sessionId":"session-1","committedTranscriptsWithTimestamps":[{"text":"Hola","language_code":"es"}]}}}
            ]
            """,
            await parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "finishes with committed text when the socket closes before timestamps arrive",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Finishes_with_committed_text_when_the_socket_closes_before_timestamps_arrive()
    {
        MockWebSocket.Reset();
        var result = await DoStream(
            Transcription(),
            Audio(new byte[] { 1 }),
            providerOptions: TimestampsOptions
        );

        var parts = Collect(result!);
        var ws = Socket();
        await StartSessionAsync(ws, 2);
        ws.Receive("""{"message_type":"committed_transcript","text":"Hello"}""");
        ws.ServerClose();

        AssertParts(
            """
            [
              {"type":"stream-start","warnings":[]},
              {"type":"transcript-final","id":"session-1:0","text":"Hello"},
              {"type":"finish","text":"Hello","segments":[],"providerMetadata":{"elevenlabs":{"sessionId":"session-1"}}}
            ]
            """,
            await parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "finishes a timestamp-only response to the final commit",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Finishes_a_timestamp_only_response_to_the_final_commit()
    {
        MockWebSocket.Reset();
        var result = await DoStream(
            Transcription(),
            Audio(new byte[] { 1 }),
            providerOptions: TimestampsOptions
        );

        var parts = Collect(result!);
        var ws = Socket();
        await StartSessionAsync(ws, 2);
        ws.Receive(
            """{"message_type":"committed_transcript_with_timestamps","text":"Hello","language_code":"en","words":[{"text":"Hello","start":0,"end":0.4,"type":"word"}]}"""
        );

        AssertParts(
            """
            [
              {"type":"stream-start","warnings":[]},
              {"type":"transcript-final","id":"session-1:0","text":"Hello","startSecond":0,"endSecond":0.4},
              {"type":"finish","text":"Hello","segments":[{"text":"Hello","startSecond":0,"endSecond":0.4}],"language":"en","durationInSeconds":0.4,"providerMetadata":{"elevenlabs":{"sessionId":"session-1"}}}
            ]
            """,
            await parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "drains commits received after the input ends and correlates partial IDs",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Drains_commits_received_after_the_input_ends_and_correlates_partial_IDs()
    {
        MockWebSocket.Reset();
        var result = await DoStream(Transcription(), Audio(new byte[] { 1 }));

        var parts = Collect(result!);
        var ws = Socket();
        await StartSessionAsync(ws, 2);

        ws.Receive("""{"message_type":"partial_transcript","text":"First"}""");
        ws.Receive("""{"message_type":"committed_transcript","text":" First  "}""");
        await Wait.FlushAsync();
        Assert.Empty(ws.Closes);

        // A server-initiated VAD/36-second commit can arrive just before the
        // explicit final commit. The first one must not finish the stream early.
        ws.Receive("""{"message_type":"partial_transcript","text":"Second"}""");
        ws.Receive("""{"message_type":"committed_transcript","text":" Second "}""");

        AssertParts(
            """
            [
              {"type":"stream-start","warnings":[]},
              {"type":"transcript-partial","id":"session-1:0","text":"First"},
              {"type":"transcript-final","id":"session-1:0","text":"First"},
              {"type":"transcript-partial","id":"session-1:1","text":"Second"},
              {"type":"transcript-final","id":"session-1:1","text":"Second"},
              {"type":"finish","text":"First Second","segments":[],"providerMetadata":{"elevenlabs":{"sessionId":"session-1"}}}
            ]
            """,
            await parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "handles legacy final transcript event variants",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Handles_legacy_final_transcript_event_variants()
    {
        MockWebSocket.Reset();
        var result = await DoStream(
            Transcription(),
            Audio(new byte[] { 1 }),
            providerOptions: TimestampsOptions
        );

        var parts = Collect(result!);
        var ws = Socket();
        await StartSessionAsync(ws, 2);
        ws.Receive("""{"message_type":"final_transcript","text":"Legacy final"}""");
        ws.Receive(
            """{"message_type":"final_transcript_with_timestamps","text":"Legacy final","language_code":"en","words":[{"text":"Legacy final","start":0,"end":0.5,"type":"word"}]}"""
        );

        AssertParts(
            """
            [
              {"type":"stream-start","warnings":[]},
              {"type":"transcript-final","id":"session-1:0","text":"Legacy final"},
              {"type":"finish","text":"Legacy final","segments":[{"text":"Legacy final","startSecond":0,"endSecond":0.5}],"language":"en","durationInSeconds":0.5,"providerMetadata":{"elevenlabs":{"sessionId":"session-1"}}}
            ]
            """,
            await parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "finishes normally when the final empty commit is rejected",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Finishes_normally_when_the_final_empty_commit_is_rejected()
    {
        MockWebSocket.Reset();
        var audio = new AudioChunkStream();
        audio.Write(new byte[] { 1 });
        var result = await DoStream(Transcription(), audio);

        var parts = Collect(result!);
        var ws = Socket();
        await StartSessionAsync(ws, 1);
        ws.Receive("""{"message_type":"committed_transcript","text":"Already done"}""");
        audio.Complete();
        await Wait.UntilAsync(() => ws.Sent.Count >= 2);
        ws.Receive("""{"message_type":"insufficient_audio_activity","error":"not enough audio"}""");

        AssertParts(
            """
            [
              {"type":"stream-start","warnings":[]},
              {"type":"transcript-final","id":"session-1:0","text":"Already done"},
              {"type":"finish","text":"Already done","segments":[],"providerMetadata":{"elevenlabs":{"sessionId":"session-1"}}}
            ]
            """,
            await parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "errors when the upstream closes before the final commit",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Errors_when_the_upstream_closes_before_the_final_commit()
    {
        MockWebSocket.Reset();
        var result = await DoStream(Transcription(), new AudioChunkStream());

        var parts = Collect(result!);
        var ws = Socket();
        ws.Open();
        ws.Receive("""{"message_type":"session_started","session_id":"session-1"}""");
        ws.ServerClose();

        var error = await Assert.ThrowsAsync<AiSdkException>(() => parts);
        Assert.Contains(
            "ElevenLabs realtime transcription stream closed before completion",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "supports 8 kHz mu-law input", Coverage = UpstreamCoverage.Covered)]
    public async Task Supports_8_kHz_mu_law_input()
    {
        MockWebSocket.Reset();
        var result = await DoStream(
            Transcription(),
            Audio(new byte[] { 1 }),
            new AudioFormat("audio/pcmu", 8000)
        );

        var parts = Collect(result!);
        var ws = Socket();
        Assert.Equal("ulaw_8000", Query(ws.Url)["audio_format"]);
        await StartSessionAsync(ws, 2);
        ws.Receive("""{"message_type":"committed_transcript","text":"Hello"}""");
        Assert.NotNull(await parts);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "defaults PCM input without a rate to 16 kHz",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Defaults_PCM_input_without_a_rate_to_16_kHz()
    {
        MockWebSocket.Reset();
        var result = await DoStream(Transcription(), Audio(), new AudioFormat("audio/pcm"));

        var parts = Collect(result!);
        var ws = Socket();
        Assert.Equal("pcm_16000", Query(ws.Url)["audio_format"]);
        await StartSessionAsync(ws, 1);
        ws.Receive("""{"message_type":"committed_transcript","text":"Hello"}""");
        Assert.NotNull(await parts);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects non-realtime models and unsupported input formats",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_non_realtime_models_and_unsupported_input_formats()
    {
        MockWebSocket.Reset();
        await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            DoStream(Transcription("scribe_v2"), Audio(), new AudioFormat("audio/pcm", 16000))
        );

        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            DoStream(Transcription(), Audio(), new AudioFormat("audio/pcm", 32000))
        );
        Assert.Contains("ElevenLabs realtime transcription supports", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects background filtering together with timestamps",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_background_filtering_together_with_timestamps()
    {
        MockWebSocket.Reset();
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            DoStream(
                Transcription(),
                Audio(),
                providerOptions: """{"elevenlabs":{"streaming":{"filterBackgroundAudio":true,"includeTimestamps":true}}}"""
            )
        );
        Assert.Contains("cannot be combined", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects background filtering together with language detection",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_background_filtering_together_with_language_detection()
    {
        MockWebSocket.Reset();
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            DoStream(
                Transcription(),
                Audio(),
                providerOptions: """{"elevenlabs":{"streaming":{"filterBackgroundAudio":true,"includeLanguageDetection":true}}}"""
            )
        );
        Assert.Contains("cannot be combined", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts explicit null values in realtime provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Accepts_explicit_null_values_in_realtime_provider_options()
    {
        MockWebSocket.Reset();
        var result = await DoStream(
            Transcription(),
            Audio(),
            providerOptions: """
            {"elevenlabs":{"streaming":{"commitStrategy":null,"diarize":null,"enableLogging":null,"entityDetection":null,"entityRedaction":null,"entityRedactionMode":null,"filterBackgroundAudio":null,"includeLanguageDetection":null,"includeTimestamps":null,"keyterms":null,"minSilenceDurationMs":null,"minSpeechDurationMs":null,"multilangMode":null,"noVerbatim":null,"previousText":null,"secondaryLanguages":null,"transcriptEdit":null,"vadSilenceThresholdSecs":null,"vadThreshold":null}}}
            """
        );

        var query = Query(Socket().Url);
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["model_id"] = "scribe_v2_realtime",
                ["audio_format"] = "pcm_16000",
            },
            query
        );
        result!.Stream.Cancel();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "warns about batch-only provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Warns_about_batch_only_provider_options()
    {
        MockWebSocket.Reset();
        var result = await DoStream(
            Transcription(),
            Audio(new byte[] { 1 }),
            providerOptions: """{"elevenlabs":{"diarize":true,"numSpeakers":2,"numbersFormat":"words","secondaryLanguageCodes":["es"]}}"""
        );

        var parts = Collect(result!);
        var ws = Socket();
        await StartSessionAsync(ws, 2);
        ws.Receive("""{"message_type":"committed_transcript","text":"Hello"}""");

        var all = await parts;
        AssertParts(
            """
            [
              {"type":"stream-start","warnings":[
                {"type":"unsupported","feature":"providerOptions.elevenlabs.diarize","details":"ElevenLabs realtime transcription does not support diarize. Realtime diarization is providerOptions.elevenlabs.streaming.diarize, on the realtime models that support it."},
                {"type":"unsupported","feature":"providerOptions.elevenlabs.numSpeakers","details":"ElevenLabs realtime transcription does not support numSpeakers."},
                {"type":"unsupported","feature":"providerOptions.elevenlabs.numbersFormat","details":"ElevenLabs realtime transcription does not support numbersFormat."},
                {"type":"unsupported","feature":"providerOptions.elevenlabs.secondaryLanguageCodes","details":"ElevenLabs realtime transcription reads secondary languages from providerOptions.elevenlabs.streaming.secondaryLanguages."}
              ]}
            ]
            """,
            all.Take(1)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "errors the stream with the provider error message",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Errors_the_stream_with_the_provider_error_message()
    {
        MockWebSocket.Reset();
        var result = await DoStream(Transcription(), Audio(new byte[] { 1 }));

        var parts = Collect(result!);
        var ws = Socket();
        ws.Open();
        ws.Receive("""{"message_type":"session_started","session_id":"session-1"}""");
        ws.Receive("""{"message_type":"quota_exceeded","error":"quota exhausted"}""");

        var error = await Assert.ThrowsAnyAsync<AiSdkException>(() => parts);
        Assert.Contains("quota exhausted", error.Message);
        Assert.NotEmpty(ws.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "explains the native WebSocket header requirement on socket errors",
        Coverage = UpstreamCoverage.Covered,
        Note = "The default transport is ClientWebSocket, which fails to connect to a closed local port."
    )]
    public async Task Explains_the_native_WebSocket_header_requirement_on_socket_errors()
    {
        MockWebSocket.Reset();
        var result = await DoStream(
            Transcription(
                configure: options => options.BaseUrl = "http://127.0.0.1:1",
                mockWebSocket: false
            ),
            Audio()
        );

        var error = await Assert.ThrowsAsync<AiSdkException>(() => Collect(result!));
        Assert.Contains("Pass a header-capable WebSocket implementation", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "cancels the audio stream when the WebSocket constructor throws",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Cancels_the_audio_stream_when_the_WebSocket_constructor_throws()
    {
        MockWebSocket.Reset();
        var audioCancelled = false;
        var audio = new AudioChunkStream(_ => audioCancelled = true);
        var model = Transcription(configure: options =>
            options.WebSocket = (_, _, _) =>
                throw new InvalidOperationException("constructor failed")
        );

        var result = await DoStream(model, audio);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => Collect(result!));

        Assert.Equal("constructor failed", error.Message);
        Assert.True(audioCancelled);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "streams Scribe v3 Live with the turn prediction commit strategy",
        Coverage = UpstreamCoverage.Covered,
        Commit = "fd3d9336bdb71544a61ba35c8a4596bcc4379774"
    )]
    public async Task Streams_Scribe_v3_Live_with_the_turn_prediction_commit_strategy()
    {
        var session = await Open(Streaming("""{"commitStrategy":"turn_prediction"}"""));
        Assert.Equal(
            "wss://api.elevenlabs.io/v1/speech-to-text/realtime",
            session.Socket.Url.GetLeftPart(UriPartial.Path)
        );
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["model_id"] = "scribe_v3_live",
                ["audio_format"] = "pcm_16000",
                ["commit_strategy"] = "turn_prediction",
            },
            Query(session.Socket.Url)
        );

        session.Committed("Hello world.");
        await session.AdvanceAsync(250);

        AssertParts(
            """
            [
              {"type":"stream-start","warnings":[]},
              {"type":"transcript-final","id":"session-1:0","text":"Hello world."},
              {"type":"finish","text":"Hello world.","segments":[],"providerMetadata":{"elevenlabs":{"sessionId":"session-1"}}}
            ]
            """,
            await session.Parts
        );
        Assert.Equal("scribe_v3_live", session.Start.Response!.ModelId);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "passes the Scribe v3 Live session options as query parameters",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Passes_the_Scribe_v3_Live_session_options_as_query_parameters()
    {
        MockWebSocket.Reset();
        var model = Transcription("scribe_v3_live");

        var result = await DoStream(
            model,
            Audio(),
            providerOptions: Streaming(
                """{"diarize":true,"entityDetection":["email_address","phone_number"],"entityRedaction":"pii","entityRedactionMode":"entity_type","multilangMode":true}"""
            )
        );
        var url = Socket().Url;
        var query = Query(url);
        Assert.Equal("true", query["diarize"]);
        Assert.Equal("pii", query["entity_redaction"]);
        Assert.Equal("entity_type", query["entity_redaction_mode"]);
        Assert.Equal("true", query["multilang_mode"]);
        Assert.Equal(new[] { "email_address", "phone_number" }, QueryAll(url, "entity_detection"));
        result!.Stream.Cancel();

        var editResult = await DoStream(
            model,
            Audio(),
            providerOptions: Streaming("""{"transcriptEdit":"Write dates as YYYY-MM-DD"}""")
        );
        Assert.Equal("Write dates as YYYY-MM-DD", Query(Socket(1).Url)["transcript_edit"]);
        editResult!.Stream.Cancel();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns diarized transcripts with merged speakers in provider metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Returns_diarized_transcripts_with_merged_speakers_in_provider_metadata()
    {
        var session = await Open(Streaming("""{"diarize":true}"""));
        const string draftWords =
            """[{"text":"Hello","start":null,"end":null,"type":"word","speaker_id":null}]""";
        session.Receive(
            """{"message_type":"partial_transcript","text":"Hello","words":""" + draftWords + "}"
        );
        session.Receive(
            """{"message_type":"committed_transcript","text":"Hello there.","segment_index":0}"""
        );
        session.Receive(
            """{"message_type":"diarized_transcript","segment_index":0,"text":"Hello there.","words":[{"text":"Hello","start":0,"end":0.4,"type":"word","speaker_id":null},{"text":"there.","start":0.5,"end":0.9,"type":"word","speaker_id":"speaker_1"}]}"""
        );
        // The final commit has no text; ElevenLabs still sends its diarized event.
        session.Receive("""{"message_type":"committed_transcript","text":"","segment_index":1}""");
        session.Receive(
            """{"message_type":"diarized_transcript","segment_index":1,"text":"","words":[]}"""
        );

        // Every diarized transcript has arrived, but a merge can still follow.
        await session.AdvanceAsync(4000);
        Assert.False(session.Settled);
        session.Receive(
            """{"message_type":"speakers_merged","from_speaker_id":"speaker_1","to_speaker_id":"speaker_0"}"""
        );

        await session.AdvanceAsync(999);
        Assert.False(session.Settled);
        await session.AdvanceAsync(1);
        Assert.True(session.Settled);

        AssertParts(
            """
            [
              {"type":"stream-start","warnings":[]},
              {"type":"transcript-partial","id":"session-1:0","text":"Hello","providerMetadata":{"elevenlabs":{"words":
            """
                + draftWords
                + """
                }}},
                  {"type":"transcript-final","id":"session-1:0","text":"Hello there.","providerMetadata":{"elevenlabs":{"segmentIndex":0}}},
                  {"type":"finish","text":"Hello there.","segments":[],"providerMetadata":{"elevenlabs":{"sessionId":"session-1","diarizedTranscripts":[{"segment_index":0,"text":"Hello there.","words":[{"text":"Hello","start":0,"end":0.4,"type":"word","speaker_id":null},{"text":"there.","start":0.5,"end":0.9,"type":"word","speaker_id":"speaker_0"}]}]}}}
                ]
                """,
            await session.Parts
        );

        var typed = ElevenLabsStreamingTranscriptionProviderMetadata.From(
            (await session.Parts).Last().ProviderMetadata
        )!;
        Assert.Equal("speaker_0", typed.DiarizedTranscripts![0].Words[1].SpeakerId);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "drops per-character timing from diarized words",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a6453902e6d0b793907e8f891ff87bd0a3de7972"
    )]
    public async Task Drops_per_character_timing_from_diarized_words()
    {
        var session = await Open(Streaming("""{"diarize":true}"""));
        session.Receive(
            """{"message_type":"committed_transcript","text":"Hi.","segment_index":0}"""
        );
        session.Receive(
            """{"message_type":"diarized_transcript","segment_index":0,"text":"Hi.","words":[{"text":"Hi.","start":0,"end":0.3,"type":"word","speaker_id":"speaker_0","logprob":-0.1,"characters":[{"text":"H","start":0,"end":0.1}]}]}"""
        );
        await session.AdvanceAsync(5000);

        AssertPart(
            """{"type":"finish","text":"Hi.","segments":[],"providerMetadata":{"elevenlabs":{"sessionId":"session-1","diarizedTranscripts":[{"segment_index":0,"text":"Hi.","words":[{"text":"Hi.","start":0,"end":0.3,"type":"word","speaker_id":"speaker_0","logprob":-0.1}]}]}}}""",
            (await session.Parts).Last()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "waits for entity and redaction events that follow the final commit",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Waits_for_entity_and_redaction_events_that_follow_the_final_commit()
    {
        var session = await Open(
            Streaming("""{"entityDetection":"all","entityRedaction":"pii"}""")
        );
        session.Committed("Call me at 555-0142.");
        // Longer than the grace period that follows a final commit.
        await session.AdvanceAsync(400);
        Assert.False(session.Settled);
        const string entities =
            """[{"text":"555-0142","entity_type":"phone_number","start_char":11,"end_char":19}]""";
        session.Receive(
            """{"message_type":"committed_transcript_entities","text":"Call me at 555-0142.","entities":"""
                + entities
                + "}"
        );
        session.Receive(
            """{"message_type":"redacted_transcript","text":"Call me at 555-0142.","redacted_text":"Call me at {PHONE_NUMBER_0}."}"""
        );
        await session.AdvanceAsync(250);

        AssertPart(
            """{"type":"finish","text":"Call me at 555-0142.","segments":[],"providerMetadata":{"elevenlabs":{"sessionId":"session-1","committedTranscriptEntities":[{"text":"Call me at 555-0142.","entities":"""
                + entities
                + """}],"redactedTranscripts":[{"text":"Call me at 555-0142.","redacted_text":"Call me at {PHONE_NUMBER_0}."}]}}}""",
            (await session.Parts).Last()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns edited transcripts in provider metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Returns_edited_transcripts_in_provider_metadata()
    {
        var session = await Open(Streaming("""{"transcriptEdit":"Write dates as YYYY-MM-DD"}"""));
        session.Committed("We meet on the 12th of July, 2026.");
        session.Receive(
            """{"message_type":"edited_transcript","text":"We meet on the 12th of July, 2026.","edited_text":"We meet on 2026-07-12."}"""
        );
        await session.AdvanceAsync(250);

        var parts = await session.Parts;
        Assert.Equal("We meet on the 12th of July, 2026.", parts.Last().Text);
        AssertFinishMetadata(
            """{"sessionId":"session-1","editedTranscripts":[{"text":"We meet on the 12th of July, 2026.","edited_text":"We meet on 2026-07-12."}]}""",
            parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "finishes after a timeout when an edited transcript never arrives",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Finishes_after_a_timeout_when_an_edited_transcript_never_arrives()
    {
        var session = await Open(Streaming("""{"transcriptEdit":"Write dates as YYYY-MM-DD"}"""));
        session.Committed("Hello");

        await session.AdvanceAsync(4999);
        Assert.False(session.Settled);

        await session.AdvanceAsync(1);
        Assert.True(session.Settled);
        AssertPart(
            """{"type":"finish","text":"Hello","segments":[],"providerMetadata":{"elevenlabs":{"sessionId":"session-1","editedTranscripts":[]}}}""",
            (await session.Parts).Last()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "fails at the follow-up deadline, without extending it, when a redacted transcript never arrives",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Fails_at_the_follow_up_deadline_without_extending_it_when_a_redacted_transcript_never_arrives()
    {
        var session = await Open(
            Streaming("""{"entityDetection":"all","entityRedaction":"pii"}""")
        );
        session.Committed("Hello");

        // The entities arrive late and the redacted transcript never does.
        await session.AdvanceAsync(4000);
        session.Receive(
            """{"message_type":"committed_transcript_entities","text":"Hello","entities":[]}"""
        );
        await session.AdvanceAsync(999);
        Assert.False(session.Settled);

        await session.AdvanceAsync(1);
        var error = await Assert.ThrowsAnyAsync<AiSdkException>(() => session.Parts);
        Assert.Contains(
            "ElevenLabs realtime transcription ended without a redacted transcript for every committed transcript, so the result is not returned unredacted.",
            error.Message
        );

        // An error event after the deadline changes nothing.
        session.Receive("""{"message_type":"error","error":"Entity detection failed"}""");
        await session.AdvanceAsync(0);
        Assert.NotEmpty(session.Socket.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "fails when ElevenLabs closes the connection while a redacted transcript is pending",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Fails_when_ElevenLabs_closes_the_connection_while_a_redacted_transcript_is_pending()
    {
        var session = await Open(Streaming("""{"entityRedaction":"pii"}"""));
        session.Committed("Call Jane.");
        session.Committed("Bye.");
        session.Receive(
            """{"message_type":"redacted_transcript","text":"Bye.","redacted_text":"Bye."}"""
        );
        session.Socket.ServerClose();

        var error = await Assert.ThrowsAnyAsync<AiSdkException>(() => session.Parts);
        Assert.Contains(
            "ended without a redacted transcript for every committed transcript",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "finishes once the final commit is edited, though an earlier segment was not",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Finishes_once_the_final_commit_is_edited_though_an_earlier_segment_was_not()
    {
        var audio = new AudioChunkStream();
        audio.Write(new byte[] { 1 });
        var session = await Open(
            Streaming("""{"commitStrategy":"vad","transcriptEdit":"Write numbers as digits."}"""),
            audio: audio,
            sends: 1
        );
        // A segment committed before the input ends, which ElevenLabs does not edit.
        session.Committed("Hi there.");
        audio.Complete();
        await Wait.UntilAsync(() => session.Socket.Sent.Count >= 2);
        session.Committed("I have two cats.");
        await session.AdvanceAsync(400);
        session.Receive(
            """{"message_type":"edited_transcript","text":"I have two cats.","edited_text":"I have 2 cats."}"""
        );

        await session.AdvanceAsync(250);
        Assert.True(session.Settled);
        var parts = await session.Parts;
        Assert.Equal("Hi there. I have two cats.", parts.Last().Text);
        AssertFinishMetadata(
            """{"sessionId":"session-1","editedTranscripts":[{"text":"I have two cats.","edited_text":"I have 2 cats."}]}""",
            parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "waits for the redaction of the final commit when an earlier commit has the same text",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Waits_for_the_redaction_of_the_final_commit_when_an_earlier_commit_has_the_same_text()
    {
        var session = await Open(Streaming("""{"commitStrategy":"vad","entityRedaction":"pii"}"""));
        const string redacted =
            """{"message_type":"redacted_transcript","text":"Yes.","redacted_text":"Yes."}""";
        session.Committed("Yes.");
        session.Committed("Yes.");
        // The first commit's redaction arrives late, after the second commit.
        session.Receive(redacted);

        await session.AdvanceAsync(400);
        Assert.False(session.Settled);
        session.Receive(redacted);
        await session.AdvanceAsync(250);

        Assert.True(session.Settled);
        AssertFinishMetadata(
            """{"sessionId":"session-1","redactedTranscripts":[{"text":"Yes.","redacted_text":"Yes."},{"text":"Yes.","redacted_text":"Yes."}]}""",
            await session.Parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "waits for an earlier commit redaction that arrives after the final commit redaction",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Waits_for_an_earlier_commit_redaction_that_arrives_after_the_final_commit_redaction()
    {
        var session = await Open(Streaming("""{"commitStrategy":"vad","entityRedaction":"pii"}"""));
        session.Committed("Call Jane.");
        session.Committed("Bye.");
        session.Receive(
            """{"message_type":"redacted_transcript","text":"Bye.","redacted_text":"Bye."}"""
        );

        await session.AdvanceAsync(400);
        Assert.False(session.Settled);
        session.Receive(
            """{"message_type":"redacted_transcript","text":"Call Jane.","redacted_text":"Call {NAME_0}."}"""
        );
        await session.AdvanceAsync(250);

        Assert.True(session.Settled);
        var parts = await session.Parts;
        Assert.Equal("Call Jane. Bye.", parts.Last().Text);
        AssertFinishMetadata(
            """{"sessionId":"session-1","redactedTranscripts":[{"text":"Bye.","redacted_text":"Bye."},{"text":"Call Jane.","redacted_text":"Call {NAME_0}."}]}""",
            parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "ignores follow-up events for a commit without text",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Ignores_follow_up_events_for_a_commit_without_text()
    {
        var session = await Open(Streaming("""{"commitStrategy":"vad","entityDetection":"all"}"""));
        session.Committed("");
        session.Committed("Call Jane.");
        session.Receive(
            """{"message_type":"committed_transcript_entities","text":"","entities":[]}"""
        );

        await session.AdvanceAsync(300);
        Assert.False(session.Settled);
        const string entities =
            """[{"text":"Jane","entity_type":"name","start_char":5,"end_char":9}]""";
        session.Receive(
            """{"message_type":"committed_transcript_entities","text":"Call Jane.","entities":"""
                + entities
                + "}"
        );
        await session.AdvanceAsync(250);

        Assert.True(session.Settled);
        AssertFinishMetadata(
            """{"sessionId":"session-1","committedTranscriptEntities":[{"text":"Call Jane.","entities":"""
                + entities
                + "}]}",
            await session.Parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not re-arm the finish timer for a follow-up event after cancel",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25",
        Note = "Counts the calls to the timer seam instead of vi.getTimerCount()."
    )]
    public async Task Does_not_re_arm_the_finish_timer_for_a_follow_up_event_after_cancel()
    {
        var session = await Open(Streaming("""{"diarize":true}"""));
        session.Receive(
            """{"message_type":"committed_transcript","text":"Hello","segment_index":0}"""
        );
        await Wait.UntilAsync(() => session.Timers() == 1);

        session.Start.Stream.Cancel();
        session.Receive(
            """{"message_type":"diarized_transcript","segment_index":0,"text":"Hello","words":[]}"""
        );
        await session.AdvanceAsync(0);
        Assert.Equal(1, session.Timers());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "finishes within the follow-up timeout when the last event arrives just before it",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Finishes_within_the_follow_up_timeout_when_the_last_event_arrives_just_before_it()
    {
        var session = await Open(Streaming("""{"transcriptEdit":"Write dates as YYYY-MM-DD"}"""));
        session.Committed("Hello");

        await session.AdvanceAsync(4900);
        session.Receive(
            """{"message_type":"edited_transcript","text":"Hello","edited_text":"Hello"}"""
        );
        await session.AdvanceAsync(100);

        Assert.True(session.Settled);
        AssertFinishMetadata(
            """{"sessionId":"session-1","editedTranscripts":[{"text":"Hello","edited_text":"Hello"}]}""",
            await session.Parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns the language of each committed transcript",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Returns_the_language_of_each_committed_transcript()
    {
        var session = await Open(
            Streaming("""{"includeLanguageDetection":true,"multilangMode":true}""")
        );
        session.Committed("Thanks, John.");
        session.Receive(
            """{"message_type":"committed_transcript_with_timestamps","text":"Thanks, John.","language_code":"en","words":[{"text":"Thanks,","start":0,"end":0.4,"type":"word"}]}"""
        );
        session.Committed("Nos vemos.");
        session.Receive(
            """{"message_type":"committed_transcript_with_timestamps","text":"Nos vemos.","language_code":"es","words":[{"text":"Nos","start":1,"end":1.2,"type":"word"}]}"""
        );
        // The final commit has no text and is not reported.
        session.Receive(
            """{"message_type":"committed_transcript_with_timestamps","text":"","language_code":null}"""
        );
        session.Committed("");
        await session.AdvanceAsync(250);

        AssertPart(
            """{"type":"finish","text":"Thanks, John. Nos vemos.","segments":[],"language":"es","providerMetadata":{"elevenlabs":{"sessionId":"session-1","committedTranscriptsWithTimestamps":[{"text":"Thanks, John.","language_code":"en"},{"text":"Nos vemos.","language_code":"es"}]}}}""",
            (await session.Parts).Last()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps the requested language when timestamps carry no language code",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a6453902e6d0b793907e8f891ff87bd0a3de7972"
    )]
    public async Task Keeps_the_requested_language_when_timestamps_carry_no_language_code()
    {
        var session = await Open(
            """{"elevenlabs":{"languageCode":"en","streaming":{"includeTimestamps":true}}}"""
        );
        session.Committed("Hello");
        // Without include_language_detection, ElevenLabs sends a null language.
        session.Receive(
            """{"message_type":"committed_transcript_with_timestamps","text":"Hello","language_code":null,"words":[{"text":"Hello","start":0,"end":0.4,"type":"word"}]}"""
        );
        await session.AdvanceAsync(250);

        var parts = await session.Parts;
        Assert.Equal("Hello", parts.Last().Text);
        Assert.Equal("en", parts.Last().Language);
        AssertFinishMetadata("""{"sessionId":"session-1"}""", parts);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "waits for follow-up events after a timestamp-only final commit",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Waits_for_follow_up_events_after_a_timestamp_only_final_commit()
    {
        var session = await Open(
            Streaming("""{"includeTimestamps":true,"transcriptEdit":"Write numbers as digits."}""")
        );
        session.Receive(
            """{"message_type":"committed_transcript_with_timestamps","text":"I have two cats.","language_code":"en","words":[{"text":"I","start":0,"end":0.1,"type":"word"}]}"""
        );

        await session.AdvanceAsync(400);
        Assert.False(session.Settled);
        session.Receive(
            """{"message_type":"edited_transcript","text":"I have two cats.","edited_text":"I have 2 cats."}"""
        );
        await session.AdvanceAsync(250);

        Assert.True(session.Settled);
        var parts = await session.Parts;
        Assert.Equal("I have two cats.", parts.Last().Text);
        AssertFinishMetadata(
            """{"sessionId":"session-1","editedTranscripts":[{"text":"I have two cats.","edited_text":"I have 2 cats."}]}""",
            parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "pairs timestamps with their commit after an empty commit",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Pairs_timestamps_with_their_commit_after_an_empty_commit()
    {
        var session = await Open(
            Streaming("""{"includeTimestamps":true,"transcriptEdit":"Write numbers as digits."}""")
        );
        session.Committed("");
        session.Receive(
            """{"message_type":"committed_transcript_with_timestamps","text":"","language_code":null}"""
        );
        session.Committed("I have two cats.");
        session.Receive(
            """{"message_type":"committed_transcript_with_timestamps","text":"I have two cats.","language_code":null,"words":[{"text":"I","start":0,"end":0.1,"type":"word"}]}"""
        );
        session.Receive(
            """{"message_type":"edited_transcript","text":"I have two cats.","edited_text":"I have 2 cats."}"""
        );

        // Nothing else is pending, so only the grace period remains.
        await session.AdvanceAsync(250);
        Assert.True(session.Settled);
        var parts = await session.Parts;
        AssertParts(
            """[{"type":"transcript-final","id":"session-1:0","text":"I have two cats."}]""",
            parts.Where(part => part.Type == "transcript-final")
        );
        Assert.Equal("finish", parts.Last().Type);
        Assert.Equal("I have two cats.", parts.Last().Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "pairs timestamps with their commit after a timestamp-only commit",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Pairs_timestamps_with_their_commit_after_a_timestamp_only_commit()
    {
        var session = await Open(Streaming("""{"includeTimestamps":true}"""), "scribe_v2_realtime");
        session.Receive(
            """{"message_type":"committed_transcript_with_timestamps","text":"Hello.","words":[{"text":"Hello.","start":0,"end":0.4,"type":"word"}]}"""
        );
        session.Committed("Goodbye.");
        session.Receive(
            """{"message_type":"committed_transcript_with_timestamps","text":"Goodbye.","words":[{"text":"Goodbye.","start":1,"end":1.4,"type":"word"}]}"""
        );
        await session.AdvanceAsync(250);

        var parts = await session.Parts;
        Assert.Equal(
            new[] { "Hello.", "Goodbye." },
            parts.Where(part => part.Type == "transcript-final").Select(part => part.Text)
        );
        Assert.Equal("finish", parts.Last().Type);
        Assert.Equal("Hello. Goodbye.", parts.Last().Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps the segment index on the final part of a timestamp-only commit",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Keeps_the_segment_index_on_the_final_part_of_a_timestamp_only_commit()
    {
        var session = await Open(Streaming("""{"includeTimestamps":true}"""));
        session.Receive(
            """{"message_type":"committed_transcript_with_timestamps","segment_index":7,"text":"Hello","words":[{"text":"Hello","start":0,"end":0.4,"type":"word"}]}"""
        );
        await session.AdvanceAsync(250);

        AssertPart(
            """{"type":"transcript-final","id":"session-1:0","text":"Hello","startSecond":0,"endSecond":0.4,"providerMetadata":{"elevenlabs":{"segmentIndex":7}}}""",
            (await session.Parts)[1]
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "waits for pending follow-up events when the final empty commit is rejected",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Waits_for_pending_follow_up_events_when_the_final_empty_commit_is_rejected()
    {
        var audio = new AudioChunkStream();
        audio.Write(new byte[] { 1 });
        var session = await Open(
            Streaming("""{"commitStrategy":"vad","transcriptEdit":"Write numbers as digits."}"""),
            audio: audio,
            sends: 1
        );
        session.Committed("Call me at one.");
        audio.Complete();
        await Wait.UntilAsync(() => session.Socket.Sent.Count >= 2);
        session.Receive(
            """{"message_type":"insufficient_audio_activity","error":"not enough audio"}"""
        );
        session.Receive(
            """{"message_type":"edited_transcript","text":"Call me at one.","edited_text":"Call me at 1."}"""
        );
        await session.AdvanceAsync(250);

        AssertPart(
            """{"type":"finish","text":"Call me at one.","segments":[],"providerMetadata":{"elevenlabs":{"sessionId":"session-1","editedTranscripts":[{"text":"Call me at one.","edited_text":"Call me at 1."}]}}}""",
            (await session.Parts).Last()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "includes the close code and reason when the upstream closes early",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a6453902e6d0b793907e8f891ff87bd0a3de7972"
    )]
    public async Task Includes_the_close_code_and_reason_when_the_upstream_closes_early()
    {
        var session = await Open(audio: new AudioChunkStream(), sends: 0);
        session.Socket.ServerClose(1011, "internal error");

        var error = await Assert.ThrowsAnyAsync<AiSdkException>(() => session.Parts);
        Assert.Equal(
            "ElevenLabs realtime transcription stream closed before completion (code 1011: internal error).",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects turn prediction before connecting on a model that does not predict turns",
        Coverage = UpstreamCoverage.Covered,
        Commit = "fd3d9336bdb71544a61ba35c8a4596bcc4379774"
    )]
    public async Task Rejects_turn_prediction_before_connecting_on_a_model_that_does_not_predict_turns()
    {
        MockWebSocket.Reset();

        var error = await Assert.ThrowsAnyAsync<AiSdkException>(() =>
            DoStream(
                Transcription(),
                Audio(),
                providerOptions: Streaming("""{"commitStrategy":"turn_prediction"}""")
            )
        );

        Assert.Contains(
            "providerOptions.elevenlabs.streaming.commitStrategy 'turn_prediction' is not supported by scribe_v2_realtime. Use 'vad' or 'manual'.",
            error.Message
        );
        Assert.Empty(MockWebSocket.Instances);
    }

    [Theory]
    [InlineData("auth_error", false)]
    [InlineData("invalid_request", false)]
    [InlineData("quota_exceeded", false)]
    [InlineData("rate_limited", true)]
    [InlineData("queue_overflow", true)]
    [InlineData("resource_exhausted", true)]
    [InlineData("transcriber_error", true)]
    [InlineData("error", true)]
    [UpstreamTest(
        Prefix + "errors with an API call error that carries the $messageType event",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a6453902e6d0b793907e8f891ff87bd0a3de7972"
    )]
    public async Task Errors_with_an_API_call_error_that_carries_the_event(
        string messageType,
        bool isRetryable
    )
    {
        var session = await Open();
        var json = new JsonObject
        {
            ["message_type"] = messageType,
            ["error"] = "Provider message.",
        }.ToJsonString();
        session.Receive(json);

        var error = await Assert.ThrowsAsync<ApiException>(() => session.Parts);
        Assert.Equal("Provider message.", error.Message);
        Assert.Equal("wss://api.elevenlabs.io/v1/speech-to-text/realtime", error.Url);
        Assert.Equal(json, Assert.IsType<JsonElement>(error.ErrorData).GetRawText());
        Assert.Equal(json, error.ResponseBody);
        Assert.Equal(isRetryable, error.IsRetryable);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps caller-supplied query values off the error",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a6453902e6d0b793907e8f891ff87bd0a3de7972"
    )]
    public async Task Keeps_caller_supplied_query_values_off_the_error()
    {
        var session = await Open(
            """{"elevenlabs":{"languageCode":"en","streaming":{"keyterms":["Project Bluebird"],"transcriptEdit":"Write dates as YYYY-MM-DD."}}}"""
        );
        Assert.Equal("Project Bluebird", Query(session.Socket.Url)["keyterms"]);
        session.Receive("""{"message_type":"rate_limited","error":"Too many requests."}""");

        var error = await Assert.ThrowsAsync<ApiException>(() => session.Parts);
        Assert.Equal("wss://api.elevenlabs.io/v1/speech-to-text/realtime", error.Url);
        var everything = error.ToString() + error.ResponseBody + error.ErrorData;
        Assert.DoesNotContain("Bluebird", everything);
        Assert.DoesNotContain("YYYY", everything);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "fails with the provider message for an unknown error type",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a6453902e6d0b793907e8f891ff87bd0a3de7972"
    )]
    public async Task Fails_with_the_provider_message_for_an_unknown_error_type()
    {
        var session = await Open();
        const string json =
            """{"message_type":"model_overloaded","error":"The model is overloaded."}""";
        session.Receive(json);

        var error = await Assert.ThrowsAsync<ApiException>(() => session.Parts);
        Assert.Equal("The model is overloaded.", error.Message);
        Assert.Equal(json, Assert.IsType<JsonElement>(error.ErrorData).GetRawText());
        Assert.False(error.IsRetryable);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "fails with a generic message for an error event without one",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a6453902e6d0b793907e8f891ff87bd0a3de7972"
    )]
    public async Task Fails_with_a_generic_message_for_an_error_event_without_one()
    {
        var session = await Open();
        session.Receive("""{"message_type":"transcriber_error"}""");

        var error = await Assert.ThrowsAsync<ApiException>(() => session.Parts);
        Assert.Equal("ElevenLabs realtime transcription error", error.Message);
        Assert.True(error.IsRetryable);
    }

    [Theory]
    [InlineData(1011, null, " (code 1011)")]
    [InlineData(null, "Server shutting down", " (Server shutting down)")]
    [InlineData(null, null, "")]
    [UpstreamTest(
        Prefix + "reports a close with %j as %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a6453902e6d0b793907e8f891ff87bd0a3de7972"
    )]
    public async Task Reports_a_close(int? code, string? reason, string suffix)
    {
        var session = await Open(audio: new AudioChunkStream(), sends: 0);
        session.Socket.OnClose!(new WebSocketCloseEvent(code, reason));

        var error = await Assert.ThrowsAnyAsync<AiSdkException>(() => session.Parts);
        Assert.Equal(
            $"ElevenLabs realtime transcription stream closed before completion{suffix}.",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps a turn probability of 0 and omits a null one",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a6453902e6d0b793907e8f891ff87bd0a3de7972"
    )]
    public async Task Keeps_a_turn_probability_of_0_and_omits_a_null_one()
    {
        var session = await Open();
        session.Receive(
            """{"message_type":"partial_transcript","text":"My","turn_probability":0}"""
        );
        session.Receive(
            """{"message_type":"partial_transcript","text":"My phone","turn_probability":null}"""
        );
        session.Committed("My phone.");
        await session.AdvanceAsync(250);

        var parts = await session.Parts;
        AssertPart(
            """{"type":"transcript-partial","id":"session-1:0","text":"My","providerMetadata":{"elevenlabs":{"turnProbability":0}}}""",
            parts[1]
        );
        AssertPart(
            """{"type":"transcript-partial","id":"session-1:0","text":"My phone"}""",
            parts[2]
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns provider warnings in provider metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a6453902e6d0b793907e8f891ff87bd0a3de7972"
    )]
    public async Task Returns_provider_warnings_in_provider_metadata()
    {
        var session = await Open();
        session.Receive("""{"message_type":"warning","warning":"Provider warning."}""");
        session.Committed("Hello");
        await session.AdvanceAsync(250);

        AssertFinishMetadata(
            """{"sessionId":"session-1","warnings":["Provider warning."]}""",
            await session.Parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns the turn probability of partial transcripts",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a6453902e6d0b793907e8f891ff87bd0a3de7972"
    )]
    public async Task Returns_the_turn_probability_of_partial_transcripts()
    {
        var session = await Open();
        session.Receive(
            """{"message_type":"partial_transcript","text":"My phone number is 415","turn_probability":0.08}"""
        );
        session.Committed("My phone number is 415 555 0142.");
        await session.AdvanceAsync(250);

        AssertPart(
            """{"type":"transcript-partial","id":"session-1:0","text":"My phone number is 415","providerMetadata":{"elevenlabs":{"turnProbability":0.08}}}""",
            (await session.Parts)[1]
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "errors the stream when entity redaction fails after the final commit",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public async Task Errors_the_stream_when_entity_redaction_fails_after_the_final_commit()
    {
        var session = await Open(Streaming("""{"entityRedaction":"pii"}"""));
        session.Committed("Hello");
        session.Receive("""{"message_type":"error","error":"Entity detection failed"}""");

        var error = await Assert.ThrowsAnyAsync<AiSdkException>(() => session.Parts);
        Assert.Contains("Entity detection failed", error.Message);
        Assert.NotEmpty(session.Socket.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "errors the stream when the provider rejects the session configuration",
        Coverage = UpstreamCoverage.Covered,
        Commit = "fd3d9336bdb71544a61ba35c8a4596bcc4379774"
    )]
    public async Task Errors_the_stream_when_the_provider_rejects_the_session_configuration()
    {
        var session = await Open("""{"elevenlabs":{"languageCode":"xx"}}""", "scribe_v2_realtime");
        session.Receive(
            """{"message_type":"invalid_request","error":"language_code 'xx' is not supported"}"""
        );

        var error = await Assert.ThrowsAnyAsync<AiSdkException>(() => session.Parts);
        Assert.Contains("language_code 'xx' is not supported", error.Message);
        Assert.NotEmpty(session.Socket.Closes);
    }
}
