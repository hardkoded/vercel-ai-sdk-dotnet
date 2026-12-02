// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>MockEmbeddingModelV4</c> with its defaults (<c>mock-provider</c>, <c>mock-model-id</c>, one embedding per call, no parallel calls).</summary>
internal sealed class IntegrationEmbeddingModel(
    Func<EmbeddingModelCall, Task<EmbeddingModelResponse>> doEmbed
) : IEmbeddingCaller
{
    public string Provider => "mock-provider";

    public string ModelId => "mock-model-id";

    public string SpecificationVersion => "v4";

    public int? MaxEmbeddingsPerCall { get; init; } = 1;

    public double? MaxInputBytesPerCall => null;

    public bool SupportsParallelCalls { get; init; }

    public Task<JsonElement?> TransformProviderOptionsAsync(
        JsonElement? providerOptions,
        IReadOnlyList<string> values,
        int startIndex,
        int endIndex,
        CancellationToken cancellationToken
    ) => Task.FromResult(providerOptions);

    public Task<EmbeddingModelResponse> DoEmbedAsync(
        EmbeddingModelCall call,
        CancellationToken cancellationToken
    ) => doEmbed(call);
}
