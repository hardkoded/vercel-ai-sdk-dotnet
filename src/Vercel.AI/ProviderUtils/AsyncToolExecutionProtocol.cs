// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;

namespace Vercel.AI.ProviderUtils;

/// <summary>
/// Experimental. Protocol supplied by a wait tool for running client tools across steps. Attach it with
/// <c>WithExperimentalAsyncToolExecution</c>. A tool can be shared by concurrent calls, so keep per-call state out of fields.
/// Maps to <c>AsyncToolExecutionProtocol</c> in <c>async-tool-execution.ts</c>.
/// </summary>
public interface IAsyncToolExecutionProtocol
{
    /// <summary>
    /// The result that stands for a call while it runs, or null when the call does not run in the background.
    /// Maps to <c>getRunningResult</c>.
    /// </summary>
    AsyncToolRunningResult? GetRunningResult(AsyncToolRunningResultOptions options);

    /// <summary>
    /// Longest time in milliseconds the wait call with <paramref name="input"/> may be held, or null for no limit.
    /// Maps to <c>getWaitTimeoutMs</c>.
    /// </summary>
    double? GetWaitTimeoutMs(JsonElement input);

    /// <summary>The answer to a wait call. Maps to <c>getWaitResult</c>.</summary>
    string GetWaitResult(AsyncToolWaitResultOptions options);

    /// <summary>
    /// Whether results can be sent after a response with <paramref name="rawFinishReason"/>. Maps to <c>canSendResults</c>.
    /// </summary>
    bool CanSendResults(string? rawFinishReason);
}

/// <summary>The call that <see cref="IAsyncToolExecutionProtocol.GetRunningResult"/> decides about.</summary>
public sealed class AsyncToolRunningResultOptions
{
    /// <summary>Id of the tool call.</summary>
    public string ToolCallId { get; init; } = "";

    /// <summary>Name of the called tool.</summary>
    public string ToolName { get; init; } = "";

    /// <summary>The <see cref="Tool.ProviderOptions"/> of the called tool.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; init; }

    /// <summary>Provider metadata of the tool call.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderMetadata { get; init; }
}

/// <summary>
/// The result that stands for a call while it runs.
/// Maps to the return value of <c>getRunningResult</c>.
/// </summary>
/// <param name="Text">Text of the tool result.</param>
/// <param name="ProviderOptions">Provider options of the tool result.</param>
public sealed record AsyncToolRunningResult(
    string Text,
    IReadOnlyDictionary<string, JsonElement> ProviderOptions
);

/// <summary>The state that <see cref="IAsyncToolExecutionProtocol.GetWaitResult"/> answers for.</summary>
public sealed class AsyncToolWaitResultOptions
{
    /// <summary>Whether results are delivered with this answer.</summary>
    public bool HasResults { get; init; }

    /// <summary>Whether calls are still running.</summary>
    public bool HasRunningCalls { get; init; }

    /// <summary>Time in milliseconds since the wait started.</summary>
    public double ElapsedMs { get; init; }
}

/// <summary>
/// Experimental. Opt-in capability for wait tools, kept off the public members of <see cref="Tool"/>.
/// Maps to <c>EXPERIMENTAL_ASYNC_TOOL_EXECUTION</c>, the symbol property of a wait tool.
/// </summary>
public static class AsyncToolExecutionUtils
{
    /// <summary>
    /// A copy of <paramref name="tool"/> that runs client tools across steps with <paramref name="protocol"/>.
    /// Only a provider-defined tool that the provider does not execute (<see cref="Tool.IsProviderExecuted"/>) can be a
    /// wait tool. The protocol of any other tool is ignored.
    /// Maps to <c>{ ...tool, [EXPERIMENTAL_ASYNC_TOOL_EXECUTION]: protocol }</c>.
    /// </summary>
    public static Tool WithExperimentalAsyncToolExecution(
        this Tool tool,
        IAsyncToolExecutionProtocol protocol
    )
    {
        if (tool is null)
        {
            throw new ArgumentNullException(nameof(tool));
        }

        var copy = tool.Copy();
        copy.AsyncToolExecution = protocol ?? throw new ArgumentNullException(nameof(protocol));
        return copy;
    }

    /// <summary>
    /// The protocol of <paramref name="tool"/>, or null when it has none. Maps to
    /// <c>tool[EXPERIMENTAL_ASYNC_TOOL_EXECUTION]</c>.
    /// </summary>
    public static IAsyncToolExecutionProtocol? GetExperimentalAsyncToolExecution(this Tool tool) =>
        tool is null ? throw new ArgumentNullException(nameof(tool)) : tool.AsyncToolExecution;
}
