// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.ProviderUtils;
using static Vercel.AI.Tests.Upstream.Deepgram.DeepgramSpeechStream.SpeechStreamSupport;

namespace Vercel.AI.Tests.Upstream.Deepgram.DeepgramSpeechStream;

/// <summary>
/// Port of <c>deepgram-speech-stream.test.ts</c> &gt; <c>Deepgram Aura speech streaming</c>. The test that advances
/// fake timers runs with a shorter keepalive interval and waits in real time.
/// </summary>
[Collection("MockWebSocket")]
public sealed class DeepgramAuraSpeechStreamingTests
{
    private const string Prefix =
        "packages/deepgram/src/deepgram-speech-stream.test.ts::Deepgram Aura speech streaming::";
    private const string Commit = "743e15b5f5ae46b2365b56a66efc94fd0ce35d93";
    private const string AuraMetadata =
        """{"type":"Metadata","request_id":"request-id","model_name":"aura-2-thalia-en","model_version":"2025-04-07.0","model_uuid":"model-uuid"}""";
    private const string Flushed = """{"type":"Flushed","sequence_id":0}""";

    public DeepgramAuraSpeechStreamingTests()
    {
        MockWebSocket.Reset();
    }

    private static MockWebSocket Socket => MockWebSocket.Instances[0];

    private static JsonNode Node(string json) => JsonNode.Parse(json)!;

    private static async Task<List<SpeechModelStreamPart>> OpenAndFinishAsync(
        MockWebSocket socket,
        Task<List<SpeechModelStreamPart>> parts,
        int sent
    )
    {
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= sent);
        await Wait.FlushAsync();
        socket.Message(Node(Flushed));
        await Wait.FlushAsync();
        socket.ServerClose(1000);
        return await parts;
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "uses the /v1/speak endpoint, the composed Aura voice, auth subprotocols, and options",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Uses_the_v1_speak_endpoint_the_composed_Aura_voice_auth_subprotocols_and_options()
    {
        var result = await DoStreamAsync(
            Model("aura-2"),
            Text("Hello"),
            voice: "thalia",
            language: "en",
            speed: 1.1,
            outputFormat: new SpeechAudioFormat("audio/pcm", 16000),
            headers: new Dictionary<string, string> { ["X-Request"] = "request" },
            providerOptions: """{"deepgram":{"mipOptOut":true,"tag":["one","two"]}}"""
        );
        var socket = Socket;
        Assert.Equal("wss://api.deepgram.com/v1/speak", socket.Url.GetLeftPart(UriPartial.Path));
        Assert.Equal(
            new[] { "encoding", "mip_opt_out", "model", "sample_rate", "speed", "tag", "tag" },
            Query(socket.Url).Select(pair => pair.Key).OrderBy(key => key, StringComparer.Ordinal)
        );
        var query = QueryMap(socket.Url);
        Assert.Equal("aura-2-thalia-en", query["model"]);
        Assert.Equal("linear16", query["encoding"]);
        Assert.Equal("16000", query["sample_rate"]);
        Assert.Equal("1.1", query["speed"]);
        Assert.Equal("true", query["mip_opt_out"]);
        Assert.Equal(
            new[] { "one", "two" },
            Query(socket.Url).Where(pair => pair.Key == "tag").Select(pair => pair.Value)
        );
        Assert.Equal(new[] { "token", "test-key" }, socket.Protocols);
        Assert.Equal("Token test-key", socket.Headers!["authorization"]);
        Assert.Equal("request", socket.Headers["x-request"]);
        Assert.DoesNotContain("test-key", Json(result.RequestBody));
        await CancelAsync(result);
        Assert.NotEmpty(socket.Closes);
    }

    [Theory]
    [InlineData("aura-2", "thalia", "aura-2-thalia-en")]
    [InlineData("aura", "asteria", "aura-asteria-en")]
    [InlineData("aura-2-helena-en", null, "aura-2-helena-en")]
    [UpstreamTest(
        Prefix + "streams %s with voice %j as %s at the 24 kHz PCM default",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Streams_the_model_with_the_voice_as_the_upstream_model_at_the_24_kHz_PCM_default(
        string modelId,
        string? voice,
        string upstream
    )
    {
        var result = await DoStreamAsync(Model(modelId), Text("Hello"), voice: voice);
        Assert.Equal("/v1/speak", Socket.Url.AbsolutePath);
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["model"] = upstream,
                ["encoding"] = "linear16",
                ["sample_rate"] = "24000",
            },
            QueryMap(Socket.Url)
        );
        await CancelAsync(result);
    }

    [Theory]
    [InlineData("audio/pcmu", "mulaw")]
    [InlineData("audio/pcma", "alaw")]
    [UpstreamTest(
        Prefix + "supports %s at its 8 kHz default",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Supports_the_type_at_its_8_kHz_default(string type, string encoding)
    {
        var result = await DoStreamAsync(
            Model("aura-2"),
            Text("Hello"),
            voice: "thalia",
            outputFormat: new SpeechAudioFormat(type)
        );
        var query = QueryMap(Socket.Url);
        Assert.Equal(encoding, query["encoding"]);
        Assert.Equal("8000", query["sample_rate"]);
        await CancelAsync(result);
    }

    [Theory]
    [InlineData("audio/mpeg", null)]
    [InlineData("audio/pcm", 44100)]
    [InlineData("audio/pcmu", 24000)]
    [UpstreamTest(
        Prefix + "rejects output formats the Aura socket cannot emit, before connecting: %j",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_output_formats_the_Aura_socket_cannot_emit_before_connecting(
        string type,
        int? rate
    )
    {
        var text = new PushText();
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            DoStreamAsync(
                Model("aura-2"),
                text,
                voice: "thalia",
                outputFormat: new SpeechAudioFormat(type, rate)
            )
        );
        Assert.Contains("48000 Hz for Aura", error.Message);
        Assert.True(text.Cancelled);
        Assert.Empty(MockWebSocket.Instances);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "rejects a missing voice for a non-English language as on batch, before connecting",
        Coverage = UpstreamCoverage.Covered,
        Commit = "1b3488c5f9833178778449f449b0884ca7783235"
    )]
    public async Task Rejects_a_missing_voice_for_a_non_English_language_as_on_batch_before_connecting()
    {
        var text = new PushText();
        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            DoStreamAsync(Model("aura-2"), text, language: "es")
        );
        Assert.Contains("requires a `voice` to be set", error.Message);
        Assert.True(text.Cancelled);
        Assert.Empty(MockWebSocket.Instances);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects the callback option before connecting",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_the_callback_option_before_connecting()
    {
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            DoStreamAsync(
                Model("aura-2"),
                Text("Hello"),
                voice: "thalia",
                providerOptions: """{"deepgram":{"callback":"https://example.com/callback"}}"""
            )
        );
        Assert.Equal("providerOptions.deepgram.callback", error.Parameter);
        Assert.Empty(MockWebSocket.Instances);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "warns that expressivity is a Flux option and leaves it off the URL",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Warns_that_expressivity_is_a_Flux_option_and_leaves_it_off_the_URL()
    {
        var result = await DoStreamAsync(
            Model("aura-2"),
            Text(),
            voice: "thalia",
            providerOptions: """{"deepgram":{"expressivity":1}}"""
        );
        var parts = Collect(result);
        var socket = Socket;
        Assert.False(QueryMap(socket.Url).ContainsKey("expressivity"));
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 1);
        await Wait.FlushAsync();
        socket.ServerClose(1000);
        var start = (await parts)[0];
        Assert.Equal("stream-start", start.Type);
        var warning = Assert.Single(start.Warnings!);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("providerOptions.deepgram.expressivity", warning.Feature);
        Assert.Equal(
            "Expressivity is only supported by Flux TTS models and was ignored for \"aura-2\".",
            warning.Details
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "sends text parts as Speak messages, flushes, closes after Flushed, and finishes on the close",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit,
        Note = "The keepalive interval is shortened with DeepgramOptions.FluxKeepaliveInterval instead of fake timers."
    )]
    public async Task Sends_text_parts_as_Speak_messages_flushes_closes_after_Flushed_and_finishes_on_the_close()
    {
        var keepalive = TimeSpan.FromMilliseconds(100);
        var result = await DoStreamAsync(
            Model("aura-2", keepalive),
            Text("Hello ", "", "there."),
            voice: "thalia"
        );
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 3);
        Assert.Equal(new[] { Speak("Hello "), Speak("there."), Flush }, Sent(socket));

        // No keepalive: the Aura socket has no inactivity timeout to reset.
        await Task.Delay(keepalive * 3);
        Assert.Equal(3, socket.Sent.Count);

        socket.Message(Node(Flushed));
        await Wait.UntilAsync(() => socket.Sent.Count == 4);
        Assert.Equal(Close, Sent(socket).Last());
        socket.ServerClose(1000);
        var finish = (await parts).Last();
        Assert.Equal("finish", finish.Type);
        Assert.Equal(12, finish.Usage!.InputCharacters);
        AssertJson("""{"deepgram":{}}""", Json(finish.ProviderMetadata));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "emits audio frames, response metadata, raw chunks, usage, and provider metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Emits_audio_frames_response_metadata_raw_chunks_usage_and_provider_metadata()
    {
        var result = await DoStreamAsync(
            Model("aura-2"),
            Text("Hello there."),
            voice: "thalia",
            includeRawChunks: true
        );
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 2);
        await Wait.FlushAsync();
        socket.Message(Node(AuraMetadata));
        socket.Audio(1, 2);
        socket.Audio();
        socket.Audio(3, 4);
        socket.Message(Node(Flushed));
        await Wait.FlushAsync();
        socket.ServerClose(1000);
        var values = await parts;

        Assert.Equal("stream-start", values[0].Type);
        Assert.Empty(values[0].Warnings!);
        var metadata = Assert.Single(values, part => part.Type == "response-metadata");
        Assert.NotNull(metadata.Timestamp);
        Assert.Equal("aura-2", metadata.ModelId);
        AssertJson(AuraMetadata, Json(metadata.Body));
        var audio = values.Where(part => part.Type == "audio").ToList();
        Assert.Equal(
            new[] { new byte[] { 1, 2 }, new byte[] { 3, 4 } },
            audio.Select(part => part.Audio)
        );
        Assert.All(audio, part =>
        {
            Assert.Equal("audio/pcm", part.AudioFormat!.Type);
            Assert.Equal(24000, part.AudioFormat.Rate);
        });
        var raw = values.Where(part => part.Type == "raw").ToList();
        Assert.Equal(2, raw.Count);
        AssertJson(AuraMetadata, Json(raw[0].RawValue));
        AssertJson(Flushed, Json(raw[1].RawValue));
        var finish = values.Last();
        Assert.Equal("finish", finish.Type);
        Assert.Equal(12, finish.Usage!.InputCharacters);
        AssertJson(
            """{"deepgram":{"modelName":"aura-2-thalia-en","requestId":"request-id"}}""",
            Json(finish.ProviderMetadata)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "counts input characters as Unicode code points",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Counts_input_characters_as_Unicode_code_points()
    {
        var result = await DoStreamAsync(
            Model("aura-2"),
            // 3 code points in 4 UTF-16 code units and 9 UTF-8 bytes.
            Text("é日", "😀"),
            voice: "thalia"
        );
        var parts = Collect(result);
        var values = await OpenAndFinishAsync(Socket, parts, 3);
        var finish = values.Last();
        Assert.Equal("finish", finish.Type);
        Assert.Equal(3, finish.Usage!.InputCharacters);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "closes without a flush when there is no text to speak",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Closes_without_a_flush_when_there_is_no_text_to_speak()
    {
        var result = await DoStreamAsync(Model("aura-2"), Text(), voice: "thalia");
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 1);
        await Wait.FlushAsync();
        Assert.Equal(new[] { Close }, Sent(socket));
        socket.ServerClose(1000);
        var finish = (await parts).Last();
        Assert.Equal("finish", finish.Type);
        Assert.Equal(0, finish.Usage!.InputCharacters);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "ignores a Flushed message before the end of the text",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Ignores_a_Flushed_message_before_the_end_of_the_text()
    {
        var text = new PushText();
        text.Enqueue("Hello.");
        var result = await DoStreamAsync(Model("aura-2"), text, voice: "thalia");
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 1);
        await Wait.FlushAsync();
        socket.Message(Node(Flushed));
        await Wait.FlushAsync();
        Assert.Equal(new[] { Speak("Hello.") }, Sent(socket));
        text.Close();
        await Wait.UntilAsync(() => socket.Sent.Count >= 2);
        await Wait.FlushAsync();
        Assert.Equal(Flush, Sent(socket).Last());
        socket.Message(Node("""{"type":"Flushed","sequence_id":1}"""));
        await Wait.FlushAsync();
        socket.ServerClose(1000);
        Assert.Equal("finish", (await parts).Last().Type);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reports a Warning as a non-fatal error part and keeps streaming",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Reports_a_Warning_as_a_non_fatal_error_part_and_keeps_streaming()
    {
        var result = await DoStreamAsync(Model("aura-2"), Text("Hello."), voice: "thalia");
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 2);
        await Wait.FlushAsync();
        socket.Message(
            Node(
                """{"type":"Warning","code":"FLUSH_LIMIT","description":"Too many flush messages."}"""
            )
        );
        socket.Audio(1, 2);
        socket.Message(Node(Flushed));
        await Wait.FlushAsync();
        socket.ServerClose(1000);
        var values = await parts;
        var errors = values.Where(part => part.Type == "error").ToList();
        var error = Assert.Single(errors);
        Assert.Equal(
            "Deepgram speech stream warning: Too many flush messages.",
            error.Error!.Message
        );
        Assert.Single(values, part => part.Type == "audio");
        Assert.Equal("finish", values.Last().Type);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [UpstreamTest(
        Prefix + "errors the stream on %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Errors_the_stream_on_a_close_before_Close_is_sent_or_an_abnormal_close_after_it(
        int scenario
    )
    {
        var result = await DoStreamAsync(Model("aura-2"), Text("Hello"), voice: "thalia");
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 2);
        await Wait.FlushAsync();
        string message;
        if (scenario == 0)
        {
            socket.ServerClose(1000);
            message = "closed before completion (1000).";
        }
        else
        {
            socket.Message(Node(Flushed));
            await Wait.FlushAsync();
            socket.ServerClose(1011, "server error");
            message = "closed before completion (1011): server error";
        }

        var failure = await ErrorOf(parts);
        Assert.Contains(message, failure.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "aborts an active connection and cancels a pending text read",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Aborts_an_active_connection_and_cancels_a_pending_text_read()
    {
        using var abort = new CancellationTokenSource();
        var text = new PushText();
        var result = await DoStreamAsync(
            Model("aura-2"),
            text,
            voice: "thalia",
            abortSignal: abort.Token,
            abortReason: new Exception("stop")
        );
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        abort.Cancel();
        var failure = await ErrorOf(parts);
        Assert.Contains("stop", failure.Message);
        await Wait.UntilAsync(() => text.Cancelled);
        Assert.NotEmpty(socket.Closes);
        Assert.Empty(socket.Sent);
    }

    [Theory]
    [InlineData("helena")]
    [InlineData("aura-2-helena-en")]
    [InlineData("aura-2-thalia-es")]
    [InlineData("flux-thalia-en")]
    [UpstreamTest(
        Prefix + "errors the stream when a text part requests another voice (%s)",
        Coverage = UpstreamCoverage.Covered,
        Commit = "1b3488c5f9833178778449f449b0884ca7783235"
    )]
    public async Task Errors_the_stream_when_a_text_part_requests_another_voice(string partVoice)
    {
        var result = await DoStreamAsync(
            Model("aura-2"),
            Text("Hello", new SpeechTextPart("Hi", partVoice)),
            voice: "thalia"
        );
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        var failure = await ErrorOf(parts);
        Assert.Contains("single voice per stream (\"thalia\")", failure.Message);
        Assert.NotEmpty(socket.Closes);
    }

    [Theory]
    [InlineData("aura-2", "aura-2-thalia-en", "thalia")]
    [InlineData("aura-2", "thalia", "aura-2-thalia-en")]
    [InlineData("aura-2", null, "aura-2-thalia")]
    [UpstreamTest(
        Prefix + "accepts %s voice %j in a text part of voice %j",
        Coverage = UpstreamCoverage.Covered,
        Commit = "1b3488c5f9833178778449f449b0884ca7783235"
    )]
    public async Task Accepts_the_voice_of_the_stream_in_a_text_part(
        string modelId,
        string? voice,
        string partVoice
    )
    {
        var result = await DoStreamAsync(
            Model(modelId),
            Text("Hello", new SpeechTextPart(" again", partVoice)),
            voice: voice
        );
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 2);
        Assert.Contains(Speak(" again"), Sent(socket));
        await CancelAsync(result);
    }

    [Theory]
    [InlineData("nova-3")]
    [InlineData("aura-3")]
    [InlineData("Aura-2")]
    [InlineData("")]
    [InlineData("aura-2-thalia")]
    [InlineData("aura-2-en")]
    [UpstreamTest(
        Prefix + "rejects %j, which is neither Flux nor an Aura voice, before connecting",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_an_ID_that_is_neither_Flux_nor_an_Aura_voice_before_connecting(
        string modelId
    )
    {
        var text = new PushText();
        var error = await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            DoStreamAsync(Model(modelId), text, voice: "thalia")
        );
        Assert.Contains("requires a Flux TTS or Aura voice", error.Message);
        Assert.True(text.Cancelled);
        Assert.Empty(MockWebSocket.Instances);
    }

    // The rule applies to the dialed ID, so a full ID and the same ID composed from a family, voice and language are
    // treated alike.
    [Theory]
    [InlineData("AURA-2-THALIA-EN", null, null, "AURA-2-THALIA-EN")]
    [InlineData("aura-2-thalia-EN", null, null, "aura-2-thalia-EN")]
    [InlineData("aura-2", "Thalia", null, "aura-2-Thalia-en")]
    [InlineData("aura-2-thalia-eng", null, null, "aura-2-thalia-eng")]
    [InlineData("aura-2-thalia-en-us", null, null, "aura-2-thalia-en-us")]
    [InlineData("aura-2", "thalia", "en-US", "aura-2-thalia-en-US")]
    [InlineData("aura-2-thalia-en?x=1", null, null, "aura-2-thalia-en?x=1")]
    [InlineData("x-aura-2-thalia-en", null, null, "x-aura-2-thalia-en")]
    [UpstreamTest(
        Prefix + "rejects an ID with %s before connecting",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_an_ID_with_an_invalid_shape_before_connecting(
        string modelId,
        string? voice,
        string? language,
        string dialed
    )
    {
        var error = await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            DoStreamAsync(Model(modelId), Text("Hello"), voice: voice, language: language)
        );
        Assert.Contains("\"" + dialed + "\" is not one", error.Message);
        Assert.Empty(MockWebSocket.Instances);
    }

    [Theory]
    [InlineData("aura-2", "thalia", "es", "aura-2-thalia-es")]
    [InlineData("aura", "asteria", null, "aura-asteria-en")]
    [UpstreamTest(
        Prefix + "streams %s composed with %j as %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Streams_the_model_composed_with_the_call_options_as_the_dialed_ID(
        string modelId,
        string voice,
        string? language,
        string dialed
    )
    {
        var result = await DoStreamAsync(
            Model(modelId),
            Text("Hello"),
            voice: voice,
            language: language
        );
        Assert.Equal(dialed, QueryMap(Socket.Url)["model"]);
        await CancelAsync(result);
    }

    [Theory]
    [InlineData("aura-2-agustina-es")]
    [InlineData("aura-2-ama-ja")]
    [InlineData("aura-zeus-en")]
    [UpstreamTest(
        Prefix + "streams the documented voice ID %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Streams_the_documented_voice_ID(string modelId)
    {
        var result = await DoStreamAsync(Model(modelId), Text("Hola"));
        Assert.Equal(modelId, QueryMap(Socket.Url)["model"]);
        await CancelAsync(result);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "fails the stream on an Error message, as on Flux",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Fails_the_stream_on_an_Error_message_as_on_Flux()
    {
        var result = await DoStreamAsync(Model("aura-2"), Text("Hello"), voice: "thalia");
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 2);
        await Wait.FlushAsync();
        socket.Message(
            Node("""{"type":"Error","code":"SOME_ERROR","description":"Something failed."}""")
        );
        var failure = await ErrorOf(parts);
        Assert.Contains("Deepgram speech stream error: Something failed.", failure.Message);
        Assert.NotEmpty(socket.Closes);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [UpstreamTest(
        Prefix + "ignores %s, as on Flux, and finishes normally",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Ignores_an_unknown_type_or_a_Flux_only_message_as_on_Flux_and_finishes_normally(
        int scenario
    )
    {
        var result = await DoStreamAsync(Model("aura-2"), Text("Hello."), voice: "thalia");
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 2);
        await Wait.FlushAsync();
        var sessionMetadata = JsonNode.Parse(SessionMetadata.ToJsonString())!;
        sessionMetadata["total_billable_character_count"] = 99;
        socket.Message(scenario == 0 ? Node("""{"type":"Mystery"}""") : sessionMetadata);
        socket.Message(Node("""{"type":"Cleared","sequence_id":0}"""));
        socket.Audio(1, 2);
        socket.Message(Node(Flushed));
        await Wait.FlushAsync();
        socket.ServerClose(1000);
        var values = await parts;
        Assert.DoesNotContain(values, part => part.Type == "error");
        Assert.Single(values, part => part.Type == "audio");
        // The finish comes from the close after `Close`, with the SDK's count, not from a Flux-only message.
        var finish = values.Last();
        Assert.Equal("finish", finish.Type);
        Assert.Equal(6, finish.Usage!.InputCharacters);
        AssertJson("""{"deepgram":{}}""", Json(finish.ProviderMetadata));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [UpstreamTest(
        Prefix + "keeps a surrogate pair split %s together and counts it once",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keeps_a_surrogate_pair_split_together_and_counts_it_once(int scenario)
    {
        var (input, sent, characters) = scenario switch
        {
            0 => (new[] { "Hi \ud83d", "\ude00 there" }, new[] { "Hi ", "\ud83d\ude00 there" }, 10),
            1 => (new[] { "\ud83d", "\ude00" }, new[] { "\ud83d\ude00" }, 1),
            _ => (new[] { "Hi \ud83d" }, new[] { "Hi ", @"\ud83d" }, 4),
        };
        var result = await DoStreamAsync(
            Model("aura-2"),
            Text(input.Cast<object>().ToArray()),
            voice: "thalia"
        );
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= sent.Length + 1);
        await Wait.FlushAsync();
        Assert.Equal(sent.Select(Speak).Append(Flush), Sent(socket));
        socket.Message(Node(Flushed));
        await Wait.FlushAsync();
        socket.ServerClose(1000);
        var finish = (await parts).Last();
        Assert.Equal("finish", finish.Type);
        Assert.Equal(characters, finish.Usage!.InputCharacters);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts text parts that name the stream voice of a full Aura voice ID",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Accepts_text_parts_that_name_the_stream_voice_of_a_full_Aura_voice_ID()
    {
        var result = await DoStreamAsync(
            Model("aura-asteria-en"),
            Text(new SpeechTextPart("Hi.", "asteria"))
        );
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 2);
        await Wait.FlushAsync();
        Assert.Equal(new[] { Speak("Hi."), Flush }, Sent(socket));
        socket.Message(Node(Flushed));
        await Wait.FlushAsync();
        socket.ServerClose(1000);
        Assert.Equal("finish", (await parts).Last().Type);
    }
}
