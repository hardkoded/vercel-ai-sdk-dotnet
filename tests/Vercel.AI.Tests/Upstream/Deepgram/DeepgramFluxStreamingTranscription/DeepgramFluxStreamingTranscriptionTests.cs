// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Deepgram;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.Upstream.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.Deepgram.DeepgramFluxStreamingTranscription;

/// <summary>
/// Port of <c>deepgram-flux-streaming-transcription.test.ts</c> &gt; <c>Deepgram Flux streaming transcription</c>.
/// The tests that advance fake timers by <c>KEEPALIVE_INTERVAL_MS</c> run with a 100 ms keepalive interval, set
/// through <c>DeepgramOptions.FluxKeepaliveInterval</c>, and wait in real time.
/// </summary>
[Collection("MockWebSocket")]
public sealed class DeepgramFluxStreamingTranscriptionTests
{
    private const string Prefix =
        "packages/deepgram/src/deepgram-flux-streaming-transcription.test.ts::Deepgram Flux streaming transcription::";
    private const string Commit = "743e15b5f5ae46b2365b56a66efc94fd0ce35d93";
    private const string MipCommit = "29dc37561de0db9e8dad6c6d348d12bf6789dbe2";
    private static readonly TimeSpan Keepalive = TimeSpan.FromMilliseconds(100);
    private static readonly AudioFormat Pcm16 = new AudioFormat("audio/pcm", 16000);

    [Fact]
    [UpstreamTest(
        Prefix + "uses the /v2/listen endpoint, auth subprotocols, and Flux options",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Uses_the_v2_listen_endpoint_auth_subprotocols_and_Flux_options()
    {
        MockWebSocket.Reset();
        var result = await Stream(
            Model("flux-general-multi"),
            Audio(),
            Pcm16,
            headers: new Dictionary<string, string> { ["X-Request"] = "request" },
            providerOptions: @"{""deepgram"":{""keyterm"":""AI SDK"",""redact"":[""numbers"",""aggressive_numbers""],""streaming"":{""eotThreshold"":0.8,""eagerEotThreshold"":0.5,""eotTimeoutMs"":3000,""languageHints"":[""en"",""es""]}}}"
        );
        var socket = MockWebSocket.Instances[0];
        Assert.Equal("wss://api.deepgram.com/v2/listen", socket.Url.GetLeftPart(UriPartial.Path));
        var query = Query(socket.Url);
        Assert.Equal("flux-general-multi", query["model"][0]);
        Assert.Equal("linear16", query["encoding"][0]);
        Assert.Equal("16000", query["sample_rate"][0]);
        Assert.Equal("AI SDK", query["keyterm"][0]);
        Assert.Equal("0.8", query["eot_threshold"][0]);
        Assert.Equal("0.5", query["eager_eot_threshold"][0]);
        Assert.Equal("3000", query["eot_timeout_ms"][0]);
        Assert.Equal(new[] { "numbers", "aggressive_numbers" }, query["redact"]);
        Assert.Equal(new[] { "en", "es" }, query["language_hint"]);
        Assert.Equal(new[] { "token", "test-key" }, socket.Protocols);
        Assert.Equal("Token test-key", socket.Headers!["authorization"]);
        Assert.Equal("request", socket.Headers["x-request"]);
        Assert.DoesNotContain("test-key", result.Request!.Body);
        result.Stream.Cancel();
        Assert.NotEmpty(socket.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "uses the language option as a single language hint for flux-general-multi",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Uses_the_language_option_as_a_single_language_hint_for_flux_general_multi()
    {
        MockWebSocket.Reset();
        var result = await Stream(
            Model("flux-general-multi"),
            Audio(),
            Pcm16,
            providerOptions: @"{""deepgram"":{""language"":""es""}}"
        );
        var query = Query(MockWebSocket.Instances[0].Url);
        Assert.Equal(new[] { "es" }, query["language_hint"]);
        Assert.False(query.ContainsKey("language"));
        result.Stream.Cancel();
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "warns about language hints, Nova-only and batch-only options instead of sending them",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Warns_about_language_hints_Nova_only_and_batch_only_options_instead_of_sending_them()
    {
        MockWebSocket.Reset();
        var result = await Stream(
            Model(),
            Audio(),
            Pcm16,
            providerOptions: @"{""deepgram"":{""smartFormat"":true,""diarize"":false,""streaming"":{""interimResults"":true,""languageHints"":[""es""]}}}"
        );
        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        Assert.Equal(new[] { "model", "encoding", "sample_rate" }, Query(socket.Url).Keys);
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count == 3);
        socket.ServerClose(1005);
        var first = (await parts)[0];
        Assert.Equal("stream-start", first.Type);
        Assert.Equal(
            new[]
            {
                "providerOptions.deepgram.smartFormat",
                "providerOptions.deepgram.streaming.interimResults",
                "providerOptions.deepgram.streaming.languageHints",
            },
            first.Warnings!.Select(warning => warning.Feature)
        );
        Assert.All(first.Warnings!, warning => Assert.Equal("unsupported", warning.Type));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "keeps a paused connection alive with single samples of silence that do not count as audio",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keeps_a_paused_connection_alive_with_single_samples_of_silence_that_do_not_count_as_audio()
    {
        MockWebSocket.Reset();
        var audio = new AudioChunkStream();
        audio.Write(new byte[3200]);
        var result = await Stream(Model(keepalive: Keepalive), audio, Pcm16);
        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        socket.Open();

        // The audio producer pauses (e.g. a muted microphone) for longer than the server's inactivity timeout.
        await Wait.UntilAsync(() => socket.Sent.Count >= 3);
        var sent = socket.Sent;
        Assert.Equal(new byte[3200], (byte[])sent[0]);
        Assert.All(sent.Skip(1), value => Assert.Equal(new byte[] { 0, 0 }, (byte[])value));

        audio.Complete();
        await Wait.UntilAsync(() => socket.Sent.Last() is string);
        Assert.Equal(@"{""type"":""CloseStream""}", socket.Sent.Last());

        // No keepalive follows the end of the input.
        var count = socket.Sent.Count;
        await Task.Delay(Keepalive * 3);
        Assert.Equal(count, socket.Sent.Count);
        socket.ServerClose(1005);
        var finish = (await parts).Last();
        Assert.Equal("finish", finish.Type);
        Assert.Equal(0.1, finish.DurationInSeconds!.Value, 6);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps the connection alive before the first audio and stops on cancellation",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keeps_the_connection_alive_before_the_first_audio_and_stops_on_cancellation()
    {
        MockWebSocket.Reset();
        var result = await Stream(Model(keepalive: Keepalive), new AudioChunkStream(), Pcm16);
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 1);
        Assert.Equal(new byte[] { 0, 0 }, (byte[])socket.Sent[0]);
        result.Stream.Cancel();
        await Task.Delay(Keepalive);
        var count = socket.Sent.Count;
        await Task.Delay(Keepalive * 3);
        Assert.Equal(count, socket.Sent.Count);
    }

    [Theory]
    [InlineData("audio/pcmu", 0xff)]
    [InlineData("audio/pcma", 0xd5)]
    [UpstreamTest(
        Prefix + "uses the silence value of %s for keepalives",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Uses_the_silence_value_of_the_input_format_for_keepalives(
        string type,
        int silence
    )
    {
        MockWebSocket.Reset();
        var result = await Stream(
            Model(keepalive: Keepalive),
            new AudioChunkStream(),
            new AudioFormat(type, 8000)
        );
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 1);
        Assert.Equal(new[] { (byte)silence }, (byte[])socket.Sent[0]);
        result.Stream.Cancel();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "maps eager end-of-turn and resumed-turn events to partial transcripts",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Maps_eager_end_of_turn_and_resumed_turn_events_to_partial_transcripts()
    {
        MockWebSocket.Reset();
        var result = await Stream(
            Model(),
            Audio(),
            Pcm16,
            providerOptions: @"{""deepgram"":{""streaming"":{""eagerEotThreshold"":0.5}}}"
        );
        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        Assert.Equal("0.5", Query(socket.Url)["eager_eot_threshold"][0]);
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count == 3);
        socket.Message(TurnInfo("StartOfTurn", "I would"));
        socket.Message(
            TurnInfo(
                "EagerEndOfTurn",
                "I would like",
                new JsonObject { ["end_of_turn_confidence"] = 0.6 }
            )
        );
        socket.Message(TurnInfo("TurnResumed", "I would like a"));
        socket.Message(
            TurnInfo(
                "EndOfTurn",
                "I would like a coffee.",
                new JsonObject { ["end_of_turn_confidence"] = 0.9, ["trigger"] = "model" }
            )
        );
        socket.ServerClose(1005);
        var values = await parts;

        Assert.Equal(
            new[]
            {
                "transcript-partial|StartOfTurn|I would",
                "transcript-partial|EagerEndOfTurn|I would like",
                "transcript-partial|TurnResumed|I would like a",
                "transcript-final|EndOfTurn|I would like a coffee.",
            },
            values
                .Where(part => part.Type is "transcript-partial" or "transcript-final")
                .Select(part =>
                    part.Type
                    + "|"
                    + part.ProviderMetadata!.Value.GetProperty("deepgram")
                        .GetProperty("event")
                        .GetString()
                    + "|"
                    + part.Text
                )
        );
        Assert.Contains(values, part =>
            part.Type == "transcript-partial"
            && part.ProviderMetadata!.Value.GetRawText()
                == @"{""deepgram"":{""event"":""EagerEndOfTurn"",""turnIndex"":0,""endOfTurnConfidence"":0.6}}"
        );
        // The eager end of turn is not a final transcript: the turn resumed.
        var finish = values.Last();
        Assert.Equal("finish", finish.Type);
        Assert.Equal("I would like a coffee.", finish.Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "warns when disabling something Flux always does, but not for features it lacks",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Warns_when_disabling_something_Flux_always_does_but_not_for_features_it_lacks()
    {
        MockWebSocket.Reset();
        var result = await Stream(
            Model(),
            Audio(),
            Pcm16,
            providerOptions: @"{""deepgram"":{""punctuate"":false,""fillerWords"":false,""diarize"":false,""smartFormat"":false}}"
        );
        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count == 3);
        socket.ServerClose(1005);
        var first = (await parts)[0];
        Assert.Equal("stream-start", first.Type);
        Assert.Equal(
            new[] { "providerOptions.deepgram.punctuate", "providerOptions.deepgram.fillerWords" },
            first.Warnings!.Select(warning => warning.Feature)
        );
        Assert.All(first.Warnings!, warning =>
        {
            Assert.Equal("unsupported", warning.Type);
            Assert.Equal(
                "Deepgram Flux always applies this and it cannot be turned off.",
                warning.Details
            );
        });
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps caller-controlled model IDs on a single warning line",
        Coverage = UpstreamCoverage.Covered,
        Commit = "9f9e0fe2909595d1b173f887e20271cc8614f9e1"
    )]
    public async Task Keeps_caller_controlled_model_IDs_on_a_single_warning_line()
    {
        MockWebSocket.Reset();
        var modelId =
            "flux-general-en\nAI SDK Warning (deepgram.transcription / flux-general-en): forged\r"
            + (char)0x2028
            + "line";
        var result = await Stream(
            Model(modelId),
            Audio(),
            Pcm16,
            providerOptions: @"{""deepgram"":{""language"":""en""}}"
        );
        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count == 3);
        socket.ServerClose(1005);
        var warning = Assert.Single((await parts)[0].Warnings!);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("providerOptions.deepgram.language", warning.Feature);
        Assert.Equal(
            "Language hints are only supported by flux-general-multi and were ignored for flux-general-en\\nAI SDK Warning (deepgram.transcription / flux-general-en): forged\\r\\u2028line.",
            warning.Details
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "aborts an active connection, cancels a pending audio read, and stops keepalives",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Aborts_an_active_connection_cancels_a_pending_audio_read_and_stops_keepalives()
    {
        MockWebSocket.Reset();
        var cancels = 0;
        using var controller = new CancellationTokenSource();
        var result = await Stream(
            Model(keepalive: Keepalive),
            new AudioChunkStream(_ => Interlocked.Increment(ref cancels)),
            Pcm16,
            cancellationToken: controller.Token,
            abortReason: new Exception("stop")
        );
        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        controller.Cancel();
        var failure = await Assert.ThrowsAnyAsync<Exception>(() => parts);
        Assert.Equal("stop", failure.Message);
        Assert.Equal(1, cancels);
        Assert.NotEmpty(socket.Closes);
        await Task.Delay(Keepalive * 3);
        Assert.Empty(socket.Sent);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "propagates errors from the audio producer and closes the socket",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Propagates_errors_from_the_audio_producer_and_closes_the_socket()
    {
        MockWebSocket.Reset();
        var audio = new AudioChunkStream();
        audio.Write(new byte[] { 1, 2 });
        var result = await Stream(Model(keepalive: Keepalive), audio, Pcm16);
        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count == 1);
        audio.Fail(new InvalidOperationException("microphone disconnected"));
        var error = await Assert.ThrowsAnyAsync<Exception>(() => parts);
        Assert.Equal("microphone disconnected", error.Message);
        // The socket close runs on the producer's continuation, so it can land just after the error surfaces.
        await Wait.UntilAsync(() => socket.Closes.Count > 0);
        Assert.NotEmpty(socket.Closes);
        // Neither CloseStream nor a keepalive follows a failed input.
        await Task.Delay(Keepalive * 3);
        Assert.Equal(new byte[] { 1, 2 }, Assert.Single(socket.Sent));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "maps turn events to partial and final transcripts with turn metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Maps_turn_events_to_partial_and_final_transcripts_with_turn_metadata()
    {
        MockWebSocket.Reset();
        var result = await Stream(
            Model("flux-general-multi"),
            Audio(),
            Pcm16,
            includeRawChunks: true
        );
        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count == 3);
        Assert.Equal(@"{""type"":""CloseStream""}", socket.Sent.Last());
        var connected = new JsonObject
        {
            ["type"] = "Connected",
            ["request_id"] = "request-id",
            ["sequence_id"] = 0,
        };
        var endOfTurn = TurnInfo(
            "EndOfTurn",
            "Hola mundo",
            new JsonObject
            {
                ["end_of_turn_confidence"] = 0.9,
                ["trigger"] = "model",
                ["languages"] = new JsonArray("es"),
            }
        );
        socket.Message(connected);
        socket.Message(
            TurnInfo("StartOfTurn", "Hola", new JsonObject { ["languages"] = new JsonArray("es") })
        );
        socket.Message(endOfTurn);
        socket.ServerClose(1005);
        var values = await parts;

        Assert.Contains(values, part =>
            part.Type == "response-metadata"
            && part.Timestamp is not null
            && part.ModelId == "flux-general-multi"
            && part.Body!.Value.GetRawText() == connected.ToJsonString()
        );
        Assert.Contains(values, part =>
            part.Type == "raw" && part.Raw!.Value.GetRawText() == endOfTurn.ToJsonString()
        );
        var partial = Assert.Single(values, part => part.Type == "transcript-partial");
        Assert.Equal("Hola", partial.Text);
        Assert.Equal(0, partial.StartSecond);
        Assert.Equal(1.5, partial.DurationInSeconds);
        Assert.Equal(
            @"{""deepgram"":{""event"":""StartOfTurn"",""turnIndex"":0,""endOfTurnConfidence"":0.1,""languages"":[""es""]}}",
            partial.ProviderMetadata!.Value.GetRawText()
        );
        var final = Assert.Single(values, part => part.Type == "transcript-final");
        Assert.Equal("Hola mundo", final.Text);
        Assert.Equal(0, final.StartSecond);
        Assert.Equal(1.5, final.EndSecond);
        Assert.Equal(
            @"{""deepgram"":{""event"":""EndOfTurn"",""turnIndex"":0,""endOfTurnConfidence"":0.9,""trigger"":""model"",""languages"":[""es""]}}",
            final.ProviderMetadata!.Value.GetRawText()
        );
        var finish = values.Last();
        Assert.Equal("finish", finish.Type);
        Assert.Equal("Hola mundo", finish.Text);
        Assert.Equal(
            new[] { ("Hola", 0d, 0.4), ("mundo", 0.5, 0.9) },
            finish.Segments!.Select(segment =>
                (segment.Text, segment.StartSecond, Math.Round(segment.EndSecond, 6))
            )
        );
        Assert.Equal("es", finish.Language);
        Assert.Equal(1, finish.DurationInSeconds);
        Assert.Contains(1000, socket.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "finishes on a close without a status code and treats the last update of the open turn as final",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Finishes_on_a_close_without_a_status_code_and_treats_the_last_update_of_the_open_turn_as_final()
    {
        MockWebSocket.Reset();
        var result = await Stream(Model(), Audio(), Pcm16);
        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count == 3);
        socket.Message(TurnInfo("EndOfTurn", "First turn."));
        socket.Message(TurnInfo("StartOfTurn", "Second", new JsonObject { ["turn_index"] = 1 }));
        socket.Message(TurnInfo("Update", "Second turn", new JsonObject { ["turn_index"] = 1 }));
        socket.ServerClose(1005);
        var values = await parts;

        Assert.Equal(
            new[] { "First turn.", "Second turn" },
            values.Where(part => part.Type == "transcript-final").Select(part => part.Text)
        );
        var finish = values.Last();
        Assert.Equal("finish", finish.Type);
        Assert.Equal("First turn. Second turn", finish.Text);
        Assert.Equal("en", finish.Language);
        Assert.Equal(1, finish.DurationInSeconds);
        // Flux reports no usage summary.
        Assert.Null(finish.Usage);
        Assert.Null(finish.UsageValue);
    }

    [Theory]
    [InlineData("a fatal error event", "language_hint is not supported")]
    [InlineData("an abnormal close code", "closed unexpectedly (1011): server error")]
    [UpstreamTest(
        Prefix + "errors the stream on %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Errors_the_stream_on(string name, string message)
    {
        MockWebSocket.Reset();
        var result = await Stream(Model(), Audio(), Pcm16);
        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count == 3);
        if (name == "a fatal error event")
        {
            socket.Message(
                new JsonObject
                {
                    ["type"] = "Error",
                    ["sequence_id"] = 1,
                    ["code"] = "INVALID_PARAMETER",
                    ["description"] = "language_hint is not supported",
                }
            );
        }
        else
        {
            socket.ServerClose(1011, "server error");
        }

        var error = await Assert.ThrowsAnyAsync<Exception>(() => parts);
        Assert.Contains(message, error.Message);
        Assert.NotEmpty(socket.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "errors the stream when the server closes before the audio input ends",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Errors_the_stream_when_the_server_closes_before_the_audio_input_ends()
    {
        MockWebSocket.Reset();
        var result = await Stream(Model(), new AudioChunkStream(), Pcm16);
        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        await Wait.FlushAsync();
        socket.ServerClose(1005);
        var error = await Assert.ThrowsAnyAsync<Exception>(() => parts);
        Assert.Contains("closed unexpectedly (1005)", error.Message);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [UpstreamTest(
        Prefix + "sends mipOptOut %s as mip_opt_out on /v2/listen",
        Coverage = UpstreamCoverage.Covered,
        Commit = MipCommit
    )]
    public async Task Sends_mipOptOut_as_mip_opt_out_on_v2_listen(bool mipOptOut)
    {
        MockWebSocket.Reset();
        var result = await Stream(
            Model(),
            Audio(),
            Pcm16,
            providerOptions: @"{""deepgram"":{""mipOptOut"":"
                + (mipOptOut ? "true" : "false")
                + "}}"
        );
        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count == 3);
        socket.ServerClose();
        var first = (await parts)[0];
        Assert.Equal("stream-start", first.Type);
        Assert.Empty(first.Warnings!);
        Assert.Equal("/v2/listen", socket.Url.AbsolutePath);
        Assert.Equal(mipOptOut ? "true" : "false", Query(socket.Url)["mip_opt_out"][0]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "omits mip_opt_out on /v2/listen when mipOptOut is unset",
        Coverage = UpstreamCoverage.Covered,
        Commit = MipCommit
    )]
    public async Task Omits_mip_opt_out_on_v2_listen_when_mipOptOut_is_unset()
    {
        MockWebSocket.Reset();
        var result = await Stream(Model(), Audio(), Pcm16);
        Assert.False(Query(MockWebSocket.Instances[0].Url).ContainsKey("mip_opt_out"));
        result.Stream.Cancel();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "omits mip_opt_out on /v2/listen when mipOptOut is null",
        Coverage = UpstreamCoverage.Covered,
        Commit = MipCommit
    )]
    public async Task Omits_mip_opt_out_on_v2_listen_when_mipOptOut_is_null()
    {
        MockWebSocket.Reset();
        var result = await Stream(
            Model(),
            Audio(),
            Pcm16,
            providerOptions: @"{""deepgram"":{""mipOptOut"":null}}"
        );
        Assert.False(Query(MockWebSocket.Instances[0].Url).ContainsKey("mip_opt_out"));
        result.Stream.Cancel();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects unsupported input formats",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_unsupported_input_formats()
    {
        MockWebSocket.Reset();
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            Stream(Model(), Audio(), new AudioFormat("audio/mp3", 16000))
        );
        Assert.Contains("Deepgram streaming requires", error.Message);
        Assert.Empty(MockWebSocket.Instances);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects non-streaming transcription because Flux is streaming-only",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_non_streaming_transcription_because_Flux_is_streaming_only()
    {
        var error = await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            ((ITranscriptionCaller)Model("flux-general-multi")).DoGenerateAsync(
                new TranscriptionModelCall(
                    new byte[] { 1 },
                    "audio/wav",
                    null,
                    new Dictionary<string, string>(),
                    default
                ),
                CancellationToken.None
            )
        );
        Assert.Contains("StreamTranscription", error.Message);
    }

    private static Vercel.AI.Provider.ITranscriptionModel Model(
        string modelId = "flux-general-en",
        TimeSpan? keepalive = null
    )
    {
        return DeepgramProvider
            .Create(
                new DeepgramOptions
                {
                    ApiKey = "test-key",
                    WebSocket = MockWebSocket.Factory,
                    FluxKeepaliveInterval = keepalive,
                }
            )
            .TranscriptionModel(modelId);
    }

    private static async Task<TranscriptionStreamStart> Stream(
        Vercel.AI.Provider.ITranscriptionModel model,
        AudioChunkStream audio,
        AudioFormat format,
        bool? includeRawChunks = null,
        string? providerOptions = null,
        IReadOnlyDictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default,
        Exception? abortReason = null
    )
    {
        var call = new TranscriptionStreamCall(
            audio,
            format,
            OperationJson.ToDictionary(OperationJson.Parse(providerOptions ?? "{}")),
            (IReadOnlyDictionary<string, string?>?)headers ?? new Dictionary<string, string?>(),
            includeRawChunks,
            cancellationToken,
            abortReason
        );
        var start = await ((ITranscriptionCaller)model).DoStreamAsync(call, cancellationToken);
        return start!;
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

    private static Dictionary<string, List<string>> Query(Uri url)
    {
        var query = new Dictionary<string, List<string>>();
        foreach (
            var pair in url.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries)
        )
        {
            var index = pair.IndexOf('=');
            var key = Uri.UnescapeDataString(pair.Substring(0, index).Replace('+', ' '));
            if (!query.TryGetValue(key, out var list))
            {
                query[key] = list = new List<string>();
            }

            list.Add(Uri.UnescapeDataString(pair.Substring(index + 1).Replace('+', ' ')));
        }

        return query;
    }

    // One second of 16 kHz, 16-bit mono PCM, partly base64-encoded.
    private static AudioChunkStream Audio()
    {
        var audio = new AudioChunkStream();
        audio.Write(new byte[31998]);
        audio.Write("AwQ=");
        audio.Write(Array.Empty<byte>());
        audio.Complete();
        return audio;
    }

    private static JsonObject TurnInfo(
        string eventName,
        string transcript,
        JsonObject? overrides = null
    )
    {
        var words = new JsonArray();
        var index = 0;
        foreach (var word in transcript.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            words.Add(
                new JsonObject
                {
                    ["word"] = word,
                    ["confidence"] = 0.9,
                    ["start"] = index * 0.5,
                    ["end"] = (index * 0.5) + 0.4,
                }
            );
            index++;
        }

        var turn = new JsonObject
        {
            ["type"] = "TurnInfo",
            ["request_id"] = "request-id",
            ["sequence_id"] = 1,
            ["event"] = eventName,
            ["turn_index"] = 0,
            ["audio_window_start"] = 0,
            ["audio_window_end"] = 1.5,
            ["transcript"] = transcript,
            ["words"] = words,
            ["end_of_turn_confidence"] = 0.1,
        };
        foreach (var pair in overrides ?? new JsonObject())
        {
            turn[pair.Key] = pair.Value?.DeepClone();
        }

        return turn;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [UpstreamTest(
        Prefix + "sends redactUsage %s as redact_usage on /v2/listen",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Sends_redactUsage_as_redact_usage_on_v2_listen(bool redactUsage)
    {
        var (url, warnings) = await Connect(
            "{\"redactUsage\":" + (redactUsage ? "true" : "false") + "}"
        );
        Assert.Equal("/v2/listen", url.AbsolutePath);
        Assert.Equal(new[] { redactUsage ? "true" : "false" }, Query(url)["redact_usage"]);
        Assert.Empty(warnings);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"redactUsage\":null}")]
    [UpstreamTest(
        Prefix + "omits redact_usage on /v2/listen when redactUsage is %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Omits_redact_usage_on_v2_listen_when_redactUsage_is_unset_or_null(
        string deepgram
    )
    {
        var (url, _) = await Connect(deepgram);
        Assert.False(Query(url).ContainsKey("redact_usage"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends each keyterm entry as its own parameter on /v2/listen",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Sends_each_keyterm_entry_as_its_own_parameter_on_v2_listen()
    {
        var (url, warnings) = await Connect(
            "{\"keyterm\":[\"Acme\",\"Jane Doe\",\"one, two\",\"R&D\",\"C++\",\"Zürich\"]}"
        );
        Assert.Equal(
            new[] { "Acme", "Jane Doe", "one, two", "R&D", "C++", "Zürich" },
            Query(url)["keyterm"]
        );
        Assert.Contains(
            "keyterm=Acme&keyterm=Jane+Doe&keyterm=one%2C+two&keyterm=R%26D&keyterm=C%2B%2B&keyterm=Z%C3%BCrich",
            url.Query,
            StringComparison.Ordinal
        );
        Assert.Empty(warnings);
    }

    [Theory]
    [InlineData("[\"Acme\",\"\"]", "Acme", 1)]
    [InlineData("[\"  \",\"Acme\",\"\\t\"]", "Acme", 1)]
    [InlineData("[\" Acme \"]", " Acme ", 1)]
    [InlineData("[\"\"]", "", 0)]
    [InlineData("[\" \"]", "", 0)]
    [InlineData("[\"\\uFEFF\"]", "", 0)]
    [InlineData("[\"\\u0085\"]", "\u0085", 1)]
    [UpstreamTest(
        Prefix + "skips empty and whitespace-only keyterm entries in %j on /v2/listen",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Skips_empty_and_whitespace_only_keyterm_entries_on_v2_listen(
        string keyterm,
        string expected,
        int count
    )
    {
        var (url, warnings) = await Connect("{\"keyterm\":" + keyterm + "}");
        var sent = Query(url).TryGetValue("keyterm", out var values) ? values : new List<string>();
        Assert.Equal(count == 0 ? Array.Empty<string>() : expected.Split('|'), sent);
        Assert.Empty(warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects a keyterm list with a non-string entry on /v2/listen",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Rejects_a_keyterm_list_with_a_non_string_entry_on_v2_listen()
    {
        await AssertRejects("{\"keyterm\":[\"Acme\",42]}");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends a single empty keyterm string as given on /v2/listen",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Sends_a_single_empty_keyterm_string_as_given_on_v2_listen()
    {
        var (url, _) = await Connect("{\"keyterm\":\"\"}");
        Assert.Equal(new[] { "" }, Query(url)["keyterm"]);
    }

    [Theory]
    [InlineData("\"true\"")]
    [InlineData("1")]
    [InlineData("\"yes\"")]
    [UpstreamTest(
        Prefix + "rejects a non-boolean redactUsage %j on /v2/listen",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Rejects_a_non_boolean_redactUsage_on_v2_listen(string redactUsage)
    {
        await AssertRejects("{\"redactUsage\":" + redactUsage + "}");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends a single keyterm string as one parameter on /v2/listen",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Sends_a_single_keyterm_string_as_one_parameter_on_v2_listen()
    {
        var (url, _) = await Connect("{\"keyterm\":\"Jane Doe\"}");
        Assert.Equal(new[] { "Jane Doe" }, Query(url)["keyterm"]);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"keyterm\":null}")]
    [InlineData("{\"keyterm\":[]}")]
    [UpstreamTest(
        Prefix + "omits keyterm on /v2/listen when keyterm is %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Omits_keyterm_on_v2_listen_when_keyterm_is_unset_null_or_an_empty_list(
        string deepgram
    )
    {
        var (url, warnings) = await Connect(deepgram);
        Assert.False(Query(url).ContainsKey("keyterm"));
        Assert.Empty(warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "does not send detectEntities on /v2/listen and warns, as Flux has no entity detection",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Does_not_send_detectEntities_on_v2_listen_and_warns()
    {
        var (url, warnings) = await Connect("{\"detectEntities\":true}");
        Assert.False(Query(url).ContainsKey("detect_entities"));
        var warning = Assert.Single(warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("providerOptions.deepgram.detectEntities", warning.Feature);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "builds the /v2/listen query with keyterm, mipOptOut and redactUsage",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public async Task Builds_the_v2_listen_query_with_keyterm_mipOptOut_and_redactUsage()
    {
        var (url, _) = await Connect(
            "{\"keyterm\":[\"Acme\",\"Jane Doe\"],\"mipOptOut\":true,\"redactUsage\":true}"
        );
        Assert.Equal(
            "?model=flux-general-en&encoding=linear16&sample_rate=16000&keyterm=Acme&keyterm=Jane+Doe&mip_opt_out=true&redact_usage=true",
            url.Query
        );
    }

    // Opens a session with the options and returns its URL and the warnings on stream-start.
    private static async Task<(Uri Url, IReadOnlyList<OperationWarning> Warnings)> Connect(
        string deepgram
    )
    {
        MockWebSocket.Reset();
        var result = await Stream(
            Model(),
            Audio(),
            Pcm16,
            providerOptions: "{\"deepgram\":" + deepgram + "}"
        );
        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count == 3);
        socket.ServerClose();
        var first = (await parts)[0];
        Assert.Equal("stream-start", first.Type);
        return (socket.Url, first.Warnings!);
    }

    private static async Task AssertRejects(string deepgram)
    {
        MockWebSocket.Reset();
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            Stream(Model(), Audio(), Pcm16, providerOptions: "{\"deepgram\":" + deepgram + "}")
        );
        Assert.Equal("providerOptions", error.Parameter);
        Assert.Empty(MockWebSocket.Instances);
    }
}
