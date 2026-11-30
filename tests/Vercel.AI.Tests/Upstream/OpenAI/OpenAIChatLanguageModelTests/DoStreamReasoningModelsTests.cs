// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIChatLanguageModelTests;

/// <summary>Port of <c>openai-chat-language-model.test.ts</c> &gt; <c>doStream</c> &gt; <c>reasoning models</c>.</summary>
public sealed class DoStreamReasoningModelsTests
{
    private const string Prefix =
        "packages/openai/src/chat/openai-chat-language-model.test.ts::doStream > reasoning models::";

    private const string Head =
        "{\"id\":\"chatcmpl-96aZqmeDpA9IPD6tACY8djkMsJCMP\",\"object\":\"chat.completion.chunk\",\"created\":1702657020,\"model\":\"o4-mini\",\"system_fingerprint\":null,";

    private static Task<(List<LanguageModelStreamPart> Parts, OpenAICapture Capture)> Run(
        string usage
    ) =>
        OpenAIChatStreamSnapshot.Run(
            new[]
            {
                Head
                    + "\"choices\":[{\"index\":0,\"delta\":{\"role\":\"assistant\",\"content\":\"\"},\"finish_reason\":null}]}",
                Head
                    + "\"choices\":[{\"index\":1,\"delta\":{\"content\":\"Hello, World!\"},\"finish_reason\":null}]}",
                Head
                    + "\"choices\":[{\"index\":0,\"delta\":{},\"finish_reason\":\"stop\",\"logprobs\":null}]}",
                "{\"id\":\"chatcmpl-96aZqmeDpA9IPD6tACY8djkMsJCMP\",\"object\":\"chat.completion.chunk\",\"created\":1702657020,\"model\":\"o4-mini\",\"system_fingerprint\":\"fp_3bc1b5746c\",\"choices\":[],\"usage\":"
                    + usage
                    + "}",
            },
            "o4-mini"
        );

    private static string[] TextLines() =>
        new[]
        {
            "stream-start:warnings=0",
            "response-metadata:chatcmpl-96aZqmeDpA9IPD6tACY8djkMsJCMP|o4-mini|2023-12-15T16:17:00.000Z",
            "text-start:0",
            "text-delta:0:",
            "text-delta:0:Hello, World!",
            "text-end:0",
        };

    [Fact]
    [UpstreamTest(Prefix + "should stream text delta", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_stream_text_delta()
    {
        var (parts, _) = await Run(
            "{\"prompt_tokens\":17,\"total_tokens\":244,\"completion_tokens\":227}"
        );

        Assert.Equal(
            TextLines()
                .Append(
                    "finish:Stop|raw=stop|metadata={\"openai\":{}}|input(total=17,noCache=17,cacheRead=0,cacheWrite=)|output(total=227,text=227,reasoning=0)|raw={\"prompt_tokens\":17,\"total_tokens\":244,\"completion_tokens\":227}"
                ),
            OpenAIChatStreamSnapshot.Describe(parts)
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should send reasoning tokens", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_reasoning_tokens()
    {
        var (parts, _) = await Run(
            "{\"prompt_tokens\":15,\"completion_tokens\":20,\"total_tokens\":35,\"completion_tokens_details\":{\"reasoning_tokens\":10}}"
        );

        Assert.Equal(
            TextLines()
                .Append(
                    "finish:Stop|raw=stop|metadata={\"openai\":{}}|input(total=15,noCache=15,cacheRead=0,cacheWrite=)|output(total=20,text=10,reasoning=10)|raw={\"prompt_tokens\":15,\"completion_tokens\":20,\"total_tokens\":35,\"completion_tokens_details\":{\"reasoning_tokens\":10}}"
                ),
            OpenAIChatStreamSnapshot.Describe(parts)
        );
    }
}
