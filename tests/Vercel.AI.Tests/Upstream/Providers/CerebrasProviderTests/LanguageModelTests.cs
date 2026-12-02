// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Cerebras;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.CerebrasProviderTests;

/// <summary>Port of <c>cerebras-provider.test.ts</c> &gt; <c>CerebrasProvider</c> &gt; <c>languageModel</c>.</summary>
public sealed class LanguageModelTests
{
    [Fact]
    [UpstreamTest(
        "packages/cerebras/src/cerebras-provider.test.ts::CerebrasProvider > languageModel::should construct a language model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Language_model_configuration_matches_chat()
    {
        var model = (OpenAICompatibleLanguageModel)
            CerebrasProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                .LanguageModel("gpt-oss-120b");
        Assert.True(model.SupportsStructuredOutputs);
        Assert.Equal("cerebras.chat", model.Provider);
    }
}
