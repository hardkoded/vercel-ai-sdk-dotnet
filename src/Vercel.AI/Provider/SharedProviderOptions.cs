// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Vercel.AI.Provider;

/// <summary>
/// Provider options keyed by provider name, as a typed options class's <c>ToProviderOptions()</c> returns them. Maps to
/// <c>SharedV4ProviderOptions</c>. Pass it to a <c>ProviderOptions</c> that takes a dictionary, or to one that takes a
/// <see cref="JsonElement"/>: it converts implicitly to a JSON object with one property per provider.
/// </summary>
public sealed class SharedProviderOptions : IReadOnlyDictionary<string, JsonElement>
{
    private readonly Dictionary<string, JsonElement> _entries;

    /// <summary>Creates the options from provider entries. A later entry with the same provider name replaces an earlier one.</summary>
    public SharedProviderOptions(IEnumerable<KeyValuePair<string, JsonElement>> entries)
    {
        if (entries is null)
        {
            throw new ArgumentNullException(nameof(entries));
        }

        _entries = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (var entry in entries)
        {
            _entries[entry.Key] = entry.Value.Clone();
        }
    }

    /// <summary>Creates options with one provider entry.</summary>
    public SharedProviderOptions(string provider, JsonElement options)
        : this([new KeyValuePair<string, JsonElement>(provider, options)]) { }

    /// <summary>Creates options with one provider entry.</summary>
    public SharedProviderOptions(string provider, JsonNode options)
        : this(provider, ToElement(options)) { }

    /// <inheritdoc />
    public JsonElement this[string key] => _entries[key];

    /// <inheritdoc />
    public IEnumerable<string> Keys => _entries.Keys;

    /// <inheritdoc />
    public IEnumerable<JsonElement> Values => _entries.Values;

    /// <inheritdoc />
    public int Count => _entries.Count;

    /// <inheritdoc />
    public bool ContainsKey(string key) => _entries.ContainsKey(key);

    /// <inheritdoc />
    public bool TryGetValue(string key, out JsonElement value) =>
        _entries.TryGetValue(key, out value);

    /// <inheritdoc />
    public IEnumerator<KeyValuePair<string, JsonElement>> GetEnumerator() =>
        _entries.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// Returns options with the entries of both. An entry of <paramref name="other"/> replaces the entry of this instance
    /// with the same provider name. Use it to send options for more than one provider, such as <c>gateway</c> and
    /// <c>google</c>.
    /// </summary>
    public SharedProviderOptions Merge(IReadOnlyDictionary<string, JsonElement> other)
    {
        if (other is null)
        {
            throw new ArgumentNullException(nameof(other));
        }

        return new SharedProviderOptions(_entries.Concat(other));
    }

    /// <summary>Returns the options as a JSON object with one property per provider.</summary>
    public JsonElement ToJsonElement()
    {
        var json = new JsonObject();
        foreach (var entry in _entries)
        {
            json[entry.Key] = JsonNode.Parse(entry.Value.GetRawText());
        }

        return ToElement(json);
    }

    /// <summary>Converts the options to a JSON object with one property per provider. See <see cref="ToJsonElement"/>.</summary>
    public static implicit operator JsonElement(SharedProviderOptions options)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        return options.ToJsonElement();
    }

    private static JsonElement ToElement(JsonNode node)
    {
        if (node is null)
        {
            throw new ArgumentNullException(nameof(node));
        }

        return JsonSerializer.SerializeToElement(node);
    }
}
