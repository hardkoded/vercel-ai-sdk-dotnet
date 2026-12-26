// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections;
using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Provider;

/// <summary>
/// Provider options keyed by provider name. Maps to <c>SharedV4ProviderOptions</c>. Build one with a collection
/// initializer, <c>new SharedProviderOptions { { "cohere", new { language = "en" } } }</c>: the value of each entry is
/// any object, such as an anonymous object, a typed options class or a dictionary, and no JSON handling is needed. It
/// is a read-only dictionary of JSON objects, so it fits every <c>ProviderOptions</c> property. A typed options class,
/// such as <c>GoogleDecisionModelOptions</c>, derives from it, so it is assigned to <c>ProviderOptions</c> as it is,
/// without a conversion. It validates its values each time the entries are read.
/// </summary>
public class SharedProviderOptions : IReadOnlyDictionary<string, JsonElement>
{
    private readonly Dictionary<string, JsonElement> _entries = new(StringComparer.Ordinal);

    /// <summary>Creates empty options.</summary>
    public SharedProviderOptions() { }

    /// <summary>The entries. A typed options class overrides it to build them from its properties.</summary>
    protected virtual IReadOnlyDictionary<string, JsonElement> Entries => _entries;

    /// <inheritdoc />
    public JsonElement this[string key] => Entries[key];

    /// <inheritdoc />
    public IEnumerable<string> Keys => Entries.Keys;

    /// <inheritdoc />
    public IEnumerable<JsonElement> Values => Entries.Values;

    /// <inheritdoc />
    public int Count => Entries.Count;

    /// <summary>
    /// Sets the options of one provider. <paramref name="options"/> is serialized to a JSON object with camel-case
    /// property names kept as written. A later call with the same provider replaces the earlier one.
    /// </summary>
    public void Add(string provider, object options)
    {
        if (GetType() != typeof(SharedProviderOptions))
        {
            throw new NotSupportedException("Set the properties of a typed options class instead.");
        }

        if (provider is null)
        {
            throw new ArgumentNullException(nameof(provider));
        }

        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var element = JsonStrings.SerializeToElement(options);
        if (element.ValueKind != JsonValueKind.Object)
        {
            throw new ArgumentException(
                "The options of a provider must serialize to a JSON object.",
                nameof(options)
            );
        }

        _entries[provider] = element;
    }

    /// <inheritdoc />
    public bool ContainsKey(string key) => Entries.ContainsKey(key);

    /// <inheritdoc />
    public bool TryGetValue(string key, out JsonElement value) =>
        Entries.TryGetValue(key, out value);

    /// <inheritdoc />
    public IEnumerator<KeyValuePair<string, JsonElement>> GetEnumerator() =>
        Entries.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
