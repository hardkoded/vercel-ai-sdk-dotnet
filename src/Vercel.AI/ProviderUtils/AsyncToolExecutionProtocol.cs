// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;

namespace Vercel.AI.ProviderUtils;

/// <summary>
/// Protocol supplied by a wait tool for running client tools across steps. Kept off the public tool types.
/// Maps to <c>AsyncToolExecutionProtocol</c> in <c>async-tool-execution.ts</c>.
/// </summary>
internal interface IAsyncToolExecutionProtocol
{
    /// <summary>The result that stands for a call while it runs, or null when the call does not run in the background.</summary>
    RunningToolResult? GetRunningResult(
        string toolCallId,
        string toolName,
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        JsonElement? providerMetadata
    );

    /// <summary>Longest time the wait call with <paramref name="input"/> may be held, or null for no limit.</summary>
    double? GetWaitTimeoutMs(JsonElement input);

    /// <summary>The answer to a wait call.</summary>
    string GetWaitResult(bool hasResults, bool hasRunningCalls, double elapsedMs);

    /// <summary>Whether results can be sent after a response with <paramref name="rawFinishReason"/>.</summary>
    bool CanSendResults(string? rawFinishReason);
}

/// <summary>Maps to the return value of <c>getRunningResult</c>.</summary>
internal sealed record RunningToolResult(
    string Text,
    IReadOnlyDictionary<string, JsonElement> ProviderOptions
);
