// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Alibaba.AlibabaChatLanguageModelTests.AlibabaChatTestSupport;

namespace Vercel.AI.Tests.Upstream.Alibaba.AlibabaChatLanguageModelTests;

/// <summary>Port of <c>alibaba-chat-language-model.test.ts</c> &gt; <c>doStream &gt; text</c>.</summary>
public sealed class DoStreamTextTests
{
    [Fact]
    [UpstreamTest(
        "packages/alibaba/src/alibaba-chat-language-model.test.ts::doStream > text::should send reasoning_effort and prompt_cache_options when streaming",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_reasoning_effort_and_prompt_cache_options_when_streaming()
    {
        var handler = FixtureStream("alibaba-text");
        var model = StreamModel(handler, "qwen4-max");
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "high";
        options.ProviderOptions = AlibabaOptions(
            "{\"promptCacheOptions\":{\"mode\":\"implicit\",\"ttl\":\"1h\"}}"
        );

        await ReadStream(model, options);

        var body = JsonNode.Parse(handler.Body)!;
        Assert.True(body["stream"]!.GetValue<bool>());
        Assert.Equal("high", body["reasoning_effort"]!.GetValue<string>());
        AssertJson("{\"mode\":\"implicit\",\"ttl\":\"1h\"}", body["prompt_cache_options"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/alibaba/src/alibaba-chat-language-model.test.ts::doStream > text::should stream text",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_text()
    {
        var model = StreamModel(FixtureStream("alibaba-text"));

        var parts = await ReadStream(model, ChatTestSupport.Prompt());

        AssertStreamSnapshot(parts, "alibaba-text");
    }
}
