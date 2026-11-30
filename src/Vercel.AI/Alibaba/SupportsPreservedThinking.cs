// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Alibaba;

/// <summary>Maps to <c>supports-preserved-thinking.ts</c>.</summary>
internal static class SupportsPreservedThinkingChecker
{
    /// <summary>True when the model replays the <c>reasoning_content</c> of earlier turns. Maps to <c>supportsPreservedThinking</c>.</summary>
    public static bool SupportsPreservedThinking(string modelId)
    {
        return AlibabaModelCatalog.GetAlibabaLanguageModelEntry(modelId).PreservedReasoning;
    }
}
