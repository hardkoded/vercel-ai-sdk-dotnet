// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.Chat.ChatTestHelpers;

namespace Vercel.AI.Tests.Upstream.Chat;

/// <summary>Private helpers of the tool output and tool approval test classes of <c>chat.test.ts</c>.</summary>
internal static class AddToolTestHelpers
{
    public const string Prefix = "packages/ai/src/ui/chat.test.ts::Chat > ";

    public static JsonElement El(string json) => JsonDocument.Parse(json).RootElement.Clone();

    /// <summary>Maps <c>formatChunk</c> of a chunk written as JSON.</summary>
    public static string Chunk(string json) => FormatChunk(Json(json));

    /// <summary>Maps a list of <c>stream-chunks</c> responses. The last one repeats.</summary>
    public static void StreamChunksSequence(ChatTestServer server, params string[][] responses)
    {
        var index = -1;
        server.Response = () =>
        {
            var i = Math.Min(Interlocked.Increment(ref index), responses.Length - 1);
            return StreamResponse(responses[i]);
        };
    }

    /// <summary>Maps <c>vi.waitFor</c>.</summary>
    public static async Task WaitFor(Func<bool> condition, int milliseconds = 10000)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(milliseconds);
        while (!condition())
        {
            Assert.True(DateTime.UtcNow < deadline, "Timed out waiting for the condition.");
            await Task.Delay(5);
        }
    }

    public static ToolUIPartState ParseState(string state) =>
        state switch
        {
            "output-available" => ToolUIPartState.OutputAvailable,
            "output-error" => ToolUIPartState.OutputError,
            _ => throw new ArgumentOutOfRangeException(nameof(state)),
        };

    public static UIMessage Message(string id, UIMessageRole role, params UIMessagePart[] parts) =>
        new(role, parts) { Id = id };

    public static UIMessage UserText(string id, string text) =>
        Message(id, UIMessageRole.User, new TextUIPart(text));

    public static UIMessage AssistantText(string id, string text) =>
        Message(id, UIMessageRole.Assistant, new TextUIPart(text));

    public static ToolUIPart WeatherApprovalRequested() =>
        new("weather", "call-1", ToolUIPartState.ApprovalRequested)
        {
            Input = El("""{"city":"Tokyo"}"""),
            Approval = new ToolUIApproval("approval-1"),
        };

    /// <summary>Maps <c>expect(actual).toEqual(expected)</c> of two message lists.</summary>
    public static void AssertMessagesEqual(
        IEnumerable<UIMessage> expected,
        IEnumerable<UIMessage> actual
    ) => AssertJson(ToJson(expected).ToJsonString(), ToJson(actual));

    public static string? Header(RecordedServerCall call, string name) =>
        call
            .Headers.FirstOrDefault(h =>
                string.Equals(h.Key, name, StringComparison.OrdinalIgnoreCase)
            )
            .Value;
}
