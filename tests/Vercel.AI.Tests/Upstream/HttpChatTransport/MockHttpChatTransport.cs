// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using Vercel.AI.Ui;
using Transport = Vercel.AI.Ui.HttpChatTransport;

namespace Vercel.AI.Tests.Upstream.HttpChatTransport;

/// <summary>Maps <c>MockHttpChatTransport</c> and the recording that stands in for <c>createTestServer</c>.</summary>
internal sealed class MockHttpChatTransport : Transport
{
    public MockHttpChatTransport(HttpChatTransportInitOptions? options = null)
        : base(options) { }

    protected override IAsyncEnumerable<JsonObject> ProcessResponseStream(Stream stream) => Empty();

    private static async IAsyncEnumerable<JsonObject> Empty()
    {
        await Task.CompletedTask;
        yield break;
    }
}

internal sealed class RecordedChatCall
{
    public required string Url { get; init; }

    public required ChatTransportRequestInit Init { get; init; }
}

// A zero-length body whose length is unknown, as a streamed response with no chunks.
internal sealed class EmptyForwardOnlyStream : Stream
{
    public override bool CanRead => true;

    public override bool CanSeek => false;

    public override bool CanWrite => false;

    public override long Length => throw new NotSupportedException();

    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override void Flush() { }

    public override int Read(byte[] buffer, int offset, int count) => 0;

    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    public override void SetLength(long value) => throw new NotSupportedException();

    public override void Write(byte[] buffer, int offset, int count) =>
        throw new NotSupportedException();
}

internal static class ChatTransportTestHelpers
{
    public static HttpResponseMessage EmptyStream() =>
        new(HttpStatusCode.OK) { Content = new StreamContent(new EmptyForwardOnlyStream()) };

    public static (List<RecordedChatCall> Calls, ChatTransportFetch Fetch) Recording(
        Func<HttpResponseMessage>? respond = null
    )
    {
        var calls = new List<RecordedChatCall>();
        return (calls, (url, init) =>
        {
            calls.Add(new RecordedChatCall { Url = url, Init = init });
            return Task.FromResult((respond ?? EmptyStream)());
        });
    }

    public static ChatTransportSendMessagesOptions SendOptions(
        IReadOnlyList<UIMessage>? messages = null,
        IReadOnlyDictionary<string, string>? headers = null
    ) =>
        new()
        {
            ChatId = "c123",
            MessageId = "m123",
            Trigger = ChatTrigger.SubmitMessage,
            Messages = messages ?? [],
            AbortSignal = new Vercel.AI.Util.AbortController().Signal,
            Headers = headers,
        };

    public static IReadOnlyList<UIMessage> HelloMessages() =>
        [new UIMessage(UIMessageRole.User, [new TextUIPart("Hello, world!")]) { Id = "m123" }];
}
