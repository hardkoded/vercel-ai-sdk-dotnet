// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.OpenAI.OpenAICapabilities;

/// <summary>Port of <c>openai-language-model-capabilities.test.ts</c> &gt; <c>getOpenAILanguageModelCapabilities &gt; video understanding capability</c>.</summary>
public sealed class VideoUnderstandingCapabilityTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/openai-language-model-capabilities.test.ts::getOpenAILanguageModelCapabilities > video understanding capability::gates video understanding to the exact gpt-6.3-astra model ID",
        Coverage = UpstreamCoverage.Covered,
        Note = "The port's catalog entry holds the matrix row, so the endpoint flag is read from OpenAILanguageModelCapabilities and the entry-level input from VideoInput.",
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public void Gates_video_understanding_to_the_exact_gpt_6_3_astra_model_ID()
    {
        var astra = OpenAIModelCatalog.GetOpenAILanguageModelEntry("gpt-6.3-astra");
        Assert.True(OpenAILanguageModelCapabilities.ForModel("gpt-6.3-astra").VideoUnderstanding);
        Assert.True(astra.Row.VideoUnderstanding);
        Assert.Equal(OpenAIModelConditions.ResponsesApiOnly, astra.VideoInput);

        var astraCapabilities = OpenAIModelCapabilitiesLookup.Get("gpt-6.3-astra");
        var responses = (OpenAILanguageCapabilities)
            astraCapabilities!.Endpoints["responses"].Capabilities.Language!;
        var chat = (OpenAILanguageCapabilities)
            astraCapabilities.Endpoints["chat"].Capabilities.Language!;
        Assert.Equal(ModelCapability.Supported, responses.Inputs.Video);
        Assert.True(responses.Tools.VideoRead);
        Assert.Equal(ModelCapability.Unsupported, chat.Inputs.Video);

        foreach (
            var modelId in new[]
            {
                "gpt-6.3-astra-2026-12-01",
                "gpt-6.2-astra",
                "gpt-6.2-sol",
                "gpt-6-astra",
                "gpt-5.6",
                "gpt-4o",
                "gpt-99",
                "custom-model",
            }
        )
        {
            var entry = OpenAIModelCatalog.GetOpenAILanguageModelEntry(modelId);
            Assert.False(entry.Row.VideoUnderstanding, modelId);
            Assert.False(OpenAILanguageModelCapabilities.ForModel(modelId).VideoUnderstanding);
            Assert.NotEqual(OpenAIModelConditions.ResponsesApiOnly, entry.VideoInput);
            if (
                OpenAIModelCapabilitiesLookup
                    .Get(modelId)
                    ?.Endpoints.TryGetValue("responses", out var endpoint) == true
            )
            {
                var language = (OpenAILanguageCapabilities)endpoint.Capabilities.Language!;
                Assert.False(language.Tools.VideoRead, modelId);
            }
        }
    }
}
