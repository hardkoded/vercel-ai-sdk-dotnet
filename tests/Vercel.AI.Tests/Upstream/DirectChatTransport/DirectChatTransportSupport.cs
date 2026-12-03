// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Testing;
using Vercel.AI.Tests.Upstream.GenerateTextSteering;
using Vercel.AI.Ui;

namespace Vercel.AI.Tests.Upstream.DirectChatTransport;

/// <summary>Shared helpers of <c>direct-chat-transport.test.ts</c>.</summary>
internal static class DirectChatTransportSupport
{
    public static JsonElement Json(string json) => JsonDocument.Parse(json).RootElement.Clone();

    /// <summary>Maps the <c>mockModel</c> of the <c>beforeEach</c>.</summary>
    public static TestLanguageModel MockModel(string text = "Hello, world!") =>
        new()
        {
            StreamParts =
            [
                new StreamStartStreamPart([]),
                new ResponseMetadataStreamPart("id-0", "mock-model-id", DateTimeOffset.UnixEpoch),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "Hello"),
                new TextDeltaStreamPart("1", ", "),
                new TextDeltaStreamPart("1", "world!"),
                new TextEndStreamPart("1"),
                new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(3, 10, 13), "stop"),
            ],
        };

    public static TestLanguageModel SimpleModel(string text) =>
        new()
        {
            StreamParts =
            [
                new StreamStartStreamPart([]),
                new ResponseMetadataStreamPart("id-0", "mock-model-id", DateTimeOffset.UnixEpoch),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", text),
                new TextEndStreamPart("1"),
                new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(1, 1, 2), "stop"),
            ],
        };

    public static Agent CreateAgent(ILanguageModel model, IReadOnlyList<Tool>? tools = null) =>
        new(new AgentOptions { Model = model, Tools = tools }, SteeringTestSupport.Client());

    public static UIMessage UserText(string id, string text) =>
        new(UIMessageRole.User, [new TextUIPart(text)]) { Id = id };

    public static ChatTransportSendMessagesOptions Send(
        IReadOnlyList<UIMessage> messages,
        string? messageId = null,
        Vercel.AI.Util.AbortSignal? abortSignal = null
    ) =>
        new()
        {
            ChatId = "chat-1",
            MessageId = messageId,
            Trigger = ChatTrigger.SubmitMessage,
            Messages = messages,
            AbortSignal = abortSignal,
        };

    /// <summary>Maps <c>convertReadableStreamToArray</c>.</summary>
    public static async Task<List<JsonObject>> ToList(IAsyncEnumerable<JsonObject> stream)
    {
        var chunks = new List<JsonObject>();
        await foreach (var chunk in stream)
        {
            chunks.Add(chunk);
        }

        return chunks;
    }
}
