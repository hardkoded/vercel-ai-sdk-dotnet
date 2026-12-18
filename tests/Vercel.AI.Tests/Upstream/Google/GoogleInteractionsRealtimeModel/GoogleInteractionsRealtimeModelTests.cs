// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Google.GoogleInteractionsRealtimeTestSupport;

namespace Vercel.AI.Tests.Upstream.Google.GoogleInteractionsRealtimeModel;

/// <summary>Port of <c>google-interactions-realtime-model.test.ts</c> &gt; <c>GoogleInteractionsRealtimeModel</c>.</summary>
public sealed class GoogleInteractionsRealtimeModelTests
{
    private const string Id =
        "packages/google/src/realtime/interactions/google-interactions-realtime-model.test.ts::GoogleInteractionsRealtimeModel::";

    [Theory]
    [InlineData(null, "turn-based")]
    [InlineData("turn-based", "turn-based")]
    [InlineData("continuous", "continuous")]
    [UpstreamTest(
        Id + "declares capabilities for %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Declares_capabilities_for(string? conversation, string expected)
    {
        var capabilities = CreateModel(
            conversation == null ? null : Conversation(conversation)
        ).Capabilities;

        Assert.Equal(expected, capabilities.Conversation);
        Assert.Equal(["websocket"], capabilities.Transports);
        Assert.Equal(["server-websocket"], capabilities.Connections);
        Assert.Equal("session-update", capabilities.Startup);
        Assert.Equal("session-close", capabilities.Finalization);
    }

    [Fact]
    [UpstreamTest(
        Id + "connects to the live interactions endpoint with the API key header",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public async Task Connects_to_the_live_interactions_endpoint_with_the_API_key_header()
    {
        var connection = await CreateModel()
            .GetServerWebSocketConfigAsync(null, CancellationToken.None);

        Assert.Equal(
            "wss://generativelanguage.googleapis.com/v1beta/interactions/live",
            connection.Url
        );
        var header = Assert.Single(connection.Headers);
        Assert.Equal("x-goog-api-key", header.Key);
        Assert.Equal("test-key", header.Value);
        Assert.Null(connection.Protocols);
    }

    [Fact]
    [UpstreamTest(
        Id + "derives the endpoint from a custom base URL",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public async Task Derives_the_endpoint_from_a_custom_base_URL()
    {
        var connection = await CreateModel(null, "http://localhost:8080/proxy/v1beta/")
            .GetServerWebSocketConfigAsync(null, CancellationToken.None);

        Assert.Equal("ws://localhost:8080/proxy/v1beta/interactions/live", connection.Url);
    }

    [Fact]
    [UpstreamTest(
        Id + "rejects unsupported intents",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public async Task Rejects_unsupported_intents()
    {
        var model = CreateModel();
        var intent = RealtimeModelV4SessionIntent.Transcription;

        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            model.GetServerWebSocketConfigAsync(intent, CancellationToken.None)
        );
        Assert.Matches("does not support the 'transcription' session intent", error.Message);
        error = Assert.Throws<AiSdkException>(() =>
            model.SerializeClientEvent(new RealtimeModelV4ClientEvent("session-close"), intent)
        );
        Assert.Matches("does not support", error.Message);
        error = Assert.Throws<AiSdkException>(() =>
            model.BuildSessionConfig(new RealtimeModelV4SessionConfig(), intent)
        );
        Assert.Matches("does not support", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Id + "builds the create payload without consuming the first session-update",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Builds_the_create_payload_without_consuming_the_first_session_update()
    {
        var model = CreateModel();

        GoogleTestSupport.JsonEqual(
            model.BuildSessionConfig(new RealtimeModelV4SessionConfig { Instructions = "A" }),
            """{"event_type":"interaction.create","model":"test-model","store":false,"system_instruction":"A"}"""
        );
        JsonMatches(
            model.SerializeClientEvent(Update()),
            """{"event_type":"interaction.create"}"""
        );
        JsonMatches(
            model.SerializeClientEvent(
                Update(new RealtimeModelV4SessionConfig { Instructions = "B" })
            ),
            """{"event_type":"interaction.update"}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "isolates turn state between server connections",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Isolates_turn_state_between_server_connections()
    {
        var model = CreateModel();
        var first = model.CreateServerEventParser();
        var second = model.CreateServerEventParser();

        first(El("""{"event_type":"interaction.status_update","status":"in_progress"}"""));

        AssertMatch(
            Assert.Single(
                second(El("""{"event_type":"interaction.status_update","status":"in_progress"}"""))
            ),
            "response-created",
            responseId: "google-resp-1"
        );
        AssertMatch(
            Assert.Single(
                model.ParseServerEvent(
                    El("""{"event_type":"interaction.status_update","status":"idle"}""")
                )
            ),
            "custom"
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "uses continuous parsing when configured",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Uses_continuous_parsing_when_configured()
    {
        var events = CreateModel(GoogleInteractionsRealtimeConversation.Continuous)
            .ParseServerEvent(El("""{"event_type":"output.audio.append","data":"AA"}"""));

        AssertMatch(Assert.Single(events), "audio-chunk", delta: "AA");
    }
}
