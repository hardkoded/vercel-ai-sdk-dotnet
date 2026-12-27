// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.AspNetCore;

public static partial class UIMessageStreamResponses
{
    private static ReadableStream<string> JsonToSseTransformStream(
        ReadableStream<JsonObject> stream
    ) => CreateSseTransformer(stream, static frame => frame);

    // createSseTransformer
    private static ReadableStream<T> CreateSseTransformer<T>(
        ReadableStream<JsonObject> stream,
        Func<string, T> encode
    )
    {
        var reader = stream.GetReader();
        return new ReadableStream<T>(
            start: reader.PipeErrorTo,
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
                    controller.Enqueue(encode("data: [DONE]\n\n"));
                    controller.Close();
                    return;
                }

                controller.Enqueue(encode("data: " + JsonSchemas.Stringify(read.Value) + "\n\n"));
            },
            cancel: reason => reader.CancelFromPipeAsync(reason)
        );
    }
}
