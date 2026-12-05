// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.Tests.Upstream.ToolSearch;
using static Vercel.AI.Tests.Upstream.ToolSearch.ToolSearchSupport;
using Prepare = Vercel.AI.Operations.PrepareToolSearch;
using ToolSearchTool = Vercel.AI.Operations.ToolSearch;

namespace Vercel.AI.Tests.Upstream.PrepareToolSearch;

/// <summary>Port of <c>prepare-tool-search.test.ts</c> &gt; <c>deferred tool search</c>.</summary>
public sealed class DeferredToolSearchTests
{
    private const string Direct = "AI_SDK_DIRECT_TOOL_CALL";

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_toolCallers =
        Callers(("search", ["code"]), ("getWeather", ["code"]));

    private static List<Tool> BaseTools(Tool? weather = null) =>
        [Caller(), ToolSearchTool.Create("search"), weather ?? Weather()];

    private static List<Tool> Candidates(int count = 8) =>
        [.. Enumerable.Range(0, count).Select(i => Weather($"candidate{i}"))];

    private static Task<IReadOnlyList<string>> Ranked(params string[] names) =>
        Task.FromResult<IReadOnlyList<string>>(names);

    private static List<Tool> Without(IEnumerable<Tool> tools, string name) =>
        [.. tools.Where(tool => tool.Name != name)];

    public static TheoryData<bool, int?> AsyncAndMaxResults()
    {
        var data = new TheoryData<bool, int?>();
        foreach (var asyncSearch in new[] { false, true })
        {
            foreach (var maxResults in new int?[] { null, 1, 3, 8, 20 })
            {
                data.Add(asyncSearch, maxResults);
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(AsyncAndMaxResults))]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::lets a custom search rank all candidates before limiting results (async: $asyncSearch, maxResults: $maxResults)",
        Coverage = UpstreamCoverage.Covered,
        Note = "A custom search is always a Task-returning delegate, so the synchronous and asynchronous cases differ only by an awaited Task.Yield."
    )]
    public async Task Lets_a_custom_search_rank_all_candidates_before_limiting_results(
        bool asyncSearch,
        int? maxResults
    )
    {
        var seen = new List<(string Query, List<ToolSearchCandidate> Tools)>();
        async Task<IReadOnlyList<string>> Rank(ToolSearchOptions options, CancellationToken _)
        {
            seen.Add((options.Query, [.. options.Tools]));
            if (asyncSearch)
            {
                await Task.Yield();
            }

            return [.. options.Tools.Select(tool => tool.Name).Reverse()];
        }

        var registry = new List<Tool> { ToolSearchTool.Create("search", Rank, maxResults ?? 5) };
        registry.AddRange(Candidates());
        var prepare = Prepare.CreateToolSearchState(registry, null);
        var first = prepare(registry)!;

        // The query deliberately has no keyword overlap with the candidates.
        var result = await Search(first, "meteorology");

        var call = Assert.Single(seen);
        Assert.Equal("meteorology", call.Query);
        Assert.Equal(
            Enumerable.Range(0, 8).Select(i => ($"candidate{i}", (string?)"Weather forecast.")),
            call.Tools.Select(tool => (tool.Name, tool.Description))
        );
        var expected = Enumerable
            .Range(0, 8)
            .Select(i => $"candidate{i}")
            .Reverse()
            .Take(maxResults ?? 5)
            .ToArray();
        Assert.Equal(expected, result.Select(tool => tool.Name));
        Assert.Equal(new[] { "search" }, Names(first));
        Assert.Equal(new[] { "search" }.Concat(expected.Reverse()), Names(prepare(registry)!));
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::filters ineligible names and duplicates before applying the limit",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Filters_ineligible_names_and_duplicates_before_applying_the_limit()
    {
        var seen = new List<ToolSearchCandidate>();
        string[] ranking =
        [
            "missing",
            "toString",
            "otherWeather",
            "excludedWeather",
            "code",
            "search",
            "candidate0",
            "candidate0",
            "candidate1",
            "candidate2",
            "candidate3",
            "candidate4",
            "candidate5",
        ];
        var registry = new List<Tool>
        {
            Caller("code"),
            Caller("otherCode"),
            ToolSearchTool.Create("search", (options, _) =>
            {
                seen.AddRange(options.Tools);
                return Ranked(ranking);
            }),
            Weather("excludedWeather"),
            Weather("otherWeather"),
        };
        registry.AddRange(Candidates(6));
        var callers = new Dictionary<string, IReadOnlyList<string>>
        {
            ["search"] = ["code"],
            ["excludedWeather"] = ["code"],
            ["otherWeather"] = ["otherCode"],
        };
        for (var i = 0; i < 6; i++)
        {
            callers[$"candidate{i}"] = ["code"];
        }

        var prepare = Prepare.CreateToolSearchState(registry, callers);
        var eligible = Without(registry, "excludedWeather");

        var result = await Search(prepare(eligible)!, "weather");

        Assert.Equal(
            Enumerable.Range(0, 6).Select(i => ($"candidate{i}", (string?)"Weather forecast.")),
            seen.Select(tool => (tool.Name, tool.Description))
        );
        Assert.Equal(
            new[] { "candidate0", "candidate1", "candidate2", "candidate3", "candidate4" },
            result.Select(tool => tool.Name)
        );
        Assert.Equal(
            new[]
            {
                "code",
                "otherCode",
                "search",
                "candidate0",
                "candidate1",
                "candidate2",
                "candidate3",
                "candidate4",
            },
            Names(prepare(registry)!)
        );
    }

    private static Tool ContextualWeather()
    {
        var tool = Tool.Function("getWeather", null, EmptySchema, null);
        tool.DescriptionFactory = context =>
            ((JsonElement)context.Context!).GetProperty("capability").GetString()!;
        tool.DeferLoading = true;
        return tool;
    }

    private static IReadOnlyDictionary<string, JsonElement> CapabilityContext() =>
        new Dictionary<string, JsonElement>
        {
            ["getWeather"] = JsonSerializer.SerializeToElement(new { capability = "Meteorology" }),
        };

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::resolves candidate descriptions with the current context",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Resolves_candidate_descriptions_with_the_current_context()
    {
        var seen = new List<ToolSearchCandidate>();
        var registry = new List<Tool> { ToolSearchTool.Create("search", (options, _) =>
            {
                seen.AddRange(options.Tools);
                return Ranked([.. options.Tools.Select(tool => tool.Name)]);
            }), ContextualWeather() };
        var prepare = Prepare.CreateToolSearchState(registry, null);

        var result = await Search(prepare(registry, CapabilityContext())!, "forecast");

        Assert.Equal(new[] { ("getWeather", (string?)"Meteorology") }, result);
        Assert.Equal(
            new[] { ("getWeather", (string?)"Meteorology") },
            seen.Select(tool => (tool.Name, tool.Description))
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::preserves SDK metadata when a callback mutates its candidate list",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_SDK_metadata_when_a_callback_mutates_its_candidate_list()
    {
        var registry = new List<Tool> { ToolSearchTool.Create("search", (options, _) =>
            {
                options.Tools[0].Name = "missing";
                options.Tools[0].Description = "Changed description";
                options.Tools.Add(new ToolSearchCandidate("missing"));
                return Ranked("missing", "getWeather");
            }), Weather() };
        var prepare = Prepare.CreateToolSearchState(registry, null);

        Assert.Equal(
            new[] { ("getWeather", (string?)"Weather forecast.") },
            await Search(prepare(registry)!, "weather")
        );
        Assert.Equal(new[] { "search", "getWeather" }, Names(prepare(registry)!));
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::honors empty results instead of falling back to keyword search",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Honors_empty_results_instead_of_falling_back_to_keyword_search()
    {
        var registry = new List<Tool>
        {
            ToolSearchTool.Create("search", (_, _) => Ranked()),
            Weather(),
        };
        var prepare = Prepare.CreateToolSearchState(registry, null);

        Assert.Empty(await Search(prepare(registry)!, "weather"));
        Assert.Equal(new[] { "search" }, Names(prepare(registry)!));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::propagates search failures without discovery (async: %s)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Propagates_search_failures_without_discovery(bool asyncSearch)
    {
        var error = new InvalidOperationException("Search unavailable");
        var registry = new List<Tool> { ToolSearchTool.Create("search", async (_, _) =>
            {
                if (asyncSearch)
                {
                    await Task.Yield();
                }

                throw error;
            }), Weather() };
        var prepare = Prepare.CreateToolSearchState(registry, null);

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            Search(prepare(registry)!, "weather")
        );
        Assert.Same(error, thrown);
        Assert.Equal(new[] { "search" }, Names(prepare(registry)!));
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::resolves description functions with the current tool context",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Resolves_description_functions_with_the_current_tool_context()
    {
        var registry = new List<Tool>
        {
            Caller(),
            ToolSearchTool.Create("search"),
            ContextualWeather(),
        };
        var prepare = Prepare.CreateToolSearchState(registry, s_toolCallers);

        Assert.Equal(
            new[] { ("getWeather", (string?)"Meteorology") },
            await Search(prepare(registry, CapabilityContext())!, "meteorology")
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::accumulates independent searches in the same step",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Accumulates_independent_searches_in_the_same_step()
    {
        var registry = BaseTools();
        registry.Add(Deferred("getStockPrice"));
        var prepare = Prepare.CreateToolSearchState(
            registry,
            Callers(("search", ["code"]), ("getWeather", ["code"]), ("getStockPrice", ["code"]))
        );
        var first = prepare(registry)!;

        await Task.WhenAll(Search(first, "weather"), Search(first, "stock price"));

        Assert.Equal(new[] { "code", "search" }, Names(first));
        Assert.Equal(
            new[] { "code", "search", "getWeather", "getStockPrice" },
            Names(prepare(registry)!)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::discovers tools for the next preparation without exposing schemas in results",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Discovers_tools_for_the_next_preparation_without_exposing_schemas_in_results()
    {
        var weather = Weather();
        var registry = BaseTools(weather);
        var prepare = Prepare.CreateToolSearchState(registry, s_toolCallers);
        var first = prepare(registry)!;

        Assert.Equal(new[] { "code", "search" }, Names(first));
        Assert.Equal(
            new[] { ("getWeather", (string?)"Weather forecast.") },
            await Search(first, "WEATHER")
        );
        Assert.Equal(new[] { "code", "search" }, Names(first));
        Assert.Same(weather, prepare(registry)!.Single(tool => tool.Name == "getWeather"));
        Assert.Same(weather, prepare(registry)!.Single(tool => tool.Name == "getWeather"));
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::keeps state isolated when generations share tool instances",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Keeps_state_isolated_when_generations_share_tool_instances()
    {
        var weather = Weather();
        var registry = BaseTools(weather);
        var first = Prepare.CreateToolSearchState(registry, s_toolCallers);
        var second = Prepare.CreateToolSearchState(registry, s_toolCallers);

        await Search(first(registry)!, "weather");

        Assert.Same(weather, first(registry)!.Single(tool => tool.Name == "getWeather"));
        Assert.DoesNotContain(second(registry)!, tool => tool.Name == "getWeather");
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            registry[1]
                .Execute!(JsonSerializer.SerializeToElement(new { query = "weather" }), default)
        );
        Assert.Contains("must be bound", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::does not discover excluded tools or tools belonging to another caller",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_discover_excluded_tools_or_tools_belonging_to_another_caller()
    {
        var registry = BaseTools();
        registry.Add(Caller("otherCode"));
        registry.Add(Weather("otherWeather"));
        var prepare = Prepare.CreateToolSearchState(
            registry,
            Callers(("search", ["code"]), ("getWeather", ["code"]), ("otherWeather", ["otherCode"]))
        );
        var eligible = Without(registry, "getWeather");

        Assert.Empty(await Search(prepare(eligible)!, "weather"));
        await Search(prepare(registry)!, "weather");
        Assert.DoesNotContain(prepare(eligible)!, tool => tool.Name == "getWeather");
        Assert.DoesNotContain(prepare(registry)!, tool => tool.Name == "otherWeather");
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::requires an active caller to discover tools",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Requires_an_active_caller_to_discover_tools()
    {
        var registry = BaseTools();
        var prepare = Prepare.CreateToolSearchState(registry, s_toolCallers);

        Assert.Empty(await Search(prepare(Without(registry, "code"))!, "weather"));
    }

    [Theory]
    [InlineData("unrelated")]
    [InlineData("   ")]
    [InlineData(".*")]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::returns no matches for %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Returns_no_matches_for(string query)
    {
        var registry = BaseTools();
        var prepare = Prepare.CreateToolSearchState(registry, s_toolCallers);

        Assert.Empty(await Search(prepare(registry)!, query));
        Assert.DoesNotContain(prepare(registry)!, tool => tool.Name == "getWeather");
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::ranks names above descriptions and caps discovery at five tools",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Ranks_names_above_descriptions_and_caps_discovery_at_five_tools()
    {
        var candidates = Candidates();
        var registry = new List<Tool>(candidates);
        registry.AddRange(BaseTools());
        var callers = new Dictionary<string, IReadOnlyList<string>>(s_toolCallers);
        foreach (var candidate in candidates)
        {
            callers[candidate.Name] = ["code"];
        }

        var prepare = Prepare.CreateToolSearchState(registry, callers);

        var result = await Search(prepare(registry)!, "weather");

        Assert.Equal(
            new[] { "getWeather", "candidate0", "candidate1", "candidate2", "candidate3" },
            result.Select(tool => tool.Name)
        );
        Assert.Equal(7, prepare(registry)!.Count);
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::preserves the search marker when spreading the tool",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_the_search_marker_when_spreading_the_tool()
    {
        var registry = BaseTools();
        var spread = registry[1].Copy();
        registry[1] = spread;
        var prepare = Prepare.CreateToolSearchState(registry, s_toolCallers);

        var result = await Search(prepare(registry)!, "weather");

        Assert.Equal("getWeather", Assert.Single(result).Name);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(8)]
    [InlineData(20)]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::applies maxResults %i to search output and next-step discovery",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Applies_maxResults_to_search_output_and_next_step_discovery(int maxResults)
    {
        var candidates = Candidates();
        var registry = new List<Tool> { ToolSearchTool.Create("search", maxResults: maxResults) };
        registry.AddRange(candidates);
        var prepare = Prepare.CreateToolSearchState(registry, null);
        var first = prepare(registry)!;
        var expected = candidates.Select(tool => tool.Name).Take(maxResults).ToArray();

        Assert.Equal(new[] { "search" }, Names(first));
        var result = await Search(first, "weather");
        Assert.Equal(expected, result.Select(tool => tool.Name));
        Assert.Equal(new[] { "search" }, Names(first));
        Assert.Equal(new[] { "search" }.Concat(expected), Names(prepare(registry)!));
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::keeps configured limits independent for multiple search tools",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Keeps_configured_limits_independent_for_multiple_search_tools()
    {
        var registry = new List<Tool>
        {
            ToolSearchTool.Create("search", maxResults: 1),
            ToolSearchTool.Create("broadSearch", maxResults: 8),
        };
        registry.AddRange(Candidates());
        var prepare = Prepare.CreateToolSearchState(registry, null);
        var first = prepare(registry)!;

        Assert.Single(await Search(first, "weather"));
        Assert.Equal(8, (await Search(first, "weather", "broadSearch")).Count);
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::respects active tools and caller restrictions with a larger limit",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Respects_active_tools_and_caller_restrictions_with_a_larger_limit()
    {
        var registry = new List<Tool>
        {
            Caller(),
            ToolSearchTool.Create("search", maxResults: 10),
            Weather(),
            Caller("otherCode"),
            Weather("otherWeather"),
            Weather("excludedWeather"),
        };
        var prepare = Prepare.CreateToolSearchState(
            registry,
            Callers(
                ("search", ["code"]),
                ("getWeather", ["code"]),
                ("otherWeather", ["otherCode"]),
                ("excludedWeather", ["code"])
            )
        );
        var eligible = Without(registry, "excludedWeather");

        Assert.Equal(
            new[] { ("getWeather", (string?)"Weather forecast.") },
            await Search(prepare(eligible)!, "weather")
        );
        Assert.DoesNotContain(prepare(registry)!, tool => tool.Name == "otherWeather");
        Assert.DoesNotContain(prepare(registry)!, tool => tool.Name == "excludedWeather");
    }

    public static TheoryData<int> DirectRoutings()
    {
        var data = new TheoryData<int>();
        for (var i = 0; i < 6; i++)
        {
            data.Add(i);
        }

        return data;
    }

    private static IReadOnlyDictionary<string, IReadOnlyList<string>>? DirectRouting(int index) =>
        index switch
        {
            0 => null,
            1 => new Dictionary<string, IReadOnlyList<string>>(),
            2 => Callers(("search", [Direct])),
            3 => Callers(("getWeather", [Direct])),
            4 => Callers(("search", [Direct]), ("getWeather", [Direct])),
            _ => Callers(("search", ["code", Direct]), ("getWeather", [Direct])),
        };

    [Theory]
    [MemberData(nameof(DirectRoutings))]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::discovers directly callable tools with routing %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Discovers_directly_callable_tools_with_routing(int routing)
    {
        var weather = Weather();
        var registry = BaseTools(weather);
        var prepare = Prepare.CreateToolSearchState(registry, DirectRouting(routing));
        var first = prepare(registry)!;

        Assert.DoesNotContain(first, tool => tool.Name == "getWeather");
        Assert.Equal(
            new[] { ("getWeather", (string?)"Weather forecast.") },
            await Search(first, "weather")
        );
        Assert.DoesNotContain(first, tool => tool.Name == "getWeather");
        Assert.Same(weather, prepare(registry)!.Single(tool => tool.Name == "getWeather"));
    }

    public static TheoryData<int> BoundaryRoutings()
    {
        var data = new TheoryData<int>();
        for (var i = 0; i < 4; i++)
        {
            data.Add(i);
        }

        return data;
    }

    private static IReadOnlyDictionary<string, IReadOnlyList<string>> BoundaryRouting(int index) =>
        index switch
        {
            0 => Callers(("getWeather", [])),
            1 => Callers(("search", [])),
            2 => Callers(("getWeather", ["code"])),
            _ => Callers(("search", ["code"])),
        };

    [Theory]
    [MemberData(nameof(BoundaryRoutings))]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::does not cross caller boundaries with routing %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_cross_caller_boundaries_with_routing(int routing)
    {
        var registry = BaseTools();
        var prepare = Prepare.CreateToolSearchState(registry, BoundaryRouting(routing));

        Assert.Empty(await Search(prepare(registry)!, "weather"));
        Assert.DoesNotContain(prepare(registry)!, tool => tool.Name == "getWeather");
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::respects activeTools before and after direct discovery",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Respects_activeTools_before_and_after_direct_discovery()
    {
        var registry = BaseTools();
        var prepare = Prepare.CreateToolSearchState(registry, null);
        var eligible = Without(registry, "getWeather");

        Assert.Empty(await Search(prepare(eligible)!, "weather"));
        await Search(prepare(registry)!, "weather");
        Assert.DoesNotContain(prepare(eligible)!, tool => tool.Name == "getWeather");
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::treats inherited routing properties as omitted entries",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Treats_inherited_routing_properties_as_omitted_entries()
    {
        var weather = Weather("constructor");
        var registry = new List<Tool> { ToolSearchTool.Create("search"), weather };
        var prepare = Prepare.CreateToolSearchState(
            registry,
            new Dictionary<string, IReadOnlyList<string>>()
        );

        Assert.Equal(
            new[] { ("constructor", (string?)"Weather forecast.") },
            await Search(prepare(registry)!, "weather")
        );
        Assert.Same(weather, prepare(registry)!.Single(tool => tool.Name == "constructor"));
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::rejects description discovery and provider callers",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Rejects_description_discovery_and_provider_callers()
    {
        var local = Caller("code", withMessage: false);
        var provider = Vercel.AI.ProviderUtils.ToolCallerUtils.ToolCaller(
            Tool.Function("code", null, EmptySchema, null),
            Vercel.AI.ProviderUtils.ToolCallerDefinition.CreateProvider(_ =>
                JsonSerializer.SerializeToElement(new { })
            )
        );
        foreach (var code in new[] { local, provider })
        {
            var registry = new List<Tool> { code, ToolSearchTool.Create("search"), Weather() };
            var error = Assert.Throws<InvalidArgumentException>(() =>
                Prepare.CreateToolSearchState(registry, s_toolCallers)
            );
            Assert.Contains("toolDiscovery: 'conversation'", error.Message);
        }
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/prepare-tool-search.test.ts::deferred tool search::rejects deferring the search tool itself",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Rejects_deferring_the_search_tool_itself()
    {
        var search = ToolSearchTool.Create("search");
        search.DeferLoading = true;
        var registry = new List<Tool> { Caller(), search, Weather() };

        var error = Assert.Throws<InvalidArgumentException>(() =>
            Prepare.CreateToolSearchState(registry, s_toolCallers)
        );
        Assert.Contains("search tool itself must not defer loading", error.Message);
    }
}
