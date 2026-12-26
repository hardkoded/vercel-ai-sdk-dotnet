// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>
/// The <c>openai</c> provider options of a chat message. Assign it to the <c>ProviderOptions</c> of a message as it is.
/// </summary>
public sealed class OpenAIChatMessageOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>The <c>name</c> of the participant of a user or assistant message.</summary>
    public string? Name { get; set; }

    /// <summary>Returns the options under <c>openai</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (Name is not null)
        {
            json["name"] = Name;
        }

        return new Dictionary<string, JsonElement>
        {
            [OpenAIProvider.ProviderId] = JsonStrings.SerializeToElement(json),
        };
    }
}
