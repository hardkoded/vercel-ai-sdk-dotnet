// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAICompatible;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/openai-compatible.mjs</c>.</summary>
internal static class OpenaiCompatible
{
    /// <summary>Upstream <c>openaiCompatibleDocs</c>.</summary>
    public static ProviderDocs OpenaiCompatibleDocs { get; } =
        new(
            "docs/articles/models/openai-compatible.md",
            CatalogModel.From(OpenAICompatibleModelCatalog.Entries),
            []
        )
        {
            ProviderOptions =
            [
                new("language", OpenAICompatibleProviderOptions.Language),
                new("embedding", OpenAICompatibleProviderOptions.Embedding),
                new("image", OpenAICompatibleProviderOptions.Image),
            ],
            ProviderOptionTables = [new("openai-compatible-provider-options")],
        };
}
