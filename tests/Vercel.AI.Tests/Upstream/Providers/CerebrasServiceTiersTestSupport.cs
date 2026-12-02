// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Cerebras;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests;

/// <summary>Helpers shared by the tests ported from the split <c>CerebrasServiceTiers</c> classes.</summary>
internal static class CerebrasServiceTiersTestSupport
{
    internal const string Prefix =
        "packages/cerebras/src/cerebras-chat-language-model.test.ts::service tiers > ";

    internal const string ResponseBody =
        "{\"id\":\"chatcmpl-test\",\"model\":\"gpt-oss-120b\",\"choices\":[{\"message\":{\"role\":\"assistant\",\"content\":\"blue\"},\"finish_reason\":\"stop\"}],\"usage\":{\"prompt_tokens\":1,\"completion_tokens\":1,\"total_tokens\":2}}";

    internal const string ProviderPrefix =
        "packages/cerebras/src/cerebras-provider.test.ts::CerebrasProvider > service tier options::";

    internal static JsonObject TransformBody(string json)
    {
        var options = CerebrasProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
            .Options;
        return options.TransformRequestBody!(
            (JsonObject)JsonNode.Parse(json)!,
            new List<CallWarning>()
        );
    }

    internal static string WithTier(string tierJson)
    {
        return ResponseBody.Substring(0, ResponseBody.Length - 1)
            + ",\"service_tier\":"
            + tierJson
            + "}";
    }

    internal static RequestCaptureHandler Capture(string body)
    {
        return new RequestCaptureHandler { ResponseBody = body };
    }

    // Upstream SERVICE_TIER_STREAM_CHUNKS with the tier of each chunk overridden: the first chunk gets
    // firstTier and the last gets lastTier. A null tier writes JSON null; the test data uses the string "null".
    internal static RequestCaptureHandler StreamCapture(
        string? firstTier,
        string? lastTier,
        string? usage = null
    )
    {
        static string Tier(string? tier) =>
            tier is null
                ? string.Empty
                : ",\"service_tier\":"
                    + (tier.StartsWith('"') || tier == "null" ? tier : "\"" + tier + "\"");
        var first =
            "{\"id\":\"chatcmpl-test\",\"model\":\"gpt-oss-120b\",\"choices\":[{\"delta\":{\"role\":\"assistant\",\"content\":\"blue\"}}]"
            + Tier(firstTier)
            + "}";
        var last =
            "{\"id\":\"chatcmpl-test\",\"model\":\"gpt-oss-120b\",\"choices\":[{\"delta\":{},\"finish_reason\":\"stop\"}],\"usage\":"
            + (usage ?? "{\"prompt_tokens\":1,\"completion_tokens\":1,\"total_tokens\":2}")
            + Tier(lastTier)
            + "}";
        return new RequestCaptureHandler
        {
            MediaType = "text/event-stream",
            ResponseBody = ChatTestSupport.Sse(first, last),
        };
    }

    internal static LanguageModelCallOptions Options(string cerebrasOptions)
    {
        var options = ChatTestSupport.Prompt();
        options.ProviderOptions = ChatTestSupport.Bag("cerebras", cerebrasOptions);
        return options;
    }

    internal static OpenAICompatibleLanguageModel Chat(RequestCaptureHandler capture)
    {
        return (OpenAICompatibleLanguageModel)
            CerebrasProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .LanguageModel("gpt-oss-120b");
    }
}
