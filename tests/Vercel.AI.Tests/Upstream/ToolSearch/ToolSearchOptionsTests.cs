// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using ToolSearchTool = Vercel.AI.Operations.ToolSearch;

namespace Vercel.AI.Tests.Upstream.ToolSearch;

/// <summary>Port of <c>tool-search.test.ts</c> &gt; <c>toolSearch options</c>.</summary>
public sealed class ToolSearchOptionsTests
{
    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/tool-search.test.ts::toolSearch options::describes the default five-result limit for %j",
        Coverage = UpstreamCoverage.Covered,
        Note = "A C# call has no undefined options object, so the cases are the default arguments and an explicit 5."
    )]
    public void Describes_the_default_five_result_limit()
    {
        Assert.Contains("Returns up to five matching tools.", ToolSearchTool.Create().Description);
        Assert.Contains(
            "Returns up to five matching tools.",
            ToolSearchTool.Create(maxResults: 5).Description
        );
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(10)]
    [UpstreamTest(
        "packages/ai/src/tool-search/tool-search.test.ts::toolSearch options::describes a configured limit of %i",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Describes_a_configured_limit(int maxResults)
    {
        Assert.Contains(
            $"Returns up to {maxResults} matching tools.",
            ToolSearchTool.Create(maxResults: maxResults).Description
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/tool-search.test.ts::toolSearch options::describes custom search with its configured result limit",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Describes_custom_search_with_its_configured_result_limit()
    {
        var description = ToolSearchTool
            .Create(search: (_, _) => Task.FromResult<IReadOnlyList<string>>([]), maxResults: 3)
            .Description;
        Assert.Contains("Search for tools matching a query.", description);
        Assert.Contains("Returns up to 3 matching tools.", description);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    [UpstreamTest(
        "packages/ai/src/tool-search/tool-search.test.ts::toolSearch options::rejects an invalid maxResults of %s",
        Coverage = UpstreamCoverage.Partial,
        Note = "maxResults is an int, so 1.5, NaN, Infinity, -Infinity and Number.MAX_SAFE_INTEGER + 1 cannot be passed."
    )]
    public void Rejects_an_invalid_maxResults(int maxResults)
    {
        var error = Assert.Throws<InvalidArgumentException>(() =>
            ToolSearchTool.Create(maxResults: maxResults)
        );
        Assert.Equal("maxResults", error.Parameter);
        Assert.Equal(maxResults, error.Value);
        Assert.Contains("maxResults must be a positive safe integer.", error.Message);
    }
}
