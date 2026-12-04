// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Gateway;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Gateway.ParallelSearch;

/// <summary>Port of <c>parallel-search.test.ts</c> &gt; <c>parallelSearch</c> &gt; <c>output schema</c>.</summary>
public sealed class ParallelSearchOutputSchemaTests
{
    private const string Prefix =
        "packages/gateway/src/tool/parallel-search.test.ts::parallelSearch > output schema::";

    private static IReadOnlyList<string> ValidateOutput(string json)
    {
        using var document = JsonDocument.Parse(json);
        return ToolInputSchemaValidator.Validate(
            GatewayParallelSearch.OutputSchema,
            document.RootElement
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "validates a Beta response", Coverage = UpstreamCoverage.Covered)]
    public void Validates_a_Beta_response()
    {
        Assert.Empty(
            ValidateOutput(
                """
                {
                  "search_id": "search_beta_1",
                  "results": [
                    { "url": "https://example.com/docs", "title": "Example Docs", "excerpts": ["# Example Docs\nGetting started."] }
                  ],
                  "usage": [{ "name": "sku_search", "count": 1 }]
                }
                """
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates a GA response with null fields",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Validates_a_GA_response_with_null_fields()
    {
        Assert.Empty(
            ValidateOutput(
                """
                {
                  "search_id": "search_ga_1",
                  "results": [
                    { "url": "https://example.com/docs", "title": null, "publish_date": null, "excerpts": ["First excerpt", "Second excerpt"] },
                    { "url": "https://example.com/blog", "title": "Example Blog", "publish_date": "2026-01-15", "excerpts": [] }
                  ],
                  "warnings": null,
                  "usage": [{ "name": "sku_search", "count": 1 }],
                  "session_id": "session_ga_1",
                  "metadata": null
                }
                """
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates a GA response with warnings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Validates_a_GA_response_with_warnings()
    {
        Assert.Empty(
            ValidateOutput(
                """
                {
                  "search_id": "search_ga_2",
                  "results": [],
                  "warnings": [
                    { "type": "input_validation_warning", "message": "Invalid location was ignored.", "detail": { "field": "location" } }
                  ],
                  "session_id": "session_ga_2"
                }
                """
            )
        );
    }

    [Theory]
    [InlineData(
        """{ "error": "execution_error", "message": "Search failed" }""",
        "execution_error"
    )]
    [InlineData(
        """{ "error": "timeout", "message": "Search timed out", "statusCode": 504 }""",
        "timeout"
    )]
    [InlineData(
        """{ "error": "gateway_rate_limit", "message": "Too many requests" }""",
        "gateway_rate_limit"
    )]
    [UpstreamTest(
        Prefix + "validates a gateway error ($error)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Validates_a_gateway_error(string value, string error)
    {
        Assert.Contains(error, value);
        Assert.Empty(ValidateOutput(value));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects a response without search_id",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Rejects_a_response_without_search_id()
    {
        Assert.NotEmpty(
            ValidateOutput(
                """{ "results": [{ "url": "https://example.com", "excerpts": ["Excerpt"] }] }"""
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects the previously declared camelCase shape",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Rejects_the_previously_declared_camelCase_shape()
    {
        Assert.NotEmpty(
            ValidateOutput(
                """
                {
                  "searchId": "search_old_1",
                  "results": [{ "url": "https://example.com", "title": "Example", "excerpt": "Excerpt" }]
                }
                """
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not declare fields the gateway never returns",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Does_not_declare_fields_the_gateway_never_returns()
    {
        var serialized = GatewayParallelSearch.OutputSchema.GetRawText();

        Assert.DoesNotContain("relevanceScore", serialized);
        Assert.DoesNotContain("searchId", serialized);
        Assert.DoesNotContain("publishDate", serialized);
        Assert.DoesNotContain("\"excerpt\"", serialized);
    }
}
