// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Gateway;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Gateway.GatewayToolError;

/// <summary>Port of <c>gateway-tool-error.test.ts</c> &gt; <c>Gateway tool errors</c>. Only the DeepSeek and Tako Contents tools are ported.</summary>
public sealed class GatewayToolErrorTests
{
    private const string Json = """
        {
          "error": "gateway_rate_limit",
          "message": "Retry later",
          "statusCode": 429,
          "retryAfter": "60",
          "statusText": "Too Many Requests",
          "future_field": true
        }
        """;

    [Theory]
    [InlineData("deepseekFetch")]
    [InlineData("deepseekSearch")]
    [InlineData("takoContents")]
    [UpstreamTest(
        "packages/gateway/src/tool/gateway-tool-error.test.ts::Gateway tool errors::%s preserves structured errors and additive fields",
        Coverage = UpstreamCoverage.Partial,
        Note = "Only deepseekFetch, deepseekSearch and takoContents are ported. parallelSearch is not ported; takoSearch has its own tests.",
        Commit = "42a41f2a97b4154625742e612eba4ec9e5c65afb"
    )]
    public void Preserves_structured_errors_and_additive_fields(string name)
    {
        var schema = name switch
        {
            "deepseekFetch" => GatewayDeepSeekFetch.OutputSchema,
            "deepseekSearch" => GatewayDeepSeekSearch.OutputSchema,
            _ => GatewayTakoContents.OutputSchema,
        };
        using var document = JsonDocument.Parse(Json);
        Assert.Empty(ToolInputSchemaValidator.Validate(schema, document.RootElement));

        var error = name switch
        {
            "deepseekFetch" => JsonSerializer.Deserialize<DeepSeekFetchOutput>(Json)!.Error,
            "deepseekSearch" => JsonSerializer.Deserialize<DeepSeekSearchOutput>(Json)!.Error,
            _ => JsonSerializer.Deserialize<TakoContentsOutput>(Json)!.Error,
        };
        Assert.NotNull(error);
        Assert.Equal(429, error.StatusCode);
        Assert.True(error.AdditionalProperties!["future_field"].GetBoolean());
        var roundTrip = JsonSerializer.Serialize(error);
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(Json), JsonNode.Parse(roundTrip)));
    }
}
