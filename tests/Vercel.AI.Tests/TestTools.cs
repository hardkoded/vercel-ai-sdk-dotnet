// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Tests;

internal static class TestTools
{
    // The model-level form of a factory tool, for a test that calls a language model directly.
    public static LanguageModelTool ToModelTool(this Tool tool, string? name = null) =>
        LanguageModelTool.ProviderDefined(
            tool.ProviderToolId!,
            name ?? tool.Name,
            tool.ProviderToolArgs,
            tool.RedactArgs
        );
}
