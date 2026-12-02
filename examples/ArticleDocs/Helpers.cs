// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using Vercel.AI;
using Vercel.AI.OpenTelemetry;

namespace ArticleDocs;

/// <summary>Stands in for the application code that the guides call but do not show.</summary>
internal sealed class TokenStore
{
    public Task<string> GetKeyAsync(CancellationToken cancellationToken) => Task.FromResult("key");

    public Task<string> GetAsync(CancellationToken cancellationToken) => Task.FromResult("key");
}

internal sealed record ChatRequest(string Prompt);

internal static class AppCode
{
    public static bool IsTransient(Exception error) => true;

    public static IAsyncEnumerable<TextStreamPart> StopAtWord(
        IAsyncEnumerable<TextStreamPart> stream,
        Action stopStream,
        CancellationToken cancellationToken
    ) => stream;

    public static Tool BuildCodeModeTool(IReadOnlyList<Tool> tools) => tools[0];
}

internal sealed class MyTelemetry : OpenTelemetry;
