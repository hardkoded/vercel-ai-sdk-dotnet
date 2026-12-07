// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Anthropic;

/// <summary>Public model capability lookup of Claude Platform on AWS. Upstream <c>anthropicAwsModelCapabilities</c>.</summary>
public static class AnthropicAwsModelCapabilitiesLookup
{
    /// <summary>
    /// Looks up the Anthropic catalog used by Claude Platform on AWS. The result is that of
    /// <see cref="AnthropicModelCapabilitiesLookup.Get"/> with the provider <c>anthropic-aws</c>. Returns null for an
    /// unlisted id.
    /// </summary>
    public static ModelCapabilitiesResult? Get(string modelId)
    {
        var model = AnthropicModelCapabilitiesLookup.Get(modelId);
        return model is null
            ? null
            : new ModelCapabilitiesResult("anthropic-aws", model.ModelId, model.Endpoints);
    }
}
