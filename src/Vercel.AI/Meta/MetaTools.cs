// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

namespace Vercel.AI.Meta;

/// <summary>Tools that Meta runs for the model on the Responses API. Maps to <c>metaTools</c>.</summary>
public static class MetaTools
{
    /// <summary>
    /// Grounds responses in web search results with citations. Supported by the reasoning models on the Responses API.
    /// </summary>
    public static LanguageModelTool WebSearch(OpenAIWebSearchToolOptions? options = null) =>
        OpenAITools.WebSearch(options);
}
