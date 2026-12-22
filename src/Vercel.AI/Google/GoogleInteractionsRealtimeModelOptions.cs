// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Google;

/// <summary>
/// Conversation semantics of a Gemini Live Interactions API model. Maps to
/// <c>GoogleInteractionsRealtimeConversation</c> of <c>google-interactions-realtime-model-options.ts</c>.
/// </summary>
public enum GoogleInteractionsRealtimeConversation
{
    /// <summary>
    /// <c>turn-based</c>: discrete turns with text and audio input and optional manual turn detection.
    /// </summary>
    TurnBased,

    /// <summary>
    /// <c>continuous</c>: simultaneous audio in both directions with automatic turn-taking, no text input and
    /// only custom function tool updates mid-session.
    /// </summary>
    Continuous,
}

/// <summary>Reasoning depth of a Gemini Live Interactions session. Maps to <c>thinkingConfig</c> of <c>GoogleInteractionsRealtimeModelOptions</c>.</summary>
public sealed class GoogleInteractionsRealtimeThinkingConfig
{
    /// <summary>Reasoning depth: <c>minimal</c>, <c>low</c>, <c>medium</c> or <c>high</c>. Model support for each level varies.</summary>
    public string? ThinkingLevel { get; set; }
}

/// <summary>
/// Provider options (<c>providerOptions.google</c>) for Gemini Live Interactions API sessions. Maps to
/// <c>GoogleInteractionsRealtimeModelOptions</c>. Assign it to
/// <see cref="Provider.RealtimeModelV4SessionConfig.ProviderOptions"/> as it is, or put <see cref="ToJsonObject"/> under
/// its <c>google</c> key.
/// </summary>
public sealed class GoogleInteractionsRealtimeModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries =>
        ProviderOptionsJson.Wrap(GoogleProvider.ProviderName, ToJsonObject());

    /// <summary>BCP-47 language code for speech, sent with the voice in <c>speech_config</c>.</summary>
    public string? Language { get; set; }

    /// <summary>Adds the built-in Google Search tool to the session.</summary>
    public bool? GoogleSearch { get; set; }

    /// <summary>Reasoning depth. Model support for each level varies.</summary>
    public GoogleInteractionsRealtimeThinkingConfig? ThinkingConfig { get; set; }

    /// <summary>Converts the options to the JSON shape the session builder reads from <c>providerOptions.google</c>.</summary>
    public JsonObject ToJsonObject()
    {
        var result = new JsonObject();
        if (Language != null)
        {
            result["language"] = Language;
        }

        if (GoogleSearch is { } search)
        {
            result["googleSearch"] = search;
        }

        if (ThinkingConfig is { } thinking)
        {
            var node = new JsonObject();
            if (thinking.ThinkingLevel != null)
            {
                node["thinkingLevel"] = thinking.ThinkingLevel;
            }

            result["thinkingConfig"] = node;
        }

        return result;
    }
}
