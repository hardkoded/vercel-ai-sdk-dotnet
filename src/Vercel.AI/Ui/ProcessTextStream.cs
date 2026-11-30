// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Ui;

/// <summary>Reads a UTF-8 text stream chunk by chunk. Maps to <c>processTextStream</c>.</summary>
public static class ProcessTextStream
{
    /// <summary>Decodes <paramref name="stream"/> and calls <paramref name="onTextPart"/> for each decoded chunk.</summary>
    public static async Task ProcessAsync(
        Stream stream,
        Func<string, Task> onTextPart,
        CancellationToken cancellationToken = default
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
                break;
            }

            await onTextPart(new string(buffer, 0, count)).ConfigureAwait(false);
        }
    }
}
