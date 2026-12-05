// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Tests.Upstream.ProviderUtils;
using static Vercel.AI.Tests.Upstream.Deepgram.DeepgramSpeechStream.SpeechStreamSupport;

namespace Vercel.AI.Tests.Upstream.Deepgram.DeepgramSpeechStream;

/// <summary>
/// Port of <c>deepgram-speech-stream.test.ts</c> &gt; <c>Deepgram speech streaming</c>. The tests that advance fake
/// timers by <c>KEEPALIVE_INTERVAL_MS</c> run with a shorter keepalive interval, set through
/// <c>DeepgramOptions.FluxKeepaliveInterval</c>, and wait in real time.
/// </summary>
[Collection("MockWebSocket")]
public sealed class DeepgramSpeechStreamingTests
{
    private const string Prefix =
        "packages/deepgram/src/deepgram-speech-stream.test.ts::Deepgram speech streaming::";
    private const string Commit = "743e15b5f5ae46b2365b56a66efc94fd0ce35d93";
    private static readonly TimeSpan Keepalive = TimeSpan.FromMilliseconds(250);

    public DeepgramSpeechStreamingTests()
    {
        MockWebSocket.Reset();
    }

    private static MockWebSocket Socket => MockWebSocket.Instances[0];

    [Fact]
    [UpstreamTest(
        Prefix
            + "uses the /v2/speak endpoint, the composed Flux voice, auth subprotocols, and options",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Uses_the_v2_speak_endpoint_the_composed_Flux_voice_auth_subprotocols_and_options()
    {
        var result = await DoStreamAsync(
            Model(),
            Text("Hello"),
            voice: "haley",
            language: "en",
            speed: 1.1,
            outputFormat: new SpeechAudioFormat("audio/pcm", 16000),
            headers: new Dictionary<string, string> { ["X-Request"] = "request" },
            providerOptions: """{"deepgram":{"expressivity":1,"mipOptOut":true,"tag":["one","two"]}}"""
        );
        var socket = Socket;
        Assert.Equal("wss://api.deepgram.com/v2/speak", socket.Url.GetLeftPart(UriPartial.Path));
        var query = QueryMap(socket.Url);
        Assert.Equal("flux-haley-en", query["model"]);
        Assert.Equal("linear16", query["encoding"]);
        Assert.Equal("16000", query["sample_rate"]);
        Assert.Equal("1.1", query["speed"]);
        Assert.Equal("1", query["expressivity"]);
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

    [Fact]
    [UpstreamTest(
        Prefix + "defaults to 24 kHz PCM and passes full Flux voice IDs through",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Defaults_to_24_kHz_PCM_and_passes_full_Flux_voice_IDs_through()
    {
        var result = await DoStreamAsync(Model("flux-kit-en"), Text("Hello"));
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["model"] = "flux-kit-en",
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
            Model(),
            Text("Hello"),
            voice: "haley",
            outputFormat: new SpeechAudioFormat(type)
        );
        var query = QueryMap(Socket.Url);
        Assert.Equal(encoding, query["encoding"]);
        Assert.Equal("8000", query["sample_rate"]);
        await CancelAsync(result);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "forwards text parts as Speak messages, flushes, and closes once the turn is complete",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Forwards_text_parts_as_Speak_messages_flushes_and_closes_once_the_turn_is_complete()
    {
        var result = await DoStreamAsync(Model(), Text("Hello ", "", "there."), voice: "haley");
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 3);
        await Wait.FlushAsync();
        // `Close` waits for the turn to finish synthesizing.
        Assert.Equal(new[] { Speak("Hello "), Speak("there."), Flush }, Sent(socket));
        socket.Message(SpeechMetadata);
        await Wait.UntilAsync(() => socket.Sent.Count == 4);
        Assert.Equal(Close, Sent(socket).Last());
        socket.Message(SessionMetadata);
        await parts;
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "keeps the session alive while the final turn is synthesized after the end of the input",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit,
        Note = "The keepalive interval is shortened with DeepgramOptions.FluxKeepaliveInterval instead of fake timers."
    )]
    public async Task Keeps_the_session_alive_while_the_final_turn_is_synthesized_after_the_end_of_the_input()
    {
        var result = await DoStreamAsync(
            Model(keepalive: Keepalive),
            Text("A long final part."),
            voice: "haley"
        );
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 2);
        Assert.Equal(new[] { Speak("A long final part."), Flush }, Sent(socket).Take(2));

        // Synthesizing the rest of the turn takes longer than the server's 60 s inactivity timeout.
        socket.Audio(1, 2);
        await Wait.UntilAsync(() => socket.Sent.Count >= 4);
        Assert.Equal(new[] { Configure, Configure }, Sent(socket).Skip(2).Take(2));

        socket.Message(SpeechMetadata);
        await Wait.UntilAsync(() => Sent(socket).Contains(Close));
        Assert.Equal(Close, Sent(socket).Last());

        // No keepalive follows `Close`.
        var sent = socket.Sent.Count;
        await Task.Delay(Keepalive * 2);
        Assert.Equal(sent, socket.Sent.Count);
        socket.Message(SessionMetadata);
        Assert.Equal("finish", (await parts).Last().Type);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "aborts an active connection, cancels a pending text read, and stops keepalives",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit,
        Note = "The keepalive interval is shortened with DeepgramOptions.FluxKeepaliveInterval instead of fake timers."
    )]
    public async Task Aborts_an_active_connection_cancels_a_pending_text_read_and_stops_keepalives()
    {
        using var abort = new CancellationTokenSource();
        var text = new PushText();
        var result = await DoStreamAsync(
            Model(keepalive: Keepalive),
            text,
            voice: "haley",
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
        await Task.Delay(Keepalive * 2);
        Assert.Empty(socket.Sent);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "propagates an error from the text producer mid-stream without flushing",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit,
        Note = "The keepalive interval is shortened with DeepgramOptions.FluxKeepaliveInterval instead of fake timers."
    )]
    public async Task Propagates_an_error_from_the_text_producer_mid_stream_without_flushing()
    {
        var text = new PushText();
        text.Enqueue("Hello");
        var result = await DoStreamAsync(Model(keepalive: Keepalive), text, voice: "haley");
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count == 1);
        text.Fail(new Exception("model failed"));
        var failure = await ErrorOf(parts);
        Assert.Contains("model failed", failure.Message);
        Assert.NotEmpty(socket.Closes);
        // Neither Flush, Close, nor a keepalive follows a failed input.
        await Task.Delay(Keepalive * 2);
        Assert.Equal(new[] { Speak("Hello") }, Sent(socket));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "emits audio frames, response metadata, usage, and provider metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Emits_audio_frames_response_metadata_usage_and_provider_metadata()
    {
        var result = await DoStreamAsync(
            Model(),
            Text("Hello there."),
            voice: "haley",
            includeRawChunks: true
        );
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 2);
        await Wait.FlushAsync();
        socket.Message(Connected);
        socket.Message(JsonNode.Parse("""{"type":"SpeechStarted","speech_id":"dg_sp_1"}""")!);
        socket.Audio(1, 2);
        socket.Audio();
        socket.Audio(3, 4);
        socket.Message(SessionMetadata);
        var values = await parts;

        Assert.Equal("stream-start", values[0].Type);
        Assert.Empty(values[0].Warnings!);
        var metadata = Assert.Single(values, part => part.Type == "response-metadata");
        Assert.NotNull(metadata.Timestamp);
        Assert.Equal("flux", metadata.ModelId);
        AssertJson(Connected, metadata.Body);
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
        Assert.Equal(3, raw.Count);
        AssertJson(Connected, raw[0].RawValue);
        AssertJson("""{"type":"SpeechStarted","speech_id":"dg_sp_1"}""", Json(raw[1].RawValue));
        AssertJson(SessionMetadata, raw[2].RawValue);
        var finish = values.Last();
        Assert.Equal("finish", finish.Type);
        Assert.Equal(11, finish.Usage!.InputCharacters);
        AssertJson(
            """{"total_audio_duration_ms":1200,"total_input_character_count":12,"total_billable_character_count":11}""",
            Json(finish.Usage.Raw)
        );
        AssertJson(
            """{"deepgram":{"modelName":"haley","charCount":11,"requestId":"request-id"}}""",
            Json(finish.ProviderMetadata)
        );
        Assert.Contains(1000, socket.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "skips the flush when there is no text to speak",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Skips_the_flush_when_there_is_no_text_to_speak()
    {
        var result = await DoStreamAsync(Model(), Text(), voice: "haley");
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 1);
        await Wait.FlushAsync();
        Assert.Equal(new[] { Close }, Sent(socket));
        var metadata = JsonNode.Parse(SessionMetadata.ToJsonString())!;
        metadata["total_billable_character_count"] = 0;
        socket.Message(metadata);
        var finish = (await parts).Last();
        Assert.Equal("finish", finish.Type);
        Assert.Equal(0, finish.Usage!.InputCharacters);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "warns about batch-only provider options, instructions, and an ignored voice",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Warns_about_batch_only_provider_options_instructions_and_an_ignored_voice()
    {
        var result = await DoStreamAsync(
            Model("flux-haley-en"),
            Text("Hello"),
            voice: "kit",
            instructions: "Speak slowly.",
            providerOptions: """{"deepgram":{"encoding":"mp3","bitRate":48000}}"""
        );
        var parts = Collect(result);
        var socket = Socket;
        var query = QueryMap(socket.Url);
        Assert.Equal("flux-haley-en", query["model"]);
        Assert.Equal("linear16", query["encoding"]);
        Assert.False(query.ContainsKey("bit_rate"));
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 2);
        await Wait.FlushAsync();
        socket.Message(SessionMetadata);
        var start = (await parts)[0];
        Assert.Equal("stream-start", start.Type);
        Assert.Equal(
            new[]
            {
                "voice",
                "providerOptions.deepgram.encoding",
                "providerOptions.deepgram.bitRate",
                "instructions",
            },
            start.Warnings!.Select(warning =>
                warning.Type == "unsupported" ? warning.Feature : warning.Type
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps caller-controlled voice and language values on a single warning line",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keeps_caller_controlled_voice_and_language_values_on_a_single_warning_line()
    {
        var result = await DoStreamAsync(
            Model("flux-haley-en"),
            Text("Hello"),
            voice: "kit\nAI SDK Warning (deepgram.speech / flux-haley-en): forged\r\u2028line",
            language: "en\rAI SDK Warning (deepgram.speech / flux-haley-en): forged\n\u2029line"
        );
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 2);
        await Wait.FlushAsync();
        socket.Message(SessionMetadata);
        var start = (await parts)[0];
        var warnings = start.Warnings!;
        Assert.Equal(2, warnings.Count);
        Assert.Equal("unsupported", warnings[0].Type);
        Assert.Equal("voice", warnings[0].Feature);
        Assert.Equal(
            @"Deepgram TTS models embed the voice in the model ID. The voice parameter ""kit\nAI SDK Warning (deepgram.speech / flux-haley-en): forged\r\u2028line"" was ignored. Use the model ID to select a voice (e.g., ""aura-2-helena-en"").",
            warnings[0].Details
        );
        Assert.Equal("unsupported", warnings[1].Type);
        Assert.Equal("language", warnings[1].Feature);
        Assert.Equal(
            @"Deepgram TTS models are language-specific via the model ID. Language parameter ""en\rAI SDK Warning (deepgram.speech / flux-haley-en): forged\n\u2029line"" was ignored. Select a model with the appropriate language suffix (e.g., ""-en"" for English).",
            warnings[1].Details
        );
        foreach (var warning in warnings)
        {
            var text = warning.Feature + " " + (warning.Details ?? "");
            Assert.Single(text.Split('\r', '\n', '\u2028', '\u2029'));
        }
    }

    [Theory]
    [InlineData("audio/mpeg", null)]
    [InlineData("audio/pcm", 22050)]
    [InlineData("audio/pcmu", 24000)]
    [UpstreamTest(
        Prefix + "rejects output formats the socket cannot emit: %j",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_output_formats_the_socket_cannot_emit(string type, int? rate)
    {
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            DoStreamAsync(
                Model(),
                Text("Hello"),
                voice: "haley",
                outputFormat: new SpeechAudioFormat(type, rate)
            )
        );
        Assert.Contains("raw audio only", error.Message);
        Assert.Empty(MockWebSocket.Instances);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects the callback option",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_the_callback_option()
    {
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            DoStreamAsync(
                Model(),
                Text("Hello"),
                voice: "haley",
                providerOptions: """{"deepgram":{"callback":"https://example.com/callback"}}"""
            )
        );
        Assert.Contains("callback", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "errors the stream when a text part requests another voice",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Errors_the_stream_when_a_text_part_requests_another_voice()
    {
        var result = await DoStreamAsync(
            Model(),
            Text("Hello", new SpeechTextPart("Hi", "kit")),
            voice: "haley"
        );
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        var failure = await ErrorOf(parts);
        Assert.Contains("single voice per stream (\"haley\")", failure.Message);
        Assert.NotEmpty(socket.Closes);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [UpstreamTest(
        Prefix + "errors the stream on %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Errors_the_stream_on_a_fatal_error_event_or_a_close_before_the_session_totals(
        int scenario
    )
    {
        var result = await DoStreamAsync(Model(), Text("Hello"), voice: "haley");
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 2);
        await Wait.FlushAsync();
        string message;
        if (scenario == 0)
        {
            socket.Message(
                JsonNode.Parse(
                    """{"type":"Error","code":"DATA-0002","description":"Inline pause is not supported."}"""
                )!
            );
            message = "Deepgram speech stream error: Inline pause is not supported.";
        }
        else
        {
            socket.ServerClose(1011, "server error");
            message = "closed before completion (1011): server error";
        }

        var failure = await ErrorOf(parts);
        Assert.Contains(message, failure.Message);
        Assert.NotEmpty(socket.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "keeps an idle session alive with empty Configure messages and stops on cancellation",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit,
        Note = "The keepalive interval is shortened with DeepgramOptions.FluxKeepaliveInterval instead of fake timers."
    )]
    public async Task Keeps_an_idle_session_alive_with_empty_Configure_messages_and_stops_on_cancellation()
    {
        var text = new PushText();
        text.Enqueue("Hello");
        var result = await DoStreamAsync(Model(keepalive: Keepalive), text, voice: "haley");
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 3);
        Assert.Equal(new[] { Speak("Hello"), Configure, Configure }, Sent(socket).Take(3));
        await CancelAsync(result);
        await Wait.UntilAsync(() => text.Cancelled);
        await Task.Delay(Keepalive / 2);
        var sent = socket.Sent.Count;
        await Task.Delay(Keepalive * 2);
        Assert.Equal(sent, socket.Sent.Count);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps the session alive while waiting for the first text part",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit,
        Note = "The keepalive interval is shortened with DeepgramOptions.FluxKeepaliveInterval instead of fake timers."
    )]
    public async Task Keeps_the_session_alive_while_waiting_for_the_first_text_part()
    {
        var text = new PushText();
        var result = await DoStreamAsync(Model(keepalive: Keepalive), text, voice: "haley");
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();

        // A slow text producer (e.g. a reasoning model) sends nothing for longer than the server's 60 s inactivity
        // timeout.
        await Wait.UntilAsync(() => socket.Sent.Count >= 2);
        Assert.Equal(new[] { Configure, Configure }, Sent(socket).Take(2));

        text.Enqueue("Hello");
        text.Close();
        await Wait.UntilAsync(() => Sent(socket).Contains(Flush));
        Assert.Equal(new[] { Speak("Hello"), Flush }, Sent(socket).Skip(2));
        socket.Message(SpeechMetadata);
        await Wait.UntilAsync(() => Sent(socket).Contains(Close));
        Assert.Equal(Close, Sent(socket).Last());

        // No keepalive follows `Close`.
        var sent = socket.Sent.Count;
        await Task.Delay(Keepalive * 2);
        Assert.Equal(sent, socket.Sent.Count);
        socket.Message(SessionMetadata);
        await parts;
    }

    [Fact]
    [UpstreamTest(
        Prefix + "handles an already aborted request without opening a socket",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Handles_an_already_aborted_request_without_opening_a_socket()
    {
        using var abort = new CancellationTokenSource();
        abort.Cancel();
        var result = await DoStreamAsync(
            Model(),
            Text("Hello"),
            voice: "haley",
            abortSignal: abort.Token,
            abortReason: new Exception("stop")
        );
        var failure = await ErrorOf(Collect(result));
        Assert.Contains("stop", failure.Message);
        Assert.Empty(MockWebSocket.Instances);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "stops submitting text while queued audio is over the budget and resumes when the consumer reads",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Stops_submitting_text_while_queued_audio_is_over_the_budget_and_resumes_when_the_consumer_reads()
    {
        var text = new PushText();
        var result = await DoStreamAsync(Model(), text, voice: "haley");
        var socket = Socket;
        socket.Open();
        await Wait.FlushAsync();

        text.Enqueue("First.");
        await Wait.UntilAsync(() => socket.Sent.Count == 1);
        Assert.Equal(new[] { Speak("First.") }, Sent(socket));

        // The server synthesizes more audio than the consumer has read.
        var frameBytes = (int)(Budget / 2) + 1024;
        socket.Audio(new byte[frameBytes]);
        socket.Audio(new byte[frameBytes]);
        await Wait.FlushAsync();

        // The next text part is not submitted while the queue is over the budget.
        text.Enqueue("Second.");
        await Wait.FlushAsync();
        Assert.Equal(new[] { Speak("First.") }, Sent(socket));

        // Reading one frame makes room, so the pending part is submitted.
        await using var reader = result.Stream.GetAsyncEnumerator();
        Assert.True(await reader.MoveNextAsync()); // stream-start
        Assert.True(await reader.MoveNextAsync()); // first audio frame
        await Wait.UntilAsync(() => socket.Sent.Count == 2);
        Assert.Equal(new[] { Speak("First."), Speak("Second.") }, Sent(socket));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "delivers every audio frame unchanged to a draining consumer",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Delivers_every_audio_frame_unchanged_to_a_draining_consumer()
    {
        var result = await DoStreamAsync(Model(), Text("Hello"), voice: "haley");
        var parts = Collect(result);
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 2);
        await Wait.FlushAsync();

        var frameBytes = (int)(Budget / 2) + 1;
        var frames = new[]
        {
            Enumerable.Repeat((byte)1, frameBytes).ToArray(),
            Enumerable.Repeat((byte)2, frameBytes).ToArray(),
        };
        foreach (var frame in frames)
        {
            socket.Audio(frame);
        }

        socket.Message(SessionMetadata);

        var audio = AudioOf(await parts);
        Assert.Equal(frames.Select(frame => frame.Length), audio.Select(frame => frame.Length));
        for (var index = 0; index < frames.Length; index++)
        {
            Assert.True(frames[index].AsSpan().SequenceEqual(audio[index]));
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "closes the socket when the consumer cancels during a backpressure pause",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Closes_the_socket_when_the_consumer_cancels_during_a_backpressure_pause()
    {
        var text = new PushText();
        var result = await DoStreamAsync(Model(), text, voice: "haley");
        var socket = Socket;
        socket.Open();
        await Wait.FlushAsync();

        text.Enqueue("First.");
        await Wait.UntilAsync(() => socket.Sent.Count == 1);
        socket.Audio(new byte[Budget + 1]);
        await Wait.FlushAsync();
        // Reading the next part blocks on the full audio queue.
        text.Enqueue("Second.");
        await Wait.FlushAsync();
        Assert.Equal(new[] { Speak("First.") }, Sent(socket));

        await CancelAsync(result);
        Assert.NotEmpty(socket.Closes);
        await Wait.UntilAsync(() => text.Cancelled);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects and closes without hanging when aborted during a backpressure pause",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_and_closes_without_hanging_when_aborted_during_a_backpressure_pause()
    {
        using var abort = new CancellationTokenSource();
        var text = new PushText();
        var result = await DoStreamAsync(
            Model(),
            text,
            voice: "haley",
            abortSignal: abort.Token,
            abortReason: new Exception("stop")
        );
        var socket = Socket;
        socket.Open();
        await Wait.FlushAsync();

        text.Enqueue("First.");
        await Wait.UntilAsync(() => socket.Sent.Count == 1);
        socket.Audio(new byte[Budget + 1]);
        await Wait.FlushAsync();
        text.Enqueue("Second.");
        await Wait.FlushAsync();
        Assert.Equal(new[] { Speak("First.") }, Sent(socket));

        abort.Cancel();
        var failure = await ErrorOf(Collect(result));
        Assert.Contains("stop", failure.Message);
        Assert.NotEmpty(socket.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps the session alive while paused, then resumes, flushes, and closes",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit,
        Note = "The keepalive interval is shortened with DeepgramOptions.FluxKeepaliveInterval instead of fake timers."
    )]
    public async Task Keeps_the_session_alive_while_paused_then_resumes_flushes_and_closes()
    {
        var text = new PushText();
        var result = await DoStreamAsync(Model(keepalive: Keepalive), text, voice: "haley");
        var socket = Socket;
        socket.Open();
        await Wait.FlushAsync();

        text.Enqueue("First.");
        await Wait.UntilAsync(() => socket.Sent.Count == 1);
        Assert.Equal(new[] { Speak("First.") }, Sent(socket));

        // Fill the audio queue; the next part pauses before it is submitted.
        socket.Audio(new byte[Budget + 1]);
        await Wait.FlushAsync();
        text.Enqueue("Second.");
        await Wait.FlushAsync();
        Assert.Equal(new[] { Speak("First.") }, Sent(socket));

        // The keepalive still runs while text submission is paused.
        await Wait.UntilAsync(() => socket.Sent.Count >= 2);
        Assert.Equal(new[] { Speak("First."), Configure }, Sent(socket).Take(2));

        // Draining makes room, the pending part is submitted, and the turn ends.
        await using var reader = result.Stream.GetAsyncEnumerator();
        Assert.True(await reader.MoveNextAsync()); // stream-start
        Assert.True(await reader.MoveNextAsync()); // audio frame
        await Wait.UntilAsync(() => Sent(socket).Contains(Speak("Second.")));
        Assert.Equal(Speak("Second."), Sent(socket).Skip(2).First());

        text.Close();
        await Wait.UntilAsync(() => Sent(socket).Contains(Flush));
        Assert.Equal(Flush, Sent(socket).Last());
        socket.Message(SpeechMetadata);
        await Wait.UntilAsync(() => Sent(socket).Contains(Close));
        Assert.Equal(Close, Sent(socket).Last());

        // Omit the server's billable count so the local `sentCharacters` total is exercised: "First." + "Second." is
        // 13 characters.
        var metadata = JsonNode.Parse(SessionMetadata.ToJsonString())!.AsObject();
        metadata.Remove("total_billable_character_count");
        socket.Message(metadata);
        SpeechModelStreamPart? last = null;
        while (await reader.MoveNextAsync())
        {
            last = reader.Current;
        }

        Assert.Equal("finish", last!.Type);
        Assert.Equal(13, last.Usage!.InputCharacters);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "errors without hanging when the socket closes during a backpressure pause",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Errors_without_hanging_when_the_socket_closes_during_a_backpressure_pause()
    {
        var text = new PushText();
        var result = await DoStreamAsync(Model(), text, voice: "haley");
        var socket = Socket;
        socket.Open();
        await Wait.FlushAsync();

        text.Enqueue("First.");
        await Wait.UntilAsync(() => socket.Sent.Count == 1);
        socket.Audio(new byte[Budget + 1]);
        await Wait.FlushAsync();
        text.Enqueue("Second.");
        await Wait.FlushAsync();
        Assert.Equal(new[] { Speak("First.") }, Sent(socket));

        socket.ServerClose(1011, "server error");
        await Wait.FlushAsync();
        var failure = await ErrorOf(Collect(result));
        Assert.Contains("closed before completion (1011): server error", failure.Message);
        Assert.NotEmpty(socket.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "delivers audio received during a backpressure pause to a consumer that drains",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Delivers_audio_received_during_a_backpressure_pause_to_a_consumer_that_drains()
    {
        var text = new PushText();
        var result = await DoStreamAsync(Model(), text, voice: "haley");
        var socket = Socket;
        socket.Open();
        await Wait.FlushAsync();

        text.Enqueue("First.");
        await Wait.UntilAsync(() => socket.Sent.Count == 1);
        var frameBytes = (int)(Budget / 2) + 1024;
        var frames = new[]
        {
            Enumerable.Repeat((byte)3, frameBytes).ToArray(),
            Enumerable.Repeat((byte)4, frameBytes).ToArray(),
        };
        foreach (var frame in frames)
        {
            socket.Audio(frame);
        }

        await Wait.FlushAsync();
        text.Enqueue("Second.");
        await Wait.FlushAsync();
        // Paused: the second part is not submitted yet.
        Assert.Equal(new[] { Speak("First.") }, Sent(socket));

        // A consumer that now drains receives the queued audio unchanged.
        var parts = Collect(result);
        socket.Message(SessionMetadata);
        var audio = AudioOf(await parts);
        Assert.Equal(frames.Select(frame => frame.Length), audio.Select(frame => frame.Length));
        for (var index = 0; index < frames.Length; index++)
        {
            Assert.True(frames[index].AsSpan().SequenceEqual(audio[index]));
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends each part as it arrives, split surrogates included",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_each_part_as_it_arrives_split_surrogates_included()
    {
        var result = await DoStreamAsync(
            Model(),
            Text("Hi \ud83d", "\ude00 there"),
            voice: "haley"
        );
        var socket = Socket;
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 3);
        await Wait.FlushAsync();
        Assert.Equal(
            new[]
            {
                @"{""type"":""Speak"",""text"":""Hi \ud83d""}",
                @"{""type"":""Speak"",""text"":""\ude00 there""}",
                Flush,
            },
            Sent(socket)
        );
        await CancelAsync(result);
    }
}
