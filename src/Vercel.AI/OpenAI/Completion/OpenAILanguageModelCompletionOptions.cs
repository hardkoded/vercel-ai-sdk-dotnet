// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.OpenAI;

/// <summary>
/// OpenAI completion options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>OpenAILanguageModelCompletionOptions</c>.
/// </summary>
public sealed class OpenAILanguageModelCompletionOptions : SharedProviderOptions
{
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

    /// <summary>Returns the log probabilities of the tokens. Use <see cref="TopLogprobs"/> for the top n tokens.</summary>
    public bool? Logprobs { get; set; }

    /// <summary>Returns the log probabilities of the top n tokens. It takes precedence over <see cref="Logprobs"/>.</summary>
    public int? TopLogprobs { get; set; }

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
        if (TopLogprobs is { } topLogprobs)
        {
            json["logprobs"] = topLogprobs;
        }
        else
        {
            ProviderOptionsJson.Set(json, "logprobs", Logprobs);
        }

        return ProviderOptionsJson.Wrap("openai", json);
    }
}
