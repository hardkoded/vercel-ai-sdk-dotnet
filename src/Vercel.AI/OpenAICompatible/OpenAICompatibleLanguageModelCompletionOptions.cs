// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.OpenAICompatible;

/// <summary>
/// OpenAI-compatible completion options, sent under the camel-case provider name. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>OpenAICompatibleLanguageModelCompletionOptions</c>.
/// </summary>
public sealed class OpenAICompatibleLanguageModelCompletionOptions : SharedProviderOptions
{
    private readonly string _providerName;

    /// <summary>Creates the options of the provider named <paramref name="providerName"/>.</summary>
    public OpenAICompatibleLanguageModelCompletionOptions(string providerName)
    {
        _providerName = providerName ?? throw new ArgumentNullException(nameof(providerName));
    }

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Echoes back the prompt in addition to the completion.</summary>
    public bool? Echo { get; set; }

    /// <summary>Bias from -100 to 100 by token id.</summary>
    public IReadOnlyDictionary<string, double>? LogitBias { get; set; }

    /// <summary>The text that comes after the completion.</summary>
    public string? Suffix { get; set; }

    /// <summary>An identifier of your end user, which helps the provider to detect abuse.</summary>
    public string? User { get; set; }

    /// <summary>Builds the provider options entry. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        ProviderOptionsJson.Set(json, "echo", Echo);
        if (LogitBias is { } logitBias)
        {
            var bias = new JsonObject();
            foreach (var pair in logitBias)
            {
                bias[pair.Key] = ProviderOptionsJson.Number(pair.Value);
            }

            json["logitBias"] = bias;
        }

        ProviderOptionsJson.Set(json, "suffix", Suffix);
        ProviderOptionsJson.Set(json, "user", User);

        return ProviderOptionsJson.Wrap(OpenAICompatibleChat.ToCamelCase(_providerName), json);
    }
}
