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

/// <summary>Port of <c>baseten-provider.unit.test.ts</c> &gt; <c>BasetenProvider</c> &gt; <c>chatModel</c> &gt; <c>supportsStructuredOutputs</c>.</summary>
public sealed class ChatModelSupportsStructuredOutputsTests
{
    [Fact]
    [UpstreamTest(
        "packages/baseten/src/baseten-provider.unit.test.ts::BasetenProvider > chatModel > supportsStructuredOutputs::should be set for the default Model APIs path",
        Coverage = UpstreamCoverage.Covered
    )]
    public void The_default_chat_model_supports_structured_outputs()
    {
        var model = (OpenAICompatibleLanguageModel)
            BasetenProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                .LanguageModel("m");
        Assert.True(model.SupportsStructuredOutputs);
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "chatModel > supportsStructuredOutputs::should be set for a dedicated /sync/v1 deployment",
        Coverage = UpstreamCoverage.Covered
    )]
    public void A_deployment_chat_model_supports_structured_outputs()
    {
        var model = (OpenAICompatibleLanguageModel)
            BasetenProvider
                .Create(new BasetenOptions { ApiKey = "secret", ModelUrl = SyncUrl + "/v1" })
                .LanguageModel(string.Empty);
        Assert.True(model.SupportsStructuredOutputs);
    }
}
