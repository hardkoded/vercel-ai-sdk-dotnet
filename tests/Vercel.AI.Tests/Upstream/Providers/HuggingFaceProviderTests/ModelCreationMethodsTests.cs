// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.HuggingFace;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.HuggingFaceProviderTests;

/// <summary>Port of <c>huggingface-provider.test.ts</c> &gt; <c>HuggingFaceProvider</c> &gt; <c>model creation methods</c>.</summary>
public sealed class ModelCreationMethodsTests
{
    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/huggingface-provider.test.ts::HuggingFaceProvider > model creation methods::should expose responses method",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Responses_returns_a_responses_model()
    {
        var model = HuggingFaceProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
            .ResponsesModel("org/model");
        Assert.Equal("huggingface.responses", model.Provider);
        Assert.Equal("org/model", model.ModelId);
        Assert.Equal("V4", model.SpecificationVersion);
    }

    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/huggingface-provider.test.ts::HuggingFaceProvider > model creation methods::should expose languageModel method",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Language_model_stays_on_chat_completions()
    {
        var model = HuggingFaceProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
            .LanguageModel("org/model");
        Assert.Equal("huggingface.chat", model.Provider);
        Assert.Equal("org/model", model.ModelId);
    }
}
