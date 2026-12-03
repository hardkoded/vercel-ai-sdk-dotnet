// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Testing;
using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.DirectChatTransport.DirectChatTransportSupport;

namespace Vercel.AI.Tests.Upstream.DirectChatTransport;

/// <summary>Port of <c>direct-chat-transport.test.ts</c> &gt; <c>DirectChatTransport</c> &gt; <c>reconnectToStream</c>.</summary>
public sealed class DirectChatTransportReconnectToStreamTests
{
    private const string Prefix =
        "packages/ai/src/ui/direct-chat-transport.test.ts::DirectChatTransport > reconnectToStream::";

    [Fact]
    [UpstreamTest(Prefix + "should return null", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_return_null()
    {
        var model = new TestLanguageModel { StreamParts = [] };
        var transport = new Vercel.AI.Ui.DirectChatTransport(
            new DirectChatTransportOptions { Agent = CreateAgent(model) }
        );

        var result = await transport.ReconnectToStreamAsync(
            new ChatTransportReconnectToStreamOptions { ChatId = "chat-1" }
        );

        Assert.Null(result);
    }
}
