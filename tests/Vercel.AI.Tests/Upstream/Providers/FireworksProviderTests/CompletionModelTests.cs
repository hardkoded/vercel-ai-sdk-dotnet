// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.Fireworks;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.FireworksTestSupport;

namespace Vercel.AI.Tests.FireworksProviderTests;

/// <summary>Port of <c>fireworks-provider.test.ts</c> &gt; <c>FireworksProvider</c> &gt; <c>completionModel</c>.</summary>
public sealed class CompletionModelTests
{
    [Fact]
    [UpstreamTest(
        ProviderTests
            + "completionModel::should construct a completion model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Completion_model_uses_the_fireworks_completion_provider()
    {
        var model = FireworksProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
            .CompletionModel("fireworks-completion-model");
        Assert.Equal("fireworks.completion", model.Provider);
        Assert.Equal("fireworks-completion-model", model.ModelId);
    }

    [Fact]
    [UpstreamTest(
        ProviderTests
            + "completionModel::should set includeUsage so streaming responses report token usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Completion_streams_request_usage()
    {
        var capture = Stream("{\"choices\":[{\"text\":\"Hi\",\"finish_reason\":\"stop\"}]}");
        var model = FireworksProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
            .CompletionModel("test-model");
        await ChatTestSupport.Read(
            (await model.DoStreamAsync(ChatTestSupport.Prompt(), CancellationToken.None))
        );
        Assert.True(
            ChatTestSupport.Body(capture)["stream_options"]!["include_usage"]!.GetValue<bool>()
        );
    }
}
