// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Builders for the expected stream parts of the <c>doStream</c> tests, in the JSON shape of the upstream parts.</summary>
internal static class StreamExpectations
{
    public const string StreamStart = """{"type":"stream-start","warnings":[]}""";

    public static string Json(string value) => JsonSerializer.Serialize(value);

    public static string Join(params string[] parts) => "[" + string.Join(",", parts) + "]";

    public static string ResponseMetadata(string id, string modelId, string timestamp) =>
        $$"""{"type":"response-metadata","id":"{{id}}","modelId":"{{modelId}}","timestamp":"{{timestamp}}"}""";

    public static string TextStart(string id = "txt-0") =>
        $$"""{"type":"text-start","id":"{{id}}"}""";

    public static string TextDelta(string delta, string id = "txt-0") =>
        $$"""{"type":"text-delta","id":"{{id}}","delta":{{Json(delta)}}}""";

    public static string TextEnd(string id = "txt-0") => $$"""{"type":"text-end","id":"{{id}}"}""";

    public static string ReasoningStart(string id = "reasoning-0") =>
        $$"""{"type":"reasoning-start","id":"{{id}}"}""";

    public static string ReasoningDelta(string delta, string id = "reasoning-0") =>
        $$"""{"type":"reasoning-delta","id":"{{id}}","delta":{{Json(delta)}}}""";

    public static string ReasoningEnd(string id = "reasoning-0") =>
        $$"""{"type":"reasoning-end","id":"{{id}}"}""";

    public static string ToolInputStart(string id, string toolName) =>
        $$"""{"type":"tool-input-start","id":"{{id}}","toolName":"{{toolName}}"}""";

    public static string ToolInputDelta(string id, string delta) =>
        $$"""{"type":"tool-input-delta","id":"{{id}}","delta":{{Json(delta)}}}""";

    public static string ToolInputEnd(string id) => $$"""{"type":"tool-input-end","id":"{{id}}"}""";

    public static string ToolCall(string id, string toolName, string input) =>
        $$"""{"type":"tool-call","toolCallId":"{{id}}","toolName":"{{toolName}}","input":{{Json(input)}}}""";

    /// <summary>A finish part. <paramref name="usage"/> is the JSON of <c>usage</c>, and <paramref name="metadata"/> the JSON of <c>providerMetadata</c>.</summary>
    public static string Finish(
        string unified,
        string? raw,
        string usage,
        string metadata = """{"test-provider":{}}"""
    )
    {
        var finishReason =
            raw == null
                ? $$"""{"unified":"{{unified}}"}"""
                : $$"""{"unified":"{{unified}}","raw":"{{raw}}"}""";
        return $$"""{"type":"finish","finishReason":{{finishReason}},"providerMetadata":{{metadata}},"usage":{{usage}}}""";
    }

    /// <summary>The usage of a finish part that has no usage: every count and <c>raw</c> are <c>undefined</c>.</summary>
    public const string NoUsage = """{"inputTokens":{},"outputTokens":{}}""";

    /// <summary>The usage of a stream whose last chunk reported <c>prompt_tokens</c> 18 and <c>completion_tokens</c> 439.</summary>
    public const string Usage18And439 = """
        {
          "inputTokens": {"cacheRead": 0, "noCache": 18, "total": 18},
          "outputTokens": {"reasoning": 0, "text": 439, "total": 439},
          "raw": {"completion_tokens": 439, "prompt_tokens": 18}
        }
        """;

    /// <summary>The usage of the streams that end with the Groq-style usage object (<c>queue_time</c> and friends).</summary>
    public const string UsageWithTimings = """
        {
          "inputTokens": {"cacheRead": 0, "noCache": 18, "total": 18},
          "outputTokens": {"reasoning": 0, "text": 439, "total": 439},
          "raw": {
            "completion_time": 0.798181818,
            "completion_tokens": 439,
            "prompt_time": 0.000211569,
            "prompt_tokens": 18,
            "queue_time": 0.061348671,
            "total_time": 0.798393387,
            "total_tokens": 457
          }
        }
        """;
}
