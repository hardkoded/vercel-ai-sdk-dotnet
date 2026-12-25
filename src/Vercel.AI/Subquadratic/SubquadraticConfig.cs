// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Subquadratic;

/// <summary>
/// The serializable settings of a SubQ model: provider id, base URL and resolved request headers. Maps to <c>SubquadraticConfig</c>
/// (<c>subquadratic-config.ts</c>). The HTTP client is not serialized.
/// </summary>
internal static class SubquadraticConfig
{
    /// <summary>Serializes the model id, the endpoint, and the resolved request headers (including authentication).</summary>
    internal static SerializedModelOptions Serialize(
        SubquadraticProvider provider,
        string providerId,
        string modelId
    )
    {
        var headers = new Dictionary<string, string>();
        foreach (var pair in provider.CreateHeadersForSerialization())
        {
            if (pair.Value != null)
            {
                headers[pair.Key] = pair.Value;
            }
        }

        var config = new Dictionary<string, object?>
        {
            ["provider"] = providerId,
            ["baseURL"] = provider.Options.BaseUrl,
            ["headers"] = headers,
        };
        return ModelOptionsSerialization.SerializeModelOptions(modelId, config);
    }

    /// <summary>Restores a provider from the serialized config.</summary>
    internal static SubquadraticProvider Restore(
        SerializedModelOptions options,
        HttpClient? httpClient
    )
    {
        if (options == null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var providerOptions = new OpenAICompatibleOptions();
        if (options.Config.TryGetValue("baseURL", out var baseUrl) && AsString(baseUrl) is { } url)
        {
            providerOptions.BaseUrl = url;
        }

        if (options.Config.TryGetValue("headers", out var headers))
        {
            switch (headers)
            {
                case JsonElement { ValueKind: JsonValueKind.Object } element:
                    foreach (var property in element.EnumerateObject())
                    {
                        if (property.Value.ValueKind == JsonValueKind.String)
                        {
                            RestoreHeader(
                                providerOptions,
                                property.Name,
                                property.Value.GetStringValue()!
                            );
                        }
                    }

                    break;
                case IDictionary<string, object?> values:
                    foreach (var pair in values)
                    {
                        if (AsString(pair.Value) is { } value)
                        {
                            RestoreHeader(providerOptions, pair.Key, value);
                        }
                    }

                    break;
            }
        }

        return new SubquadraticProvider(httpClient ?? new HttpClient(), providerOptions);
    }

    private static void RestoreHeader(OpenAICompatibleOptions options, string name, string value)
    {
        const string BearerPrefix = "Bearer ";
        if (
            name.Equals("authorization", StringComparison.OrdinalIgnoreCase)
            && value.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase)
        )
        {
            options.ApiKey = value.Substring(BearerPrefix.Length);
        }
        else
        {
            options.Headers[name] = value;
        }
    }

    private static string? AsString(object? value)
    {
        return value switch
        {
            string text => text,
            JsonElement { ValueKind: JsonValueKind.String } element => element.GetStringValue(),
            _ => null,
        };
    }
}
