// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenResponses;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/open-responses.mjs</c>.</summary>
internal static class OpenResponses
{
    /// <summary>Upstream <c>openResponsesDocs</c>.</summary>
    public static ProviderDocs OpenResponsesDocs { get; } =
        new(
            "docs/articles/models/open-responses.md",
            CatalogModel.From(OpenResponsesModelCatalog.Entries),
            []
        )
        {
            ProviderOptions = [new("language", OpenResponsesProviderOptions.Language)],
            ProviderOptionTables = [new("open-responses-provider-options")],
        };
}
