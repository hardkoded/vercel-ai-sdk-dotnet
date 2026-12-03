// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.AspNetCore;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Ui;

/// <summary>Chat transport for endpoints that stream plain text. Maps to <c>TextStreamChatTransport</c>.</summary>
public class TextStreamChatTransport : HttpChatTransport
{
    /// <summary>Creates a transport.</summary>
    public TextStreamChatTransport(HttpChatTransportInitOptions? options = null)
        : base(options) { }

    /// <inheritdoc />
    protected override IAsyncEnumerable<JsonObject> ProcessResponseStream(Stream stream) =>
        TextUIMessageStream.TransformAsync(DecodeAsync(stream));

    private static async IAsyncEnumerable<string> DecodeAsync(
        Stream stream,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        using var reader = new StreamReader(stream, new UTF8Encoding(false), true, 1024, true);
        var buffer = new char[1024];
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var count = await CancellableReads
                .ReadAsync(reader, buffer, cancellationToken)
                .ConfigureAwait(false);
            if (count == 0)
            {
                yield break;
            }

            yield return new string(buffer, 0, count);
        }
    }
}
