// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Gateway;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Gateway.BrowserbaseSearch;

/// <summary>Port of <c>browserbase-search.test.ts</c> &gt; <c>browserbaseSearch</c>.</summary>
public sealed class BrowserbaseSearchTests
{
    private const string Prefix =
        "packages/gateway/src/tool/browserbase-search.test.ts::browserbaseSearch::";

    private static IReadOnlyList<string> ValidateOutput(string json)
    {
        using var document = JsonDocument.Parse(json);
        return ToolInputSchemaValidator.Validate(
            GatewayBrowserbaseSearch.OutputSchema,
            document.RootElement
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "creates a provider-executed Browserbase Search tool",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Creates_a_provider_executed_Browserbase_Search_tool()
    {
        var tool = GatewayBrowserbaseSearch.Create(
            new GatewayBrowserbaseSearchConfig { NumResults = 5 }
        );

        Assert.True(tool.IsProviderDefined);
        Assert.True(tool.IsProviderExecuted);
        Assert.Equal("gateway.browserbase_search", tool.ProviderToolId);
        Assert.Null(tool.Execute);
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse("""{ "numResults": 5 }"""),
                JsonNode.Parse(tool.ProviderToolArgs.GetRawText())
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "describes the Browserbase Search API input constraints",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Describes_the_Browserbase_Search_API_input_constraints()
    {
        var schema = GatewayBrowserbaseSearch.Create().InputSchema;
        var properties = schema.GetProperty("properties");

        Assert.Equal("query", schema.GetProperty("required")[0].GetString());
        Assert.Equal(1, properties.GetProperty("query").GetProperty("minLength").GetInt32());
        Assert.Equal(200, properties.GetProperty("query").GetProperty("maxLength").GetInt32());
        Assert.Equal(1, properties.GetProperty("num_results").GetProperty("minimum").GetInt32());
        Assert.Equal(25, properties.GetProperty("num_results").GetProperty("maximum").GetInt32());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates a Browserbase Search API success response",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Validates_a_Browserbase_Search_API_success_response()
    {
        Assert.Empty(
            ValidateOutput(
                """
                {
                  "requestId": "req_9f8e7d6c5b4a",
                  "query": "half dome permit",
                  "results": [
                    {
                      "id": "result_1",
                      "url": "https://www.nps.gov/yose/planyourvisit/halfdome.htm",
                      "title": "Half Dome - Yosemite National Park",
                      "author": "National Park Service",
                      "favicon": "https://www.nps.gov/favicon.ico",
                      "image": "https://www.nps.gov/halfdome.jpg",
                      "publishedDate": "2026-01-15T00:00:00Z"
                    },
                    {
                      "id": "result_2",
                      "url": "https://www.recreation.gov/permits/234652",
                      "title": "Half Dome Permits"
                    }
                  ]
                }
                """
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates a Browserbase Search API error response",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Validates_a_Browserbase_Search_API_error_response()
    {
        Assert.Empty(
            ValidateOutput(
                """{ "error": "timeout", "statusCode": 504, "message": "Search request timed out" }"""
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects a success response missing requestId",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Rejects_a_success_response_missing_requestId()
    {
        Assert.NotEmpty(ValidateOutput("""{ "query": "half dome permit", "results": [] }"""));
    }
}
