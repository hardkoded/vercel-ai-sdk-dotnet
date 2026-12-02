// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.GmiCloud;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.GmiCloudTestSupport;

namespace Vercel.AI.Tests.GmiCloudChatLanguageModelTests;

/// <summary>Port of <c>gmicloud-chat-language-model.test.ts</c> &gt; <c>GmicloudChatLanguageModel error handling</c>.</summary>
public sealed class GmicloudChatLanguageModelErrorHandlingTests
{
    [Fact]
    [UpstreamTest(
        "packages/gmicloud/src/gmicloud-chat-language-model.test.ts::GmicloudChatLanguageModel error handling::surfaces the engine diagnostic from error.details on a 400",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_400_surfaces_the_inner_engine_diagnostic()
    {
        var capture = new RequestCaptureHandler
        {
            Status = System.Net.HttpStatusCode.BadRequest,
            ResponseBody = MaxTokensBody,
        };
        var model = (OpenAICompatibleLanguageModel)
            GmiCloudProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "test-key" }, capture)
                .LanguageModel("deepseek-ai/DeepSeek-V4-Flash-0731");
        var error = await Assert.ThrowsAsync<BadRequestException>(() =>
            model.DoGenerateAsync(ChatTestSupport.Prompt("hi"), CancellationToken.None)
        );
        Assert.Equal(400, error.StatusCode);
        Assert.Equal(
            "The request is invalid: Invalid max_tokens value, the valid range of max_tokens is [1, 393216]. Please check the request body, required fields, and request format.",
            error.Message
        );
    }
}
