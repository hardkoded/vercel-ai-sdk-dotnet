// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.RevAI;

/// <summary>
/// Reads <c>providerOptions.revai</c> into the job config, as <c>revai-transcription-model.ts</c> does with
/// <c>revaiTranscriptionModelOptionsSchema</c>.
/// </summary>
internal static class RevAITranscriptionOptionsReader
{
    private static readonly string[] Languages =
    [
        "en",
        "en-us",
        "en-gb",
        "ar",
        "pt",
        "pt-br",
        "pt-pt",
        "fr",
        "fr-ca",
        "es",
        "es-es",
        "es-la",
        "it",
        "ja",
        "ko",
        "de",
        "ru",
    ];

    internal static RevAITranscriptionRequest Read(
        JsonElement providerOptions,
        IReadOnlyDictionary<string, string> headers
    )
    {
        var request = new RevAITranscriptionRequest
        {
            Headers = headers.ToDictionary(pair => pair.Key, pair => pair.Value),
        };
        if (
            providerOptions.ValueKind != JsonValueKind.Object
            || !providerOptions.TryGetProperty(RevAIProvider.ProviderId, out var options)
            || options.ValueKind == JsonValueKind.Null
        )
        {
            return request;
        }

        if (options.ValueKind != JsonValueKind.Object)
        {
            throw Invalid("expected an object");
        }

        if (options.TryGetProperty("pollTimeoutMs", out var timeout))
        {
            request.PollTimeoutMs =
                timeout.ValueKind == JsonValueKind.Number
                && timeout.TryGetInt32(out var milliseconds)
                && milliseconds > 0
                    ? milliseconds
                    : throw Invalid("pollTimeoutMs");

            // A polling-only override must not enable API defaults from the schema.
            if (options.EnumerateObject().All(property => property.Name == "pollTimeoutMs"))
            {
                return request;
            }
        }

        var config = new JsonObject();
        Text(config, options, "metadata");
        Nested(config, options, "notification_config", Notification);
        Number(config, options, "delete_after_seconds");
        Flag(config, options, "verbatim", nullable: false);
        Flag(config, options, "rush", fallback: false);
        Flag(config, options, "test_mode", fallback: false);
        List(config, options, "segments_to_transcribe", Segment);
        List(config, options, "speaker_names", SpeakerName);
        Flag(config, options, "skip_diarization", fallback: false);
        Flag(config, options, "skip_postprocessing", fallback: false);
        Flag(config, options, "skip_punctuation", fallback: false);
        Flag(config, options, "remove_disfluencies", fallback: false);
        Flag(config, options, "remove_atmospherics", fallback: false);
        Flag(config, options, "filter_profanity", fallback: false);
        Number(config, options, "speaker_channels_count");
        Number(config, options, "speakers_count");
        Choice(config, options, "diarization_type", "standard", "standard", "premium");
        Text(config, options, "custom_vocabulary_id");
        List(config, options, "custom_vocabularies", _ => new JsonObject());
        Flag(config, options, "strict_custom_vocabulary", nullable: false);
        Nested(config, options, "summarization_config", Summarization);
        Nested(config, options, "translation_config", Translation);
        Text(config, options, "language", "en");
        Flag(config, options, "forced_alignment", fallback: false);
        request.Config = config;
        return request;
    }

    private static JsonNode Notification(JsonElement value)
    {
        var json = new JsonObject { ["url"] = Required(value, "url", JsonValueKind.String) };
        Nested(json, value, "auth_headers", headers => new JsonObject
        {
            ["Authorization"] = Required(headers, "Authorization", JsonValueKind.String),
        });
        return json;
    }

    private static JsonNode Segment(JsonElement value) =>
        new JsonObject
        {
            ["start"] = Required(value, "start", JsonValueKind.Number),
            ["end"] = Required(value, "end", JsonValueKind.Number),
        };

    private static JsonNode SpeakerName(JsonElement value) =>
        new JsonObject { ["display_name"] = Required(value, "display_name", JsonValueKind.String) };

    private static JsonNode Summarization(JsonElement value)
    {
        var json = new JsonObject();
        Choice(json, value, "model", "standard", "standard", "premium");
        Choice(json, value, "type", "paragraph", "paragraph", "bullets");
        Text(json, value, "prompt");
        return json;
    }

    private static JsonNode Translation(JsonElement value)
    {
        if (
            !value.TryGetProperty("target_languages", out var targets)
            || targets.ValueKind != JsonValueKind.Array
        )
        {
            throw Invalid("target_languages");
        }

        var json = new JsonObject
        {
            ["target_languages"] = ProviderOptionsJson.Array(targets.EnumerateArray(), Target),
        };
        Choice(json, value, "model", "standard", "standard", "premium");
        return json;
    }

    private static JsonNode Target(JsonElement value)
    {
        var language = Required(value, "language", JsonValueKind.String);
        return Array.IndexOf(Languages, language.GetValue<string>()) >= 0
            ? new JsonObject { ["language"] = language }
            : throw Invalid("language");
    }

    private static JsonNode Required(JsonElement source, string name, JsonValueKind kind) =>
        source.ValueKind == JsonValueKind.Object
        && source.TryGetProperty(name, out var value)
        && value.ValueKind == kind
            ? JsonNode.Parse(value.GetRawText())!
            : throw Invalid(name);

    // A missing key takes the fallback. A null one is left out, like `?? undefined` upstream.
    private static void Set(
        JsonObject json,
        JsonElement source,
        string name,
        Func<JsonElement, bool> valid,
        JsonNode? fallback
    )
    {
        if (!source.TryGetProperty(name, out var value))
        {
            if (fallback is not null)
            {
                json[name] = fallback;
            }
        }
        else if (value.ValueKind != JsonValueKind.Null)
        {
            json[name] = valid(value) ? JsonNode.Parse(value.GetRawText()) : throw Invalid(name);
        }
    }

    private static void Text(
        JsonObject json,
        JsonElement source,
        string name,
        string? fallback = null
    ) =>
        Set(
            json,
            source,
            name,
            value => value.ValueKind == JsonValueKind.String,
            fallback is null ? null : JsonValue.Create(fallback)
        );

    private static void Number(JsonObject json, JsonElement source, string name) =>
        Set(json, source, name, value => value.ValueKind == JsonValueKind.Number, null);

    private static void Flag(
        JsonObject json,
        JsonElement source,
        string name,
        bool? fallback = null,
        bool nullable = true
    )
    {
        if (
            !nullable
            && source.TryGetProperty(name, out var raw)
            && raw.ValueKind == JsonValueKind.Null
        )
        {
            throw Invalid(name);
        }

        Set(
            json,
            source,
            name,
            value => value.ValueKind is JsonValueKind.True or JsonValueKind.False,
            fallback is { } flag ? JsonValue.Create(flag) : null
        );
    }

    private static void Choice(
        JsonObject json,
        JsonElement source,
        string name,
        string fallback,
        params string[] allowed
    ) =>
        Set(
            json,
            source,
            name,
            value =>
                value.ValueKind == JsonValueKind.String
                && Array.IndexOf(allowed, value.GetString()) >= 0,
            JsonValue.Create(fallback)
        );

    private static void Nested(
        JsonObject json,
        JsonElement source,
        string name,
        Func<JsonElement, JsonNode> map
    )
    {
        if (source.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null)
        {
            json[name] = value.ValueKind == JsonValueKind.Object ? map(value) : throw Invalid(name);
        }
    }

    private static void List(
        JsonObject json,
        JsonElement source,
        string name,
        Func<JsonElement, JsonNode?> map
    )
    {
        if (source.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null)
        {
            json[name] =
                value.ValueKind == JsonValueKind.Array
                    ? ProviderOptionsJson.Array(value.EnumerateArray(), map)
                    : throw Invalid(name);
        }
    }

    private static InvalidArgumentException Invalid(string name) =>
        new("providerOptions", null, "Invalid revai provider options: " + name + ".");
}
