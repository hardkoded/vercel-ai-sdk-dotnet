// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.OpenResponses;

/// <summary>
/// Changes the request body before it is sent, for example to add vendor-specific fields. Maps to
/// <c>OpenResponsesTransformRequestBody</c> of <c>open-responses-config.ts</c>. Return null to keep the body as it was.
/// </summary>
public delegate JsonObject? OpenResponsesTransformRequestBody(
    JsonObject args,
    OpenResponsesTransformRequestBodyContext context
);

/// <summary>Input of <see cref="OpenResponsesTransformRequestBody"/> besides the body.</summary>
public sealed class OpenResponsesTransformRequestBodyContext
{
    /// <summary>Creates the context.</summary>
    public OpenResponsesTransformRequestBodyContext(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        IList<CallWarning> warnings
    )
    {
        ProviderOptions = providerOptions;
        Warnings = warnings ?? throw new ArgumentNullException(nameof(warnings));
    }

    /// <summary>The provider options of the call.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; }

    /// <summary>The warnings of the call. The transform can add to them.</summary>
    public IList<CallWarning> Warnings { get; }
}
