// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Gateway;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Testing;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>Port of <c>stream-text.test.ts</c> &gt; <c>options.experimental_toolCallers</c>.</summary>
public sealed class OptionsExperimentalToolCallersTests
{
    private const string EmptySchema = "{\"type\":\"object\"}";

    private const string SkuSchema =
        "{\"type\":\"object\",\"properties\":{\"sku\":{\"type\":\"string\"}},\"required\":[\"sku\"]}";

    private static AiClient Client() =>
        new(GatewayProvider.Create(new GatewayOptions { ApiKey = "test" }));

    private static async IAsyncEnumerable<LanguageModelStreamPart> Stream(
        params LanguageModelStreamPart[] parts
    )
    {
        foreach (var part in parts)
        {
            yield return part;
        }

        await Task.CompletedTask;
    }

    private static LanguageModelStreamPart Finish(FinishReason reason) =>
        new FinishStreamPart(reason, new LanguageModelUsage(3, 10, 13));

    private static TestLanguageModel StopModel() =>
        new() { StreamParts = [Finish(FinishReason.Stop)] };

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.experimental_toolCallers::late-binds local caller tools and hides local-only callees",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Late_binds_local_caller_tools_and_hides_local_only_callees()
    {
        var model = new TestLanguageModel
        {
            StreamParts =
            [
                new ToolCallStreamPart("call-1", "code_mode", "{}"),
                Finish(FinishReason.ToolCalls),
            ],
        };
        var localCaller = ToolCallerUtils.ToolCaller(
            Tool.Function("code_mode", null, EmptySchema, (_, _) =>
                throw new InvalidOperationException("Caller was not bound.")
            ),
            ToolCallerDefinition.CreateLocal(tools =>
                Tool.Function("code_mode", null, EmptySchema, (_, _) =>
                    Task.FromResult(JsonSerializer.Serialize(tools.Select(tool => tool.Name)))
                )
            )
        );

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Tools =
                    [
                        localCaller,
                        Tool.Function("getInventory", null, SkuSchema, (_, _) =>
                            Task.FromResult("{\"availableUnits\":42}")
                        ),
                    ],
                    ExperimentalToolCallers = new Dictionary<string, IReadOnlyList<string>>
                    {
                        ["getInventory"] = ["code_mode"],
                    },
                    Prompt = "Check inventory.",
                }
            );

        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        Assert.Equal(new[] { "code_mode" }, model.Calls[0].Tools!.Select(tool => tool.Name));
        Assert.Contains(parts.OfType<ToolResultPart>(), part =>
            part.Result.ToolName == "code_mode" && part.Result.OutputJson == "[\"getInventory\"]"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.experimental_toolCallers::announces local caller tools in a message while preserving the caller definition",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Announces_local_caller_tools_in_a_message_while_preserving_the_caller_definition()
    {
        var model = StopModel();
        Tool Caller(string description) =>
            Tool.Function("code_mode", description, EmptySchema, (_, _) => Task.FromResult("null"));
        var localCaller = ToolCallerUtils.ToolCaller(
            Caller("Stable caller description."),
            ToolCallerDefinition.CreateLocal(
                _ => Caller("Bound caller description."),
                tools =>
                    "Available caller tools: " + string.Join(", ", tools.Select(t => t.Name)) + "."
            )
        );

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Tools =
                    [
                        localCaller,
                        Tool.Function("getInventory", null, SkuSchema, (_, _) =>
                            Task.FromResult("{}")
                        ),
                    ],
                    ExperimentalToolCallers = new Dictionary<string, IReadOnlyList<string>>
                    {
                        ["getInventory"] = ["code_mode"],
                    },
                    Prompt = "Check inventory.",
                }
            );

        await foreach (var _ in result.Stream()) { }

        var modelTool = Assert.Single(model.Calls[0].Tools!);
        Assert.Equal("code_mode", modelTool.Name);
        Assert.Equal("Stable caller description.", modelTool.Description);
        Assert.Contains(
            model
                .Calls[0]
                .Prompt.OfType<UserModelMessage>()
                .Select(m =>
                    string.Concat(m.Content.OfType<TextContentPart>().Select(p => p.Text))
                ),
            text => text == "Available caller tools: getInventory."
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.experimental_toolCallers::adds provider caller options while preserving direct access",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Adds_provider_caller_options_while_preserving_direct_access()
    {
        var model = StopModel();
        var providerCaller = ToolCallerUtils.ToolCaller(
            Tool.Function("programmatic", null, EmptySchema, (_, _) => Task.FromResult("null")),
            ToolCallerDefinition.CreateProvider(_ =>
                JsonDocument
                    .Parse("{\"test\":{\"allowedCallers\":[\"programmatic\"]}}")
                    .RootElement.Clone()
            )
        );

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Tools =
                    [
                        providerCaller,
                        Tool.Function("getDemand", null, SkuSchema, (_, _) =>
                            Task.FromResult("{}")
                        ),
                    ],
                    ExperimentalToolCallers = new Dictionary<string, IReadOnlyList<string>>
                    {
                        ["getDemand"] =
                        [
                            Vercel.AI.GenerateText.ToolCallerConfiguration.DirectToolCall,
                            "programmatic",
                        ],
                    },
                    Prompt = "Check demand.",
                }
            );

        await foreach (var _ in result.Stream()) { }

        var getDemand = model.Calls[0].Tools!.Single(tool => tool.Name == "getDemand");
        Assert.Equal(
            "programmatic",
            getDemand
                .ProviderOptionsElement!.Value.GetProperty("test")
                .GetProperty("allowedCallers")[0]
                .GetString()
        );
    }
}
