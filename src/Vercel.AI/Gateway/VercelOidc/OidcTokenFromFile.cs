// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Gateway.VercelOidc;

/// <summary>Maps to <c>oidc-token-from-file.ts</c> in <c>@vercel/oidc</c>.</summary>
internal static class OidcTokenFile
{
    private static readonly AsyncLocal<Func<string, Task<string>>?> s_readFileOverride = new();

    /// <summary>Test seam that replaces the file read.</summary>
    internal static Func<string, Task<string>>? ReadFileOverride
    {
        get => s_readFileOverride.Value;
        set => s_readFileOverride.Value = value;
    }

    /// <summary>
    /// Returns a function that reads the workload's OIDC token from a file, for
    /// <see cref="VercelAppTokenProviderOptions.GetOidcToken"/>. It reads the file again on each call, so a token
    /// that rotates on disk stays current. While a read runs, later calls wait for it instead of starting another,
    /// so a hung mount cannot block more and more threads.
    /// </summary>
    public static Func<Task<string>> OidcTokenFromFile(string filePath)
    {
        if (string.IsNullOrEmpty(filePath))
        {
            throw new ArgumentException("`filePath` is required.");
        }

        var gate = new object();
        Task<string>? pendingRead = null;

        async Task ReadAsync(TaskCompletionSource<string> read)
        {
            try
            {
                var token = await ReadTokenFileAsync(filePath).ConfigureAwait(false);
                Settle();
                read.SetResult(token);
            }
            catch (Exception error)
            {
                Settle();
                read.SetException(error);
                // A caller can have stopped waiting.
                _ = read.Task.Exception;
            }
        }

        void Settle()
        {
            lock (gate)
            {
                pendingRead = null;
            }
        }

        return () =>
        {
            TaskCompletionSource<string> read;
            lock (gate)
            {
                if (pendingRead is not null)
                {
                    return pendingRead;
                }

                read = new TaskCompletionSource<string>(
                    TaskCreationOptions.RunContinuationsAsynchronously
                );
                pendingRead = read.Task;
            }

            // Task.Run, so that opening a file on a hung mount does not block the caller.
            _ = Task.Run(() => ReadAsync(read));
            return read.Task;
        };
    }

    private static async Task<string> ReadTokenFileAsync(string filePath)
    {
        string text;
        if (ReadFileOverride is { } read)
        {
            text = await read(filePath).ConfigureAwait(false);
        }
        else
        {
            using var reader = new StreamReader(filePath);
            text = await reader.ReadToEndAsync().ConfigureAwait(false);
        }

        var token = text.Trim();
        if (token.Length == 0)
        {
            throw new VercelAppTokenError($"The OIDC token file is empty: {filePath}");
        }

        return token;
    }
}
