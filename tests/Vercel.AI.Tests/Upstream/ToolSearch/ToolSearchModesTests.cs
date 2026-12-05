// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Gateway;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using ToolSearchTool = Vercel.AI.Operations.ToolSearch;

namespace Vercel.AI.Tests.Upstream.ToolSearch;

/// <summary>Port of <c>tool-search.test.ts</c> &gt; <c>%s tool search</c> for generateText, streamText, agent.generate and agent.stream.</summary>
public sealed class ToolSearchModesTests
{
    private const string Prompt = "Find the weather.";

    private static readonly string[] s_modes =
    [
        "generateText",
        "streamText",
        "agent.generate",
        "agent.stream",
    ];

    public static TheoryData<string, bool, bool> EarlyCallAndCustomSearch()
    {
        var data = new TheoryData<string, bool, bool>();
        foreach (var mode in s_modes)
        {
            foreach (
                var (callEarly, customSearch) in new[]
                {
                    (false, false),
                    (true, false),
                    (false, true),
                    (true, true),
                }
            )
            {
                data.Add(mode, callEarly, customSearch);
            }
        }

        return data;
    }

    public static TheoryData<string> Modes()
    {
        var data = new TheoryData<string>();
        foreach (var mode in s_modes)
        {
            data.Add(mode);
        }

        return data;
    }

    private static AiClient Client() =>
        new(GatewayProvider.Create(new GatewayOptions { ApiKey = "test" }));

    private static async Task<(string Text, IReadOnlyList<StepResult> Steps)> Run(
        string mode,
        ScriptedToolModel model,
        IReadOnlyList<Tool> tools,
        IReadOnlyDictionary<string, IReadOnlyList<string>>? toolCallers
    )
    {
        switch (mode)
        {
            case "generateText":
            {
                var result = await Client()
                    .GenerateTextAsync(
                        new GenerateTextOptions
                        {
                            Model = model,
                            Tools = tools,
                            ExperimentalToolCallers = toolCallers,
                            Prompt = Prompt,
                            StopWhen = StopWhen.IsStepCount(3),
                        }
                    );
                return (result.Text, result.Steps);
            }

            case "streamText":
            {
                var result = Client()
                    .StreamTextAsync(
                        new StreamTextOptions
                        {
                            Model = model,
                            Tools = tools,
                            ExperimentalToolCallers = toolCallers,
                            Prompt = Prompt,
                            StopWhen = StopWhen.IsStepCount(3),
                        }
                    );
                return (await result.Text, await result.Steps);
            }

            default:
            {
                var agent = new Agent(
                    new AgentOptions
                    {
                        Model = model,
                        Tools = tools,
                        ExperimentalToolCallers = toolCallers,
                        StopWhen = StopWhen.IsStepCount(3),
                    },
                    Client()
                );
                if (mode == "agent.generate")
                {
                    var result = await agent.GenerateAsync(Prompt);
                    return (result.Text, result.Steps);
                }

                var stream = agent.Stream(Prompt);
                return (await stream.Text, await stream.Steps);
            }
        }
    }

    private static GeneratedToolCall Call(string id, string tool, string input) =>
        new(id, tool, input);

    [Theory]
    [MemberData(nameof(EarlyCallAndCustomSearch))]
    [UpstreamTest(
        "packages/ai/src/tool-search/tool-search.test.ts::%s tool search::adds discovered definitions on the next step without injecting messages (early call: $callEarly, custom search: $customSearch)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Adds_discovered_definitions_on_the_next_step_without_injecting_messages(
        string mode,
        bool callEarly,
        bool customSearch
    )
    {
        var executed = new List<string>();
        var weatherCall = Call("weather", "getWeather", "{\"city\":\"Bangalore\"}");
        var firstCalls = new List<GeneratedContent>
        {
            Call("search", "search", "{\"query\":\"weather\"}"),
        };
        if (callEarly)
        {
            firstCalls.Add(Call("too-early", "getWeather", "{\"city\":\"Bangalore\"}"));
        }

        var model = new ScriptedToolModel([
            firstCalls,
            [weatherCall],
            [new GeneratedText("sunny")],
        ]);
        model.OnCall = step =>
        {
            if (step == 1)
            {
                Assert.Empty(executed);
            }
        };
        var weather = Tool.Function(
            "getWeather",
            "Weather forecast",
            "{\"type\":\"object\",\"properties\":{\"city\":{\"type\":\"string\"}},\"required\":[\"city\"]}",
            (input, _) =>
            {
                executed.Add(input.GetRawText());
                return Task.FromResult(
                    JsonSerializer.Serialize(input.GetProperty("city").GetString() + ": sunny")
                );
            }
        );
        weather.DeferLoading = true;
        var unrelated = ToolSearchSupport.Deferred("unrelated", "Send email");
        var search = ToolSearchTool.Create(
            "search",
            customSearch
                ? (options, _) =>
                    Task.FromResult<IReadOnlyList<string>>([
                        .. options
                            .Tools.Where(tool => tool.Name == "getWeather")
                            .Select(tool => tool.Name),
                    ])
                : null
        );

        var (text, steps) = await Run(mode, model, [search, weather, unrelated], null);

        Assert.Equal("sunny", text);
        Assert.Single(executed);
        Assert.Equal(
            "Bangalore",
            JsonDocument.Parse(executed[0]).RootElement.GetProperty("city").GetString()
        );
        Assert.Equal(
            new[] { new[] { "search" }, ["search", "getWeather"], ["search", "getWeather"] },
            model.Calls.Select(call => call.Tools?.Select(tool => tool.Name).ToArray()).ToArray()
        );
        var secondTool = model.Calls[1].Tools![1];
        Assert.Equal("getWeather", secondTool.Name);
        Assert.Equal("object", secondTool.InputSchema.GetProperty("type").GetString());
        Assert.Equal(
            "string",
            secondTool
                .InputSchema.GetProperty("properties")
                .GetProperty("city")
                .GetProperty("type")
                .GetString()
        );
        Assert.Equal("city", secondTool.InputSchema.GetProperty("required")[0].GetString());
        Assert.Equal(model.Calls[0].Tools![0].Description, model.Calls[1].Tools![0].Description);
        Assert.Equal(
            model.Calls[0].Tools![0].InputSchema.GetRawText(),
            model.Calls[1].Tools![0].InputSchema.GetRawText()
        );
        foreach (var call in model.Calls)
        {
            var users = call.Prompt.OfType<UserModelMessage>().ToList();
            var user = Assert.Single(users);
            Assert.Equal(Prompt, Assert.IsType<TextContentPart>(Assert.Single(user.Content)).Text);
            Assert.DoesNotContain(
                "unrelated",
                string.Join("\n", call.Tools?.Select(tool => tool.Name) ?? [])
            );
        }

        var searchResult = Assert.Single(steps[0].ToolResults, r => r.ToolCallId == "search");
        using (var output = JsonDocument.Parse(searchResult.OutputJson))
        {
            var match = Assert.Single(output.RootElement.GetProperty("tools").EnumerateArray());
            Assert.Equal("getWeather", match.GetProperty("name").GetString());
            Assert.Equal("Weather forecast", match.GetProperty("description").GetString());
        }

        Assert.Equal("\"Bangalore: sunny\"", steps[1].ToolResults[0].OutputJson);
        if (callEarly)
        {
            Assert.Contains(steps[0].Content, part =>
                part is GeneratedToolResult { IsError: true, ToolCallId: "too-early" }
            );
        }
    }

    [Theory]
    [MemberData(nameof(Modes))]
    [UpstreamTest(
        "packages/ai/src/tool-search/tool-search.test.ts::%s tool search::discovers a nested tool, announces it on the next step, and executes it with a stable model definition",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Discovers_a_nested_tool_announces_it_on_the_next_step_and_executes_it_with_a_stable_model_definition(
        string mode
    )
    {
        var bindings = new List<string[]>();
        var executed = 0;
        var inputSchema =
            "{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\"},\"input\":{\"type\":\"object\"}},\"required\":[\"name\",\"input\"]}";
        var code = ToolCallerUtils.ToolCaller(
            Tool.Function("code", "Stable code tool.", inputSchema, null),
            ToolCallerDefinition.CreateLocal(
                tools =>
                {
                    bindings.Add([.. tools.Select(tool => tool.Name)]);
                    var bound = Tool.Function(
                        "code",
                        "Bound to " + string.Join(",", tools.Select(tool => tool.Name)),
                        inputSchema,
                        null
                    );
                    bound.ExecuteWithOptions = async (input, options) =>
                    {
                        var target = tools.Single(tool =>
                            tool.Name == input.GetProperty("name").GetString()
                        );
                        var nested = input.GetProperty("input");
                        return target.ExecuteWithOptions != null
                            ? await target.ExecuteWithOptions(nested, options)
                            : await target.Execute!(nested, options.AbortSignal);
                    };
                    return bound;
                },
                tools => "Catalog: " + string.Join(", ", tools.Select(tool => tool.Name))
            )
        );
        var weather = ToolSearchSupport.Weather(description: "Weather forecast", execute: (_, _) =>
        {
            executed++;
            return Task.FromResult("\"sunny\"");
        });
        var model = new ScriptedToolModel([
            [Call("search", "code", "{\"name\":\"search\",\"input\":{\"query\":\"weather\"}}")],
            [Call("weather", "code", "{\"name\":\"getWeather\",\"input\":{}}")],
            [new GeneratedText("sunny")],
        ]);

        var (text, _) = await Run(
            mode,
            model,
            [
                code,
                ToolSearchTool.Create("search"),
                weather,
                ToolSearchSupport.Deferred("unrelated", "Send email"),
            ],
            ToolSearchSupport.Callers(
                ("search", ["code"]),
                ("getWeather", ["code"]),
                ("unrelated", ["code"])
            )
        );

        Assert.Equal("sunny", text);
        Assert.Equal(1, executed);
        Assert.Equal(
            new[] { new[] { "search" }, ["search", "getWeather"], ["search", "getWeather"] },
            bindings
        );
        var toolLists = model.Calls.Select(call => call.Tools!).ToList();
        Assert.Equal(new[] { "code" }, toolLists[0].Select(tool => tool.Name));
        foreach (var list in toolLists)
        {
            Assert.Equal(toolLists[0].Single().Description, list.Single().Description);
            Assert.Equal(
                toolLists[0].Single().InputSchema.GetRawText(),
                list.Single().InputSchema.GetRawText()
            );
        }

        string PromptJson(int call) => JsonSerializer.Serialize(Texts(model.Calls[call]));
        Assert.DoesNotContain("getWeather", PromptJson(0));
        Assert.Contains("Catalog: search, getWeather", Texts(model.Calls[1]));
        Assert.Equal(
            JsonSerializer.Serialize(model.Calls[0].Prompt),
            JsonSerializer.Serialize(model.Calls[1].Prompt.Take(model.Calls[0].Prompt.Count))
        );
        Assert.Single(Texts(model.Calls[2]), "Catalog: search, getWeather");
        Assert.DoesNotContain(
            "unrelated",
            string.Join("\n", model.Calls.SelectMany(call => Texts(call)))
        );
    }

    private static List<string> Texts(LanguageModelCallOptions call) =>
        [
            .. call
                .Prompt.OfType<UserModelMessage>()
                .Select(message =>
                    string.Concat(message.Content.OfType<TextContentPart>().Select(p => p.Text))
                ),
        ];
}
