// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Gateway;

/// <summary>
/// A <see cref="ModelCapability"/> that converts from <c>bool</c>, so the option builders can mix booleans and
/// conditions in one expression as upstream does.
/// </summary>
internal readonly struct CatalogOption
{
    private CatalogOption(ModelCapability value)
    {
        Value = value;
    }

    /// <summary>The wrapped capability.</summary>
    public ModelCapability Value { get; }

    public static implicit operator CatalogOption(bool supported) =>
        new(ModelCapability.From(supported));

    public static implicit operator CatalogOption(ModelCapability capability) => new(capability);
}

/// <summary>Per-option support map within one namespace. Maps to <c>GatewayNamespaceProviderOptions</c>.</summary>
internal sealed class OptionMap : Dictionary<string, CatalogOption>
{
    public OptionMap()
        : base(StringComparer.Ordinal) { }

    public OptionMap(IEnumerable<KeyValuePair<string, CatalogOption>> source)
        : base(StringComparer.Ordinal)
    {
        foreach (var pair in source)
        {
            this[pair.Key] = pair.Value;
        }
    }
}

/// <summary>Option maps keyed by namespace. Maps to <c>Record&lt;string, GatewayNamespaceProviderOptions&gt;</c>.</summary>
internal sealed class NamespaceMap : Dictionary<string, OptionMap>
{
    public NamespaceMap()
        : base(StringComparer.Ordinal) { }
}
