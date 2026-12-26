// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>
/// Audio format metadata of an <c>audio/*</c> input in the Responses API. Maps to <c>OpenAIResponsesAudioFormat</c>.
/// Optional for the container formats (<c>audio/wav</c>, <c>audio/mpeg</c>, <c>audio/mp4</c>, <c>audio/webm</c>,
/// <c>audio/ogg</c>). Required for raw mono signed 16-bit little-endian PCM (<c>audio/pcm</c>) with an integer
/// <see cref="SampleRate"/> from 8,000 to 48,000 Hz.
/// </summary>
public sealed class OpenAIResponsesAudioFormat
{
    /// <summary>One of <c>audio/wav</c>, <c>audio/mpeg</c>, <c>audio/mp4</c>, <c>audio/webm</c>, <c>audio/ogg</c> or <c>audio/pcm</c>.</summary>
    public string Type { get; }

    /// <summary>The sample rate in Hz. Required, and only allowed, when <see cref="Type"/> is <c>audio/pcm</c>.</summary>
    public int? SampleRate { get; }

    /// <summary>Creates the format. Pass <paramref name="sampleRate"/> for <c>audio/pcm</c>.</summary>
    public OpenAIResponsesAudioFormat(string type, int? sampleRate = null)
    {
        Type = type ?? throw new ArgumentNullException(nameof(type));
        SampleRate = sampleRate;
    }
}

/// <summary>
/// The <c>openai</c> options of a file part in Responses history. Maps to <c>OpenAIResponsesFilePartOptions</c>.
/// </summary>
public sealed class OpenAIResponsesFilePartOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// Video read execution mode of a <c>video/*</c> file reference: <c>server</c> or <c>client</c>. It must match the
    /// <c>Execution</c> of <see cref="OpenAITools.VideoRead"/>. Defaults to the tool's mode, or <c>server</c>.
    /// </summary>
    public string? Execution { get; set; }

    /// <summary>Audio format metadata for <c>audio/*</c> inputs. See <see cref="OpenAIResponsesAudioFormat"/>.</summary>
    public OpenAIResponsesAudioFormat? AudioFormat { get; set; }

    /// <summary>
    /// Marks the exact end of a reusable prompt prefix on this file part. Maps to <c>promptCacheBreakpoint</c>.
    /// </summary>
    public OpenAIResponsesPromptCacheBreakpoint? PromptCacheBreakpoint { get; set; }

    /// <summary>
    /// Returns the options as provider options under <paramref name="providerOptionsName"/> (<c>openai</c> by
    /// default), ready for <c>FileContentPart.ProviderOptions</c>.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(
        string providerOptionsName = "openai"
    )
    {
        var json = new JsonObject();
        if (Execution != null)
        {
            json["execution"] = Execution;
        }

        if (AudioFormat is { } format)
        {
            var audioFormat = new JsonObject { ["type"] = format.Type };
            if (format.SampleRate is { } sampleRate)
            {
                audioFormat["sampleRate"] = sampleRate;
            }

            json["audioFormat"] = audioFormat;
        }

        if (PromptCacheBreakpoint is { } breakpoint)
        {
            var node = new JsonObject { ["mode"] = "explicit" };
            if (breakpoint.Ttl != null)
            {
                node["ttl"] = breakpoint.Ttl;
            }

            json["promptCacheBreakpoint"] = node;
        }

        return new Dictionary<string, JsonElement>
        {
            [providerOptionsName] = JsonStrings.SerializeToElement(json),
        };
    }
}

/// <summary>An explicit prompt cache breakpoint. <c>mode</c> is always <c>explicit</c>.</summary>
public sealed class OpenAIResponsesPromptCacheBreakpoint
{
    /// <summary>
    /// <c>30m</c> or <c>12h</c>. When omitted, the breakpoint inherits the request's <c>promptCacheOptions.ttl</c>.
    /// </summary>
    public string? Ttl { get; init; }
}
