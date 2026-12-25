// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.ToolSearch.ToolSearchSupport;
using ToolSearchTool = Vercel.AI.Operations.ToolSearch;

namespace Vercel.AI.Tests.Upstream.ToolSearch;

/// <summary>Port of <c>tool-search.test.ts</c> &gt; <c>%s tool search across turns</c> for generateText and streamText.</summary>
public sealed class ToolSearchAcrossTurnsTests
{
    [Theory]
    [InlineData("generateText")]
    [InlineData("streamText")]
    [UpstreamTest(
        "packages/ai/src/tool-search/tool-search.test.ts::%s tool search across turns::keeps tools found in earlier turns loaded, so the tool list does not change between turns",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4175d369698215815633fb1ed479581b232b5eb9"
    )]
    public async Task Keeps_tools_found_in_earlier_turns_loaded_so_the_tool_list_does_not_change_between_turns(
        string mode
    )
    {
        var executed = 0;
        GeneratedContent SearchCall(int step) =>
            new GeneratedToolCall("search-" + step, "search", "{\"query\":\"weather\"}");
        GeneratedContent WeatherCall(int step) =>
            new GeneratedToolCall("weather-" + step, "getWeather", "{\"city\":\"Bangalore\"}");
        var model = new ScriptedToolModel([
            [SearchCall(1)],
            [WeatherCall(2)],
            [new GeneratedText("sunny")],
            [WeatherCall(4)],
            [new GeneratedText("sunny")],
        ]);
        var weather = Tool.Function(
            "getWeather",
            "Weather forecast",
            "{\"type\":\"object\",\"properties\":{\"city\":{\"type\":\"string\"}},\"required\":[\"city\"]}",
            (_, _) =>
            {
                executed++;
                return Task.FromResult("\"sunny\"");
            }
        );
        weather.DeferLoading = true;
        IReadOnlyList<Tool> tools =
        [
            ToolSearchTool.Create("search"),
            weather,
            Deferred("unrelated", "Send email"),
        ];
        var client = new AiClient(GatewayProvider.Create(new GatewayOptions { ApiKey = "test" }));

        async Task<(IReadOnlyList<ModelMessage> Messages, IReadOnlyList<StepResult> Steps)> Run(
            IReadOnlyList<ModelMessage> messages
        )
        {
            if (mode == "generateText")
            {
                var result = await client.GenerateTextAsync(
                    new GenerateTextOptions
                    {
                        Model = model,
                        Tools = tools,
                        Messages = messages,
                        StopWhen = StopWhen.IsStepCount(3),
                    }
                );
                return (result.ResponseMessages, result.Steps);
            }

            var stream = client.StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Tools = tools,
                    Messages = messages,
                    StopWhen = StopWhen.IsStepCount(3),
                }
            );
            return (await stream.ResponseMessages, await stream.Steps);
        }

        List<ModelMessage> firstTurn = [new UserModelMessage("Find the weather.")];
        var first = await Run(firstTurn);
        var second = await Run([
            .. firstTurn,
            .. first.Messages,
            new UserModelMessage("And again?"),
        ]);

        Assert.Equal(
            new[]
            {
                new[] { "search" },
                ["search", "getWeather"],
                ["search", "getWeather"],
                ["search", "getWeather"],
                ["search", "getWeather"],
            },
            model.Calls.Select(call => call.Tools!.Select(tool => tool.Name).ToArray()).ToArray()
        );
        Assert.Equal(Definitions(model.Calls[2]), Definitions(model.Calls[3]));
        Assert.Equal(2, executed);
        Assert.Equal("\"sunny\"", second.Steps[0].ToolResults[0].OutputJson);
        Assert.DoesNotContain("unrelated", string.Join("\n", model.Calls.SelectMany(Definitions)));
        Assert.DoesNotContain(
            "unrelated",
            string.Join("\n", model.Calls.SelectMany(call => call.Prompt).SelectMany(Texts))
        );
    }

    private static IEnumerable<string> Texts(ModelMessage message) =>
        message switch
        {
            UserModelMessage user => user.Content.OfType<TextContentPart>().Select(p => p.Text),
            AssistantModelMessage assistant => assistant
                .ToolCalls.SelectMany(call => new[] { call.ToolName, call.ArgumentsJson })
                .Append(assistant.Text ?? string.Empty),
            ToolModelMessage tool => tool.Results.SelectMany(result =>
                new[] { result.ToolName, result.OutputJson }
            ),
            _ => throw new InvalidOperationException("Unexpected message " + message.Role),
        };

    private static string[] Definitions(LanguageModelCallOptions call) =>
        [
            .. call.Tools!.Select(tool =>
                tool.Name + "|" + tool.Description + "|" + tool.InputSchema.GetRawText()
            ),
        ];
}
