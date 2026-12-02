// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.GoogleCoreTestSupport;

namespace Vercel.AI.Tests.GoogleJsonAccumulatorTests;

/// <summary>Port of <c>google-json-accumulator.test.ts</c> &gt; <c>GoogleJSONAccumulator</c> &gt; <c>nested paths</c>.</summary>
public sealed class NestedPathsTests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > nested paths::should build nested object from dotted jsonPath",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Builds_a_nested_object()
    {
        var update = new GoogleJsonAccumulator().Process(new[] { Arg("$.recipe.name", "Lasagna") });
        AssertUpdate(
            update,
            "{\"recipe\":{\"name\":\"Lasagna\"}}",
            "{\"recipe\":{\"name\":\"Lasagna\""
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > nested paths::should build nested object with array from indexed jsonPath",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Builds_a_nested_array_object()
    {
        var accumulator = new GoogleJsonAccumulator();
        AssertUpdate(
            accumulator.Process(new[] { Arg("$.recipe.ingredients[0].amount", "16 oz") }),
            "{\"recipe\":{\"ingredients\":[{\"amount\":\"16 oz\"}]}}",
            "{\"recipe\":{\"ingredients\":[{\"amount\":\"16 oz\""
        );
        AssertUpdate(
            accumulator.Process(new[] { Arg("$.recipe.ingredients[0].name", "Lasagna noodles") }),
            "{\"recipe\":{\"ingredients\":[{\"amount\":\"16 oz\",\"name\":\"Lasagna noodles\"}]}}",
            ",\"name\":\"Lasagna noodles\""
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > nested paths::should accumulate multiple array elements across chunks",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Accumulates_array_elements_and_keeps_the_concatenation_invariant()
    {
        var accumulator = new GoogleJsonAccumulator();
        var deltas = new List<string>();
        deltas.Add(
            accumulator.Process(new[] { Arg("$.recipe.ingredients[0].amount", "16 oz") }).TextDelta
        );
        deltas.Add(
            accumulator.Process(new[] { Arg("$.recipe.ingredients[0].name", "Noodles") }).TextDelta
        );
        var third = accumulator.Process(new[] { Arg("$.recipe.ingredients[1].amount", "1 lb") });
        deltas.Add(third.TextDelta);
        Assert.Equal("},{\"amount\":\"1 lb\"", third.TextDelta);
        var fourth = accumulator.Process(new[] { Arg("$.recipe.ingredients[1].name", "Beef") });
        deltas.Add(fourth.TextDelta);
        Assert.Equal(",\"name\":\"Beef\"", fourth.TextDelta);
        GoogleTestSupport.JsonEqual(
            fourth.Current,
            "{\"recipe\":{\"ingredients\":[{\"amount\":\"16 oz\",\"name\":\"Noodles\"},{\"amount\":\"1 lb\",\"name\":\"Beef\"}]}}"
        );
        var final = accumulator.Finalize();
        deltas.Add(final.ClosingDelta);
        Assert.Equal(final.FinalJson, string.Concat(deltas));
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > nested paths::should handle string continuation on nested paths",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Continues_a_string_inside_an_array()
    {
        var accumulator = new GoogleJsonAccumulator();
        var start = accumulator.Process(
            new[] { Arg("$.recipe.steps[0]", "Preheat oven", willContinue: true) }
        );
        Assert.Equal("{\"recipe\":{\"steps\":[\"Preheat oven", start.TextDelta);
        var update = accumulator.Process(new[] { Arg("$.recipe.steps[0]", " to 375\u00b0F.") });
        AssertUpdate(
            update,
            "{\"recipe\":{\"steps\":[\"Preheat oven to 375\u00b0F.\"]}}",
            " to 375\u00b0F.\""
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > nested paths::should handle mixed nested and flat paths",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Mixes_flat_and_nested_paths()
    {
        var accumulator = new GoogleJsonAccumulator();
        Assert.Equal(
            "{\"location\":\"Boston\"",
            accumulator.Process(new[] { Arg("$.location", "Boston") }).TextDelta
        );
        var details = accumulator.Process(new[] { Arg("$.details.zip", "02101") });
        AssertUpdate(
            details,
            "{\"location\":\"Boston\",\"details\":{\"zip\":\"02101\"}}",
            ",\"details\":{\"zip\":\"02101\""
        );
        var final = accumulator.Finalize();
        Assert.Equal("}}", final.ClosingDelta);
        Assert.Equal("{\"location\":\"Boston\",\"details\":{\"zip\":\"02101\"}}", final.FinalJson);
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > nested paths::should handle array elements that are direct string values",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Streams_array_string_elements()
    {
        var accumulator = new GoogleJsonAccumulator();
        Assert.Equal(
            "{\"steps\":[\"Step one\"",
            accumulator.Process(new[] { Arg("$.steps[0]", "Step one") }).TextDelta
        );
        var second = accumulator.Process(new[] { Arg("$.steps[1]", "Step two") });
        AssertUpdate(second, "{\"steps\":[\"Step one\",\"Step two\"]}", ",\"Step two\"");
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > nested paths::should handle deeply nested paths",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Streams_a_deeply_nested_path()
    {
        var accumulator = new GoogleJsonAccumulator();
        var update = accumulator.Process(new[] { Arg("$.a.b.c.d", "deep") });
        AssertUpdate(
            update,
            "{\"a\":{\"b\":{\"c\":{\"d\":\"deep\"}}}}",
            "{\"a\":{\"b\":{\"c\":{\"d\":\"deep\""
        );
        var final = accumulator.Finalize();
        Assert.Equal("}}}}", final.ClosingDelta);
        Assert.Equal("{\"a\":{\"b\":{\"c\":{\"d\":\"deep\"}}}}", final.FinalJson);
    }
}
