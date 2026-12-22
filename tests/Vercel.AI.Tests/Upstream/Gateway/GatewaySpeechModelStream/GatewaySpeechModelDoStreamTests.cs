// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Gateway;
using Vercel.AI.Operations;
using Vercel.AI.Tests.Upstream.ProviderUtils;
using static Vercel.AI.Tests.Upstream.Gateway.GatewaySpeechModelStream.GatewaySpeechModelStreamSupport;
using TimeoutError = Vercel.AI.Util.TimeoutError;

namespace Vercel.AI.Tests.Upstream.Gateway.GatewaySpeechModelStream;

/// <summary>Port of <c>gateway-speech-model-stream.test.ts</c> &gt; <c>GatewaySpeechModel.doStream</c>.</summary>
[Collection("MockWebSocket")]
public sealed class GatewaySpeechModelDoStreamTests
{
    private const string Prefix =
        "packages/gateway/src/gateway-speech-model-stream.test.ts::GatewaySpeechModel.doStream::";

    public GatewaySpeechModelDoStreamTests()
    {
        MockWebSocket.Reset();
    }

    private static MockWebSocket LastSocket()
    {
        return MockWebSocket.Instances[MockWebSocket.Instances.Count - 1];
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should speak the speech-stream envelope over the gateway WebSocket",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_speak_the_speech_stream_envelope_over_the_gateway_WebSocket()
    {
        var result = await DoStream(
            CreateStreamingTestModel(currentDate: () =>
                new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero)
            ),
            PartsOf(
                new SpeechTextPart("Hello "),
                new SpeechTextPart(
                    "world",
                    voice: "voice-2",
                    providerOptions: OperationJson.ToDictionary(
                        JsonOf("""{"elevenlabs":{"newTurn":true}}""")
                    )
                )
            ),
            voice: "voice-1",
            outputFormat: new SpeechAudioFormat("audio/mpeg"),
            speed: 1.1,
            language: "en",
            providerOptions: """{"elevenlabs":{"seed":7}}"""
        );

        var socket = LastSocket();
        Assert.Equal(
            "wss://api.test.com/speech-model?ai-model-id=elevenlabs%2Feleven-flash-v2.5",
            socket.Url.AbsoluteUri
        );
        Assert.Equal(
            new[] { "ai-gateway-speech.v1", "ai-gateway-auth.test-token" },
            socket.Protocols
        );
        Assert.True(
            JsonNode.DeepEquals(
                Node(
                    """{"type":"speech-stream.start","voice":"voice-1","outputFormat":{"type":"audio/mpeg"},"speed":1.1,"language":"en","providerOptions":{"elevenlabs":{"seed":7}}}"""
                ),
                JsonNode.Parse(result.RequestBody!.Value.GetRawText())
            )
        );
        Assert.Equal(
            new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            result.Response!.Timestamp
        );
        Assert.Equal("elevenlabs/eleven-flash-v2.5", result.Response.ModelId);

        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 4);

        var expectedFrames = new[]
        {
            """{"type":"speech-stream.start","voice":"voice-1","outputFormat":{"type":"audio/mpeg"},"speed":1.1,"language":"en","providerOptions":{"elevenlabs":{"seed":7}}}""",
            """{"type":"speech-stream.text-delta","delta":"Hello "}""",
            """{"type":"speech-stream.text-delta","delta":"world","voice":"voice-2","providerOptions":{"elevenlabs":{"newTurn":true}}}""",
            """{"type":"speech-stream.text-done"}""",
        };
        var sent = SentFrames(socket);
        Assert.Equal(expectedFrames.Length, sent.Count);
        for (var i = 0; i < expectedFrames.Length; i++)
        {
            Assert.True(JsonNode.DeepEquals(Node(expectedFrames[i]), sent[i]), $"frame {i}");
        }

        var partsTask = Collect(result);
        socket.Message(Node("""{"type":"stream-start","warnings":[]}"""));
        socket.Message(
            Node(
                """{"type":"audio","audio":"AQI=","audioFormat":{"type":"audio/mpeg","rate":44100}}"""
            )
        );
        socket.Message(Node("""{"type":"unknown-part"}"""));
        socket.Message(
            Node(
                """{"type":"finish","usage":{"inputCharacters":11},"providerMetadata":{"gateway":{"cost":"0.00044"}}}"""
            )
        );

        var parts = await partsTask;
        Assert.Equal(new[] { "stream-start", "audio", "finish" }, parts.Select(part => part.Type));
        Assert.Empty(parts[0].Warnings!);
        Assert.Equal("AQI=", parts[1].AudioBase64);
        Assert.Equal("audio/mpeg", parts[1].AudioFormat!.Type);
        Assert.Equal(44100, parts[1].AudioFormat!.Rate);
        Assert.Equal(11, parts[2].Usage!.InputCharacters);
        Assert.Equal(
            """{"gateway":{"cost":"0.00044"}}""",
            parts[2].ProviderMetadata!.Value.GetRawText()
        );
        Assert.Contains(1000, socket.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should put the voice on every frame of a split part and its provider options on the first only",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_put_the_voice_on_every_frame_of_a_split_part_and_its_provider_options_on_the_first_only()
    {
        var longText = new string('x', 70 * 1024);
        await DoStream(
            CreateStreamingTestModel(),
            PartsOf(
                new SpeechTextPart(
                    longText,
                    voice: "voice-2",
                    providerOptions: OperationJson.ToDictionary(
                        JsonOf("""{"elevenlabs":{"newTurn":true}}""")
                    )
                )
            )
        );

        var socket = LastSocket();
        socket.Open();
        await Wait.UntilAsync(() =>
            socket.Sent.OfType<string>().Any(frame => frame.Contains("text-done"))
        );

        var deltas = SentFrames(socket)
            .Where(frame => frame!["type"]!.GetValue<string>() == "speech-stream.text-delta")
            .ToList();
        Assert.True(deltas.Count > 1);
        Assert.True(deltas.All(frame => frame!["voice"]!.GetValue<string>() == "voice-2"));
        Assert.True(
            JsonNode.DeepEquals(
                Node("""{"elevenlabs":{"newTurn":true}}"""),
                deltas[0]!["providerOptions"]
            )
        );
        Assert.True(deltas.Skip(1).All(frame => frame!["providerOptions"] is null));
        Assert.Equal(
            longText,
            string.Concat(deltas.Select(frame => frame!["delta"]!.GetValue<string>()))
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include the team subprotocol when a team header is set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_the_team_subprotocol_when_a_team_header_is_set()
    {
        await DoStream(CreateStreamingTestModel(teamIdOrSlug: "my-team"), TextOf("Hi"));

        Assert.Equal(
            new[]
            {
                "ai-gateway-speech.v1",
                "ai-gateway-auth.test-token",
                "ai-gateway-team.bXktdGVhbQ",
            },
            LastSocket().Protocols
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should surface a typed gateway error from a server error part",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_surface_a_typed_gateway_error_from_a_server_error_part()
    {
        var result = await DoStream(CreateStreamingTestModel(), TextOf("Hi"));
        var socket = LastSocket();
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 3);

        socket.Message(
            Node(
                """{"type":"error","error":{"message":"Rate limited","type":"rate_limit_exceeded"}}"""
            )
        );
        socket.ServerClose(1008);

        var enumerator = result.Stream.GetAsyncEnumerator();
        Assert.True(await enumerator.MoveNextAsync());
        Assert.Equal("error", enumerator.Current.Type);
        Assert.IsType<GatewayRateLimitError>(enumerator.Current.Error);
        var error = await Assert.ThrowsAnyAsync<GatewayError>(async () =>
            await enumerator.MoveNextAsync()
        );
        Assert.IsType<GatewayRateLimitError>(error);
        await enumerator.DisposeAsync();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose a typed error to audio-stream consumers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_a_typed_error_to_audio_stream_consumers()
    {
        var result = await DoStream(CreateStreamingTestModel(), TextOf("Hi"));
        var enumerator = result.Stream.GetAsyncEnumerator();

        // Mirrors core's pull-based audioStream error propagation: the consumer reads the error part and
        // errors its audio stream with the part's error, then cancels the model stream with it.
        LastSocket()
            .Message(
                Node(
                    """{"type":"error","error":{"message":"Rate limited","type":"rate_limit_exceeded"}}"""
                )
            );

        Assert.True(await enumerator.MoveNextAsync());
        Assert.IsType<GatewayRateLimitError>(enumerator.Current.Error);
        await enumerator.DisposeAsync();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should error when the socket closes before a finish part",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_error_when_the_socket_closes_before_a_finish_part()
    {
        var result = await DoStream(CreateStreamingTestModel(), TextOf("Hi"));

        var partsTask = Collect(result);
        var socket = LastSocket();
        socket.Open();
        await Wait.FlushAsync();
        socket.ServerClose(1011);

        var error = await Assert.ThrowsAnyAsync<GatewayError>(() => partsTask);
        Assert.Contains(
            "AI Gateway speech stream closed before a finish part was received (code 1011).",
            error.Message
        );
    }

    [Theory]
    [InlineData("AbortError")]
    [InlineData("TimeoutError")]
    [UpstreamTest(
        Prefix + "should propagate an upstream text %s unchanged",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_propagate_an_upstream_text_unchanged(string name)
    {
        // The port has no DOMException: an abort is an OperationCanceledException and a timeout is a TimeoutError.
        Exception error =
            name == "AbortError"
                ? new OperationCanceledException("Text stream cancelled")
                : new TimeoutError("Text stream cancelled");
        var text = new ControlledTextStream();
        var result = await DoStream(CreateStreamingTestModel(), text);
        var socket = LastSocket();
        socket.Open();
        await Wait.FlushAsync();

        var enumerator = result.Stream.GetAsyncEnumerator();
        var reading = enumerator.MoveNextAsync().AsTask();
        text.Fail(error);

        Assert.Same(error, await Assert.ThrowsAnyAsync<Exception>(() => reading));
        await enumerator.DisposeAsync();

        // A fresh read observes the same stored error unchanged, as upstream's second `reader.read()`.
        var second = result.Stream.GetAsyncEnumerator();
        Assert.Same(
            error,
            await Assert.ThrowsAnyAsync<Exception>(async () => await second.MoveNextAsync())
        );
        await second.DisposeAsync();
        await Wait.FlushAsync();
        Assert.NotEmpty(socket.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send an empty text part that carries a voice or provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_an_empty_text_part_that_carries_a_voice_or_provider_options()
    {
        await DoStream(
            CreateStreamingTestModel(),
            PartsOf(
                new SpeechTextPart(""),
                new SpeechTextPart(
                    "",
                    providerOptions: OperationJson.ToDictionary(
                        JsonOf("""{"elevenlabs":{"newTurn":true}}""")
                    )
                ),
                new SpeechTextPart("Hi", voice: "v2")
            )
        );

        var socket = LastSocket();
        socket.Open();
        await Wait.UntilAsync(() =>
            socket.Sent.OfType<string>().Any(frame => frame.Contains("text-done"))
        );

        var frames = SentFrames(socket).Skip(1).ToList();
        var expected = new[]
        {
            """{"type":"speech-stream.text-delta","delta":"","providerOptions":{"elevenlabs":{"newTurn":true}}}""",
            """{"type":"speech-stream.text-delta","delta":"Hi","voice":"v2"}""",
            """{"type":"speech-stream.text-done"}""",
        };
        Assert.Equal(expected.Length, frames.Count);
        for (var i = 0; i < expected.Length; i++)
        {
            Assert.True(JsonNode.DeepEquals(Node(expected[i]), frames[i]), $"frame {i}");
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map an authentication error part",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_an_authentication_error_part()
    {
        var result = await DoStream(CreateStreamingTestModel(), TextOf("Hi"));

        var partsTask = Collect(result);
        var socket = LastSocket();
        socket.Open();
        await Wait.UntilAsync(() => socket.Sent.Count >= 3);
        socket.Message(
            Node(
                """{"type":"error","error":{"message":"Invalid API key","type":"authentication_error"}}"""
            )
        );
        socket.ServerClose(1008);

        var error = await Assert.ThrowsAnyAsync<GatewayError>(() => partsTask);
        Assert.IsType<GatewayAuthenticationError>(error);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should close the socket and cancel the text on stream cancel",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_close_the_socket_and_cancel_the_text_on_stream_cancel()
    {
        var text = new ControlledTextStream();
        var result = await DoStream(CreateStreamingTestModel(), text);
        var socket = LastSocket();
        socket.Open();
        await Wait.FlushAsync();

        using var cancel = new CancellationTokenSource();
        var enumerator = result.Stream.GetAsyncEnumerator(cancel.Token);
        var reading = enumerator.MoveNextAsync().AsTask();
        cancel.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => reading);
        Assert.NotEmpty(socket.Closes);
        await Wait.UntilAsync(() => text.Cancelled);
        await enumerator.DisposeAsync();
    }
}
