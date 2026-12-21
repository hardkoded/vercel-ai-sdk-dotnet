// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.MiniMax;

/// <summary>Thinking mode of <see cref="MiniMaxLanguageModelOptions.Thinking"/>. Maps to the <c>thinking</c> object of <c>MiniMaxLanguageModelOptions</c>.</summary>
public sealed class MiniMaxThinkingOptions
{
    /// <summary>Thinking types accepted by <see cref="Type"/>.</summary>
    public static IReadOnlyList<string> MiniMaxThinkingTypes { get; } =
        new[] { "adaptive", "disabled" };

    /// <summary><c>adaptive</c> or <c>disabled</c>.</summary>
    public string? Type { get; set; }
}

/// <summary>The <c>minimax</c> provider options of a chat call. Maps to <c>MiniMaxLanguageModelOptions</c> (<c>minimaxLanguageModelOptions</c>).</summary>
public sealed class MiniMaxLanguageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Efforts accepted by <see cref="Effort"/>.</summary>
    public static IReadOnlyList<string> MiniMaxEfforts { get; } =
        new[] { "low", "medium", "high", "xhigh", "max" };

    /// <summary>Service tiers accepted by <see cref="ServiceTier"/>.</summary>
    public static IReadOnlyList<string> MiniMaxServiceTiers { get; } =
        new[] { "standard", "priority" };

    /// <summary>
    /// Reasoning effort for MiniMax M3.1 and later models: <c>low</c>, <c>medium</c>, <c>high</c>, <c>xhigh</c>, or <c>max</c>.
    /// Higher levels can use more reasoning tokens and increase latency. Defaults to the server's setting.
    /// </summary>
    public string? Effort { get; set; }

    /// <summary>Request admission tier: <c>standard</c> or <c>priority</c>. Priority admission is billed at 1.5x standard.</summary>
    public string? ServiceTier { get; set; }

    /// <summary>Thinking mode.</summary>
    public MiniMaxThinkingOptions? Thinking { get; set; }

    /// <summary>
    /// Validates the options (<c>minimaxLanguageModelOptions.parse</c>) and returns them as call provider options under
    /// <c>minimax</c>, ready for <c>LanguageModelCallOptions.ProviderOptions</c>.
    /// </summary>
    /// <exception cref="InvalidArgumentException">An option has the wrong value.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        MiniMaxOptionChecks.OneOf("effort", Effort, MiniMaxEfforts);
        MiniMaxOptionChecks.OneOf("serviceTier", ServiceTier, MiniMaxServiceTiers);
        if (Thinking is not null)
        {
            MiniMaxOptionChecks.Required("thinking.type", Thinking.Type);
            MiniMaxOptionChecks.OneOf(
                "thinking.type",
                Thinking.Type,
                MiniMaxThinkingOptions.MiniMaxThinkingTypes
            );
        }

        var json = new JsonObject();
        if (Effort is not null)
        {
            json["effort"] = Effort;
        }

        if (ServiceTier is not null)
        {
            json["serviceTier"] = ServiceTier;
        }

        if (Thinking is not null)
        {
            json["thinking"] = new JsonObject { ["type"] = Thinking.Type };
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

    /// <summary>Details accepted by <see cref="Detail"/>.</summary>
    public static IReadOnlyList<string> MiniMaxImageDetails { get; } =
        new[] { "low", "default", "high" };

    /// <summary>Image processing detail: <c>low</c>, <c>default</c>, or <c>high</c>. Omit to use the server default.</summary>
    public string? Detail { get; set; }

    /// <summary>Validates the options and returns them as provider options under <c>minimax</c>.</summary>
    /// <exception cref="InvalidArgumentException">An option has the wrong value.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        MiniMaxOptionChecks.OneOf("detail", Detail, MiniMaxImageDetails);
        var json = new JsonObject();
        if (Detail is not null)
        {
            json["detail"] = Detail;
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
    internal static void OneOf(string name, string? value, IReadOnlyList<string> allowed)
    {
        if (value is not null && !allowed.Contains(value))
        {
            throw new InvalidArgumentException(
                "providerOptions",
                name,
                name + " must be one of " + string.Join(", ", allowed) + "."
            );
        }
    }

    internal static void Required(string name, string? value)
    {
        if (value is null)
        {
            throw new InvalidArgumentException("providerOptions", name, name + " is required.");
        }
    }

    internal static IReadOnlyDictionary<string, JsonElement> Wrap(JsonObject json) =>
        new Dictionary<string, JsonElement>
        {
            [MiniMaxProvider.ProviderId] = JsonSerializer.SerializeToElement(json),
        };
}
