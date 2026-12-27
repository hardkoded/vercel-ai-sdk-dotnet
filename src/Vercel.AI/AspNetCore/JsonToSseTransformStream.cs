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
    ) =>
        stream.PipeThrough<T>(
            (chunk, write) => write(encode("data: " + JsonSchemas.Stringify(chunk) + "\n\n")),
            write => write(encode("data: [DONE]\n\n"))
        );
}
