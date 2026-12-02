// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.GoogleCoreTestSupport;

namespace Vercel.AI.Tests.GoogleJsonAccumulatorTests;

/// <summary>Port of <c>google-json-accumulator.test.ts</c> &gt; <c>GoogleJSONAccumulator</c> &gt; <c>finalize</c>.</summary>
public sealed class FinalizeTests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > finalize::should produce closing delta for a continued string",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Closes_a_continued_string()
    {
        var accumulator = new GoogleJsonAccumulator();
        accumulator.Process(new[] { Arg("$.location", "Boston", willContinue: true) });
        var final = accumulator.Finalize();
        Assert.Equal("\"}", final.ClosingDelta);
        Assert.Equal("{\"location\":\"Boston\"}", final.FinalJson);
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > finalize::should produce closing delta for a complete string",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Closes_a_complete_string()
    {
        var accumulator = new GoogleJsonAccumulator();
        accumulator.Process(new[] { Arg("$.location", "Boston") });
        var final = accumulator.Finalize();
        Assert.Equal("}", final.ClosingDelta);
        Assert.Equal("{\"location\":\"Boston\"}", final.FinalJson);
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > finalize::should produce closing delta for multiple args",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Closes_multiple_args()
    {
        var accumulator = new GoogleJsonAccumulator();
        accumulator.Process(
            new[] { Arg("$.brightness", number: 50), Arg("$.enabled", flag: true) }
        );
        var final = accumulator.Finalize();
        Assert.Equal("}", final.ClosingDelta);
        Assert.Equal("{\"brightness\":50,\"enabled\":true}", final.FinalJson);
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > finalize::should produce closing delta for continued string with continuation",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Closes_a_continued_string_after_more_text()
    {
        var accumulator = new GoogleJsonAccumulator();
        accumulator.Process(new[] { Arg("$.location", "Boston", willContinue: true) });
        accumulator.Process(new[] { Arg("$.location", ", MA") });
        var final = accumulator.Finalize();
        Assert.Equal("}", final.ClosingDelta);
        Assert.Equal("{\"location\":\"Boston, MA\"}", final.FinalJson);
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > finalize::should handle empty accumulator",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Finalizes_an_empty_object()
    {
        var final = new GoogleJsonAccumulator().Finalize();
        Assert.Equal("{}", final.ClosingDelta);
        Assert.Equal("{}", final.FinalJson);
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > finalize::should finalize nested structure to proper JSON",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Finalizes_nested_json()
    {
        var accumulator = new GoogleJsonAccumulator();
        accumulator.Process(new[] { Arg("$.recipe.ingredients[0].name", "Noodles") });
        accumulator.Process(new[] { Arg("$.recipe.name", "Lasagna") });
        var parsed = JsonNode.Parse(accumulator.Finalize().FinalJson);
        GoogleTestSupport.JsonEqual(
            parsed,
            "{\"recipe\":{\"ingredients\":[{\"name\":\"Noodles\"}],\"name\":\"Lasagna\"}}"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > finalize::should finalize nested arrays with string continuation",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Finalizes_continued_array_strings()
    {
        var accumulator = new GoogleJsonAccumulator();
        accumulator.Process(new[] { Arg("$.recipe.steps[0]", "Preheat", willContinue: true) });
        accumulator.Process(new[] { Arg("$.recipe.steps[0]", " oven.") });
        accumulator.Process(new[] { Arg("$.recipe.steps[1]", "Cook.") });
        var parsed = JsonNode.Parse(accumulator.Finalize().FinalJson);
        GoogleTestSupport.JsonEqual(
            parsed,
            "{\"recipe\":{\"steps\":[\"Preheat oven.\",\"Cook.\"]}}"
        );
    }
}
