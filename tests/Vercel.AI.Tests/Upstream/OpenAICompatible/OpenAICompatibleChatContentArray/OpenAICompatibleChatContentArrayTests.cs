// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.OpenAICompatible.OpenAICompatibleChatContentArray;

/// <summary>Port of <c>openai-compatible-chat-content-array.test.ts</c>.</summary>
public sealed class OpenAICompatibleChatContentArrayTests
{
    private const string Prefix =
        "packages/openai-compatible/src/chat/openai-compatible-chat-content-array.test.ts::";

    private static async Task<List<LanguageModelStreamPart>> Stream(string content)
    {
        var capture = new RequestCaptureHandler
        {
            MediaType = "text/event-stream",
            ResponseBody = ChatTestSupport.Sse(
                "{\"choices\":[{\"index\":0,\"delta\":{\"content\":"
                    + content
                    + "},\"finish_reason\":null}]}",
                "{\"choices\":[{\"index\":0,\"delta\":{},\"finish_reason\":\"stop\"}]}"
            ),
        };
        var model = ChatTestSupport.Model(capture, name: "test-provider", modelId: "test-model");
        var options = new LanguageModelCallOptions
        {
            Prompt = new ModelMessage[] { new UserModelMessage("What is 17 * 23?") },
        };

        return await ChatTestSupport.Read(
            await model.DoStreamAsync(options, CancellationToken.None)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream text and thinking content parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_text_and_thinking_content_parts()
    {
        var events = await Stream(
            "[{\"type\":\"thinking\",\"thinking\":[{\"type\":\"text\",\"text\":\"Let me think.\"}]},{\"type\":\"text\",\"text\":\"The answer is 391.\"}]"
        );

        Assert.Empty(events.OfType<ErrorStreamPart>());
        var deltas = events
            .Where(part =>
                part is TextDeltaStreamPart or ReasoningDeltaStreamPart or ToolInputDeltaStreamPart
            )
            .ToList();
        Assert.Collection(
            deltas,
            part =>
            {
                var reasoning = Assert.IsType<ReasoningDeltaStreamPart>(part);
                Assert.Equal("reasoning-0", reasoning.Id);
                Assert.Equal("Let me think.", reasoning.Delta);
            },
            part =>
            {
                var text = Assert.IsType<TextDeltaStreamPart>(part);
                Assert.Equal("txt-0", text.Id);
                Assert.Equal("The answer is 391.", text.Delta);
            }
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should ignore unknown streamed content parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_ignore_unknown_streamed_content_parts()
    {
        var events = await Stream(
            "[{\"type\":\"future-part\",\"text\":{\"nested\":true},\"thinking\":{\"nested\":true}},{\"type\":\"text\",\"text\":\"The answer is 391.\"}]"
        );

        Assert.Empty(events.OfType<ErrorStreamPart>());
        var text = Assert.IsType<TextDeltaStreamPart>(
            Assert.Single(events.OfType<TextDeltaStreamPart>())
        );
        Assert.Equal("txt-0", text.Id);
        Assert.Equal("The answer is 391.", text.Delta);
    }
}
