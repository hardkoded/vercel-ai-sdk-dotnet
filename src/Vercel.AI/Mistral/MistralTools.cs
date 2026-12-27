// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Mistral;

/// <summary>Provider-executed tools of the Mistral Conversations API. Maps to <c>mistralTools</c> in <c>tool/index.ts</c>.</summary>
public static class MistralTools
{
    /// <summary>Searches the web using the Mistral Conversations API. Maps to <c>webSearch</c>.</summary>
    /// <param name="name">The name the tool goes by in the call and its result. It is the key of the tool in upstream's <c>tools</c> record.</param>
    public static Tool WebSearch(string name = "web_search")
    {
        return ProviderExecuted("mistral.web_search", name);
    }

    /// <summary>Searches the web and verified news using the Mistral Conversations API. Maps to <c>webSearchPremium</c>.</summary>
    /// <param name="name">The name the tool goes by in the call and its result.</param>
    public static Tool WebSearchPremium(string name = "web_search_premium")
    {
        return ProviderExecuted("mistral.web_search_premium", name);
    }

    private const string InputSchema =
        """{"type":"object","properties":{"arguments":{"type":"string"}},"required":["arguments"]}""";

    private const string OutputSchema =
        """{"type":"object","properties":{"info":{"type":"object","additionalProperties":{}}}}""";

    // Maps to `createProviderExecutedToolFactory`.
    private static Tool ProviderExecuted(string id, string name)
    {
        var tool = Tool.ProviderExecuted(id, name, Parse("{}"), Parse(InputSchema));
        tool.OutputSchema = Parse(OutputSchema);
        return tool;
    }

    private static JsonElement Parse(string json)
    {
#pragma warning disable RS0030 // An SDK constant.
        using var document = JsonStrings.ParseDocument(json);
#pragma warning restore RS0030
        return document.RootElement.Clone();
    }
}
