// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using Vercel.AI.Baseten;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.BasetenTestSupport;

namespace Vercel.AI.Tests.BasetenProviderTests;

/// <summary>Port of <c>baseten-provider.unit.test.ts</c> &gt; <c>BasetenProvider</c> &gt; <c>chatModel</c> &gt; <c>includeUsage</c>.</summary>
public sealed class ChatModelIncludeUsageTests
{
    [Fact]
    [UpstreamTest(
        "packages/baseten/src/baseten-provider.unit.test.ts::BasetenProvider > chatModel > includeUsage::should be set for the default Model APIs path",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task The_default_chat_path_requests_usage()
    {
        var capture = Stream();
        var model = (OpenAICompatibleLanguageModel)
            BasetenProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .LanguageModel("m");
        await ChatTestSupport.Read(
            (await model.DoStreamAsync(ChatTestSupport.Prompt(), CancellationToken.None))
        );
        Assert.True(
            ChatTestSupport.Body(capture)["stream_options"]!["include_usage"]!.GetValue<bool>()
        );
        Assert.Equal(
            "https://inference.baseten.co/v1/chat/completions",
            capture.Requests[0].Uri!.GetLeftPart(UriPartial.Path)
        );
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "chatModel > includeUsage::should be set for a dedicated /sync/v1 deployment",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_deployment_chat_stream_requests_usage()
    {
        var capture = Stream();
        var model = (OpenAICompatibleLanguageModel)
            BasetenProvider
                .Create(
                    new BasetenOptions { ApiKey = "secret", ModelUrl = SyncUrl + "/v1" },
                    capture
                )
                .LanguageModel(string.Empty);
        await ChatTestSupport.Read(
            (await model.DoStreamAsync(ChatTestSupport.Prompt(), CancellationToken.None))
        );
        Assert.True(
            ChatTestSupport.Body(capture)["stream_options"]!["include_usage"]!.GetValue<bool>()
        );
        Assert.Equal("placeholder", model.ModelId);
    }
}
