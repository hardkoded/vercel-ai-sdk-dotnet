// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.OpenAI.OpenAICapabilities;

/// <summary>Port of <c>openai-language-model-capabilities.test.ts</c> &gt; <c>getOpenAILanguageModelCapabilities > audio understanding capability</c>.</summary>
public sealed class AudioUnderstandingCapabilityTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/openai-language-model-capabilities.test.ts::getOpenAILanguageModelCapabilities > audio understanding capability::gates Responses API audio understanding to the exact gpt-6.3-astra model ID",
        Commit = "ae3beec5c511d4a5be799058f9eb0bad28d02e86"
    )]
    public void Gates_Responses_API_audio_understanding_to_the_exact_gpt_6_3_astra_model_ID()
    {
        var astraEntry = OpenAIModelCatalog.GetOpenAILanguageModelEntry("gpt-6.3-astra");
        Assert.True(astraEntry.AudioUnderstanding);
        Assert.Equal(OpenAIModelConditions.ResponsesApiOnly, astraEntry.AudioInput);
        Assert.True(
            OpenAILanguageModelCapabilities.ForModel("gpt-6.3-astra").SupportsAudioUnderstanding
        );

        var astra = OpenAIModelCapabilitiesLookup.Get("gpt-6.3-astra");
        Assert.True(astra?.Endpoints["responses"].Capabilities.Language!.Inputs.Audio.IsSupported);
        Assert.Same(
            ModelCapability.Unsupported,
            astra?.Endpoints["chat"].Capabilities.Language!.Inputs.Audio
        );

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
            Assert.False(entry.AudioUnderstanding, modelId);
            Assert.NotEqual(OpenAIModelConditions.ResponsesApiOnly, entry.AudioInput);
            Assert.False(
                OpenAILanguageModelCapabilities.ForModel(modelId).SupportsAudioUnderstanding,
                modelId
            );
        }
    }
}
