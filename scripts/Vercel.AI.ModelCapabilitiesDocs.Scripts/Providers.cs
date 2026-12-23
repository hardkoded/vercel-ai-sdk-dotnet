// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers.mjs</c>.</summary>
internal static class Providers
{
    /// <summary>
    /// Register a provider here to generate its docs from its source catalog. Table IDs match the
    /// model-capabilities markers in the provider's Markdown file. Upstream <c>providers</c>.
    /// </summary>
    public static IReadOnlyList<ProviderDocs> All { get; } = [GoogleVertex.GoogleVertexDocs];
}

/// <summary>A model of a catalog. A catalog keeps the order of its entries.</summary>
internal sealed record CatalogModel(string Id, ModelCapabilities Capabilities);

/// <summary>The provider option definitions of one operation.</summary>
internal sealed record ProviderOptionGroup(
    string Operation,
    IReadOnlyDictionary<string, ProviderOptionDefinition> Definitions
);

/// <summary>A column of a capability table. <c>Format</c> defaults to <see cref="RenderTables.FormatSupport"/>.</summary>
internal sealed record CapabilityColumn(
    string Heading,
    Func<object, object?> Value,
    Func<object?, string>? Format = null
)
{
    /// <summary>A column that reads a member of a capability section of type <typeparamref name="T"/>.</summary>
    public static CapabilityColumn Of<T>(
        string heading,
        Func<T, object?> value,
        Func<object?, string>? format = null
    ) => new(heading, section => value((T)section), format);
}

/// <summary>A generated capability table. <c>Capability</c> selects the section a model must declare.</summary>
internal sealed record CapabilityTable(
    string Id,
    Func<ModelCapabilities, object?> Capability,
    IReadOnlyList<CapabilityColumn> Columns
)
{
    /// <summary>The catalog of this table, when it is not the provider's own. Upstream <c>catalogExport</c>.</summary>
    public IReadOnlyList<CatalogModel>? Entries { get; init; }

    /// <summary>Upstream <c>filter</c>.</summary>
    public Func<CatalogModel, bool>? Filter { get; init; }

    /// <summary>Upstream <c>formatModelId</c>.</summary>
    public Func<string, string>? FormatModelId { get; init; }
}

/// <summary>A generated provider option table. A null <c>Section</c> lists every operation.</summary>
internal sealed record ProviderOptionTable(string Id, string? Section = null);

/// <summary>The generated tables of one documentation file.</summary>
internal sealed record ProviderDocs(
    string DocsPath,
    IReadOnlyList<CatalogModel> Catalog,
    IReadOnlyList<CapabilityTable> Tables
)
{
    /// <summary>Upstream <c>providerOptionsExport</c>.</summary>
    public IReadOnlyList<ProviderOptionGroup> ProviderOptions { get; init; } = [];

    /// <summary>Upstream <c>providerOptionTables</c>.</summary>
    public IReadOnlyList<ProviderOptionTable> ProviderOptionTables { get; init; } = [];
}
