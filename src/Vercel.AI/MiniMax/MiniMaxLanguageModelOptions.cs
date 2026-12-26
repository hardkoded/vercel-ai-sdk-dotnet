// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.MiniMax;

/// <summary>Thinking type of <see cref="MiniMaxThinkingOptions"/>.</summary>
public enum MiniMaxThinkingType
{
    /// <summary><c>adaptive</c>.</summary>
    Adaptive,

    /// <summary><c>disabled</c>.</summary>
    Disabled,
}

/// <summary>Reasoning effort of <see cref="MiniMaxLanguageModelOptions.Effort"/>.</summary>
public enum MiniMaxEffort
{
    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,

    /// <summary><c>xhigh</c>.</summary>
    XHigh,

    /// <summary><c>max</c>.</summary>
    Max,
}

/// <summary>Request admission tier of <see cref="MiniMaxLanguageModelOptions.ServiceTier"/>.</summary>
public enum MiniMaxServiceTier
{
    /// <summary><c>standard</c>.</summary>
    Standard,

    /// <summary><c>priority</c>.</summary>
    Priority,
}

/// <summary>Image processing detail of <see cref="MiniMaxImagePartOptions.Detail"/>.</summary>
public enum MiniMaxImageDetail
{
    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>default</c>.</summary>
    Default,

    /// <summary><c>high</c>.</summary>
    High,
}

/// <summary>Thinking mode of <see cref="MiniMaxLanguageModelOptions.Thinking"/>. Maps to the <c>thinking</c> object of <c>MiniMaxLanguageModelOptions</c>.</summary>
public sealed class MiniMaxThinkingOptions
{
    /// <summary><c>adaptive</c> or <c>disabled</c>.</summary>
    public MiniMaxThinkingType? Type { get; set; }
}

/// <summary>The <c>minimax</c> provider options of a chat call. Maps to <c>MiniMaxLanguageModelOptions</c> (<c>minimaxLanguageModelOptions</c>).</summary>
public sealed class MiniMaxLanguageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// Reasoning effort for MiniMax M3.1 and later models: <c>low</c>, <c>medium</c>, <c>high</c>, <c>xhigh</c>, or <c>max</c>.
    /// Higher levels can use more reasoning tokens and increase latency. Defaults to the server's setting.
    /// </summary>
    public MiniMaxEffort? Effort { get; set; }

    /// <summary>Request admission tier: <c>standard</c> or <c>priority</c>. Priority admission is billed at 1.5x standard.</summary>
    public MiniMaxServiceTier? ServiceTier { get; set; }

    /// <summary>Thinking mode.</summary>
    public MiniMaxThinkingOptions? Thinking { get; set; }

    /// <summary>
    /// Validates the options (<c>minimaxLanguageModelOptions.parse</c>) and returns them as call provider options under
    /// <c>minimax</c>, ready for <c>LanguageModelCallOptions.ProviderOptions</c>.
    /// </summary>
    /// <exception cref="InvalidArgumentException">An option has the wrong value.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        MiniMaxOptionChecks.Defined("effort", Effort);
        MiniMaxOptionChecks.Defined("serviceTier", ServiceTier);
        if (Thinking is not null)
        {
            MiniMaxOptionChecks.Required("thinking.type", Thinking.Type);
            MiniMaxOptionChecks.Defined("thinking.type", Thinking.Type);
        }

        var json = new JsonObject();
        if (Effort is { } effort)
        {
            json["effort"] = MiniMaxOptionChecks.Wire(effort);
        }

        if (ServiceTier is { } serviceTier)
        {
            json["serviceTier"] = MiniMaxOptionChecks.Wire(serviceTier);
        }

        if (Thinking is not null)
        {
            json["thinking"] = new JsonObject
            {
                ["type"] = MiniMaxOptionChecks.Wire(Thinking.Type!.Value),
            };
        }

        return MiniMaxOptionChecks.Wrap(json);
    }
}

/// <summary>Cache options for M3.1 and later models system messages and text parts. Maps to <c>MiniMaxCacheControlOptions</c>.</summary>
public sealed class MiniMaxCacheControlOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Marks a stable prompt prefix for caching with <c>{ type: 'ephemeral' }</c>. A cache hit is not guaranteed.</summary>
    public bool CacheControl { get; set; }

    /// <summary>Returns the options as provider options under <c>minimax</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (CacheControl)
        {
            json["cacheControl"] = new JsonObject { ["type"] = "ephemeral" };
        }

        return MiniMaxOptionChecks.Wrap(json);
    }
}

/// <summary>Provider options of an image file part for M3.1 and later models. Maps to <c>MiniMaxImagePartOptions</c>.</summary>
public sealed class MiniMaxImagePartOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Image processing detail: <c>low</c>, <c>default</c>, or <c>high</c>. Omit to use the server default.</summary>
    public MiniMaxImageDetail? Detail { get; set; }

    /// <summary>Validates the options and returns them as provider options under <c>minimax</c>.</summary>
    /// <exception cref="InvalidArgumentException">An option has the wrong value.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        MiniMaxOptionChecks.Defined("detail", Detail);
        var json = new JsonObject();
        if (Detail is { } detail)
        {
            json["detail"] = MiniMaxOptionChecks.Wire(detail);
        }

        return MiniMaxOptionChecks.Wrap(json);
    }
}

/// <summary>Provider options of a video file part for M3.1 and later models. Maps to <c>MiniMaxVideoPartOptions</c>.</summary>
public sealed class MiniMaxVideoPartOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Video frame sampling rate in frames per second, from 0.2 to 5.</summary>
    public double? Fps { get; set; }

    /// <summary>Validates the options and returns them as provider options under <c>minimax</c>.</summary>
    /// <exception cref="InvalidArgumentException">An option has the wrong value.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        if (Fps is { } fps && !(fps >= 0.2 && fps <= 5))
        {
            throw new InvalidArgumentException(
                "providerOptions",
                "fps",
                "fps must be a number between 0.2 and 5."
            );
        }

        var json = new JsonObject();
        if (Fps is not null)
        {
            json["fps"] = Fps;
        }

        return MiniMaxOptionChecks.Wrap(json);
    }
}

internal static class MiniMaxOptionChecks
{
    internal static void Defined<T>(string name, T? value)
        where T : struct, Enum
    {
        if (value is { } v && !Enum.IsDefined(typeof(T), v))
        {
            throw new InvalidArgumentException(
                "providerOptions",
                name,
                name
                    + " must be one of "
                    + string.Join(", ", Enum.GetValues(typeof(T)).Cast<T>().Select(Wire))
                    + "."
            );
        }
    }

    internal static string Wire<T>(T value)
        where T : struct, Enum => value.ToString().ToLowerInvariant();

    internal static void Required<T>(string name, T? value)
        where T : struct
    {
        if (value is null)
        {
            throw new InvalidArgumentException("providerOptions", name, name + " is required.");
        }
    }

    internal static IReadOnlyDictionary<string, JsonElement> Wrap(JsonObject json) =>
        new Dictionary<string, JsonElement>
        {
            [MiniMaxProvider.ProviderId] = JsonStrings.SerializeToElement(json),
        };
}
