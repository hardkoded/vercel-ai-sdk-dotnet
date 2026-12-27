// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Util;

namespace Vercel.AI.AspNetCore;

/// <summary>Options for a UI message stream response. Maps to <c>UIMessageStreamResponseInit</c>.</summary>
public sealed class UIMessageStreamResponseInit
{
    /// <summary>The HTTP status code. Defaults to 200.</summary>
    public int? Status { get; set; }

    /// <summary>The HTTP status text.</summary>
    public string? StatusText { get; set; }

    /// <summary>Additional HTTP headers. They take precedence over the protocol headers.</summary>
    public HeaderCollection? Headers { get; set; }

    /// <summary>
    /// Optional interval in milliseconds for sending SSE keep-alive comments.
    /// When set, an opening comment is sent immediately and additional comments are sent after the stream has been idle for the configured interval.
    /// </summary>
    public int? KeepAliveMs { get; set; }

    /// <summary>
    /// Optional callback to consume a copy of the SSE stream independently.
    /// This is useful for logging, debugging, or processing the stream in parallel.
    /// The callback receives a tee'd copy of the stream and does not block the response.
    /// An exception the callback throws before it returns reaches the caller. A faulted task does not.
    /// </summary>
    public Func<ReadableStream<string>, Task?>? ConsumeSseStream { get; set; }
}

/// <summary>Response whose body is a UI message stream encoded as Server-Sent Events.</summary>
public sealed class UIMessageStreamResponse
{
    /// <summary>Creates the response.</summary>
    public UIMessageStreamResponse(
        int status,
        string? statusText,
        HeaderCollection headers,
        ReadableStream<byte[]> body
    )
    {
        Status = status;
        StatusText = statusText;
        Headers = headers;
        Body = body;
    }

    /// <summary>HTTP status. Defaults to 200.</summary>
    public int Status { get; }

    /// <summary>HTTP status text.</summary>
    public string? StatusText { get; }

    /// <summary>Response headers, including the protocol headers the caller did not set.</summary>
    public HeaderCollection Headers { get; }

    /// <summary>UTF-8 encoded SSE body chunks.</summary>
    public ReadableStream<byte[]> Body { get; }
}

/// <summary>Builds UI message stream responses. Maps to <c>createUIMessageStreamResponse</c>.</summary>
public static partial class UIMessageStreamResponses
{
    /// <summary>
    /// Creates a response from a UI message stream. The stream is transformed to Server-Sent Events (SSE) format.
    /// </summary>
    /// <param name="stream">The UI message chunk stream to send.</param>
    /// <param name="init">Status, headers, keep-alive interval, and the optional SSE stream consumer.</param>
    /// <returns>A response with the UI message stream as the body.</returns>
    public static UIMessageStreamResponse CreateUIMessageStreamResponse(
        ReadableStream<JsonObject> stream,
        UIMessageStreamResponseInit? init = null
    )
    {
        if (stream is null)
        {
            throw new ArgumentNullException(nameof(stream));
        }

        init ??= new UIMessageStreamResponseInit();
        return new UIMessageStreamResponse(
            init.Status ?? 200,
            init.StatusText,
            PrepareHeaders.Apply(init.Headers, UIMessageStreamResult.ProtocolHeaders),
            CreateUIMessageStreamResponseBody(stream, init.KeepAliveMs, init.ConsumeSseStream)
        );
    }
}
