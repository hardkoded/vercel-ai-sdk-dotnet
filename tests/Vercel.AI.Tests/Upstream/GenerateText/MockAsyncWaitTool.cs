// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.GenerateText;

/// <summary>Maps to <c>mockAsyncWaitTool</c> in <c>test/mock-async-wait-tool.ts</c>.</summary>
internal sealed class MockAsyncWaitTool : IAsyncToolExecutionProtocol
{
    /// <summary>The wait tool with the mock protocol, named <c>wait</c>.</summary>
    internal static Tool Wait()
    {
        var tool = Tool.ProviderDefined(
            "test.wait",
            "wait",
            JsonSerializer.SerializeToElement(new { }),
            JsonSerializer.SerializeToElement(new { type = "object" })
        );
        tool.AsyncToolExecution = new MockAsyncWaitTool();
        return tool;
    }

    public RunningToolResult? GetRunningResult(
        string toolCallId,
        string toolName,
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        JsonElement? providerMetadata
    ) =>
        toolName == "build"
            ? new RunningToolResult("running", new Dictionary<string, JsonElement>())
            : null;

    public double? GetWaitTimeoutMs(JsonElement input) => null;

    public string GetWaitResult(bool hasResults, bool hasRunningCalls, double elapsedMs) =>
        hasResults ? "ready" : "waiting";

    public bool CanSendResults(string? rawFinishReason) => true;
}
