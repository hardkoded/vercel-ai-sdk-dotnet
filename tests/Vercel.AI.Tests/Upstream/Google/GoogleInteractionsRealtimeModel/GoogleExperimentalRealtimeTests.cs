// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using GoogleLiveModel = global::Vercel.AI.Google.GoogleRealtimeModel;
using InteractionsModel = global::Vercel.AI.Google.GoogleInteractionsRealtimeModel;

namespace Vercel.AI.Tests.Upstream.Google.GoogleInteractionsRealtimeModel;

/// <summary>Port of <c>google-interactions-realtime-model.test.ts</c> &gt; <c>google.experimental_realtime</c>.</summary>
public sealed class GoogleExperimentalRealtimeTests
{
    private const string Id =
        "packages/google/src/realtime/interactions/google-interactions-realtime-model.test.ts::google.experimental_realtime::";

    private readonly GoogleProvider _google = GoogleTestSupport.Client(
        new RecordingHandler(),
        new GoogleOptions { ApiKey = "test-key" }
    );

    public static TheoryData<GoogleRealtimeOptions, string> InvalidOptions =>
        new()
        {
            {
                new GoogleRealtimeOptions { Api = (GoogleRealtimeApi)99 },
                "api must be"
            },
            {
                new GoogleRealtimeOptions
                {
                    Conversation = GoogleInteractionsRealtimeConversation.Continuous,
                },
                "requires api \"interactions\""
            },
            {
                new GoogleRealtimeOptions
                {
                    Api = GoogleRealtimeApi.Interactions,
                    Conversation = (GoogleInteractionsRealtimeConversation)99,
                },
                "conversation must be"
            },
        };

    [Fact]
    [UpstreamTest(
        Id + "defaults to the Live API model",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Defaults_to_the_Live_API_model()
    {
        Assert.IsType<GoogleLiveModel>(_google.RealtimeModel("test-model"));
        Assert.IsType<GoogleLiveModel>(
            _google.RealtimeModel(
                "test-model",
                new GoogleRealtimeOptions { Api = GoogleRealtimeApi.Live }
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "selects the Interactions API model explicitly",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public async Task Selects_the_Interactions_API_model_explicitly()
    {
        var model = Assert.IsType<InteractionsModel>(
            _google.RealtimeModel(
                "test-model",
                new GoogleRealtimeOptions { Api = GoogleRealtimeApi.Interactions }
            )
        );

        Assert.Equal("turn-based", model.Capabilities.Conversation);
        Assert.Equal("google.generative-ai.realtime", model.Provider);
        var connection = await model.GetServerWebSocketConfigAsync(null, CancellationToken.None);
        Assert.Equal(
            "wss://generativelanguage.googleapis.com/v1beta/interactions/live",
            connection.Url
        );
        Assert.Equal("test-key", connection.Headers["x-goog-api-key"]);
        var continuous = Assert.IsType<InteractionsModel>(
            _google.RealtimeModel(
                "test-model",
                new GoogleRealtimeOptions
                {
                    Api = GoogleRealtimeApi.Interactions,
                    Conversation = GoogleInteractionsRealtimeConversation.Continuous,
                }
            )
        );
        Assert.Equal("continuous", continuous.Capabilities.Conversation);
    }

    [Theory]
    [MemberData(nameof(InvalidOptions))]
    [UpstreamTest(
        Id + "rejects invalid options %#",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Rejects_invalid_options(GoogleRealtimeOptions options, string message)
    {
        var error = Assert.Throws<InvalidArgumentException>(() =>
            _google.RealtimeModel("test-model", options)
        );

        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }
}
