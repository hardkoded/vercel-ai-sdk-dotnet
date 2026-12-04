// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Gateway;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Gateway.ParallelSearch;

/// <summary>Port of <c>parallel-search.test.ts</c> &gt; <c>parallelSearch</c> &gt; <c>input schema</c>.</summary>
public sealed class ParallelSearchInputSchemaTests
{
    private const string Prefix =
        "packages/gateway/src/tool/parallel-search.test.ts::parallelSearch > input schema::";

    private static readonly string[] Modes =
    [
        "turbo",
        "fast",
        "basic",
        "advanced",
        "one-shot",
        "agentic",
    ];

    public static TheoryData<string> ModeData => new(Modes);

    private static IReadOnlyList<string> ValidateInput(string json)
    {
        using var document = JsonDocument.Parse(json);
        return ToolInputSchemaValidator.Validate(
            GatewayParallelSearch.Create().InputSchema,
            document.RootElement
        );
    }

    [Theory]
    [MemberData(nameof(ModeData))]
    [UpstreamTest(Prefix + "accepts mode %s", Coverage = UpstreamCoverage.Covered)]
    public void Accepts_mode(string mode)
    {
        Assert.Empty(
            ValidateInput(
                $$"""{ "objective": "Find the latest TypeScript release", "mode": "{{mode}}" }"""
            )
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "rejects an unknown mode", Coverage = UpstreamCoverage.Covered)]
    public void Rejects_an_unknown_mode()
    {
        Assert.NotEmpty(
            ValidateInput(
                """{ "objective": "Find the latest TypeScript release", "mode": "deep" }"""
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps the GA input fields",
        Coverage = UpstreamCoverage.Partial,
        Note = "Does not check that the validated value equals the input: the validator returns errors only and does not copy the value. It checks that validation passes and that every input field is declared in the schema."
    )]
    public void Partial_Keeps_the_GA_input_fields()
    {
        // Upstream also checks that the validated value equals the input. Here validation does not copy the value, so the
        // check is that no declared field is rejected and every field is declared.
        var input = """
            {
              "objective": "Find the Python 3 asyncio docs",
              "search_queries": ["python asyncio docs"],
              "location": "us",
              "max_chars_total": 6000,
              "fetch_policy": { "max_age_seconds": 600, "timeout_seconds": 10, "disable_cache_fallback": true },
              "source_policy": { "include_domains": ["docs.python.org/3"] }
            }
            """;

        Assert.Empty(ValidateInput(input));

        var properties = GatewayParallelSearch.Create().InputSchema.GetProperty("properties");
        using var document = JsonDocument.Parse(input);
        foreach (var field in document.RootElement.EnumerateObject())
        {
            Assert.True(properties.TryGetProperty(field.Name, out _), field.Name);
        }

        var fetchPolicy = properties.GetProperty("fetch_policy").GetProperty("properties");
        Assert.True(fetchPolicy.TryGetProperty("max_age_seconds", out _));
        Assert.True(fetchPolicy.TryGetProperty("timeout_seconds", out _));
        Assert.True(fetchPolicy.TryGetProperty("disable_cache_fallback", out _));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "describes modes and domain/path prefixes in the JSON schema",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Describes_modes_and_domain_path_prefixes_in_the_JSON_schema()
    {
        var schema = GatewayParallelSearch.Create().InputSchema;
        var properties = schema.GetProperty("properties");

        Assert.Equal("objective", schema.GetProperty("required")[0].GetString());
        Assert.Equal(
            Modes,
            properties
                .GetProperty("mode")
                .GetProperty("enum")
                .EnumerateArray()
                .Select(m => m.GetString())
        );
        Assert.Contains(
            "domain/path",
            properties
                .GetProperty("source_policy")
                .GetProperty("properties")
                .GetProperty("include_domains")
                .GetProperty("description")
                .GetString()
        );
    }
}
