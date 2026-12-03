// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using Vercel.AI.AspNetCore;

namespace Vercel.AI.Ui;

/// <summary>Options of <see cref="DefaultChatTransport"/>.</summary>
public sealed class DefaultChatTransportInitOptions : HttpChatTransportInitOptions
{
    /// <summary>
    /// Whether resumed streams replay the response from the beginning. Defaults to true.
    /// Set to false for endpoints that only continue the interrupted response, even when they emit a start chunk.
    /// </summary>
    public bool ResumeStreamIsReplay { get; init; } = true;
}

/// <summary>Chat transport for the UI message stream protocol (server-sent events). Maps to <c>DefaultChatTransport</c>.</summary>
public class DefaultChatTransport : HttpChatTransport
{
    private readonly bool _resumeStreamIsReplay;

    /// <summary>Creates a transport.</summary>
    public DefaultChatTransport(DefaultChatTransportInitOptions? options = null)
        : base(options)
    {
        _resumeStreamIsReplay = options?.ResumeStreamIsReplay ?? true;
    }

    /// <inheritdoc />
    public override bool ResumeStreamIsReplay => _resumeStreamIsReplay;

    /// <inheritdoc />
    protected override IAsyncEnumerable<JsonObject> ProcessResponseStream(Stream stream) =>
        ReadChunksAsync(stream);

    private static async IAsyncEnumerable<JsonObject> ReadChunksAsync(
        Stream stream,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        await foreach (
            var part in ProviderUtils
                .JsonStreams.ReadJsonEventsAsync(stream, null, cancellationToken)
                .ConfigureAwait(false)
        )
        {
            if (!part.Success)
            {
                throw part.Error!;
            }

            yield return UIMessageChunks.Parse(part.Value!.Value);
        }
    }
}
