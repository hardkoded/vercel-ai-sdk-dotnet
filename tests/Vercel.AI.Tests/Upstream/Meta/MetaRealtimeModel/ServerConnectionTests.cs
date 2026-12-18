// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Meta.MetaRealtimeModel.MetaRealtimeTestSupport;

namespace Vercel.AI.Tests.Upstream.Meta.MetaRealtimeModel;

/// <summary>Port of <c>meta-realtime-model.test.ts</c> &gt; <c>MetaRealtimeModel &gt; server connection</c>.</summary>
public sealed class ServerConnectionTests
{
    private const string Id = Prefix + "server connection::";

    [Fact]
    [UpstreamTest(
        Id + "connects to the voice endpoint without sending the key as a header",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Connects_to_the_voice_endpoint_without_sending_the_key_as_a_header()
    {
        var provider = global::Vercel.AI.Meta.MetaProvider.Create(
            new Vercel.AI.OpenAICompatible.OpenAICompatibleOptions
            {
                ApiKey = "test-key",
                Headers = { ["x-custom"] = "value" },
            }
        );

        var connection = await provider
            .ExperimentalRealtime("muse-realtime-voice-1.0")
            .GetServerWebSocketConfigAsync(null, CancellationToken.None);

        Assert.Equal("wss://api.meta.ai/v1/voice/realtime", connection.Url);
        Assert.Equal("value", connection.Headers["x-custom"]);
        Assert.Contains("ai-sdk/meta/", connection.Headers["user-agent"]);
        Assert.DoesNotContain(connection.Headers.Keys, key =>
            string.Equals(key, "authorization", StringComparison.OrdinalIgnoreCase)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "rejects a transcription intent",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_a_transcription_intent()
    {
        var model = CreateModel();
        var intent = RealtimeModelV4SessionIntent.Transcription;

        var connection = await Assert.ThrowsAsync<AiSdkException>(() =>
            model.GetServerWebSocketConfigAsync(intent, CancellationToken.None)
        );
        Assert.Contains("does not support", connection.Message);
        var serialize = await Assert.ThrowsAsync<AiSdkException>(() =>
            model.SerializeClientEventAsync(
                new RealtimeModelV4ClientEvent("response-create"),
                intent
            )
        );
        Assert.Contains("does not support", serialize.Message);
    }
}
