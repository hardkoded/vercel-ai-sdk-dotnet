// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.HuggingFace;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.HuggingFaceTestSupport;

namespace Vercel.AI.Tests.HuggingFaceResponsesLanguageModelTests;

/// <summary>Port of <c>huggingface-responses-language-model.test.ts</c> &gt; <c>HuggingFaceResponsesLanguageModel</c> &gt; <c>provider options</c>.</summary>
public sealed class ProviderOptionsTests
{
    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > provider options::should send provider-specific options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Provider_options_set_metadata_instructions_and_strict()
    {
        var capture = new RequestCaptureHandler();
        await Responses(capture)
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = new ModelMessage[] { new UserModelMessage("Hello") },
                    JsonSchema = ChatTestSupport.Json("{\"type\":\"object\"}"),
                    ProviderOptions = ChatTestSupport.Bag(
                        "huggingface",
                        "{\"metadata\":{\"key\":\"value\"},\"instructions\":\"Be concise\",\"strictJsonSchema\":true}"
                    ),
                },
                CancellationToken.None
            );
        var body = JsonNode.Parse(capture.Requests[0].Body)!;
        Assert.Equal("value", body["metadata"]!["key"]!.GetValue<string>());
        Assert.Equal("Be concise", body["instructions"]!.GetValue<string>());
        Assert.True(body["text"]!["format"]!["strict"]!.GetValue<bool>());
    }
}
