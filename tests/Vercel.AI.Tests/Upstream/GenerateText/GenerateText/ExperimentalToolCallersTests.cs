// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Gateway;
using Vercel.AI.GenerateText;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Testing;

namespace Vercel.AI.Tests.Upstream.GenerateText.GenerateText;

/// <summary>Port of <c>generate-text.test.ts</c> &gt; <c>experimental_toolCallers</c>.</summary>
public sealed class ExperimentalToolCallersTests
{
    private const string EmptySchema = "{\"type\":\"object\"}";

    private const string SkuSchema =
        "{\"type\":\"object\",\"properties\":{\"sku\":{\"type\":\"string\"}},\"required\":[\"sku\"]}";

    private static AiClient Client() =>
        new(GatewayProvider.Create(new GatewayOptions { ApiKey = "test" }));

    private static Tool UnboundCaller(string name, string? description = null) =>
        Tool.Function(name, description, EmptySchema, (_, _) =>
            throw new InvalidOperationException("Caller was not bound.")
        );

    private static Tool Names(string name, IReadOnlyList<Tool> tools, string? description = null) =>
        Tool.Function(name, description, EmptySchema, (_, _) =>
            Task.FromResult(JsonSerializer.Serialize(tools.Select(tool => tool.Name)))
        );

    private static Tool Inventory(
        Func<JsonElement, CancellationToken, Task<string>>? execute = null
    ) =>
        Tool.Function(
            "getInventory",
            null,
            SkuSchema,
            execute
                ?? (
                    (input, _) =>
                        Task.FromResult(
                            "{\"sku\":"
                                + JsonSerializer.Serialize(input.GetProperty("sku").GetString())
                                + ",\"availableUnits\":42}"
                        )
                )
        );

    private static LanguageModelGenerateResult ToolCall(string id, string name, string input) =>
        new(
            new GeneratedContent[] { new GeneratedToolCall(id, name, input) },
            FinishReason.ToolCalls,
            new LanguageModelUsage(3, 10, 13),
            "tool_calls"
        );

    private static IReadOnlyDictionary<string, IReadOnlyList<string>> Callers(
        string tool,
        params string[] callers
    ) => new Dictionary<string, IReadOnlyList<string>> { [tool] = callers };

    private static IEnumerable<string> UserTexts(IEnumerable<ModelMessage> prompt) =>
        prompt
            .OfType<UserModelMessage>()
            .Select(message =>
                string.Concat(message.Content.OfType<TextContentPart>().Select(p => p.Text))
            );

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/generate-text.test.ts::experimental_toolCallers::late-binds local caller tools and hides local-only callees",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Late_binds_local_caller_tools_and_hides_local_only_callees()
    {
        var model = new TestLanguageModel
        {
            OnGenerate = _ => ToolCall("call-1", "code_mode", "{}"),
        };
        var localCaller = ToolCallerUtils.ToolCaller(
            UnboundCaller("code_mode"),
            ToolCallerDefinition.CreateLocal(tools => Names("code_mode", tools))
        );

        var result = await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = model,
                    Tools = [localCaller, Inventory()],
                    ExperimentalToolCallers = Callers("getInventory", "code_mode"),
                    Prompt = "Check inventory.",
                }
            );

        Assert.Equal(new[] { "code_mode" }, model.Calls[0].Tools!.Select(tool => tool.Name));
        Assert.Equal("[\"getInventory\"]", result.ToolResults[0].OutputJson);
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/generate-text.test.ts::experimental_toolCallers::does not execute local-only callees emitted as direct model calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_execute_local_only_callees_emitted_as_direct_model_calls()
    {
        var executed = false;
        var model = new TestLanguageModel
        {
            OnGenerate = _ => ToolCall("call-1", "getInventory", "{\"sku\":\"sku-1\"}"),
        };
        var localCaller = ToolCallerUtils.ToolCaller(
            UnboundCaller("code_mode"),
            ToolCallerDefinition.CreateLocal(tools => Names("code_mode", tools))
        );

        var result = await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = model,
                    Tools =
                    [
                        localCaller,
                        Inventory(
                            (_, _) =>
                            {
                                executed = true;
                                return Task.FromResult("null");
                            }
                        ),
                    ],
                    ExperimentalToolCallers = Callers("getInventory", "code_mode"),
                    Prompt = "Check inventory.",
                }
            );

        Assert.False(executed);
        // The port reports a failed call as an error result in ToolResults; upstream's toolResults holds successes only.
        Assert.DoesNotContain(result.ToolResults, toolResult => !toolResult.IsError);
        var call = Assert.Single(result.ToolCalls);
        Assert.Equal("getInventory", call.ToolName);
        Assert.True(call.Invalid);
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/generate-text.test.ts::experimental_toolCallers::announces local caller tools in a message while preserving the caller definition",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Announces_local_caller_tools_in_a_message_while_preserving_the_caller_definition()
    {
        var model = new TestLanguageModel
        {
            OnGenerate = _ => ToolCall("call-1", "code_mode", "{}"),
        };
        var localCaller = ToolCallerUtils.ToolCaller(
            UnboundCaller("code_mode", "Stable caller description."),
            ToolCallerDefinition.CreateLocal(
                tools =>
                    Names(
                        "code_mode",
                        tools,
                        "Bound to " + string.Join(", ", tools.Select(t => t.Name)) + "."
                    ),
                tools =>
                    "Available caller tools: " + string.Join(", ", tools.Select(t => t.Name)) + "."
            )
        );

        var result = await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = model,
                    Tools = [localCaller, Inventory()],
                    ExperimentalToolCallers = Callers("getInventory", "code_mode"),
                    Prompt = "Check inventory.",
                }
            );

        var modelTool = Assert.Single(model.Calls[0].Tools!);
        Assert.Equal("code_mode", modelTool.Name);
        Assert.Equal("Stable caller description.", modelTool.Description);
        var users = UserTexts(model.Calls[0].Prompt).ToList();
        Assert.Contains("Check inventory.", users);
        Assert.Contains("Available caller tools: getInventory.", users);
        Assert.Equal("[\"getInventory\"]", result.ToolResults[0].OutputJson);
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/generate-text.test.ts::experimental_toolCallers::does not repeat a caller message already present in model messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_repeat_a_caller_message_already_present_in_model_messages()
    {
        var model = new TestLanguageModel
        {
            OnGenerate = _ => new LanguageModelGenerateResult(
                [],
                FinishReason.Stop,
                new LanguageModelUsage(3, 10, 13)
            ),
        };
        var localCaller = ToolCallerUtils.ToolCaller(
            Tool.Function("code_mode", null, EmptySchema, (_, _) => Task.FromResult("null")),
            ToolCallerDefinition.CreateLocal(
                _ =>
                    Tool.Function("code_mode", null, EmptySchema, (_, _) =>
                        Task.FromResult("null")
                    ),
                _ => "Current code mode catalog."
            )
        );

        await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = model,
                    Tools =
                    [
                        localCaller,
                        Tool.Function("nested", null, EmptySchema, (_, _) =>
                            Task.FromResult("null")
                        ),
                    ],
                    ExperimentalToolCallers = Callers("nested", "code_mode"),
                    Messages =
                    [
                        new UserModelMessage("Prompt."),
                        new UserModelMessage("Current code mode catalog."),
                    ],
                }
            );

        Assert.Single(UserTexts(model.Calls[0].Prompt), text =>
            text == "Current code mode catalog."
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/generate-text.test.ts::experimental_toolCallers::re-announces a caller message when the catalog reverts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Re_announces_a_caller_message_when_the_catalog_reverts()
    {
        var model = new TestLanguageModel();
        model.OnGenerate = _ =>
            model.Calls.Count < 3
                ? ToolCall("call-" + model.Calls.Count, "code_mode", "{}")
                : new LanguageModelGenerateResult(
                    new GeneratedContent[] { new GeneratedText("Done.") },
                    FinishReason.Stop,
                    new LanguageModelUsage(3, 10, 13)
                );
        var localCaller = ToolCallerUtils.ToolCaller(
            Tool.Function("code_mode", null, EmptySchema, (_, _) => Task.FromResult("null")),
            ToolCallerDefinition.CreateLocal(
                _ =>
                    Tool.Function("code_mode", null, EmptySchema, (_, _) =>
                        Task.FromResult("null")
                    ),
                tools =>
                    "Available caller tools: " + string.Join(", ", tools.Select(t => t.Name)) + "."
            )
        );

        await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = model,
                    Tools =
                    [
                        localCaller,
                        Tool.Function("toolA", null, EmptySchema, (_, _) =>
                            Task.FromResult("null")
                        ),
                        Tool.Function("toolB", null, EmptySchema, (_, _) =>
                            Task.FromResult("null")
                        ),
                    ],
                    ExperimentalToolCallers = new Dictionary<string, IReadOnlyList<string>>
                    {
                        ["toolA"] = ["code_mode"],
                        ["toolB"] = ["code_mode"],
                    },
                    Prompt = "Use the available tool.",
                    StopWhen = StopWhen.IsStepCount(3),
                    PrepareStep = context => new PrepareStepUpdate
                    {
                        ActiveTools =
                            context.StepNumber == 1
                                ? ["code_mode", "toolB"]
                                : ["code_mode", "toolA"],
                    },
                }
            );

        Assert.Equal(
            new[]
            {
                "Available caller tools: toolA.",
                "Available caller tools: toolB.",
                "Available caller tools: toolA.",
            },
            model.Calls.Select(call => UserTexts(call.Prompt).Last())
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/generate-text.test.ts::experimental_toolCallers::adds provider caller options while preserving direct access",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Adds_provider_caller_options_while_preserving_direct_access()
    {
        var model = new TestLanguageModel();
        var providerCaller = ToolCallerUtils.ToolCaller(
            Tool.Function("programmatic", null, EmptySchema, (_, _) => Task.FromResult("null")),
            ToolCallerDefinition.CreateProvider(_ =>
                JsonDocument
                    .Parse("{\"test\":{\"allowedCallers\":[\"programmatic\"]}}")
                    .RootElement.Clone()
            )
        );

        await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = model,
                    Tools =
                    [
                        providerCaller,
                        Tool.Function("getDemand", null, SkuSchema, (_, _) =>
                            Task.FromResult("{}")
                        ),
                    ],
                    ExperimentalToolCallers = Callers(
                        "getDemand",
                        ToolCallerConfiguration.DirectToolCall,
                        "programmatic"
                    ),
                    Prompt = "Check demand.",
                }
            );

        var getDemand = model.Calls[0].Tools!.Single(tool => tool.Name == "getDemand");
        Assert.Equal(
            "programmatic",
            getDemand
                .ProviderOptionsElement!.Value.GetProperty("test")
                .GetProperty("allowedCallers")[0]
                .GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/generate-text.test.ts::experimental_toolCallers::distinguishes the direct marker from a caller named direct",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Distinguishes_the_direct_marker_from_a_caller_named_direct()
    {
        var model = new TestLanguageModel { OnGenerate = _ => ToolCall("call-1", "direct", "{}") };
        var directCaller = ToolCallerUtils.ToolCaller(
            Tool.Function("direct", null, EmptySchema, (_, _) => Task.FromResult("null")),
            ToolCallerDefinition.CreateLocal(tools => Names("direct", tools))
        );

        var result = await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = model,
                    Tools = [directCaller, Inventory()],
                    ExperimentalToolCallers = Callers(
                        "getInventory",
                        "direct",
                        ToolCallerConfiguration.DirectToolCall
                    ),
                    Prompt = "Check inventory.",
                }
            );

        Assert.Equal(
            new[] { "direct", "getInventory" },
            model.Calls[0].Tools!.Select(tool => tool.Name)
        );
        Assert.Equal("[\"getInventory\"]", result.ToolResults[0].OutputJson);
    }
}
