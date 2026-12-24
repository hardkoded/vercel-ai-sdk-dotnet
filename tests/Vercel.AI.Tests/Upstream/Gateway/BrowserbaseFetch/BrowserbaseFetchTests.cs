// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Gateway;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Gateway.BrowserbaseFetch;

/// <summary>Port of <c>browserbase-fetch.test.ts</c> &gt; <c>browserbaseFetch</c>.</summary>
public sealed class BrowserbaseFetchTests
{
    private const string Prefix =
        "packages/gateway/src/tool/browserbase-fetch.test.ts::browserbaseFetch::";

    private static IReadOnlyList<string> ValidateOutput(string json)
    {
        using var document = JsonDocument.Parse(json);
        return ToolInputSchemaValidator.Validate(
            GatewayBrowserbaseFetch.OutputSchema,
            document.RootElement
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "creates a provider-executed Browserbase Fetch tool",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Creates_a_provider_executed_Browserbase_Fetch_tool()
    {
        var tool = GatewayBrowserbaseFetch.Create(
            new GatewayBrowserbaseFetchConfig
            {
                AllowRedirects = true,
                Format = "markdown",
                Proxies = true,
            }
        );

        Assert.True(tool.IsProviderDefined);
        Assert.True(tool.IsProviderExecuted);
        Assert.Equal("gateway.browserbase_fetch", tool.ProviderToolId);
        Assert.Null(tool.Execute);
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """{ "allowRedirects": true, "format": "markdown", "proxies": true }"""
                ),
                JsonNode.Parse(tool.ProviderToolArgs.GetRawText())
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "describes all Browserbase Fetch API inputs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Describes_all_Browserbase_Fetch_API_inputs()
    {
        var schema = GatewayBrowserbaseFetch.Create().InputSchema;
        var properties = schema.GetProperty("properties");

        Assert.Equal("url", schema.GetProperty("required")[0].GetString());
        Assert.Equal("string", properties.GetProperty("url").GetProperty("type").GetString());
        Assert.Equal(
            "boolean",
            properties.GetProperty("allow_redirects").GetProperty("type").GetString()
        );
        Assert.Equal(
            "boolean",
            properties.GetProperty("allow_insecure_ssl").GetProperty("type").GetString()
        );
        Assert.Equal("boolean", properties.GetProperty("proxies").GetProperty("type").GetString());
        Assert.Equal(
            new[] { "raw", "json", "markdown" },
            properties
                .GetProperty("format")
                .GetProperty("enum")
                .EnumerateArray()
                .Select(value => value.GetString())
        );
        Assert.Equal("object", properties.GetProperty("schema").GetProperty("type").GetString());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates a Browserbase Fetch API success response",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Validates_a_Browserbase_Fetch_API_success_response()
    {
        Assert.Empty(
            ValidateOutput(
                """
                {
                  "id": "fetch_9f8e7d6c5b4a",
                  "statusCode": 200,
                  "headers": { "content-type": "text/html; charset=utf-8", "cache-control": "max-age=0" },
                  "content": "<!DOCTYPE html><html><body>Example</body></html>",
                  "contentType": "text/html; charset=utf-8",
                  "encoding": "utf-8"
                }
                """
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates a JSON-extraction success response",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Validates_a_JSON_extraction_success_response()
    {
        Assert.Empty(
            ValidateOutput(
                """
                {
                  "id": "fetch_1a2b3c4d5e6f",
                  "statusCode": 200,
                  "headers": { "content-type": "text/html" },
                  "content": { "title": "Example Domain", "price": 42 },
                  "contentType": "text/html",
                  "encoding": "utf-8"
                }
                """
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates a Browserbase Fetch API error response",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Validates_a_Browserbase_Fetch_API_error_response()
    {
        Assert.Empty(
            ValidateOutput(
                """{ "error": "rate_limit", "statusCode": 429, "message": "Rate limit exceeded" }"""
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects a success response missing id",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Rejects_a_success_response_missing_id()
    {
        Assert.NotEmpty(
            ValidateOutput(
                """
                {
                  "statusCode": 200,
                  "headers": { "content-type": "text/html" },
                  "content": "<!DOCTYPE html><html><body>Example</body></html>",
                  "contentType": "text/html; charset=utf-8",
                  "encoding": "utf-8"
                }
                """
            )
        );
    }
}
