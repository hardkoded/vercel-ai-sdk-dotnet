// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Gateway;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>
/// Stands in for <c>new MockLanguageModelV4({ doGenerate | doStream })</c> of the integration tests of <c>legacy-open-telemetry.test.ts</c>:
/// provider <c>mock-provider</c> and model <c>mock-model-id</c>.
/// </summary>
internal sealed class IntegrationMockModel(
    Func<LanguageModelGenerateResult>? doGenerate = null,
    Func<IAsyncEnumerable<LanguageModelStreamPart>>? doStream = null
) : ILanguageModel
{
    public IReadOnlyDictionary<string, string> SupportedUrls =>
        Vercel.AI.ProviderUtils.UrlSupport.None;

    public string SpecificationVersion => "V4";

    public string Provider => "mock-provider";

    public string ModelId => "mock-model-id";

    public Task<LanguageModelGenerateResult> DoGenerateAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    ) => Task.FromResult((doGenerate ?? throw new NotSupportedException())());

    public Task<LanguageModelStreamResult> DoStreamAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    ) =>
        Task.FromResult(
            new LanguageModelStreamResult((doStream ?? throw new NotSupportedException())())
        );
}

/// <summary>The shared values of the integration tests of <c>legacy-open-telemetry.test.ts</c>.</summary>
internal static class IntegrationTestSupport
{
    /// <summary>The schema <c>z.object({ value: z.string() })</c> converts to.</summary>
    public const string ValueSchema =
        """{"$schema":"http://json-schema.org/draft-07/schema#","type":"object","properties":{"value":{"type":"string"}},"required":["value"],"additionalProperties":false}""";

    /// <summary>Port of <c>integrationTestUsage</c>.</summary>
    public static LanguageModelUsage IntegrationTestUsage { get; } =
        new(3, 10, 13, noCacheInputTokens: 3, textTokens: 10);

    public static AiClient Client() =>
        new(GatewayProvider.Create(new GatewayOptions { ApiKey = "test" }));

    /// <summary>
    /// The user agent header carries the version of the package (<c>ai/0.0.0-test</c> in the upstream tests), which differs here.
    /// </summary>
    public static JsonArray NormalizeUserAgent(JsonArray spans)
    {
        foreach (var span in spans)
        {
            var attributes = span!["attributes"]!.AsObject();
            if (attributes.ContainsKey("ai.request.headers.user-agent"))
            {
                attributes["ai.request.headers.user-agent"] = "ai/0.0.0-test";
            }
        }

        return spans;
    }

    /// <summary>Port of <c>tracer.jsonSpans</c>, with the user agent normalised.</summary>
    public static JsonArray JsonSpans(MockTracer tracer) =>
        NormalizeUserAgent(LegacyOpenTelemetrySupport.JsonSpans(tracer));

    public static JsonElement Json(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
