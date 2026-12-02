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

/// <summary>Port of <c>baseten-provider.unit.test.ts</c> &gt; <c>BasetenProvider</c> &gt; <c>languageModel</c>.</summary>
public sealed class LanguageModelTests
{
    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider + "languageModel::should be an alias for chatModel",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Language_model_is_the_chat_model()
    {
        var provider = BasetenProvider.Create(new OpenAICompatibleOptions { ApiKey = "secret" });
        Assert.IsType<OpenAICompatibleLanguageModel>(
            provider.CreateChatModel("deepseek-ai/DeepSeek-V3-0324")
        );
        Assert.IsType<OpenAICompatibleLanguageModel>(
            provider.LanguageModel("deepseek-ai/DeepSeek-V3-0324")
        );
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider + "languageModel::should support optional modelId parameter",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Language_model_id_is_optional()
    {
        var provider = BasetenProvider.Create(new OpenAICompatibleOptions { ApiKey = "secret" });
        Assert.Equal("chat", provider.LanguageModel(string.Empty).ModelId);
        Assert.Equal(
            "deepseek-ai/DeepSeek-V3-0324",
            provider.LanguageModel("deepseek-ai/DeepSeek-V3-0324").ModelId
        );
    }
}
