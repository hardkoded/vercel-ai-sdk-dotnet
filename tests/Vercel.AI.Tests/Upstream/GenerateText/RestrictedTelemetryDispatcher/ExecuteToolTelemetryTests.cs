// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.Testing;
using Vercel.AI.Tests.Upstream.Telemetry;
using static Vercel.AI.Tests.Upstream.GenerateText.ToolExecutionCallbackSupport;

namespace Vercel.AI.Tests.Upstream.GenerateText.RestrictedTelemetryDispatcher;

/// <summary>Port of <c>restricted-telemetry-dispatcher.test.ts</c> &gt; <c>%s executeTool telemetry</c> (<c>generateText</c> and <c>streamText</c>).</summary>
public sealed class ExecuteToolTelemetryTests
{
    private const string Id =
        "packages/ai/src/generate-text/restricted-telemetry-dispatcher.test.ts::%s executeTool telemetry::";

    private const string WeatherSchema =
        "{\"type\":\"object\",\"properties\":{},\"additionalProperties\":false}";

    private const string FullWeatherContext = """{"apiKey":"secret-api-key","city":"Berlin"}""";

    public static TheoryData<string, int> Cases =>
        new()
        {
            { "generateText", 0 },
            { "generateText", 1 },
            { "generateText", 2 },
            { "streamText", 0 },
            { "streamText", 1 },
            { "streamText", 2 },
        };

    [Theory]
    [MemberData(nameof(Cases))]
    [UpstreamTest(
        Id + "filters toolContext for the wrapper with includeToolsContext = $includeToolsContext",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Filters_toolContext_for_the_wrapper_with_includeToolsContext(
        string api,
        int @case
    )
    {
        // The three it.each rows: undefined, { weather: { apiKey: false } } and { weather: { city: true } }.
        IReadOnlyDictionary<string, IReadOnlyDictionary<string, bool>>? includeToolsContext =
            @case switch
            {
                0 => null,
                1 => new Dictionary<string, IReadOnlyDictionary<string, bool>>
                {
                    ["weather"] = new Dictionary<string, bool> { ["apiKey"] = false },
                },
                _ => new Dictionary<string, IReadOnlyDictionary<string, bool>>
                {
                    ["weather"] = new Dictionary<string, bool> { ["city"] = true },
                },
            };
        var expected = @case == 2 ? """{"city":"Berlin"}""" : "{}";

        var wrapperContexts = new List<string>();
        var toolContexts = new List<string>();
        var integration = new TestTelemetry
        {
            ExecuteTool = new RecordingExecuteTool(wrapperContexts),
        };

        var tool = Tool.Function("weather", null, WeatherSchema, (_, _) =>
            Task.FromResult("sunny")
        );
        tool.ExecuteWithOptions = (_, options) =>
        {
            toolContexts.Add(options.Context!.Value.GetRawText());
            return Task.FromResult("\"sunny\"");
        };

        var toolsContext = new Dictionary<string, JsonElement>
        {
            ["weather"] = JsonDocument.Parse(FullWeatherContext).RootElement.Clone(),
        };
        var telemetry = new TelemetryOptions
        {
            IncludeToolsContext = includeToolsContext,
            Integrations = [integration],
        };

        if (api == "generateText")
        {
            await Client()
                .GenerateTextAsync(
                    new GenerateTextOptions
                    {
                        Model = WeatherModel(),
                        Prompt = "What is the weather?",
                        Tools = [tool],
                        ToolsContext = toolsContext,
                        Telemetry = telemetry,
                    }
                );
        }
        else
        {
            var result = Client()
                .StreamTextAsync(
                    new StreamTextOptions
                    {
                        Model =
                            new Vercel.AI.Tests.StreamText.StreamTextAbortSupport.ScriptedStreamModel(
                                () =>
                                    WeatherStream()
                            ),
                        Prompt = "What is the weather?",
                        Tools = [tool],
                        ToolsContext = toolsContext,
                        Telemetry = telemetry,
                    }
                );
            await ConsumeAsync(result);
        }

        Assert.Equal([expected], wrapperContexts);
        Assert.Equal([FullWeatherContext], toolContexts);
    }

    private static TestLanguageModel WeatherModel() =>
        new()
        {
            OnGenerate = _ => new LanguageModelGenerateResult(
                new GeneratedContent[] { new GeneratedToolCall("call-1", "weather", "{}") },
                FinishReason.ToolCalls,
                new LanguageModelUsage(1, 1, 2)
            ),
        };

    private static async IAsyncEnumerable<LanguageModelStreamPart> WeatherStream()
    {
        yield return new StreamStartStreamPart(null);
        yield return new ToolCallStreamPart("call-1", "weather", "{}");
        yield return new FinishStreamPart(FinishReason.ToolCalls, new LanguageModelUsage(1, 1, 2));
        await Task.CompletedTask;
    }

    private sealed class RecordingExecuteTool(List<string> contexts) : IExecuteTool
    {
        public Task<T> ExecuteAsync<T>(
            ExecuteToolOptions<T> options,
            CancellationToken cancellationToken
        )
        {
            contexts.Add(options.Event.ToolContext!.Value.GetRawText());
            return options.Execute();
        }
    }
}
