// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.DeepInfra;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using ImageModelFile = Vercel.AI.Operations.ImageModelFile;

namespace Vercel.AI.Tests.DeepInfraProviderTests;

/// <summary>Port of <c>deepinfra-provider.test.ts</c> &gt; <c>DeepInfraProvider</c> &gt; <c>completionModel</c>.</summary>
public sealed class CompletionModelTests
{
    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-provider.test.ts::DeepInfraProvider > completionModel::should construct a completion model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Completion_models_use_the_openai_compatible_completion_model()
    {
        var model = DeepInfraProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
            .CompletionModel("deepinfra-completion-model");
        Assert.IsType<OpenAICompatibleCompletionLanguageModel>(model);
        Assert.Equal("deepinfra-completion-model", model.ModelId);
    }
}
