// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.Util;

namespace Vercel.AI.AspNetCore;

public static partial class UIMessageStreamResponses
{
    // createUIMessageStreamResponseBody
    private static ReadableStream<byte[]> CreateUIMessageStreamResponseBody(
        ReadableStream<JsonObject> stream,
        int? keepAliveMs,
        Func<ReadableStream<string>, Task?>? consumeSseStream
    )
    {
        // Checked before the stream is locked to a reader.
        UIMessageStreamResult.ValidateKeepAlive(keepAliveMs);

        // Each event and keep-alive comment ends in two newlines. No surrogate
        // pair can span frames, so each frame is encoded on its own.
        var encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        if (keepAliveMs is null && consumeSseStream is null)
        {
            return CreateSseTransformer(stream, encoding.GetBytes);
        }

        var frames = UIMessageStreamResult.CreateSseStreamWithKeepAlive(
            JsonToSseTransformStream(stream),
            keepAliveMs
        );

        // when the consumeSseStream is provided, we need to tee the stream
        // and send the second part to the consumeSseStream function
        // so that it can be consumed by the client independently
        if (consumeSseStream is not null)
        {
            var (client, copy) = frames.Tee();
            frames = client;
            Consume(consumeSseStream, copy); // no await (do not block the response)
        }

        return Encode(frames, encoding, awaitCancel: consumeSseStream is null);
    }

    private static void Consume(
        Func<ReadableStream<string>, Task?> consumeSseStream,
        ReadableStream<string> stream
    )
    {
        try
        {
            var task = consumeSseStream(stream);
            if (task is not null)
            {
                // The response does not wait for the consumer. A failing consumer must not break it.
                _ = task.ContinueWith(
                    static completed => _ = completed.Exception,
                    TaskContinuationOptions.OnlyOnFaulted
                );
            }
        }
        catch (Exception)
        {
            // A consumer that throws synchronously must not break the response either.
        }
    }

    // A tee branch ends its cancel only when the other branch is cancelled too, so a response with a copy does not wait
    // for it. A cancel of upstream's pipeThrough does not wait for the source either.
    private static ReadableStream<byte[]> Encode(
        ReadableStream<string> frames,
        Encoding encoding,
        bool awaitCancel
    )
    {
        var reader = frames.GetReader();
        return new ReadableStream<byte[]>(
            pull: async controller =>
            {
                var read = await reader.ReadAsync().ConfigureAwait(false);
                if (read.Rejected)
                {
                    controller.Error(read.Reason);
                    return;
                }

                if (read.Done)
                {
                    controller.Close();
                    return;
                }

                controller.Enqueue(encoding.GetBytes(read.Value));
            },
            cancel: reason =>
            {
                var cancel = reader.CancelFromPipeAsync(reason);
                return awaitCancel ? cancel : Task.CompletedTask;
            }
        );
    }
}
