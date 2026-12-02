// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.GoogleCoreTestSupport;

namespace Vercel.AI.Tests.GoogleJsonAccumulatorTests;

/// <summary>Port of <c>google-json-accumulator.test.ts</c> &gt; <c>GoogleJSONAccumulator</c> &gt; <c>flat paths</c>.</summary>
public sealed class FlatPathsTests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > flat paths::should accumulate a simple string arg with willContinue",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Accumulates_a_continued_string()
    {
        var accumulator = new GoogleJsonAccumulator();
        var update = accumulator.Process(new[] { Arg("$.location", "Boston", willContinue: true) });
        AssertUpdate(update, "{\"location\":\"Boston\"}", "{\"location\":\"Boston");
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > flat paths::should continue a string arg across multiple chunks",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Continues_a_string_across_chunks()
    {
        var accumulator = new GoogleJsonAccumulator();
        accumulator.Process(new[] { Arg("$.location", "Boston", willContinue: true) });
        var update = accumulator.Process(new[] { Arg("$.location", ", MA") });
        AssertUpdate(update, "{\"location\":\"Boston, MA\"}", ", MA\"");
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > flat paths::should close a continued string on its final chunk",
        Coverage = UpstreamCoverage.Covered,
        Commit = "9f108f8a570c80fde8a72059a2d35c707c39b639"
    )]
    public void Closes_a_continued_string_on_its_final_chunk()
    {
        var accumulator = new GoogleJsonAccumulator();
        accumulator.Process(new[] { Arg("$.location", "Bos", willContinue: true) });
        var finalChunk = accumulator.Process(new[] { Arg("$.location", "ton") });
        Assert.Equal("ton\"", finalChunk.TextDelta);
        Assert.Equal("}", accumulator.Finalize().ClosingDelta);
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > flat paths::should close a continued string on an empty final chunk",
        Coverage = UpstreamCoverage.Covered,
        Commit = "9f108f8a570c80fde8a72059a2d35c707c39b639"
    )]
    public void Closes_a_continued_string_on_an_empty_final_chunk()
    {
        var accumulator = new GoogleJsonAccumulator();
        accumulator.Process(new[] { Arg("$.location", "Boston", willContinue: true) });
        var finalChunk = accumulator.Process(new[] { Arg("$.location", string.Empty) });
        Assert.Equal("\"", finalChunk.TextDelta);
        Assert.Equal("}", accumulator.Finalize().ClosingDelta);
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > flat paths::should accumulate a complete string arg (no willContinue)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Accumulates_a_complete_string()
    {
        var update = new GoogleJsonAccumulator().Process(new[] { Arg("$.location", "Boston") });
        AssertUpdate(update, "{\"location\":\"Boston\"}", "{\"location\":\"Boston\"");
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > flat paths::should accumulate a number arg",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Accumulates_a_number()
    {
        var update = new GoogleJsonAccumulator().Process(new[] { Arg("$.brightness", number: 50) });
        AssertUpdate(update, "{\"brightness\":50}", "{\"brightness\":50");
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > flat paths::should accumulate a boolean arg",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Accumulates_a_boolean()
    {
        var update = new GoogleJsonAccumulator().Process(new[] { Arg("$.enabled", flag: true) });
        AssertUpdate(update, "{\"enabled\":true}", "{\"enabled\":true");
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > flat paths::should accumulate a null arg",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Accumulates_null()
    {
        var update = new GoogleJsonAccumulator().Process(
            new[] { Arg("$.nickname", hasNull: true) }
        );
        AssertUpdate(update, "{\"nickname\":null}", "{\"nickname\":null");
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > flat paths::should accumulate multiple args with commas between them",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Separates_flat_args_with_commas()
    {
        var accumulator = new GoogleJsonAccumulator();
        AssertUpdate(
            accumulator.Process(new[] { Arg("$.brightness", number: 50) }),
            "{\"brightness\":50}",
            "{\"brightness\":50"
        );
        AssertUpdate(
            accumulator.Process(new[] { Arg("$.enabled", flag: true) }),
            "{\"brightness\":50,\"enabled\":true}",
            ",\"enabled\":true"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > flat paths::should accumulate multiple args in a single call",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Accumulates_several_args_in_one_call()
    {
        var update = new GoogleJsonAccumulator().Process(
            new[]
            {
                Arg("$.brightness", number: 50),
                Arg("$.enabled", flag: false),
                Arg("$.nickname", hasNull: true),
            }
        );
        AssertUpdate(
            update,
            "{\"brightness\":50,\"enabled\":false,\"nickname\":null}",
            "{\"brightness\":50,\"enabled\":false,\"nickname\":null"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > flat paths::should escape special characters in continued strings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Escapes_continued_string_fragments()
    {
        var accumulator = new GoogleJsonAccumulator();
        accumulator.Process(new[] { Arg("$.query", "Boston \"Lo", willContinue: true) });
        var update = accumulator.Process(new[] { Arg("$.query", "gan\"") });
        AssertUpdate(update, "{\"query\":\"Boston \\\"Logan\\\"\"}", "gan\\\"\"");
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > flat paths::should skip args with empty jsonPath after stripping $. prefix",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Skips_an_empty_json_path()
    {
        var update = new GoogleJsonAccumulator().Process(new[] { Arg("$.", "ignored") });
        AssertUpdate(update, "{}", "");
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > flat paths::should treat a value-less arg for a new path as an empty object",
        Coverage = UpstreamCoverage.Covered,
        Commit = "bbe2bd1163bd251ced45a72610af71a597eca4bf"
    )]
    public void Should_treat_a_value_less_arg_for_a_new_path_as_an_empty_object()
    {
        var update = new GoogleJsonAccumulator().Process(new[] { Arg("$.something") });
        AssertUpdate(update, "{\"something\":{}}", "{\"something\":{");
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-json-accumulator.test.ts::GoogleJSONAccumulator > flat paths::should return empty textDelta for empty partialArgs array",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Returns_an_empty_delta_for_no_args()
    {
        var update = new GoogleJsonAccumulator().Process(Array.Empty<GooglePartialArgument>());
        AssertUpdate(update, "{}", "");
    }
}
