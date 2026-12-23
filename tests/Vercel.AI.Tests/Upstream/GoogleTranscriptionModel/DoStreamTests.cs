// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.GoogleTranscriptionModel;

/// <summary>Port of <c>google-transcription-model.test.ts</c> &gt; <c>doStream</c>.</summary>
[Collection("MockWebSocket")]
public sealed class DoStreamTests
{
    private const string Prefix =
        "packages/google/src/transcription/google-transcription-model.test.ts::doStream::";
    private static readonly AudioFormat Pcm16 = new AudioFormat("audio/pcm", 16000);

    [Fact]
    [UpstreamTest(
        Prefix + "streams transcription over the Gemini Live API WebSocket",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task streams_transcription_over_the_Gemini_Live_API_WebSocket()
    {
        var audio = new AudioChunkStream();
        audio.Write(new byte[] { 1, 2, 3 });
        audio.Complete();
        var result = await StreamAsync(
            CreateModel(),
            audio,
            Pcm16,
            "{\"google\":{\"customVocabulary\":[\"Gemini\"],\"languageCodes\":[\"en-US\"]}}"
        );

        var parts = Collect(result);
        var ws = MockWebSocket.Instances[0];
        Assert.Equal(
            "wss://generativelanguage.googleapis.com/ws/google.ai.generativelanguage.v1beta.GenerativeService.BidiGenerateContent?key=test-api-key",
            ws.Url.ToString()
        );

        ws.Open();
        await Wait.UntilAsync(() => ws.Sent.Count == 1);
        await Wait.FlushAsync();

        // Audio is gated on setupComplete: only the setup message was sent.
        Assert.Single(ws.Sent);
        JsonAssert.Equal(
            JsonNode.Parse((string)ws.Sent[0]),
            "{\"setup\":{\"model\":\"models/gemini-3.5-transcribe-live\",\"inputAudioTranscription\":{\"languageCodes\":[\"en-US\"],\"customVocabulary\":[\"Gemini\"]}}}"
        );

        ws.Message(new JsonObject { ["setupComplete"] = new JsonObject() });
        await Wait.UntilAsync(() => ws.Sent.Count == 3);

        // Audio chunk + audioStreamEnd.
        JsonAssert.Equal(
            JsonNode.Parse((string)ws.Sent[1]),
            "{\"realtimeInput\":{\"audio\":{\"data\":\"AQID\",\"mimeType\":\"audio/pcm;rate=16000\"}}}"
        );
        JsonAssert.Equal(
            JsonNode.Parse((string)ws.Sent[2]),
            "{\"realtimeInput\":{\"audioStreamEnd\":true}}"
        );

        ws.Message(Content("interimInputTranscription", new JsonObject { ["text"] = "hel" }));
        ws.Message(
            Content(
                "inputTranscription",
                new JsonObject { ["text"] = "hello ", ["languageCode"] = "en-US" }
            )
        );
        ws.Message(
            Content(
                "inputTranscription",
                new JsonObject { ["text"] = "world.", ["finished"] = true }
            )
        );
        ws.Message(
            new JsonObject
            {
                ["usageMetadata"] = new JsonObject { ["promptTokenCount"] = 7 },
                ["serverContent"] = new JsonObject
                {
                    ["turnComplete"] = true,
                    ["interactionStatus"] = "IDLE",
                },
            }
        );

        var all = await parts;
        Assert.Equal(
            new[]
            {
                "stream-start",
                "transcript-partial",
                "transcript-delta",
                "transcript-delta",
                "transcript-final",
                "finish",
            },
            all.Select(part => part.Type).ToArray()
        );
        Assert.Empty(all[0].Warnings!);
        Assert.Equal("google-segment-0", all[1].Id);
        Assert.Equal("hel", all[1].Text);
        Assert.Equal("google-segment-0", all[2].Id);
        Assert.Equal("hello ", all[2].Delta);
        Assert.Equal("google-segment-0", all[3].Id);
        Assert.Equal("world.", all[3].Delta);
        Assert.Equal("google-segment-0", all[4].Id);
        Assert.Equal("hello world.", all[4].Text);
        var finish = all[5];
        Assert.Equal("hello world.", finish.Text);
        Assert.Empty(finish.Segments!);
        Assert.Equal("en-US", finish.Language);
        Assert.Null(finish.DurationInSeconds);
        JsonAssert.Equal(finish.UsageValue!.Value, "{\"promptTokenCount\":7}");
        JsonAssert.Equal(
            finish.ProviderMetadata!.Value,
            "{\"google\":{\"usageMetadata\":{\"promptTokenCount\":7}}}"
        );
        Assert.Contains(1000, ws.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "passes the SMART transcription mode into the live setup",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task passes_the_SMART_transcription_mode_into_the_live_setup()
    {
        var audio = new AudioChunkStream();
        audio.Write(new byte[] { 1, 2 });
        audio.Complete();
        var result = await StreamAsync(
            CreateModel(),
            audio,
            Pcm16,
            "{\"google\":{\"mode\":\"SMART\"}}"
        );

        var parts = Collect(result);
        var ws = MockWebSocket.Instances[0];
        ws.Open();
        await Wait.UntilAsync(() => ws.Sent.Count == 1);

        JsonAssert.Equal(
            JsonNode.Parse((string)ws.Sent[0]),
            "{\"setup\":{\"model\":\"models/gemini-3.5-transcribe-live\",\"inputAudioTranscription\":{\"mode\":\"SMART\"}}}"
        );

        ws.Message(new JsonObject { ["setupComplete"] = new JsonObject() });
        await Wait.UntilAsync(() => ws.Sent.Count == 3);
        ws.Message(
            Content("inputTranscription", new JsonObject { ["text"] = "hi", ["finished"] = true })
        );
        ws.Message(Content("interactionStatus", "IDLE"));
        Assert.NotNull(await parts);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts the pre-launch REQUIRES_ACTION interaction status as idle",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task accepts_the_pre_launch_REQUIRES_ACTION_interaction_status_as_idle()
    {
        var audio = new AudioChunkStream();
        audio.Write(new byte[] { 1, 2 });
        audio.Complete();
        var result = await StreamAsync(CreateModel(), audio, Pcm16, "{}");

        var parts = Collect(result);
        var ws = MockWebSocket.Instances[0];
        ws.Open();
        ws.Message(new JsonObject { ["setupComplete"] = new JsonObject() });
        await Wait.UntilAsync(() => ws.Sent.Count == 3);

        ws.Message(
            Content("inputTranscription", new JsonObject { ["text"] = "hi", ["finished"] = true })
        );
        ws.Message(Content("interactionStatus", "REQUIRES_ACTION"));

        var last = (await parts).Last();
        Assert.Equal("finish", last.Type);
        Assert.Equal("hi", last.Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "falls back to the latest interim partial when no final segment arrives",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task falls_back_to_the_latest_interim_partial_when_no_final_segment_arrives()
    {
        var audio = new AudioChunkStream();
        audio.Write(new byte[] { 1, 2 });
        audio.Complete();
        var result = await StreamAsync(CreateModel(), audio, Pcm16, "{}");

        var parts = Collect(result);
        var ws = MockWebSocket.Instances[0];
        ws.Open();
        ws.Message(new JsonObject { ["setupComplete"] = new JsonObject() });
        await Wait.UntilAsync(() => ws.Sent.Count == 3);

        ws.Message(Content("interimInputTranscription", new JsonObject { ["text"] = "hello wor" }));
        ws.Message(
            Content("interimInputTranscription", new JsonObject { ["text"] = "hello world." })
        );
        ws.Message(Content("interactionStatus", "IDLE"));

        var all = await parts;
        var final = all[^2];
        Assert.Equal("transcript-final", final.Type);
        Assert.Equal("google-segment-0", final.Id);
        Assert.Equal("hello world.", final.Text);
        Assert.Equal("finish", all[^1].Type);
        Assert.Equal("hello world.", all[^1].Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "finishes with accumulated text when the server closes after audio ended",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task finishes_with_accumulated_text_when_the_server_closes_after_audio_ended()
    {
        var audio = new AudioChunkStream();
        audio.Write(new byte[] { 1, 2 });
        audio.Complete();
        var result = await StreamAsync(CreateModel(), audio, Pcm16, "{}");

        var parts = Collect(result);
        var ws = MockWebSocket.Instances[0];
        ws.Open();
        ws.Message(new JsonObject { ["setupComplete"] = new JsonObject() });
        await Wait.UntilAsync(() => ws.Sent.Count == 3);

        ws.Message(Content("inputTranscription", new JsonObject { ["text"] = "partial words" }));
        ws.ServerClose(1000);

        var last = (await parts).Last();
        Assert.Equal("finish", last.Type);
        Assert.Equal("partial words", last.Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "completes each segment on generationComplete and finishes once server VAD ended the speech at the end of the audio",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task completes_each_segment_on_generationComplete_and_finishes_once_server_VAD_ended_the_speech_at_the_end_of_the_audio()
    {
        var audio = new AudioChunkStream();
        var result = await StreamAsync(CreateModel(), audio, Pcm16, "{}");

        var parts = Collect(result);
        var ws = MockWebSocket.Instances[0];
        ws.Open();
        ws.Message(new JsonObject { ["setupComplete"] = new JsonObject() });
        await Wait.UntilAsync(() => ws.Sent.Count == 1);

        // 5 seconds of 16kHz 16-bit audio:
        audio.Write(new byte[5 * 32000]);
        await Wait.UntilAsync(() => ws.Sent.Count == 2);

        // server-side VAD completes a segment while audio is still streaming:
        ws.Message(
            JsonNode
                .Parse("""{"voiceActivity":{"type":"ACTIVITY_START","audioOffset":"0.280s"}}""")!
                .AsObject()
        );
        ws.Message(
            JsonNode
                .Parse(
                    """{"serverContent":{"inputTranscription":{"text":"It was delivered into Earth orbit"}}}"""
                )!
                .AsObject()
        );
        ws.Message(JsonNode.Parse("""{"serverContent":{"generationComplete":true}}""")!.AsObject());
        ws.Message(
            JsonNode
                .Parse("""{"voiceActivity":{"type":"ACTIVITY_END","audioOffset":"2s"}}""")!
                .AsObject()
        );
        await Wait.FlushAsync();

        // the audio ends during the next segment:
        ws.Message(
            JsonNode
                .Parse("""{"voiceActivity":{"type":"ACTIVITY_START","audioOffset":"3s"}}""")!
                .AsObject()
        );
        await Wait.FlushAsync();
        audio.Complete();
        await Wait.UntilAsync(() => ws.Sent.Count == 3);
        await Wait.FlushAsync();
        JsonAssert.Equal(
            JsonNode.Parse((string)ws.Sent[^1]),
            "{\"realtimeInput\":{\"audioStreamEnd\":true}}"
        );
        Assert.False(parts.IsCompleted);

        // the server transcribes the rest and ends the speech at the end of the audio:
        ws.Message(
            JsonNode
                .Parse(
                    """{"serverContent":{"inputTranscription":{"text":"on October 18th, 1989."}}}"""
                )!
                .AsObject()
        );
        ws.Message(JsonNode.Parse("""{"serverContent":{"generationComplete":true}}""")!.AsObject());
        ws.Message(
            JsonNode
                .Parse("""{"voiceActivity":{"type":"ACTIVITY_END","audioOffset":"5s"}}""")!
                .AsObject()
        );

        var all = await parts;
        Assert.Equal(
            new[]
            {
                "stream-start",
                "transcript-delta",
                "transcript-final",
                "transcript-delta",
                "transcript-final",
                "finish",
            },
            all.Select(part => part.Type).ToArray()
        );
        Assert.Empty(all[0].Warnings!);
        Assert.Equal("google-segment-0", all[1].Id);
        Assert.Equal("It was delivered into Earth orbit", all[1].Delta);
        Assert.Equal("google-segment-0", all[2].Id);
        Assert.Equal("It was delivered into Earth orbit", all[2].Text);
        Assert.Equal("google-segment-1", all[3].Id);
        Assert.Equal("on October 18th, 1989.", all[3].Delta);
        Assert.Equal("google-segment-1", all[4].Id);
        Assert.Equal("on October 18th, 1989.", all[4].Text);
        var finish = all[5];
        Assert.Equal("It was delivered into Earth orbit on October 18th, 1989.", finish.Text);
        Assert.Empty(finish.Segments!);
        Assert.Null(finish.Language);
        Assert.Null(finish.DurationInSeconds);
        Assert.Null(finish.UsageValue);
        Assert.Null(finish.ProviderMetadata);
        Assert.Contains(1000, ws.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "falls back to the grace period when the audio ends in silence after the last segment",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task falls_back_to_the_grace_period_when_the_audio_ends_in_silence_after_the_last_segment()
    {
        var audio = new AudioChunkStream();
        var result = await StreamAsync(CreateModel(finishGraceMs: 50), audio, Pcm16, "{}");

        var parts = Collect(result);
        var ws = MockWebSocket.Instances[0];
        ws.Open();
        ws.Message(new JsonObject { ["setupComplete"] = new JsonObject() });
        await Wait.UntilAsync(() => ws.Sent.Count == 1);

        // 4 seconds of 16kHz 16-bit audio, with speech ending at 2 seconds:
        audio.Write(new byte[4 * 32000]);
        await Wait.UntilAsync(() => ws.Sent.Count == 2);
        ws.Message(
            JsonNode
                .Parse("""{"voiceActivity":{"type":"ACTIVITY_START","audioOffset":"0.280s"}}""")!
                .AsObject()
        );
        ws.Message(
            JsonNode
                .Parse("""{"serverContent":{"inputTranscription":{"text":"hello."}}}""")!
                .AsObject()
        );
        ws.Message(JsonNode.Parse("""{"serverContent":{"generationComplete":true}}""")!.AsObject());
        ws.Message(
            JsonNode
                .Parse("""{"voiceActivity":{"type":"ACTIVITY_END","audioOffset":"2s"}}""")!
                .AsObject()
        );
        await Wait.FlushAsync();

        // the server sends nothing after audioStreamEnd:
        Assert.False(parts.IsCompleted);
        audio.Complete();
        await Wait.UntilAsync(() => ws.Sent.Count == 3);

        // the 50 ms grace period finishes the stream:
        var finish = (await parts.WaitAsync(TimeSpan.FromSeconds(10))).Last();
        Assert.Equal("finish", finish.Type);
        Assert.Equal("hello.", finish.Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "waits for buffered audio segments when the audio was sent faster than real time",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task waits_for_buffered_audio_segments_when_the_audio_was_sent_faster_than_real_time()
    {
        var audio = new AudioChunkStream();
        var result = await StreamAsync(CreateModel(), audio, Pcm16, "{}");

        var parts = Collect(result);
        var ws = MockWebSocket.Instances[0];
        ws.Open();
        ws.Message(new JsonObject { ["setupComplete"] = new JsonObject() });
        await Wait.UntilAsync(() => ws.Sent.Count == 1);

        // 2 seconds of 16kHz 16-bit audio, sent at once:
        audio.Write(new byte[2 * 32000]);
        await Wait.UntilAsync(() => ws.Sent.Count == 2);
        ws.Message(
            JsonNode
                .Parse("""{"voiceActivity":{"type":"ACTIVITY_START","audioOffset":"0.280s"}}""")!
                .AsObject()
        );
        ws.Message(
            JsonNode
                .Parse("""{"serverContent":{"inputTranscription":{"text":"hello."}}}""")!
                .AsObject()
        );
        ws.Message(JsonNode.Parse("""{"serverContent":{"generationComplete":true}}""")!.AsObject());
        ws.Message(
            JsonNode
                .Parse("""{"voiceActivity":{"type":"ACTIVITY_END","audioOffset":"1s"}}""")!
                .AsObject()
        );
        await Wait.FlushAsync();
        audio.Complete();
        await Wait.UntilAsync(() => ws.Sent.Count == 3);
        await Wait.FlushAsync();

        // the server is still processing the rest of the buffered audio:
        Assert.False(parts.IsCompleted);

        ws.Message(
            JsonNode
                .Parse("""{"voiceActivity":{"type":"ACTIVITY_START","audioOffset":"1.200s"}}""")!
                .AsObject()
        );
        ws.Message(
            JsonNode
                .Parse("""{"serverContent":{"inputTranscription":{"text":"world."}}}""")!
                .AsObject()
        );
        ws.Message(JsonNode.Parse("""{"serverContent":{"generationComplete":true}}""")!.AsObject());
        await Wait.FlushAsync();
        Assert.False(parts.IsCompleted);

        ws.Message(
            JsonNode
                .Parse("""{"voiceActivity":{"type":"ACTIVITY_END","audioOffset":"2s"}}""")!
                .AsObject()
        );

        var finish = (await parts).Last();
        Assert.Equal("finish", finish.Type);
        Assert.Equal("hello. world.", finish.Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "transcribes the audio as a single turn when automatic activity detection is disabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task transcribes_the_audio_as_a_single_turn_when_automatic_activity_detection_is_disabled()
    {
        var audio = new AudioChunkStream();
        var result = await StreamAsync(
            CreateModel(),
            audio,
            Pcm16,
            "{\"google\":{\"streaming\":{\"automaticActivityDetection\":{\"disabled\":true}}}}"
        );

        var parts = Collect(result);
        var ws = MockWebSocket.Instances[0];
        ws.Open();
        ws.Message(new JsonObject { ["setupComplete"] = new JsonObject() });
        await Wait.UntilAsync(() => ws.Sent.Count == 2);

        const string realtimeInputConfig = "{\"automaticActivityDetection\":{\"disabled\":true}}";
        JsonAssert.Equal(
            JsonNode.Parse((string)ws.Sent[0])!["setup"]!["realtimeInputConfig"],
            realtimeInputConfig
        );
        JsonAssert.Equal(
            JsonNode.Parse(result.Request!.Body!)!["realtimeInputConfig"],
            realtimeInputConfig
        );

        // 3 seconds of 16kHz 16-bit audio, including a trailing pause:
        audio.Write(new byte[3 * 32000]);
        await Wait.UntilAsync(() => ws.Sent.Count == 3);
        audio.Complete();
        await Wait.UntilAsync(() => ws.Sent.Count == 4);

        var sent = ws.Sent.Select(message => JsonNode.Parse((string)message)!).ToList();
        JsonAssert.Equal(sent[1], "{\"realtimeInput\":{\"activityStart\":{}}}");
        Assert.NotNull(sent[2]["realtimeInput"]!["audio"]);
        JsonAssert.Equal(sent[^1], "{\"realtimeInput\":{\"activityEnd\":{}}}");
        Assert.DoesNotContain(sent, message => message["realtimeInput"]?["audioStreamEnd"] != null);

        ws.Message(
            JsonNode
                .Parse("""{"voiceActivity":{"type":"ACTIVITY_START","audioOffset":"0s"}}""")!
                .AsObject()
        );
        ws.Message(
            JsonNode
                .Parse(
                    """{"serverContent":{"inputTranscription":{"text":"Book a venue. Then ask Sam."}}}"""
                )!
                .AsObject()
        );
        ws.Message(JsonNode.Parse("""{"serverContent":{"generationComplete":true}}""")!.AsObject());
        ws.Message(
            JsonNode
                .Parse("""{"voiceActivity":{"type":"ACTIVITY_END","audioOffset":"3s"}}""")!
                .AsObject()
        );

        var all = await parts;
        var final = Assert.Single(all, part => part.Type == "transcript-final");
        Assert.Equal("google-segment-0", final.Id);
        Assert.Equal("Book a venue. Then ask Sam.", final.Text);
        Assert.Equal("finish", all[^1].Type);
        Assert.Equal("Book a venue. Then ask Sam.", all[^1].Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "finishes when a manual activity contains no speech",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task finishes_when_a_manual_activity_contains_no_speech()
    {
        var audio = new AudioChunkStream();
        var result = await StreamAsync(
            CreateModel(),
            audio,
            Pcm16,
            "{\"google\":{\"streaming\":{\"automaticActivityDetection\":{\"disabled\":true}}}}"
        );

        var parts = Collect(result);
        var ws = MockWebSocket.Instances[0];
        ws.Open();
        ws.Message(new JsonObject { ["setupComplete"] = new JsonObject() });
        await Wait.UntilAsync(() => ws.Sent.Count == 2);

        // 3 seconds of silence:
        audio.Write(new byte[3 * 32000]);
        await Wait.UntilAsync(() => ws.Sent.Count == 3);
        audio.Complete();
        await Wait.UntilAsync(() => ws.Sent.Count == 4);

        // without speech, the server sends no transcript or generationComplete:
        ws.Message(
            JsonNode
                .Parse("""{"voiceActivity":{"type":"ACTIVITY_START","audioOffset":"0s"}}""")!
                .AsObject()
        );
        ws.Message(
            JsonNode
                .Parse("""{"voiceActivity":{"type":"ACTIVITY_END","audioOffset":"3s"}}""")!
                .AsObject()
        );

        var finish = (await parts).Last();
        Assert.Equal("finish", finish.Type);
        Assert.Equal(string.Empty, finish.Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "errors when the socket closes before the audio ended",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task errors_when_the_socket_closes_before_the_audio_ended()
    {
        var result = await StreamAsync(CreateModel(), new AudioChunkStream(), Pcm16, "{}");

        var parts = Collect(result);
        var ws = MockWebSocket.Instances[0];
        ws.Open();
        ws.Message(new JsonObject { ["setupComplete"] = new JsonObject() });
        await Wait.FlushAsync();

        ws.ServerClose(1011, "internal error");
        var error = await Assert.ThrowsAsync<AiSdkException>(() => parts);
        Assert.Contains(
            "closed unexpectedly before finishing (code 1011, reason: internal error)",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "surfaces server error messages", Coverage = UpstreamCoverage.Covered)]
    public async Task surfaces_server_error_messages()
    {
        var audio = new AudioChunkStream();
        audio.Write(new byte[] { 1 });
        audio.Complete();
        var result = await StreamAsync(CreateModel(), audio, Pcm16, "{}");

        var parts = Collect(result);
        var ws = MockWebSocket.Instances[0];
        ws.Open();
        ws.Message(new JsonObject { ["setupComplete"] = new JsonObject() });
        await Wait.FlushAsync();
        ws.Message(
            new JsonObject { ["error"] = new JsonObject { ["message"] = "quota exceeded" } }
        );

        var error = await Assert.ThrowsAsync<AiSdkException>(() => parts);
        Assert.Contains("quota exceeded", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects streaming on unary model ids",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task rejects_streaming_on_unary_model_ids()
    {
        var audio = new AudioChunkStream();
        audio.Write(new byte[] { 1 });
        audio.Complete();
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            StreamAsync(CreateModel("gemini-3.5-transcribe"), audio, Pcm16, "{}")
        );
        Assert.Contains("does not support streaming transcription", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects non-16kHz PCM input audio",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task rejects_non_16kHz_PCM_input_audio()
    {
        var audio = new AudioChunkStream();
        audio.Write(new byte[] { 1 });
        audio.Complete();
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            StreamAsync(CreateModel(), audio, new AudioFormat("audio/pcm", 24000), "{}")
        );
        Assert.Contains("only supports 16kHz 16-bit PCM input audio", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "emits raw chunks when includeRawChunks is set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task emits_raw_chunks_when_includeRawChunks_is_set()
    {
        var audio = new AudioChunkStream();
        audio.Write(new byte[] { 1 });
        audio.Complete();
        var result = await StreamAsync(CreateModel(), audio, Pcm16, "{}", includeRawChunks: true);

        var parts = Collect(result);
        var ws = MockWebSocket.Instances[0];
        ws.Open();
        ws.Message(new JsonObject { ["setupComplete"] = new JsonObject() });
        await Wait.UntilAsync(() => ws.Sent.Count == 3);
        ws.Message(
            Content("inputTranscription", new JsonObject { ["text"] = "ok", ["finished"] = true })
        );
        ws.Message(Content("interactionStatus", "IDLE"));

        Assert.True((await parts).Count(part => part.Type == "raw") > 0);
    }

    private static JsonObject Content(string key, JsonNode value)
    {
        return new JsonObject { ["serverContent"] = new JsonObject { [key] = value } };
    }

    private static ITranscriptionCaller CreateModel(
        string modelId = "gemini-3.5-transcribe-live",
        int finishGraceMs = 5000
    )
    {
        MockWebSocket.Reset();
        var provider = GoogleProvider.Create(
            new GoogleOptions
            {
                ApiKey = "test-api-key",
                WebSocket = MockWebSocket.Factory,
                FinishGraceMs = finishGraceMs,
            }
        );
        return (ITranscriptionCaller)provider.TranscriptionModel(modelId);
    }

    private static async Task<TranscriptionStreamStart> StreamAsync(
        ITranscriptionCaller model,
        AudioChunkStream audio,
        AudioFormat format,
        string providerOptions,
        bool? includeRawChunks = null
    )
    {
        var call = new TranscriptionStreamCall(
            audio,
            format,
            OperationJson.ToDictionary(OperationJson.Parse(providerOptions)),
            new Dictionary<string, string?>(),
            includeRawChunks,
            CancellationToken.None,
            null
        );
        return (await model.DoStreamAsync(call, CancellationToken.None))!;
    }

    private static async Task<List<ModelStreamPart>> Collect(TranscriptionStreamStart start)
    {
        var parts = new List<ModelStreamPart>();
        await foreach (var part in start.Stream.ReadAsync())
        {
            parts.Add(part);
        }

        return parts;
    }
}
