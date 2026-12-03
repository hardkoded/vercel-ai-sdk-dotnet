// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;

namespace Vercel.AI.Tests.Upstream.WebSocketChatTransport;

/// <summary>Port of <c>websocket-chat-transport.test.ts</c> &gt; <c>safeValidateWebSocketChatTransportRequest</c>.</summary>
public sealed class SafeValidateWebSocketChatTransportRequestTests
{
    private const string Prefix =
        "packages/ai/src/ui/websocket-chat-transport.test.ts::safeValidateWebSocketChatTransportRequest::";

    private static JsonElement Json(string json) => JsonDocument.Parse(json).RootElement.Clone();

    [Fact]
    [UpstreamTest(
        Prefix + "validates UI messages and rejects malformed envelopes",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Validates_UI_messages_and_rejects_malformed_envelopes()
    {
        var valid = await Ai.SafeValidateWebSocketChatTransportRequestAsync(
            Json(
                """
                {"type":"send","requestId":"request-1","id":"chat-1","trigger":"submit-message",
                 "messages":[{"id":"message-1","role":"user","parts":[{"type":"text","text":"hello"}]}],
                 "headers":{},"body":{}}
                """
            )
        );
        Assert.True(valid.Success);

        var invalid = await Ai.SafeValidateWebSocketChatTransportRequestAsync(
            Json(
                """
                {"type":"send","requestId":"request-1","id":"chat-1","trigger":"submit-message",
                 "messages":[{"role":"user","parts":[]}],"headers":{},"body":{}}
                """
            )
        );
        Assert.False(invalid.Success);
    }

    [Theory]
    [InlineData(
        "null resume sequence",
        """{"type":"resume","requestId":"request-1","id":"chat-1","lastSequence":null,"headers":{},"body":{}}"""
    )]
    [InlineData(
        "null send message id",
        """{"type":"send","requestId":"request-1","id":"chat-1","trigger":"submit-message","messageId":null,"messages":[],"headers":{},"body":{}}"""
    )]
    [UpstreamTest(Prefix + "rejects $name", Coverage = UpstreamCoverage.Covered)]
    public async Task Rejects(string name, string value)
    {
        Assert.NotEmpty(name);
        var result = await Ai.SafeValidateWebSocketChatTransportRequestAsync(Json(value));

        Assert.False(result.Success);
    }
}
