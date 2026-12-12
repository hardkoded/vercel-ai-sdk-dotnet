// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;

namespace Vercel.AI.OpenAI;

/// <summary>
/// The <c>openai</c> options of a file part in Responses history. Maps to <c>OpenAIResponsesFilePartOptions</c>.
/// </summary>
public sealed class OpenAIResponsesFilePartOptions
{
    /// <summary>
    /// Video read execution mode of a <c>video/*</c> file reference: <c>server</c> or <c>client</c>. It must match the
    /// <c>Execution</c> of <see cref="OpenAITools.VideoRead"/>. Defaults to the tool's mode, or <c>server</c>.
    /// </summary>
    public string? Execution { get; set; }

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

        return new Dictionary<string, JsonElement>
        {
            [providerOptionsName] = JsonSerializer.SerializeToElement(json),
        };
    }
}
