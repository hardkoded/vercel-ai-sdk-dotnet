// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Zai;

namespace Vercel.AI.Tests;

/// <summary>Helpers shared by the tests ported from the split <c>Zai</c> classes.</summary>
internal static class ZaiTestSupport
{
    internal static async Task AssertFinish(string raw, FinishReason unified)
    {
        var capture = new RequestCaptureHandler
        {
            ResponseBody =
                "{\"id\":\"chatcmpl-123\",\"created\":1777000000,\"model\":\"glm-5.3\",\"choices\":[{\"message\":{\"role\":\"assistant\",\"content\":null},\"finish_reason\":\""
                + raw
                + "\"}],\"usage\":{\"prompt_tokens\":10,\"completion_tokens\":7,\"total_tokens\":17}}",
        };
        var result = await Chat(capture)
            .DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None);
        Assert.Equal(unified, result.FinishReason);
        Assert.Equal(raw, result.RawFinishReason);
    }

    internal static OpenAICompatibleLanguageModel Chat(RequestCaptureHandler capture)
    {
        return (OpenAICompatibleLanguageModel)
            ZaiProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "test-key" }, capture)
                .LanguageModel("glm-5.3");
    }
}
