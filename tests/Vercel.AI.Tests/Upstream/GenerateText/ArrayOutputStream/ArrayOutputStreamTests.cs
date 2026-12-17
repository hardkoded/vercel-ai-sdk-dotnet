// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.GenerateText.StreamText;

namespace Vercel.AI.Tests.Upstream.GenerateText.ArrayOutputStream;

/// <summary>Port of <c>array-output-stream.test.ts</c>, the tests outside any <c>describe</c>. Only the tests below are ported.</summary>
public sealed class ArrayOutputStreamTests
{
    private const string Prefix = "packages/ai/src/generate-text/array-output-stream.test.ts::";
    private const string Commit = "1a4307aa46a2ac8161fa71c3d337525d6fa2d3c4";
    private const string NumberSchema = "{\"type\":\"number\"}";

    // Maps to modelFor: one text delta per character.
    private static StreamTextResult StreamFor(string text, OutputSpec output)
    {
        return OptionsOutputSupport.Stream(
            OptionsOutputSupport.Text(text.Select(character => character.ToString()).ToArray()),
            output
        );
    }

    private static async Task<List<string>> Collect(IAsyncEnumerable<JsonElement> stream)
    {
        var values = new List<string>();
        await foreach (var value in stream)
        {
            values.Add(value.GetRawText());
        }

        return values;
    }

    [Fact]
    [UpstreamTest(
        Prefix + "isolates concurrent streams that reuse an Output.array specification",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Isolates_concurrent_streams_that_reuse_an_Output_array_specification()
    {
        var output = OutputSpec.Array(NumberSchema);
        var results = new[] { 1, 2 }
            .Select(value => StreamFor("{\"elements\":[" + value + "]}", output))
            .ToArray();

        var elements = await Task.WhenAll(
            results.Select(result => Collect(result.ElementStream()))
        );

        Assert.Equal(new[] { "1" }, elements[0]);
        Assert.Equal(new[] { "2" }, elements[1]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reads elements without materializing any partial arrays until replay",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Reads_elements_without_materializing_any_partial_arrays_until_replay()
    {
        var result = StreamFor("{\"elements\":[1,2,3]}", OutputSpec.Array(NumberSchema));

        Assert.Equal(new[] { "1", "2", "3" }, await Collect(result.ElementStream()));
        var snapshots = (await result.Stream().ToListAsync())
            .OfType<TextDeltaPart>()
            .Select(part => part.ArraySnapshot)
            .Where(snapshot => snapshot != null)
            .ToList();
        // A getter spy is not available, so the shared storage counts its prefix copies.
        Assert.Equal(0, snapshots[0]!.Elements.PrefixCopies);

        Assert.Equal(
            new[] { "[]", "[1]", "[1,2]", "[1,2,3]" },
            await Collect(result.PartialOutputStream())
        );
        Assert.Equal(4, snapshots[0]!.Elements.PrefixCopies);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "replays the original array prefixes after consuming and editing partials",
        Coverage = UpstreamCoverage.Partial,
        Commit = Commit
    )]
    public async Task Replays_the_original_array_prefixes_after_consuming_and_editing_partials()
    {
        var result = StreamFor("{\"elements\":[1,2,3]}", OutputSpec.Array(NumberSchema));
        var expected = new[] { "[]", "[1]", "[1,2]", "[1,2,3]" };

        // A JsonElement is immutable, so a caller cannot push to or reverse a partial array.
        Assert.Equal(expected, await Collect(result.PartialOutputStream()));
        Assert.Equal(new[] { "1", "2", "3" }, await Collect(result.ElementStream()));
        Assert.Equal(expected, await Collect(result.PartialOutputStream()));
        Assert.Equal("[1,2,3]", (await result.Output)!.Value.GetRawText());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reports only the prefix that exceeded maxItems when replaying elements",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Reports_only_the_prefix_that_exceeded_maxItems_when_replaying_elements()
    {
        var result = StreamFor(
            "{\"elements\":[1,2,3,4]}",
            OutputSpec.Array(NumberSchema, maxItems: 2)
        );

        await result.ConsumeStreamAsync();
        var failure = await Assert.ThrowsAsync<Vercel.AI.ProviderUtils.TypeValidationException>(
            async () =>
                await Collect(result.ElementStream())
        );

        Assert.Equal("[1,2,3]", failure.Value!.Value.GetRawText());
    }
}
