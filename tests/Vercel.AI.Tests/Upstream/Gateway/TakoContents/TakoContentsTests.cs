// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Gateway;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Gateway.TakoContents;

/// <summary>Port of <c>tako-contents.test.ts</c> &gt; <c>takoContents</c>.</summary>
public sealed class TakoContentsTests
{
    private const string Prefix = "packages/gateway/src/tool/tako-contents.test.ts::takoContents::";
    private const string Commit = "42a41f2a97b4154625742e612eba4ec9e5c65afb";

    private static IReadOnlyList<string> ValidateOutput(JsonNode value)
    {
        using var document = JsonDocument.Parse(value.ToJsonString());
        return ToolInputSchemaValidator.Validate(
            GatewayTakoContents.OutputSchema,
            document.RootElement
        );
    }

    private static JsonObject CardExport() =>
        JsonNode
            .Parse(
                """
                {
                  "request_id": "contents-1",
                  "contents": [
                    {
                      "source_url": "https://tako.com/card/abc/",
                      "delivery": "inline",
                      "description": "Intel quarterly revenue since 2020.",
                      "content_format": "csv",
                      "cost": 0.021,
                      "data": "Timestamp,Revenue\n2025-12-31 00:00:00+00:00,13.7",
                      "total_rows": 1,
                      "truncated": false,
                      "offset": 0,
                      "premium": false,
                      "export_pricing": {
                        "baseline_usd": 0.001,
                        "max_rows_ceiling": 100000,
                        "row_cpm_usd": 0.01
                      }
                    }
                  ],
                  "usage": {
                    "total_cost_usd": 0.021,
                    "data": { "cost_usd": 0.021, "datasets": 1, "data_points": 2 }
                  }
                }
                """
            )!
            .AsObject();

    private static void AssertAccepted(JsonNode value)
    {
        var expected = value.DeepClone();
        Assert.Empty(ValidateOutput(value));
        Assert.True(JsonNode.DeepEquals(expected, value));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "passes configuration through as camelCase args",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Passes_configuration_through_as_camelCase_args()
    {
        var tool = GatewayTakoContents.Create(
            new GatewayTakoContentsConfig
            {
                Mode = "url",
                ContentFormat = "csv",
                MaxRows = 500,
                MaxChars = 10000,
                Premium = true,
                MaxCostUsd = 2.5,
                ExtraBody = new Dictionary<string, JsonNode?> { ["zdr"] = true },
            }
        );

        Assert.True(tool.IsProviderDefined);
        Assert.Equal("gateway.tako_contents", tool.ProviderToolId);
        Assert.Null(tool.Execute);
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """
                    {
                      "mode": "url",
                      "contentFormat": "csv",
                      "maxRows": 500,
                      "maxChars": 10000,
                      "premium": true,
                      "maxCostUsd": 2.5,
                      "extraBody": { "zdr": true }
                    }
                    """
                ),
                JsonNode.Parse(tool.ProviderToolArgs.GetRawText())
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "describes the model-facing Tako Contents inputs",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Describes_the_model_facing_Tako_Contents_inputs()
    {
        var schema = GatewayTakoContents.Create().InputSchema;
        var properties = schema.GetProperty("properties");

        Assert.Equal(
            "url",
            Assert.Single(schema.GetProperty("required").EnumerateArray()).GetString()
        );
        Assert.Equal("string", properties.GetProperty("url").GetProperty("type").GetString());
        Assert.Equal(
            ["inline", "url"],
            properties
                .GetProperty("mode")
                .GetProperty("enum")
                .EnumerateArray()
                .Select(v => v.GetString())
        );
        Assert.Equal(
            ["card_json", "csv", "json_compact", "json_records"],
            properties
                .GetProperty("content_format")
                .GetProperty("enum")
                .EnumerateArray()
                .Select(v => v.GetString())
        );
        Assert.Equal("number", properties.GetProperty("max_rows").GetProperty("type").GetString());
        Assert.Contains(
            "per 1,000 exported rows",
            properties.GetProperty("max_rows").GetProperty("description").GetString()
        );
        Assert.Equal("number", properties.GetProperty("offset").GetProperty("type").GetString());
        Assert.Equal("number", properties.GetProperty("max_chars").GetProperty("type").GetString());
        var highlights = properties.GetProperty("highlights");
        Assert.Equal("object", highlights.GetProperty("type").GetString());
        Assert.Equal(
            "string",
            highlights
                .GetProperty("properties")
                .GetProperty("query")
                .GetProperty("type")
                .GetString()
        );
        Assert.Equal(
            "number",
            highlights
                .GetProperty("properties")
                .GetProperty("max_characters")
                .GetProperty("type")
                .GetString()
        );
        Assert.Equal(
            "boolean",
            properties.GetProperty("quote_only").GetProperty("type").GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps developer-only fields out of the input schema",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Keeps_developer_only_fields_out_of_the_input_schema()
    {
        var schema = GatewayTakoContents.Create().InputSchema;
        var serializedSchema = schema.GetRawText();

        Assert.False(schema.GetProperty("properties").TryGetProperty("premium", out _));
        foreach (var field in new[] { "max_cost_usd", "extra_body", "maxCostUsd", "extraBody" })
        {
            Assert.DoesNotContain(field, serializedSchema);
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts inline card rows",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Accepts_inline_card_rows()
    {
        AssertAccepted(CardExport());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves additive fields on the response, items, pricing and usage",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Preserves_additive_fields_on_the_response_items_pricing_and_usage()
    {
        var value = CardExport();
        value["future_field"] = 1;
        value["contents"]![0]!["future_field"] = 2;
        value["contents"]![0]!["export_pricing"]!["future_field"] = 3;
        value["usage"]!["future_field"] = 4;
        value["usage"]!["data"]!["future_field"] = 5;

        AssertAccepted(value);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts a price quote",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Accepts_a_price_quote()
    {
        AssertAccepted(
            JsonNode.Parse(
                """
                {
                  "request_id": "contents-2",
                  "contents": [
                    {
                      "source_url": "https://tako.com/card/abc/",
                      "delivery": "quote",
                      "description": null,
                      "content_format": null,
                      "cost": 0.42,
                      "data": null,
                      "url": null,
                      "offset": null,
                      "export_pricing": {
                        "baseline_usd": 0.001,
                        "max_rows_ceiling": 100000,
                        "row_cpm_usd": 0.5,
                        "premium_row_cpm_usd": { "company_record": 20 },
                        "variable_cost_max_usd": 0.25
                      },
                      "premium_rows": { "company_record": 12 }
                    }
                  ],
                  "usage": { "total_cost_usd": 0 }
                }
                """
            )!
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts a premium export with withheld cells and variable cost",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Accepts_a_premium_export_with_withheld_cells_and_variable_cost()
    {
        AssertAccepted(
            JsonNode.Parse(
                """
                {
                  "request_id": "contents-3",
                  "contents": [
                    {
                      "source_url": "https://tako.com/card/abc/",
                      "delivery": "inline",
                      "content_format": "csv",
                      "cost": 0.31,
                      "data": "Company,Email\nAcme,[premium: withheld]",
                      "total_rows": 1,
                      "truncated": false,
                      "premium": false,
                      "premium_rows": { "person_contact": 1 },
                      "redacted_cells": { "Email": [0] }
                    }
                  ],
                  "usage": {
                    "total_cost_usd": 0.33,
                    "data": { "cost_usd": 0.31, "datasets": 1 },
                    "variable_cost": { "cost_usd": 0.02 }
                  }
                }
                """
            )!
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts a card download link",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Accepts_a_card_download_link()
    {
        Assert.Empty(
            ValidateOutput(
                JsonNode.Parse(
                    """
                    {
                      "request_id": "contents-4",
                      "contents": [
                        {
                          "source_url": "https://tako.com/card/abc/",
                          "delivery": "url",
                          "content_format": "csv",
                          "cost": 0.05,
                          "url": "https://downloads.tako.com/exports/abc.csv?signature=xyz",
                          "expires_at": "2026-10-26T18:30:00Z",
                          "total_rows": 12000,
                          "truncated": false
                        }
                      ]
                    }
                    """
                )!
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts extracted web page text",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Accepts_extracted_web_page_text()
    {
        Assert.Empty(
            ValidateOutput(
                JsonNode.Parse(
                    """
                    {
                      "request_id": "contents-5",
                      "contents": [
                        {
                          "source_url": "https://example.com/article",
                          "delivery": "inline",
                          "description": null,
                          "content_format": null,
                          "cost": 0.001,
                          "data": "Example Domain\n\nThis domain is for use in examples.",
                          "truncated": false
                        }
                      ],
                      "usage": null
                    }
                    """
                )!
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts a cost-cap refusal",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Accepts_a_cost_cap_refusal()
    {
        Assert.Empty(
            ValidateOutput(
                JsonNode.Parse(
                    """
                    {
                      "error": "invalid_input",
                      "statusCode": 422,
                      "statusText": "Unprocessable Entity",
                      "message": "This export costs more than this application's limit per call."
                    }
                    """
                )!
            )
        );
    }

    /// <summary>Port of the <c>a card with an array column</c> describe.</summary>
    public sealed class ACardWithAnArrayColumn
    {
        private const string ArrayPrefix =
            "packages/gateway/src/tool/tako-contents.test.ts::takoContents > a card with an array column::";

        private static JsonObject Item(string fields)
        {
            var value = JsonNode
                .Parse(
                    """
                    {
                      "request_id": "contents-7",
                      "contents": [
                        {
                          "source_url": "https://tako.com/card/abc/",
                          "delivery": "inline",
                          "total_rows": 1,
                          "truncated": false,
                          "manifest": [
                            { "name": "Film", "dtype": "string" },
                            { "name": "Awards", "dtype": "array" },
                            { "name": "Email", "dtype": "string", "premium_class": "person_contact" }
                          ]
                        }
                      ]
                    }
                    """
                )!
                .AsObject();
            foreach (var field in JsonNode.Parse(fields)!.AsObject().ToList())
            {
                value["contents"]![0]![field.Key] = field.Value?.DeepClone();
            }

            return value;
        }

        [Fact]
        [UpstreamTest(
            ArrayPrefix + "accepts a %s export and keeps premium_class",
            Coverage = UpstreamCoverage.Covered,
            Commit = Commit
        )]
        public void Accepts_a_json_records_export_and_keeps_premium_class()
        {
            AssertAccepted(
                Item(
                    """
                    {
                      "content_format": "json_records",
                      "records": [ { "Film": "Example", "Awards": [ { "name": "Best Picture", "year": 2024 } ], "Email": null } ]
                    }
                    """
                )
            );
        }

        [Fact]
        [UpstreamTest(
            ArrayPrefix + "accepts a %s export and keeps premium_class",
            Coverage = UpstreamCoverage.Covered,
            Commit = Commit
        )]
        public void Accepts_a_json_compact_export_and_keeps_premium_class()
        {
            AssertAccepted(
                Item(
                    """
                    {
                      "content_format": "json_compact",
                      "dataset": {
                        "columns": [
                          { "name": "Film", "type": "string" },
                          { "name": "Awards", "type": "array" },
                          { "name": "Email", "type": "string" }
                        ],
                        "rows": [ [ "Example", [ { "name": "Best Picture", "year": 2024 } ], null ] ],
                        "total_rows": 1,
                        "truncated": false,
                        "ref": "https://tako.com/card/abc/",
                        "sources": [ { "name": "Example Source", "index": "data" } ],
                        "redacted_cells": { "Email": [0] }
                      }
                    }
                    """
                )
            );
        }

        [Fact]
        [UpstreamTest(
            ArrayPrefix + "accepts a %s export and keeps premium_class",
            Coverage = UpstreamCoverage.Covered,
            Commit = Commit
        )]
        public void Accepts_a_csv_export_and_keeps_premium_class()
        {
            AssertAccepted(
                Item(
                    """
                    {
                      "content_format": "csv",
                      "data": "Film,Awards,Email\nExample,\"[...]\",[premium: withheld]"
                    }
                    """
                )
            );
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts a response without contents",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Accepts_a_response_without_contents()
    {
        AssertAccepted(JsonNode.Parse("""{ "request_id": "contents-8" }""")!);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects a content item missing source_url",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Rejects_a_content_item_missing_source_url()
    {
        Assert.NotEmpty(
            ValidateOutput(
                JsonNode.Parse(
                    """
                    {
                      "request_id": "contents-6",
                      "contents": [ { "content_format": "csv", "data": "a,b\n1,2" } ]
                    }
                    """
                )!
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts an unknown delivery",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Accepts_an_unknown_delivery()
    {
        var value = CardExport();
        value["contents"]![0]!["delivery"] = "email";

        AssertAccepted(value);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts unknown column types, dtypes, source indexes and provenance",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Accepts_unknown_column_types_dtypes_source_indexes_and_provenance()
    {
        AssertAccepted(
            JsonNode.Parse(
                """
                {
                  "request_id": "contents-9",
                  "contents": [
                    {
                      "source_url": "https://tako.com/card/abc/",
                      "delivery": "inline",
                      "content_format": "json_compact",
                      "total_rows": 1,
                      "truncated": false,
                      "manifest": [ { "name": "Location", "dtype": "geo_point" } ],
                      "dataset": {
                        "columns": [ { "name": "Location", "type": "geo_point" } ],
                        "rows": [ [ "37.77,-122.42" ] ],
                        "total_rows": 1,
                        "truncated": false,
                        "ref": "https://tako.com/card/abc/",
                        "sources": [ { "name": "Example Source", "index": "archive" } ],
                        "provenance": "partner_feed"
                      }
                    }
                  ]
                }
                """
            )!
        );
    }
}
