// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.ComponentModel;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Builder;
using Vercel.AI;
using Vercel.AI.Alibaba;
using Vercel.AI.AmazonBedrock;
using Vercel.AI.Anthropic;
using Vercel.AI.AspNetCore;
using Vercel.AI.AssemblyAI;
using Vercel.AI.Azure;
using Vercel.AI.Baseten;
using Vercel.AI.BlackForestLabs;
using Vercel.AI.ByteDance;
using Vercel.AI.Cartesia;
using Vercel.AI.Cerebras;
using Vercel.AI.Cohere;
using Vercel.AI.Deepgram;
using Vercel.AI.DeepInfra;
using Vercel.AI.DeepSeek;
using Vercel.AI.ElevenLabs;
using Vercel.AI.Fal;
using Vercel.AI.Fireworks;
using Vercel.AI.FishAudio;
using Vercel.AI.Gateway;
using Vercel.AI.Gateway.VercelOidc;
using Vercel.AI.GenerateObject;
using Vercel.AI.GenerateText;
using Vercel.AI.Gladia;
using Vercel.AI.GmiCloud;
using Vercel.AI.Google;
using Vercel.AI.Groq;
using Vercel.AI.HeyGen;
using Vercel.AI.HuggingFace;
using Vercel.AI.Hume;
using Vercel.AI.KlingAI;
using Vercel.AI.Liquid;
using Vercel.AI.Luma;
using Vercel.AI.Mcp;
using Vercel.AI.MiniMax;
using Vercel.AI.Mistral;
using Vercel.AI.Moonshot;
using Vercel.AI.OpenAI;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.OpenResponses;
using Vercel.AI.OpenTelemetry;
using Vercel.AI.Operations;
using Vercel.AI.Parallel;
using Vercel.AI.Perplexity;
using Vercel.AI.Prodia;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.QuiverAI;
using Vercel.AI.Replicate;
using Vercel.AI.RevAI;
using Vercel.AI.ScaleDown;
using Vercel.AI.Tencent;
using Vercel.AI.Testing;
using Vercel.AI.TogetherAI;
using Vercel.AI.TypeSafeAi;
using Vercel.AI.Ui;
using Vercel.AI.Util;
using Vercel.AI.Voyage;
using Vercel.AI.WebFetch;
using Vercel.AI.Xai;
using Vercel.AI.Zai;
using static ArticleDocs.AppCode;

namespace ArticleDocs;

internal static class ToolsDocs
{
    #region articles-tools-1
    private sealed record CityInput(string City);

    public static async Task Example1()
    {
        var client = new AiClient(GatewayProvider.Create());

        var weather = Tool.Function(
            "weather",
            "Returns a short forecast.",
            (CityInput input, CancellationToken cancellationToken) =>
                Task.FromResult(new { city = input.City, forecast = "sunny" })
        );

        var result = await client.GenerateTextAsync(
            new GenerateTextOptions
            {
                ModelId = "openai/gpt-6-astra",
                Prompt = "Weather in Lisbon?",
                Tools = new[] { weather },
                StopWhen = StopWhen.IsStepCount(4),
            }
        );
    }
    #endregion

    public static async Task Example2()
    {
        var options = new GenerateTextOptions
        {
            #region articles-tools-2
            ToolApproval = new ToolApprovalConfiguration
            {
                { "deleteFile", "user-approval" },
                { "readFile", "approved" },
                {
                    "runQuery",
                    (input, options) =>
                        Task.FromResult<ToolApprovalStatus?>(
                            input.GetProperty("write").GetBoolean() ? "user-approval" : "approved"
                        )
                },
            },
            #endregion
        };
    }

    public static async Task Example3()
    {
        #region articles-tools-3
        var tool = Tool.Function(
            "getWeather",
            "Get the weather",
            (CityInput input, CancellationToken cancellationToken) => Task.FromResult("sunny")
        );
        tool.OnInputStart = options =>
        {
            Console.WriteLine("Tool call starting");
            return Task.CompletedTask;
        };
        tool.OnInputDelta = options =>
        {
            Console.WriteLine(options.InputTextDelta);
            return Task.CompletedTask;
        };
        tool.OnInputAvailable = options =>
        {
            Console.WriteLine(options.Input);
            return Task.CompletedTask;
        };
        #endregion
    }

    public static async Task Example4(AiClient client, IReadOnlyList<Tool> tools)
    {
        #region articles-tools-4
        var result = await client.GenerateTextAsync(
            new GenerateTextOptions
            {
                ModelId = "openai/gpt-6-astra",
                Prompt = "Update the file, then read it.",
                Tools = tools,
                ToolCallConcurrency = 1,
            }
        );
        #endregion
    }

    public static async Task Example5()
    {
        var message =
        #region articles-tools-5
        new ToolApprovalResponseModelMessage(
            "mcp-approval-1",
            approved: false,
            reason: "User denied the request",
            providerExecuted: true
        )
        #endregion
        ;
    }

    public static async Task Example6(IReadOnlyList<ModelMessage> messages)
    {
        #region articles-tools-6
        var pruned = Ai.PruneMessages(
            new PruneMessagesOptions
            {
                Messages = messages,
                Reasoning = PruneReasoning.All,
                ToolCalls = new[] { PruneToolCallsRule.BeforeLastMessages(2, new[] { "weather" }) },
            }
        );
        #endregion
    }

    public static async Task Example7(IReadOnlyList<UIMessage> uiMessages)
    {
        #region articles-tools-7
        var messages = Ai.ConvertToModelMessages(
            uiMessages,
            new ConvertToModelMessagesOptions { IgnoreIncompleteToolCalls = true }
        );
        #endregion
    }

    public static async Task Example8(
        AiClient client,
        ILanguageModel model,
        Tool zebra,
        Tool alpha,
        Tool middle
    )
    {
        #region articles-tools-8
        await client.GenerateTextAsync(
            new GenerateTextOptions
            {
                Model = model,
                Tools = [zebra, alpha, middle],
                Prompt = "...",
                ToolOrder = ["middle"], // sent as middle, alpha, zebra
            }
        );
        #endregion
    }

    #region articles-tools-code-input
    private sealed record CodeInput(string Code);
    #endregion

    public static async Task Example9(AiClient client, ILanguageModel model, Tool getInventory)
    {
        #region articles-tools-9
        var codeMode = ToolCallerUtils.ToolCaller(
            Tool.Function(
                "code_mode",
                null,
                (CodeInput input, CancellationToken cancellationToken) =>
                    Task.FromResult(input.Code)
            ),
            ToolCallerDefinition.CreateLocal(tools => BuildCodeModeTool(tools))
        );

        await client.GenerateTextAsync(
            new GenerateTextOptions
            {
                Model = model,
                Tools = [codeMode, getInventory],
                Prompt = "...",
                ExperimentalToolCallers = new Dictionary<string, IReadOnlyList<string>>
                {
                    ["getInventory"] = ["code_mode"], // the model sees only code_mode
                },
            }
        );
        #endregion
    }

    public static async Task Example10(AiClient client, ILanguageModel model, JsonDocument args)
    {
        #region articles-tools-10
        var webSearch = Tool.ProviderDefined("xai.web_search", "web_search", args.RootElement);
        webSearch.IsProviderExecuted = true;

        var result = await client.GenerateTextAsync(
            new GenerateTextOptions
            {
                Model = model,
                Prompt = "What happened today?",
                Tools = new[] { webSearch },
            }
        );
        #endregion
    }

    public static async Task Example11()
    {
        #region articles-tools-11
        var tool = GatewayTakoSearch.Create(
            new GatewayTakoSearchConfig { MaxVariableCostUsd = 0.1 }
        );
        #endregion
    }

    public static async Task Example12(ToolResultPart toolResult)
    {
        #region articles-tools-12
        var output = JsonSerializer.Deserialize<TakoSearchOutput>(toolResult.Result.OutputJson);
        Console.WriteLine(output?.Response?.Usage?.VariableCost?.CostUsd);
        #endregion
    }

    #region articles-tools-13
    private sealed record AttractionsStatus(string Status, string Text);

    public static void Example13()
    {
        var cityAttractions = Tool.Function<CityInput, AttractionsStatus>(
            "cityAttractions",
            null,
            Attractions
        );

        static async IAsyncEnumerable<AttractionsStatus> Attractions(
            CityInput input,
            ToolExecutionOptions options
        )
        {
            yield return new("loading", $"Getting attractions for {input.City}");
            yield return new("success", $"Attractions in {input.City}");
        }
    }
    #endregion

    public static async Task Example14()
    {
        #region articles-tools-14
        var writeSql = OpenAITools.CustomTool(
            new OpenAICustomToolOptions
            {
                Name = "write_sql",
                Description = "Write a SQL SELECT query to answer the user question.",
                GrammarSyntax = "regex",
                GrammarDefinition = "SELECT .+",
                Execute = (sql, options) => Task.FromResult($"Ran: {sql}"),
            }
        );
        #endregion
    }

    public static async Task Example15(AiClient client)
    {
        #region articles-tools-15
        var result = await client.GenerateTextAsync(
            new GenerateTextOptions
            {
                ModelId = "openai/gpt-6-astra",
                Tools = new[] { WebFetchTools.Create() },
                StopWhen = StopWhen.IsStepCount(5),
                Prompt = "Summarize https://ai-sdk.dev/docs/introduction.",
            }
        );
        #endregion
    }

    public static async Task Example16()
    {
        #region articles-tools-16
        var webFetch = WebFetchTools.Create(
            new WebFetchToolOptions
            {
                DefuddleOptions = new WebFetchDefuddleOptions { ContentSelector = "article" },
            }
        );
        #endregion
    }

    public static async Task Example17(
        string fileUrl,
        HeaderCollection headers,
        DownloadFetch guardedFetch
    )
    {
        #region articles-tools-17
        var response = await Download.FetchUntrustedUrlAsync(
            fileUrl,
            headers,
            credentialedOrigin: "https://api.example.com",
            fetch: guardedFetch
        );
        #endregion
    }

    public static async Task Example18(
        IMcpTransport transport,
        string inputSchemaJson,
        string outputSchemaJson
    )
    {
        #region articles-tools-18
        var tools = await McpClient.ConnectAsync(
            transport,
            new McpClientOptions
            {
                Schemas = new Dictionary<string, McpToolSchema>
                {
                    ["get-weather"] = new McpToolSchema(inputSchemaJson)
                    {
                        OutputSchema = outputSchemaJson,
                    },
                },
            }
        );
        #endregion
    }

    public static async Task Example19(IMcpTransport transport)
    {
        #region articles-tools-19
        var client = await McpClient.CreateAsync(
            transport,
            new McpClientOptions { Capabilities = McpApps.ClientCapabilities }
        );
        var resource = await McpApps.ReadMcpAppResourceAsync(client, "ui://my-server/dashboard");
        #endregion
    }

    public static async Task Example20(IMcpTransport transport, JsonElement code)
    {
        #region articles-tools-20
        var client = await McpClient.CreateAsync(transport);
        var resources = await client.ListResourcesAsync();
        var prompt = await client.GetPromptAsync(
            "code_review",
            new Dictionary<string, JsonElement> { ["code"] = code }
        );
        var completion = await client.CompleteAsync(
            new McpCompleteParams(McpCompletionReference.Prompt("code_review"), "language", "py")
        );
        #endregion
    }

    public static async Task Example21(IMcpTransport transport)
    {
        #region articles-tools-21
        var tools = await McpClient.ConnectAsync(
            transport,
            new McpClientOptions { MaxRetries = 2 }
        );
        #endregion
    }

    public static async Task Example22(IMcpTransport transport)
    {
        #region articles-tools-22
        var tools = await McpClient.ConnectAsync(transport);
        #endregion
    }

    public static async Task Example23(HttpClient httpClient, IOAuthClientProvider myProvider)
    {
        #region articles-tools-23
        var transport = new HttpMcpTransport(
            httpClient,
            new Uri("https://mcp.example.com/mcp"),
            myProvider
        );
        #endregion
    }

    public static async Task Example24(IMcpEventStore store, IMcpTransport transport)
    {
        #region articles-tools-24
        var webhook = McpEventWebhook.Create(
            new McpEventWebhookOptions
            {
                Store = store,
                OnEvent = (delivered, token) =>
                {
                    Console.WriteLine($"{delivered.Subscription.Id} {delivered.Event.Name}");
                    return Task.CompletedTask;
                },
            }
        );

        var client = await McpClient.CreateAsync(
            transport,
            new McpClientOptions { Events = new McpEventsConfig { Store = store } }
        );
        var subscription = await client.Events.SubscribeAsync(
            new SubscribeEventOptions
            {
                Name = "comment.created",
                Arguments = new JsonObject { ["document_id"] = "doc_123" },
                Delivery = new SubscribeEventDelivery
                {
                    Url = "https://my-app.example/api/mcp-events",
                },
                TtlMs = 60 * 60 * 1000,
            }
        );
        #endregion
    }

    public static async Task Example25(
        IReadOnlyDictionary<string, PromptTool> tools,
        ISandboxSession session
    )
    {
        #region articles-tools-25
        var tool = new PromptTool("function")
        {
            DescriptionFactory = context =>
                "Env: " + (context.ExperimentalSandbox?.Description ?? "none"),
        };
        var prepared = PromptTools.PrepareTools(tools, experimentalSandbox: session);
        #endregion
    }

    public static async Task Example26()
    {
        #region articles-tools-26
        var search = GatewayDeepSeekSearch.Create(
            new GatewayDeepSeekSearchConfig { Count = 5, NeedContent = true }
        );
        var fetch = GatewayDeepSeekFetch.Create(
            new GatewayDeepSeekFetchConfig { Url = "https://example.com" }
        );
        #endregion
    }

    public static async Task Example27()
    {
        #region articles-tools-27
        var tools = new[]
        {
            GatewayTakoSearch.Create(),
            GatewayTakoContents.Create(
                new GatewayTakoContentsConfig
                {
                    Mode = "url",
                    ContentFormat = "csv",
                    MaxRows = 10_000,
                    MaxCostUsd = 0.5,
                }
            ),
        };
        #endregion
    }

    public static async Task Example28(ToolResultPart toolResult)
    {
        #region articles-tools-28
        var output = JsonSerializer.Deserialize<TakoContentsOutput>(toolResult.Result.OutputJson);
        foreach (var item in output?.Response?.Contents ?? [])
        {
            Console.WriteLine($"{item.SourceUrl}: {item.Delivery}, {item.TotalRows ?? 0} rows");
        }
        #endregion
    }

    #region articles-tools-29
    private sealed record WeatherInput(
        [Description("City name.")] string City,
        TemperatureUnit Unit = TemperatureUnit.Celsius
    );

    private enum TemperatureUnit
    {
        Celsius,
        Fahrenheit,
    }

    private sealed record Weather(string City, int Temperature, TemperatureUnit Unit);

    private static Tool WeatherTool() =>
        Tool.Function(
            "weather",
            "Returns a short forecast.",
            (WeatherInput input, CancellationToken cancellationToken) =>
                Task.FromResult(new Weather(input.City, 21, input.Unit)),
            needsApproval: (input, options) => Task.FromResult(input.City == "Atlantis")
        );
    #endregion

    #region articles-tools-wait-protocol
    private sealed class MyWaitProtocol : IAsyncToolExecutionProtocol
    {
        // Return null to run the call inline.
        public AsyncToolRunningResult? GetRunningResult(AsyncToolRunningResultOptions options) =>
            options.ToolName == "run_tests"
                ? new AsyncToolRunningResult(
                    "Still running.",
                    new Dictionary<string, JsonElement>()
                )
                : null;

        // How long one wait may be held, in milliseconds. Null means no limit.
        public double? GetWaitTimeoutMs(JsonElement input) => 30_000;

        public string GetWaitResult(AsyncToolWaitResultOptions options) =>
            options.HasResults ? "A result arrived." : "No news.";

        public bool CanSendResults(string? rawFinishReason) => true;
    }

    private static Tool WaitTool() =>
        Tool.ProviderDefined("my-provider.wait", "wait", JsonSerializer.SerializeToElement(new { }))
            .WithExperimentalAsyncToolExecution(new MyWaitProtocol());
    #endregion
}
