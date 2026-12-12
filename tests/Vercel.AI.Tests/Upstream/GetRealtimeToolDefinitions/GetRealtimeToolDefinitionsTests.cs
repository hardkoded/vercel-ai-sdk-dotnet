// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Prompt;

namespace Vercel.AI.Tests.Upstream.GetRealtimeToolDefinitions;

/// <summary>
/// Checks for <c>getRealtimeToolDefinitions</c>
/// (<c>packages/ai/src/realtime/get-realtime-tool-definitions.ts</c>, exported as
/// <c>experimental_getRealtimeToolDefinitions</c>). Upstream has no test file for it at the
/// parity commit, so these follow the function's cases by value.
/// </summary>
public sealed class GetRealtimeToolDefinitionsTests
{
    [Fact]
    public void MapsFunctionToolsToDefinitionsInEntryOrder()
    {
        var tools = new Dictionary<string, Tool>
        {
            ["weather"] = Tool.Function(
                "weather",
                "Get the weather",
                """{"type":"object","properties":{"city":{"type":"string"}}}""",
                (input, token) => Task.FromResult("sunny")
            ),
            ["time"] = Tool.Function("time", null, "{}", (input, token) => Task.FromResult("now")),
        };

        var definitions = RealtimeToolDefinitions.GetRealtimeToolDefinitions(tools);

        Assert.Collection(
            definitions,
            weather =>
            {
                Assert.Equal("weather", weather.Name);
                Assert.Equal("Get the weather", weather.Description);
                Assert.Equal(
                    "string",
                    weather
                        .Parameters.GetProperty("properties")
                        .GetProperty("city")
                        .GetProperty("type")
                        .GetString()
                );
            },
            time =>
            {
                Assert.Equal("time", time.Name);
                Assert.Null(time.Description);
                Assert.Equal(JsonValueKind.Object, time.Parameters.ValueKind);
            }
        );
    }

    [Fact]
    public void SkipsProviderDefinedTools()
    {
        using var args = JsonDocument.Parse("{}");
        var tools = new Dictionary<string, Tool>
        {
            ["webSearch"] = Tool.ProviderDefined(
                "openai.web_search",
                "webSearch",
                args.RootElement
            ),
            ["weather"] = Tool.Function("weather", "Get the weather", "{}", (input, token) =>
                Task.FromResult("sunny")
            ),
        };

        var definitions = RealtimeToolDefinitions.GetRealtimeToolDefinitions(tools);

        var definition = Assert.Single(definitions);
        Assert.Equal("weather", definition.Name);
    }

    [Fact]
    public void ResolvesDescriptionFactoriesWithTheToolsContext()
    {
        var tool = Tool.Function("weather", "fallback", "{}", (input, token) =>
            Task.FromResult("sunny")
        );
        tool.DescriptionFactory = context => "Weather for " + (string?)context.Context;
        var tools = new Dictionary<string, Tool> { ["weather"] = tool };
        var toolsContext = new Dictionary<string, object?> { ["weather"] = "Berlin" };

        var definitions = RealtimeToolDefinitions.GetRealtimeToolDefinitions(tools, toolsContext);

        Assert.Equal("Weather for Berlin", Assert.Single(definitions).Description);
    }

    [Fact]
    public void IncludesDynamicTools()
    {
        var tools = new Dictionary<string, Tool>
        {
            ["dynamic"] = Tool.DynamicTool("dynamic", "A dynamic tool", "{}", (input, token) =>
                Task.FromResult("done")
            ),
        };

        var definition = Assert.Single(RealtimeToolDefinitions.GetRealtimeToolDefinitions(tools));

        Assert.Equal("dynamic", definition.Name);
        Assert.Equal("A dynamic tool", definition.Description);
    }
}
