// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.GoogleVertexGeminiTranscriptionModel;

/// <summary>Port of <c>google-vertex-gemini-transcription-model.test.ts</c> &gt; <c>doStream</c>.</summary>
[Collection("MockWebSocket")]
public sealed class DoStreamTests
{
    private const string Prefix =
        "packages/google-vertex/src/gemini-transcription/google-vertex-gemini-transcription-model.test.ts::doStream::";
    private static readonly AudioFormat Pcm16 = new AudioFormat("audio/pcm", 16000);

    [Fact]
    [UpstreamTest(
        Prefix + "streams transcription over the Vertex Live API WebSocket",
        Coverage = UpstreamCoverage.Partial
    )]
    // Partial: upstream asserts finish.usage equals the raw usageMetadata object. Here Usage is an OperationUsage, so
    // the test asserts InputTokens and the raw object through ProviderMetadata (see #1327).
    public async Task Streams_transcription_over_the_Vertex_Live_API_WebSocket()
    {
        var audio = new AudioChunkStream();
        audio.Write(new byte[] { 1, 2, 3 });
        audio.Complete();
        var result = await StreamAsync(
            CreateModel(),
            audio,
            Pcm16,
            "{\"googleVertex\":{\"customVocabulary\":[\"Gemini\"],\"mode\":\"SMART\"}}"
        );

        var parts = Collect(result);
        var ws = MockWebSocket.Instances[0];
        Assert.Equal(
            "wss://us-central1-aiplatform.googleapis.com/ws/google.cloud.aiplatform.v1.LlmBidiService/BidiGenerateContent",
            ws.Url.ToString()
        );
        Assert.Equal("Bearer test-oauth-token", ws.Headers!["Authorization"]);

        ws.Open();
        await Wait.UntilAsync(() => ws.Sent.Count == 1);
        await Wait.FlushAsync();

        // Audio is gated on setupComplete: only the setup message was sent.
        Assert.Single(ws.Sent);
        JsonAssert.Equal(
            JsonNode.Parse((string)ws.Sent[0]),
            "{\"setup\":{\"model\":\"projects/test-project/locations/us-central1/publishers/google/models/gemini-3.5-transcribe-live\",\"inputAudioTranscription\":{\"customVocabulary\":[\"Gemini\"],\"mode\":\"SMART\"}}}"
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

        ws.Message(
            new JsonObject
            {
                ["serverContent"] = new JsonObject
                {
                    ["interimInputTranscription"] = new JsonObject { ["text"] = "hel" },
                },
            }
        );
        ws.Message(
            new JsonObject
            {
                ["serverContent"] = new JsonObject
                {
                    ["inputTranscription"] = new JsonObject
                    {
                        ["text"] = "hello world.",
                        ["finished"] = true,
                    },
                },
            }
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
                "transcript-final",
                "finish",
            },
            all.Select(part => part.Type).ToArray()
        );
        Assert.Empty(all[0].Warnings!);
        Assert.Equal("google-segment-0", all[1].Id);
        Assert.Equal("hel", all[1].Text);
        Assert.Equal("google-segment-0", all[2].Id);
        Assert.Equal("hello world.", all[2].Delta);
        Assert.Equal("google-segment-0", all[3].Id);
        Assert.Equal("hello world.", all[3].Text);
        var finish = all[4];
        Assert.Equal("hello world.", finish.Text);
        Assert.Empty(finish.Segments!);
        Assert.Null(finish.Language);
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
        Prefix + "falls back to the latest interim partial when no final segment arrives",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Falls_back_to_the_latest_interim_partial_when_no_final_segment_arrives()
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
            new JsonObject
            {
                ["serverContent"] = new JsonObject
                {
                    ["interimInputTranscription"] = new JsonObject { ["text"] = "hello world." },
                },
            }
        );
        ws.Message(
            new JsonObject { ["serverContent"] = new JsonObject { ["interactionStatus"] = "IDLE" } }
        );

        var finish = (await parts).Last();
        Assert.Equal("finish", finish.Type);
        Assert.Equal("hello world.", finish.Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "completes each segment on generationComplete and finishes once server VAD ended the speech at the end of the audio",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Completes_each_segment_on_generationComplete_and_finishes_once_server_VAD_ended_the_speech_at_the_end_of_the_audio()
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
    public async Task Falls_back_to_the_grace_period_when_the_audio_ends_in_silence_after_the_last_segment()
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
    public async Task Waits_for_buffered_audio_segments_when_the_audio_was_sent_faster_than_real_time()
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
    public async Task Transcribes_the_audio_as_a_single_turn_when_automatic_activity_detection_is_disabled()
    {
        var audio = new AudioChunkStream();
        var result = await StreamAsync(
            CreateModel(),
            audio,
            Pcm16,
            "{\"googleVertex\":{\"streaming\":{\"automaticActivityDetection\":{\"disabled\":true}}}}"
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
    public async Task Finishes_when_a_manual_activity_contains_no_speech()
    {
        var audio = new AudioChunkStream();
        var result = await StreamAsync(
            CreateModel(),
            audio,
            Pcm16,
            "{\"googleVertex\":{\"streaming\":{\"automaticActivityDetection\":{\"disabled\":true}}}}"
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
    public async Task Errors_when_the_socket_closes_before_the_audio_ended()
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
    [UpstreamTest(
        Prefix + "rejects streaming on unary model ids",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_streaming_on_unary_model_ids()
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
    public async Task Rejects_non_16kHz_PCM_input_audio()
    {
        var audio = new AudioChunkStream();
        audio.Write(new byte[] { 1 });
        audio.Complete();
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            StreamAsync(CreateModel(), audio, new AudioFormat("audio/pcm", 24000), "{}")
        );
        Assert.Contains("only supports 16kHz 16-bit PCM input audio", error.Message);
    }

    private static ITranscriptionCaller CreateModel(
        string modelId = "gemini-3.5-transcribe-live",
        int finishGraceMs = 5000
    )
    {
        MockWebSocket.Reset();
        var provider = GoogleVertexProvider.Create(
            new VertexOptions
            {
                Project = "test-project",
                Region = "us-central1",
                ApiKey = "test-oauth-token",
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
        string providerOptions
    )
    {
        var call = new TranscriptionStreamCall(
            audio,
            format,
            OperationJson.ToDictionary(OperationJson.Parse(providerOptions)),
            new Dictionary<string, string?>(),
            null,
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
