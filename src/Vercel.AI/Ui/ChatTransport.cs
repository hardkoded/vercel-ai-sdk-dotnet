// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Util;

namespace Vercel.AI.Ui;

/// <summary>Values of <see cref="ChatTransportSendMessagesOptions.Trigger"/>.</summary>
public static class ChatTrigger
{
    /// <summary>Submitting a new user message. Maps to <c>'submit-message'</c>.</summary>
    public const string SubmitMessage = "submit-message";

    /// <summary>Regenerating an assistant response. Maps to <c>'regenerate-message'</c>.</summary>
    public const string RegenerateMessage = "regenerate-message";
}

/// <summary>Options of <see cref="IChatTransport.SendMessagesAsync"/>.</summary>
public sealed class ChatTransportSendMessagesOptions : ChatRequestOptions
{
    /// <summary>The type of message submission: <see cref="ChatTrigger.SubmitMessage"/> or <see cref="ChatTrigger.RegenerateMessage"/>.</summary>
    public string Trigger { get; init; } = ChatTrigger.SubmitMessage;

    /// <summary>Unique identifier for the chat session.</summary>
    public string ChatId { get; init; } = string.Empty;

    /// <summary>ID of the message to regenerate, or null for new messages.</summary>
    public string? MessageId { get; init; }

    /// <summary>The conversation history.</summary>
    public IReadOnlyList<UIMessage> Messages { get; init; } = [];

    /// <summary>Signal to abort the request if needed.</summary>
    public AbortSignal? AbortSignal { get; init; }
}

/// <summary>Options of <see cref="IChatTransport.ReconnectToStreamAsync"/>.</summary>
public sealed class ChatTransportReconnectToStreamOptions : ChatRequestOptions
{
    /// <summary>Unique identifier for the chat session to reconnect to.</summary>
    public string ChatId { get; init; } = string.Empty;

    /// <summary>Signal to abort the reconnection request if needed.</summary>
    public AbortSignal? AbortSignal { get; init; }
}

/// <summary>
/// Transport for chat message communication and streaming. Maps to <c>ChatTransport</c>.
/// Chunks are UI message chunk objects (<c>UIMessageChunk</c>).
/// </summary>
public interface IChatTransport
{
    /// <summary>
    /// Whether reconnecting returns the complete response from its beginning.
    /// Complete replays must reset the streaming message state before processing the first start chunk.
    /// </summary>
    bool ResumeStreamIsReplay { get; }

    /// <summary>
    /// Releases persistent resources owned by the transport. Maps to <c>close</c>.
    /// The caller that creates a transport owns its lifecycle.
    /// </summary>
    void Close();

    /// <summary>Sends messages to the chat API endpoint and returns the streaming response.</summary>
    Task<IAsyncEnumerable<JsonObject>> SendMessagesAsync(
        ChatTransportSendMessagesOptions options,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Reconnects to an existing streaming response for the chat session.
    /// Returns null if no active stream exists for the chat session.
    /// </summary>
    Task<IAsyncEnumerable<JsonObject>?> ReconnectToStreamAsync(
        ChatTransportReconnectToStreamOptions options,
        CancellationToken cancellationToken = default
    );
}
