// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.GoogleCoreTestSupport;

namespace Vercel.AI.Tests.GoogleJsonAccumulatorTests;

/// <summary>Port of <c>google-json-accumulator.test.ts</c> &gt; <c>GoogleJSONAccumulator</c> &gt; <c>concatenation invariant</c>.</summary>
public sealed class ConcatenationInvariantTests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > concatenation invariant::flat args: concatenated deltas + closingDelta === JSON.stringify",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Keeps_the_flat_concatenation_invariant()
    {
        var accumulator = new GoogleJsonAccumulator();
        var deltas = new List<string>
        {
            accumulator.Process(new[] { Arg("$.brightness", number: 50) }).TextDelta,
            accumulator.Process(new[] { Arg("$.enabled", flag: true) }).TextDelta,
            accumulator.Process(new[] { Arg("$.name", "test") }).TextDelta,
        };
        var final = accumulator.Finalize();
        deltas.Add(final.ClosingDelta);
        Assert.Equal(final.FinalJson, string.Concat(deltas));
        GoogleTestSupport.JsonEqual(
            JsonNode.Parse(final.FinalJson),
            "{\"brightness\":50,\"enabled\":true,\"name\":\"test\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > concatenation invariant::nested args: concatenated deltas + closingDelta === JSON.stringify",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Keeps_the_nested_concatenation_invariant()
    {
        var accumulator = new GoogleJsonAccumulator();
        var deltas = new List<string>
        {
            accumulator.Process(new[] { Arg("$.recipe.ingredients[0].amount", "16 oz") }).TextDelta,
            accumulator.Process(new[] { Arg("$.recipe.ingredients[0].name", "Noodles") }).TextDelta,
            accumulator.Process(new[] { Arg("$.recipe.ingredients[1].amount", "1 lb") }).TextDelta,
            accumulator.Process(new[] { Arg("$.recipe.ingredients[1].name", "Beef") }).TextDelta,
            accumulator.Process(new[] { Arg("$.recipe.name", "Lasagna") }).TextDelta,
            accumulator
                .Process(new[] { Arg("$.recipe.steps[0]", "Preheat", willContinue: true) })
                .TextDelta,
            accumulator.Process(new[] { Arg("$.recipe.steps[0]", " oven.") }).TextDelta,
            accumulator.Process(new[] { Arg("$.recipe.steps[1]", "Cook.") }).TextDelta,
        };
        var final = accumulator.Finalize();
        deltas.Add(final.ClosingDelta);
        Assert.Equal(final.FinalJson, string.Concat(deltas));
        GoogleTestSupport.JsonEqual(
            JsonNode.Parse(final.FinalJson),
            "{\"recipe\":{\"ingredients\":[{\"amount\":\"16 oz\",\"name\":\"Noodles\"},{\"amount\":\"1 lb\",\"name\":\"Beef\"}],\"name\":\"Lasagna\",\"steps\":[\"Preheat oven.\",\"Cook.\"]}}"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > concatenation invariant::willContinue strings: concatenated deltas + closingDelta === JSON.stringify",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Keeps_the_continued_string_concatenation_invariant()
    {
        var accumulator = new GoogleJsonAccumulator();
        var deltas = new List<string>
        {
            accumulator.Process(new[] { Arg("$.location", "Bos", willContinue: true) }).TextDelta,
            accumulator.Process(new[] { Arg("$.location", "ton") }).TextDelta,
            accumulator.Process(new[] { Arg("$.count", number: 42) }).TextDelta,
        };
        var final = accumulator.Finalize();
        deltas.Add(final.ClosingDelta);
        Assert.Equal(final.FinalJson, string.Concat(deltas));
    }
}
