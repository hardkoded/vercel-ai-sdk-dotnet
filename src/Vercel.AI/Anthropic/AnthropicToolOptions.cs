// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Anthropic;

/// <summary>
/// Provider options of a tool. Assign it to <c>Tool.ProviderOptions</c> as it is. Maps to <c>AnthropicToolOptions</c>.
/// </summary>
public sealed class AnthropicToolOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries
    {
        get
        {
            var json = new JsonObject();
            if (Async is { } runsAsync)
            {
                json["async"] = runsAsync;
            }

            if (DeferLoading is { } deferLoading)
            {
                json["deferLoading"] = deferLoading;
            }

            if (AllowedCallers is { } allowedCallers)
            {
                var callers = new JsonArray();
                foreach (var caller in allowedCallers)
                {
                    callers.Add(caller);
                }

                json["allowedCallers"] = callers;
            }

            if (EagerInputStreaming is { } eagerInputStreaming)
            {
                json["eagerInputStreaming"] = eagerInputStreaming;
            }

            return ProviderOptionsJson.Wrap("anthropic", json);
        }
    }

    /// <summary>Runs this custom tool in the background when the wait tool is available.</summary>
    public bool? Async { get; set; }

    /// <summary>Defers loading the tool.</summary>
    public bool? DeferLoading { get; set; }

    /// <summary>Who may call the tool: <c>direct</c>, <c>code_execution_20250825</c>, or <c>code_execution_20260120</c>.</summary>
    public IReadOnlyList<string>? AllowedCallers { get; set; }

    /// <summary>Streams the input of the tool eagerly.</summary>
    public bool? EagerInputStreaming { get; set; }
}
