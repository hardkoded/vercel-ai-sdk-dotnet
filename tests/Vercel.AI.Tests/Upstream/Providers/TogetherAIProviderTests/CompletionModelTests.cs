// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using Vercel.AI.TogetherAI;
using static Vercel.AI.Tests.TogetherAITestSupport;

namespace Vercel.AI.Tests.TogetherAIProviderTests;

/// <summary>Port of <c>togetherai-provider.test.ts</c> &gt; <c>TogetherAIProvider</c> &gt; <c>completionModel</c>.</summary>
public sealed class CompletionModelTests
{
    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-provider.test.ts::TogetherAIProvider > completionModel::should construct a completion model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Completion_models_use_the_openai_compatible_completion_model()
    {
        var model = TogetherAIProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
            .CompletionModel("together-completion-model");
        Assert.IsType<OpenAICompatibleCompletionLanguageModel>(model);
        Assert.Equal("together-completion-model", model.ModelId);
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-provider.test.ts::TogetherAIProvider > completionModel::should set includeUsage so streaming responses report token usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Completion_streams_request_usage()
    {
        var capture = new RequestCaptureHandler
        {
            MediaType = "text/event-stream",
            ResponseBody = ChatTestSupport.Sse(
                "{\"choices\":[{\"text\":\"Hi\",\"finish_reason\":\"stop\"}]}"
            ),
        };
        var model = TogetherAIProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
            .CompletionModel("together-completion-model");
        await ChatTestSupport.Read(
            (await model.DoStreamAsync(ChatTestSupport.Prompt(), CancellationToken.None))
        );
        Assert.True(
            ChatTestSupport.Body(capture)["stream_options"]!["include_usage"]!.GetValue<bool>()
        );
    }
}
