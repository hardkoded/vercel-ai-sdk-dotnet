// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Ui;

namespace Vercel.AI.Tests.Upstream.Chat;

/// <summary>Helpers shared by the tests of part 1 of <c>chat.test.ts</c>.</summary>
internal static class ChatPart1Helpers
{
    /// <summary>Maps <c>vi.waitUntil</c>. The wait is bounded.</summary>
    public static async Task WaitUntil(Func<bool> condition, int milliseconds = 10000)
    {
        using var timeout = new CancellationTokenSource(milliseconds);
        while (!condition())
        {
            Assert.False(timeout.IsCancellationRequested, "Timed out waiting for the condition.");
            await Task.Delay(1);
        }
    }

    /// <summary>The history of messages of a <see cref="TestChat"/> as the JSON that <c>toMatchInlineSnapshot</c> shows.</summary>
    public static JsonNode HistoryJson(IEnumerable<IReadOnlyList<UIMessage>> history) =>
        new JsonArray([.. history.Select(messages => (JsonNode?)ChatTestHelpers.ToJson(messages))]);

    /// <summary>
    /// Maps <c>toMatchObject</c>: an object has to contain every property of the expected object,
    /// an array has to have the same length and matching items, and other values have to be equal.
    /// </summary>
    public static void AssertMatchObject(JsonNode? expected, JsonNode? actual, string path = "$")
    {
        switch (expected)
        {
            case JsonObject expectedObject:
                var actualObject = Assert.IsType<JsonObject>(actual);
                foreach (var (key, value) in expectedObject)
                {
                    Assert.True(
                        actualObject.ContainsKey(key),
                        "Missing property " + path + "." + key
                    );
                    AssertMatchObject(value, actualObject[key], path + "." + key);
                }

                break;
            case JsonArray expectedArray:
                var actualArray = Assert.IsType<JsonArray>(actual);
                Assert.True(
                    expectedArray.Count == actualArray.Count,
                    "Array length differs at " + path + ": " + actualArray.ToJsonString()
                );
                for (var i = 0; i < expectedArray.Count; i++)
                {
                    AssertMatchObject(expectedArray[i], actualArray[i], path + "[" + i + "]");
                }

                break;
            default:
                Assert.True(
                    JsonNode.DeepEquals(expected, actual),
                    "Value differs at "
                        + path
                        + ": expected "
                        + expected?.ToJsonString()
                        + ", actual "
                        + actual?.ToJsonString()
                );
                break;
        }
    }

    /// <summary>Maps <c>formatChunk</c> of a chunk written as JSON.</summary>
    public static string Chunk(string json) =>
        ChatTestHelpers.FormatChunk(ChatTestHelpers.Json(json));
}
