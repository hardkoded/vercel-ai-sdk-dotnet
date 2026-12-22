// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.HeyGen;

/// <summary>
/// The <c>heygen</c> provider options of a decision call. HeyGen decision models do not support provider-specific
/// options, so it has no properties. Maps to <c>HeyGenDecisionModelOptions</c>.
/// </summary>
public sealed class HeyGenDecisionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries =>
        ProviderOptionsJson.Wrap(HeyGenProvider.ProviderId, new JsonObject());
}
