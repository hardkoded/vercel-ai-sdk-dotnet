// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Fireworks;

/// <summary>
/// The <c>fireworks</c> provider options of an embedding call. Upstream's schema is empty, so it has no properties. Maps
/// to <c>FireworksEmbeddingModelOptions</c>.
/// </summary>
public sealed class FireworksEmbeddingModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries =>
        ProviderOptionsJson.Wrap("fireworks", new JsonObject());
}
