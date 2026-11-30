// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Alibaba;

/// <summary>Maps to <c>supports-json-schema-output.ts</c>.</summary>
internal static class SupportsJsonSchemaOutputChecker
{
    /// <summary>True when the model supports JSON schema structured output. Maps to <c>supportsJsonSchemaOutput</c>.</summary>
    public static bool SupportsJsonSchemaOutput(string modelId)
    {
        return AlibabaModelCatalog.GetAlibabaLanguageModelEntry(modelId).JsonSchema;
    }
}
