// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Groq;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests;

/// <summary>Helpers shared by the tests ported from the split <c>Groq</c> classes.</summary>
internal static class GroqTestSupport
{
    internal static ILanguageModel Chat(RequestCaptureHandler capture, string modelId)
    {
        return GroqProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
            .LanguageModel(modelId);
    }

    internal static RequestCaptureHandler Stream()
    {
        return new RequestCaptureHandler
        {
            MediaType = "text/event-stream",
            ResponseBody = ChatTestSupport.Sse(
                "{\"choices\":[{\"delta\":{\"content\":\"Hi\"},\"finish_reason\":\"stop\"}]}"
            ),
        };
    }
}
