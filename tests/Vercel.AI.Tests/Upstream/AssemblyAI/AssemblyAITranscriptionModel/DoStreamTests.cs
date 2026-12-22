// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.AssemblyAI;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.AssemblyAI.AssemblyAITranscriptionModel;

/// <summary>Port of <c>assemblyai-transcription-model.test.ts</c> &gt; <c>doStream</c>.</summary>
[Collection("MockWebSocket")]
public sealed class DoStreamTests
{
    private const string Prefix =
        "packages/assemblyai/src/assemblyai-transcription-model.test.ts::doStream::";
    private static readonly AudioFormat Pcm16 = new AudioFormat("audio/pcm", 16000);
    private static readonly JsonSerializerOptions Json = new JsonSerializerOptions();

    [Fact]
    [UpstreamTest(
        Prefix + "streams turns and finishes with the session usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Streams_turns_and_finishes_with_the_session_usage()
    {
        MockWebSocket.Reset();
        var model = CreateStreamingModel();
        var audio = new AudioChunkStream();
        audio.Write(Filled(640, 1));
        // base64 for 640 bytes of 0x02
        audio.Write(Convert.ToBase64String(Filled(640, 2)));
        audio.Complete();
        var result = await Stream(
            model,
            audio,
            Pcm16,
            headers: new Dictionary<string, string> { ["Custom-Request-Header"] = "request-value" },
            providerOptions: @"{""assemblyai"":{""streaming"":{""keytermsPrompt"":[""Vercel"",""AI SDK""],""languageCodes"":[""en"",""es""],""languageDetection"":true,""maxTurnSilence"":1280,""mode"":""balanced"",""speakerLabels"":true}}}"
        );

        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        Assert.Equal(
            "wss://streaming.assemblyai.com/v3/ws",
            socket.Url.GetLeftPart(UriPartial.Path)
        );
        var query = Query(socket.Url);
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["encoding"] = "pcm_s16le",
                ["keyterms_prompt"] = "[\"Vercel\",\"AI SDK\"]",
                ["language_codes"] = "[\"en\",\"es\"]",
                ["language_detection"] = "true",
                ["max_turn_silence"] = "1280",
                ["mode"] = "balanced",
                ["sample_rate"] = "16000",
                ["speaker_labels"] = "true",
                ["speech_model"] = "assemblyai-stt-3-7-realtime",
            }.OrderBy(pair => pair.Key),
            query.OrderBy(pair => pair.Key)
        );
        Assert.Equal(socket.Url.ToString(), result.Request!.Body);
        Assert.Equal("test-api-key", socket.Headers!["Authorization"]);
        Assert.Equal("request-value", socket.Headers["Custom-Request-Header"]);

        socket.Open();
        socket.Message(
            new JsonObject
            {
                ["type"] = "Begin",
                ["id"] = "session-1",
                ["expires_at"] = 1,
            }
        );
        await Wait.UntilAsync(() => socket.Sent.Count == 3);
        socket.Message(
            new JsonObject
            {
                ["type"] = "Turn",
                ["turn_order"] = 0,
                ["end_of_turn"] = false,
                ["transcript"] = "Hello wor",
                ["words"] = new JsonArray(Word("Hello", 160, 400, false)),
            }
        );
        socket.Message(
            new JsonObject
            {
                ["type"] = "Turn",
                ["turn_order"] = 0,
                ["end_of_turn"] = true,
                ["transcript"] = "Hello world.",
                ["language_code"] = "en",
                ["speaker_label"] = "A",
                ["words"] = new JsonArray(
                    Word("Hello", 160, 400, true),
                    Word("world.", 420, 900, true)
                ),
            }
        );
        socket.Message(
            new JsonObject
            {
                ["type"] = "Termination",
                ["audio_duration_seconds"] = 2,
                ["session_duration_seconds"] = 3,
            }
        );

        var collected = await parts;
        Assert.Equal(4, collected.Count);
        Assert.Equal("stream-start", collected[0].Type);
        Assert.Empty(collected[0].Warnings!);
        Assert.Equal("transcript-partial", collected[1].Type);
        Assert.Equal("session-1:0", collected[1].Id);
        Assert.Equal("Hello wor", collected[1].Text);
        Assert.Equal("transcript-final", collected[2].Type);
        Assert.Equal("session-1:0", collected[2].Id);
        Assert.Equal("Hello world.", collected[2].Text);
        Assert.Equal(0.16, collected[2].StartSecond!.Value, 6);
        Assert.Equal(0.9, collected[2].EndSecond!.Value, 6);
        Assert.Equal(
            "{\"assemblyai\":{\"speakerLabel\":\"A\"}}",
            collected[2].ProviderMetadata!.Value.GetRawText()
        );
        var finish = collected[3];
        Assert.Equal("finish", finish.Type);
        Assert.Equal("Hello world.", finish.Text);
        Assert.Equal(2, finish.Segments!.Count);
        Assert.Equal("Hello", finish.Segments[0].Text);
        Assert.Equal(0.16, finish.Segments[0].StartSecond, 6);
        Assert.Equal(0.4, finish.Segments[0].EndSecond, 6);
        Assert.Equal("world.", finish.Segments[1].Text);
        Assert.Equal(0.42, finish.Segments[1].StartSecond, 6);
        Assert.Equal(0.9, finish.Segments[1].EndSecond, 6);
        Assert.Equal("en", finish.Language);
        // 1280 bytes of 16 kHz 16-bit PCM sent.
        Assert.Equal(0.04, finish.DurationInSeconds!.Value, 6);
        Assert.Equal(
            "{\"audio_duration_seconds\":2,\"session_duration_seconds\":3}",
            finish.UsageValue!.Value.GetRawText()
        );
        Assert.Equal(Filled(640, 1), BinaryFrames(socket)[0]);
        Assert.Equal(Filled(640, 2), BinaryFrames(socket)[1]);
        Assert.Equal(2, BinaryFrames(socket).Count);
        Assert.Equal("{\"type\":\"Terminate\"}", socket.Sent[^1]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "regroups audio into 20-100 ms frames and pads the final frame with silence",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Regroups_audio_into_20_100_ms_frames_and_pads_the_final_frame_with_silence()
    {
        MockWebSocket.Reset();
        var audio = new AudioChunkStream();
        // 16 kHz 16-bit PCM: 20 ms = 640 bytes, 100 ms = 3200 bytes.
        audio.Write(Filled(320, 1));
        audio.Write(Filled(320, 1));
        audio.Write(Filled(48000, 2));
        audio.Write(Filled(161, 3));
        audio.Complete();
        var result = await Stream(CreateStreamingModel(), audio, Pcm16);

        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        socket.Message(new JsonObject { ["type"] = "Begin", ["id"] = "session-1" });
        await Wait.UntilAsync(() => socket.Sent.Count == 18);
        socket.Message(new JsonObject { ["type"] = "Termination" });
        await parts;

        var padded = new byte[640];
        Array.Copy(Filled(161, 3), padded, 161);
        var frames = BinaryFrames(socket);
        Assert.Equal(17, frames.Count);
        Assert.Equal(Filled(640, 1), frames[0]);
        for (var index = 1; index <= 15; index++)
        {
            Assert.Equal(Filled(3200, 2), frames[index]);
        }

        Assert.Equal(padded, frames[16]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "defaults mu-law input to 8 kHz and pads with mu-law silence",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Defaults_mu_law_input_to_8_kHz_and_pads_with_mu_law_silence()
    {
        MockWebSocket.Reset();
        var audio = new AudioChunkStream();
        audio.Write(Filled(10, 7));
        audio.Complete();
        var result = await Stream(CreateStreamingModel(), audio, new AudioFormat("audio/pcmu"));

        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        var query = Query(socket.Url);
        Assert.Equal("pcm_mulaw", query["encoding"]);
        Assert.Equal("8000", query["sample_rate"]);

        socket.Open();
        socket.Message(new JsonObject { ["type"] = "Begin", ["id"] = "session-1" });
        await Wait.UntilAsync(() => socket.Sent.Count == 2);
        socket.Message(new JsonObject { ["type"] = "Termination" });
        await parts;

        var padded = new byte[160];
        for (var index = 0; index < padded.Length; index++)
        {
            padded[index] = 0xff;
        }

        Array.Copy(Filled(10, 7), padded, 10);
        Assert.Equal(new[] { padded }, BinaryFrames(socket));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "finishes with the finalized turns when the inactivity timeout ends the session",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Finishes_with_the_finalized_turns_when_the_inactivity_timeout_ends_the_session()
    {
        MockWebSocket.Reset();
        var audioCancelled = false;
        var audio = new AudioChunkStream(_ => audioCancelled = true);
        audio.Write(Filled(3200, 1));
        var result = await Stream(
            CreateStreamingModel(),
            audio,
            Pcm16,
            providerOptions: @"{""assemblyai"":{""streaming"":{""inactivityTimeout"":5}}}"
        );

        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        Assert.Equal("5", Query(socket.Url)["inactivity_timeout"]);
        socket.Open();
        socket.Message(new JsonObject { ["type"] = "Begin", ["id"] = "session-1" });
        await Wait.UntilAsync(() => socket.Sent.Count == 1);
        socket.Message(
            new JsonObject
            {
                ["type"] = "Turn",
                ["turn_order"] = 0,
                ["end_of_turn"] = true,
                ["transcript"] = "Hello world.",
                ["words"] = new JsonArray(Word("Hello", 0, 100, true)),
            }
        );
        socket.Message(
            new JsonObject
            {
                ["type"] = "Error",
                ["error_code"] = 3006,
                ["error"] =
                    "User Input Validation Error: Session terminated due to inactivity: No messages received for 5 seconds",
            }
        );

        var finish = (await parts).Last();
        Assert.Equal("finish", finish.Type);
        Assert.Equal("Hello world.", finish.Text);
        Assert.Equal("Hello", finish.Segments!.Single().Text);
        Assert.Equal(0, finish.Segments![0].StartSecond);
        Assert.Equal(0.1, finish.Segments[0].EndSecond, 6);
        Assert.Null(finish.Language);
        Assert.Equal(0.1, finish.DurationInSeconds!.Value, 6);
        Assert.Null(finish.UsageValue);
        Assert.True(audioCancelled);
        // The server already ended the session, so no `Terminate` follows.
        Assert.DoesNotContain("{\"type\":\"Terminate\"}", socket.Sent);
        Assert.NotEmpty(socket.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "terminates the session, closes the socket, and cancels the audio when the consumer cancels",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Terminates_the_session_closes_the_socket_and_cancels_the_audio_when_the_consumer_cancels()
    {
        MockWebSocket.Reset();
        var audioCancelled = false;
        var audio = new AudioChunkStream(_ => audioCancelled = true);
        var result = await Stream(CreateStreamingModel(), audio, Pcm16);

        var socket = MockWebSocket.Instances[0];
        var sentAtClose = -1;
        socket.CloseHook = () => sentAtClose = socket.Sent.Count;
        var enumerator = result.Stream.ReadAsync().GetAsyncEnumerator();
        socket.Open();
        socket.Message(new JsonObject { ["type"] = "Begin", ["id"] = "session-1" });
        Assert.True(await enumerator.MoveNextAsync());
        Assert.Equal("stream-start", enumerator.Current.Type);
        Assert.Empty(enumerator.Current.Warnings!);

        result.Stream.Cancel();

        Assert.True(audioCancelled);
        Assert.Contains("{\"type\":\"Terminate\"}", socket.Sent);
        // `Terminate` is sent before the socket closes.
        Assert.Equal(socket.Sent.Count, sentAtClose);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "terminates the session, closes the socket, and errors the stream on abort",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Terminates_the_session_closes_the_socket_and_errors_the_stream_on_abort()
    {
        MockWebSocket.Reset();
        using var abort = new CancellationTokenSource();
        var audioCancelled = false;
        var audio = new AudioChunkStream(_ => audioCancelled = true);
        var result = await Stream(
            CreateStreamingModel(),
            audio,
            Pcm16,
            cancellationToken: abort.Token,
            abortReason: new InvalidOperationException("caller aborted")
        );

        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        socket.Message(new JsonObject { ["type"] = "Begin", ["id"] = "session-1" });
        await Wait.FlushAsync();
        abort.Cancel();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => parts);
        Assert.Equal("caller aborted", error.Message);
        Assert.True(audioCancelled);
        Assert.Contains("{\"type\":\"Terminate\"}", socket.Sent);
        Assert.NotEmpty(socket.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "errors the stream with the AssemblyAI error message and code",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Errors_the_stream_with_the_AssemblyAI_error_message_and_code()
    {
        MockWebSocket.Reset();
        var audio = new AudioChunkStream();
        audio.Complete();
        var result = await Stream(CreateStreamingModel(), audio, new AudioFormat("audio/pcm"));

        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        socket.Message(
            new JsonObject
            {
                ["type"] = "Error",
                ["error_code"] = 1008,
                ["error"] = "Unauthorized Connection: Invalid API key",
            }
        );

        var error = await Assert.ThrowsAsync<AiSdkException>(() => parts);
        Assert.Contains(
            "AssemblyAI streaming transcription error (code 1008): Unauthorized Connection: Invalid API key",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "errors when the socket closes before the session terminates",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Errors_when_the_socket_closes_before_the_session_terminates()
    {
        MockWebSocket.Reset();
        var audio = new AudioChunkStream();
        audio.Complete();
        var result = await Stream(CreateStreamingModel(), audio, new AudioFormat("audio/pcm"));

        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        socket.Message(new JsonObject { ["type"] = "Begin", ["id"] = "session-1" });
        socket.ServerClose(3005, "Session Cancelled");

        var error = await Assert.ThrowsAsync<AiSdkException>(() => parts);
        Assert.Contains(
            "AssemblyAI streaming transcription closed before the session terminated (code 3005: Session Cancelled)",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "warns about pre-recorded options and previous-generation models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Warns_about_pre_recorded_options_and_previous_generation_models()
    {
        MockWebSocket.Reset();
        var audio = new AudioChunkStream();
        audio.Complete();
        var result = await Stream(
            CreateStreamingModel("universal-3-6-pro"),
            audio,
            new AudioFormat("audio/pcm"),
            providerOptions: @"{""assemblyai"":{""speakerLabels"":true}}"
        );

        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        socket.Message(new JsonObject { ["type"] = "Begin", ["id"] = "session-1" });
        await Wait.UntilAsync(() => socket.Sent.Count == 1);
        socket.Message(new JsonObject { ["type"] = "Termination" });

        var first = (await parts)[0];
        Assert.Equal("stream-start", first.Type);
        Assert.Equal(2, first.Warnings!.Count);
        Assert.Equal("unsupported", first.Warnings[0].Type);
        Assert.Equal("providerOptions.assemblyai.speakerLabels", first.Warnings[0].Feature);
        Assert.Equal(
            "AssemblyAI streaming transcription does not support speakerLabels; use providerOptions.assemblyai.streaming.",
            first.Warnings[0].Details
        );
        Assert.Equal("other", first.Warnings[1].Type);
        Assert.Equal(
            "'universal-3-6-pro' is AssemblyAI's previous flagship streaming model and is still supported; use 'assemblyai-stt-3-7-realtime' for notetakers and captions or 'assemblyai-stt-3-7-realtime-agent' for voice agents. See https://www.assemblyai.com/docs/streaming/select-the-speech-model",
            first.Warnings[1].Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not echo caller-invented option names in warnings",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_echo_caller_invented_option_names_in_warnings()
    {
        MockWebSocket.Reset();
        var audio = new AudioChunkStream();
        audio.Complete();
        var result = await Stream(
            CreateStreamingModel(),
            audio,
            new AudioFormat("audio/pcm"),
            // Unknown keys are dropped by the provider options schema, so their names must never reach the warning
            // text that the AI SDK logs.
            providerOptions: new JsonObject
            {
                ["assemblyai"] = new JsonObject
                {
                    ["wordBoost\nAI SDK Warning: forged assemblyai option line"] = true,
                    ["speakerLabels"] = true,
                },
            }.ToJsonString()
        );

        var parts = Collect(result);
        var socket = MockWebSocket.Instances[0];
        socket.Open();
        socket.Message(new JsonObject { ["type"] = "Begin", ["id"] = "session-1" });
        await Wait.UntilAsync(() => socket.Sent.Count == 1);
        socket.Message(new JsonObject { ["type"] = "Termination" });

        var collected = await parts;
        var warnings = collected[0].Warnings!;
        Assert.Equal("stream-start", collected[0].Type);
        var warning = Assert.Single(warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("providerOptions.assemblyai.speakerLabels", warning.Feature);
        Assert.Equal(
            "AssemblyAI streaming transcription does not support speakerLabels; use providerOptions.assemblyai.streaming.",
            warning.Details
        );
        Assert.DoesNotContain(
            "forged",
            string.Join(" ", warnings.Select(item => item.Feature + item.Details + item.Message))
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "rejects pre-recorded models, streaming models on doGenerate, and unsupported formats",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_pre_recorded_models_streaming_models_on_doGenerate_and_unsupported_formats()
    {
        MockWebSocket.Reset();
        var empty = new AudioChunkStream();
        empty.Complete();
        await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            Stream(CreateStreamingModel("assemblyai-stt-3-7"), empty, new AudioFormat("audio/pcm"))
        );

        await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            CreateStreamingModel()
                .DoGenerateAsync(
                    new TranscriptionModelCall(
                        new byte[] { 1, 2, 3, 4 },
                        "audio/wav",
                        OperationJson.ToDictionary(JsonDocument.Parse("{}").RootElement),
                        new Dictionary<string, string>(),
                        CancellationToken.None
                    ),
                    CancellationToken.None
                )
        );

        foreach (
            var format in new[]
            {
                new AudioFormat("audio/pcma"),
                new AudioFormat("audio/pcm", 4000),
            }
        )
        {
            var audio = new AudioChunkStream();
            audio.Complete();
            var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
                Stream(CreateStreamingModel(), audio, format)
            );
            Assert.Contains("AssemblyAI streaming transcription supports", error.Message);
        }
    }

    private static ITranscriptionCaller CreateStreamingModel(
        string modelId = "assemblyai-stt-3-7-realtime"
    )
    {
        return AssemblyAIProvider
            .Create(
                new AssemblyAIOptions { ApiKey = "test-api-key", WebSocket = MockWebSocket.Factory }
            )
            .Transcription(modelId);
    }

    private static async Task<TranscriptionStreamStart> Stream(
        ITranscriptionCaller model,
        AudioChunkStream audio,
        AudioFormat format,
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
            null,
            cancellationToken,
            abortReason
        );
        return (await model.DoStreamAsync(call, cancellationToken))!;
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

    private static Dictionary<string, string> Query(Uri url)
    {
        var query = new Dictionary<string, string>();
        foreach (
            var pair in url.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries)
        )
        {
            var index = pair.IndexOf('=');
            query[Uri.UnescapeDataString(pair.Substring(0, index))] = Uri.UnescapeDataString(
                pair.Substring(index + 1)
            );
        }

        return query;
    }

    private static List<byte[]> BinaryFrames(MockWebSocket socket)
    {
        return socket.Sent.OfType<byte[]>().ToList();
    }

    private static byte[] Filled(int length, byte value)
    {
        var bytes = new byte[length];
        Array.Fill(bytes, value);
        return bytes;
    }

    private static JsonObject Word(string text, int start, int end, bool final)
    {
        return new JsonObject
        {
            ["text"] = text,
            ["start"] = start,
            ["end"] = end,
            ["word_is_final"] = final,
        };
    }
}
