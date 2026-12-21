// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections;
using System.Text.Json;

namespace Vercel.AI.Provider;

/// <summary>
/// Provider options keyed by provider name. Maps to <c>SharedV4ProviderOptions</c>. Build one with a collection
/// initializer, <c>new SharedProviderOptions { { "cohere", new { language = "en" } } }</c>: the value of each entry is
/// any object, such as an anonymous object, a typed options class or a dictionary, and no JSON handling is needed. It
/// is a read-only dictionary of JSON objects, so it fits every <c>ProviderOptions</c> property.
/// </summary>
public sealed class SharedProviderOptions : IReadOnlyDictionary<string, JsonElement>
{
    private readonly Dictionary<string, JsonElement> _entries = new(StringComparer.Ordinal);

    /// <summary>Creates empty options.</summary>
    public SharedProviderOptions() { }

    /// <inheritdoc />
    public JsonElement this[string key] => _entries[key];

    /// <inheritdoc />
    public IEnumerable<string> Keys => _entries.Keys;

    /// <inheritdoc />
    public IEnumerable<JsonElement> Values => _entries.Values;

    /// <inheritdoc />
    public int Count => _entries.Count;

    /// <summary>
    /// Sets the options of one provider. <paramref name="options"/> is serialized to a JSON object with camel-case
    /// property names kept as written. A later call with the same provider replaces the earlier one.
    /// </summary>
    public void Add(string provider, object options)
    {
        if (provider is null)
        {
            throw new ArgumentNullException(nameof(provider));
        }

        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var element = JsonSerializer.SerializeToElement(options);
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
    public bool ContainsKey(string key) => _entries.ContainsKey(key);

    /// <inheritdoc />
    public bool TryGetValue(string key, out JsonElement value) =>
        _entries.TryGetValue(key, out value);

    /// <inheritdoc />
    public IEnumerator<KeyValuePair<string, JsonElement>> GetEnumerator() =>
        _entries.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
