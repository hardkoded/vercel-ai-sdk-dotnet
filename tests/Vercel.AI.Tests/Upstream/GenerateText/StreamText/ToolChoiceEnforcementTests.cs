// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Gateway;
using Vercel.AI.GenerateText;
using Vercel.AI.Provider;
using Vercel.AI.Testing;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>
/// Port of <c>stream-text.test.ts</c> &gt; <c>streamText &gt; result.stream &gt; tool choice enforcement</c>.
/// </summary>
public sealed class ToolChoiceEnforcementTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > result.stream > tool choice enforcement::";

    public static IEnumerable<object[]> NoneToolChoiceCases() =>
        [
            [ToolChoice.None, null!, FinishReason.Stop],
            [ToolChoice.None, null!, FinishReason.ToolCalls],
            [ToolChoice.None, null!, FinishReason.Interrupted],
            [ToolChoice.Auto, ToolChoice.None, FinishReason.ToolCalls],
        ];

    private static Tool With(Tool tool, Action<Tool> configure)
    {
        configure(tool);
        return tool;
    }

    private static AiClient Client() =>
        new(GatewayProvider.Create(new GatewayOptions { ApiKey = "test" }));

    private const string ValueSchema =
        "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}}}";

    private static LanguageModelStreamPart[] NoToolCallParts() =>
        [
            new TextStartStreamPart("1"),
            new TextDeltaStreamPart("1", "No tool call."),
            new TextEndStreamPart("1"),
            new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(3, 10, 13), "stop"),
        ];

    [Theory]
    [MemberData(nameof(NoneToolChoiceCases))]
    [UpstreamTest(
        Prefix + "should reject tool calls with none ($toolChoice, $stepToolChoice, $finishReason)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_tool_calls_with_none(
        ToolChoice toolChoice,
        ToolChoice? stepToolChoice,
        FinishReason finishReason
    )
    {
        var executed = false;
        var inputCallbacks = 0;
        var errors = new List<Exception>();
        var usage = new LanguageModelUsage(3, 10, 13);
        var model = new TestLanguageModel
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new ToolInputStartStreamPart("call-1", "tool1"),
                new ToolInputDeltaStreamPart("call-1", "{}"),
                new ToolInputEndStreamPart("call-1"),
                new ToolCallStreamPart("call-1", "tool1", "{}"),
                new FinishStreamPart(finishReason, usage, null),
            },
        };

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    Tools = new[]
                    {
                        With(
                            Tool.Function("tool1", null, "{\"type\":\"object\"}", (_, _) =>
                            {
                                executed = true;
                                return Task.FromResult("tool-result");
                            }),
                            tool =>
                            {
                                tool.OnInputStart = _ =>
                                {
                                    inputCallbacks++;
                                    return Task.CompletedTask;
                                };
                                tool.OnInputDelta = _ =>
                                {
                                    inputCallbacks++;
                                    return Task.CompletedTask;
                                };
                                tool.OnInputAvailable = _ =>
                                {
                                    inputCallbacks++;
                                    return Task.CompletedTask;
                                };
                            }
                        ),
                    },
                    ToolChoice = toolChoice,
                    PrepareStep =
                        stepToolChoice == null
                            ? null
                            : _ => new PrepareStepUpdate { ToolChoice = stepToolChoice },
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                }
            );

        await foreach (var _ in result.Stream()) { }

        var violation = Assert.IsType<ToolChoiceViolationException>(Assert.Single(errors));
        Assert.Equal("AI_ToolChoiceViolationError", violation.Name);
        Assert.Equal(
            "Model response contained a tool call even though tool choice was none.",
            violation.Message
        );
        Assert.Equal("none", violation.ToolChoice.Type);
        Assert.Equal(finishReason, violation.FinishReason);
        Assert.IsType<GeneratedToolCall>(Assert.Single(violation.Content));
        Assert.Equal(FinishReason.Error, await result.FinishReason);
        var resolvedUsage = await result.Usage;
        Assert.Equal(3, resolvedUsage.InputTokens);
        Assert.Equal(10, resolvedUsage.OutputTokens);
        Assert.Equal(13, resolvedUsage.TotalTokens);
        Assert.False(executed);
        Assert.Equal(0, inputCallbacks);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should withhold tool parts with none and not repair or refine tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_withhold_tool_parts_with_none_and_not_repair_or_refine_tool_calls()
    {
        var repaired = false;
        var refined = false;
        var model = new TestLanguageModel
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new ToolInputStartStreamPart("call-1", "tool1"),
                new ToolInputDeltaStreamPart("call-1", "invalid"),
                new ToolInputEndStreamPart("call-1"),
                new ToolCallStreamPart("call-1", "tool1", "invalid json"),
                new ToolCallStreamPart("call-2", "tool2", "{\"value\":\"x\"}"),
                new ToolCallStreamPart("call-3", "web_search", "{}")
                {
                    ProviderExecuted = true,
                    Dynamic = true,
                },
                new ToolResultStreamPart(
                    "call-3",
                    "web_search",
                    JsonDocument.Parse("{\"ok\":true}").RootElement.Clone()
                ),
                new FinishStreamPart(
                    FinishReason.ToolCalls,
                    new LanguageModelUsage(3, 10, 13),
                    null
                ),
            },
        };
        StreamTextResult Start() =>
            Client()
                .StreamTextAsync(
                    new StreamTextOptions
                    {
                        Model = model,
                        Prompt = "test-input",
                        Tools = new[]
                        {
                            // client-side tools without execute:
                            Tool.Function(
                                "tool1",
                                null,
                                "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}}}",
                                null
                            ),
                            Tool.Function(
                                "tool2",
                                null,
                                "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}}}",
                                null
                            ),
                        },
                        ToolChoice = ToolChoice.None,
                        RepairToolCall = _ =>
                        {
                            repaired = true;
                            return Task.FromResult<GeneratedToolCall?>(null);
                        },
                        RefineToolInput = new Dictionary<
                            string,
                            Func<JsonElement, CancellationToken, Task<JsonElement>>
                        >
                        {
                            ["tool2"] = (input, _) =>
                            {
                                refined = true;
                                return Task.FromResult(input);
                            },
                        },
                        OnError = (_, _) => Task.CompletedTask,
                    }
                );

        var fullStreamTypes = new List<string>();
        await foreach (var part in Start().Stream())
        {
            fullStreamTypes.Add(part.Type);
        }

        using var body = new MemoryStream();
        await Vercel.AI.AspNetCore.UIMessageStreamResult.WriteAsync(Start(), body);
        var uiStreamTypes = Encoding
            .UTF8.GetString(body.ToArray())
            .Split(new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries)
            .Select(frame => frame.Substring("data: ".Length))
            .Where(data => data != "[DONE]")
            .Select(data => JsonNode.Parse(data)!["type"]!.GetValue<string>())
            .ToList();

        Assert.Contains("error", fullStreamTypes);
        Assert.Contains("error", uiStreamTypes);
        Assert.DoesNotContain(fullStreamTypes, type =>
            type.StartsWith("tool-", StringComparison.Ordinal)
        );
        Assert.DoesNotContain(uiStreamTypes, type =>
            type.StartsWith("tool-", StringComparison.Ordinal)
        );
        Assert.False(repaired);
        Assert.False(refined);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should allow prepareStep to replace none with auto",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_allow_prepareStep_to_replace_none_with_auto()
    {
        var executed = 0;
        var inputAvailable = 0;
        var errors = new List<Exception>();
        var model = new TestLanguageModel
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new ToolCallStreamPart("call-1", "tool1", "{}"),
                new FinishStreamPart(
                    FinishReason.ToolCalls,
                    new LanguageModelUsage(3, 10, 13),
                    null
                ),
            },
        };

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    Tools = new[]
                    {
                        With(
                            Tool.Function("tool1", null, "{\"type\":\"object\"}", (_, _) =>
                            {
                                executed++;
                                return Task.FromResult("tool-result");
                            }),
                            tool =>
                            {
                                tool.OnInputAvailable = _ =>
                                {
                                    inputAvailable++;
                                    return Task.CompletedTask;
                                };
                            }
                        ),
                    },
                    ToolChoice = ToolChoice.None,
                    PrepareStep = _ => new PrepareStepUpdate { ToolChoice = ToolChoice.Auto },
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                }
            );

        await foreach (var _ in result.Stream()) { }

        Assert.Equal(1, executed);
        Assert.Equal(1, inputAvailable);
        Assert.Empty(errors);
    }

    public static IEnumerable<object[]> ToolChoices() =>
        [
            [ToolChoice.Required],
            [ToolChoice.Tool("tool1")],
        ];

    [Theory]
    [MemberData(nameof(ToolChoices))]
    [UpstreamTest(
        Prefix + "should preserve interrupted output without enforcing tool choice %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_interrupted_output_without_enforcing_tool_choice(
        ToolChoice toolChoice
    )
    {
        var errors = new List<Exception>();
        var onEnd = new List<GenerateTextEndEvent>();
        var onStepEnd = new List<StepResult>();
        var onLanguageModelCallEnd = new List<LanguageModelCallEndEvent>();
        using var metadata = JsonDocument.Parse("{\"test\":{\"partial\":true}}");
        var usage = new LanguageModelUsage(3, 10, 13);
        var model = new TestLanguageModel
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "Let me check"),
                new TextEndStreamPart("1"),
                new FinishStreamPart(
                    FinishReason.Interrupted,
                    usage,
                    null,
                    metadata.RootElement.Clone()
                ),
            },
        };

        var result = new AiClient(
            GatewayProvider.Create(new GatewayOptions { ApiKey = "test" })
        ).StreamTextAsync(
            new StreamTextOptions
            {
                Model = model,
                Prompt = "test-input",
                Tools = new[]
                {
                    Tool.Function("tool1", null, "{\"type\":\"object\",\"properties\":{}}", null),
                },
                ToolChoice = toolChoice,
                OnError = (error, _) =>
                {
                    errors.Add(error);
                    return Task.CompletedTask;
                },
                OnEnd = (e, _) =>
                {
                    onEnd.Add(e);
                    return Task.CompletedTask;
                },
                OnStepEnd = (e, _) =>
                {
                    onStepEnd.Add(e);
                    return Task.CompletedTask;
                },
                OnLanguageModelCallEnd = (e, _) =>
                {
                    onLanguageModelCallEnd.Add(e);
                    return Task.CompletedTask;
                },
            }
        );

        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        Assert.DoesNotContain(parts, part => part.Type == "error");
        var finishStep = Assert.IsType<StepFinishPart>(
            Assert.Single(parts, part => part.Type == "finish-step")
        );
        Assert.Equal(FinishReason.Interrupted, finishStep.Step.FinishReason);
        Assert.Null(finishStep.RawFinishReason);
        var finish = Assert.IsType<FinishPart>(Assert.Single(parts, part => part.Type == "finish"));
        Assert.Equal(FinishReason.Interrupted, finish.FinishReason);
        Assert.Equal("Let me check", await result.Text);
        Assert.Equal(FinishReason.Interrupted, await result.FinishReason);
        Assert.Equal(13, (await result.Usage).TotalTokens);
        Assert.True(
            (await result.Steps)[0]
                .ProviderMetadata!.Value.GetProperty("test")
                .GetProperty("partial")
                .GetBoolean()
        );
        Assert.Empty(errors);
        Assert.Equal(FinishReason.Interrupted, Assert.Single(onEnd).FinishReason);
        Assert.Equal(FinishReason.Interrupted, Assert.Single(onStepEnd).FinishReason);
        Assert.Equal(FinishReason.Interrupted, Assert.Single(onLanguageModelCallEnd).FinishReason);

        var chunks =
            await Upstream.GenerateText.SingleProviderExecutedToolCallAndResultTests.ReadUiChunks(
                new AiClient(
                    GatewayProvider.Create(new GatewayOptions { ApiKey = "test" })
                ).StreamTextAsync(
                    new StreamTextOptions
                    {
                        Model = model,
                        Prompt = "test-input",
                        Tools = new[]
                        {
                            Tool.Function(
                                "tool1",
                                null,
                                "{\"type\":\"object\",\"properties\":{}}",
                                null
                            ),
                        },
                        ToolChoice = toolChoice,
                    }
                )
            );
        Assert.Contains(chunks, chunk =>
            chunk!["type"]!.GetValue<string>() == "finish"
            && chunk["finishReason"]!.GetValue<string>() == "interrupted"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should surface an error when a required tool choice produces no tool call",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_surface_an_error_when_a_required_tool_choice_produces_no_tool_call()
    {
        var errors = new List<Exception>();
        var model = new TestLanguageModel
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new ReasoningStartStreamPart("1"),
                new ReasoningDeltaStreamPart("1", "I will not call the tool."),
                new ReasoningEndStreamPart("1"),
                new TextStartStreamPart("2"),
                new TextDeltaStreamPart("2", "No tool call."),
                new TextEndStreamPart("2"),
                new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(3, 10, 13), "stop"),
            },
        };

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    Tools = new[] { Tool.Function("tool1", null, ValueSchema, null) },
                    ToolChoice = ToolChoice.Required,
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                }
            );

        await foreach (var _ in result.Stream()) { }

        var violation = Assert.IsType<ToolChoiceViolationException>(Assert.Single(errors));
        Assert.Equal("AI_ToolChoiceViolationError", violation.Name);
        Assert.Equal(
            "Model response did not contain a tool call even though tool choice was required.",
            violation.Message
        );
        Assert.Equal("required", violation.ToolChoice.Type);
        Assert.Equal(FinishReason.Stop, violation.FinishReason);
        Assert.Equal("test", violation.Provider);
        Assert.Equal("test", violation.ModelId);
        Assert.Collection(
            violation.Content,
            part =>
                Assert.Equal(
                    "I will not call the tool.",
                    Assert.IsType<GeneratedReasoning>(part).Text
                ),
            part => Assert.Equal("No tool call.", Assert.IsType<GeneratedText>(part).Text)
        );
        Assert.Equal(FinishReason.Error, await result.FinishReason);
        var usage = await result.Usage;
        Assert.Equal(3, usage.InputTokens);
        Assert.Equal(10, usage.OutputTokens);
        Assert.Equal(13, usage.TotalTokens);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should surface an error when a different tool is called instead of the required tool",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_surface_an_error_when_a_different_tool_is_called_instead_of_the_required_tool()
    {
        var errors = new List<Exception>();
        var executed = false;
        var model = new TestLanguageModel
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new ToolCallStreamPart("call-1", "tool2", "{ \"value\": \"value\" }"),
                new FinishStreamPart(
                    FinishReason.ToolCalls,
                    new LanguageModelUsage(3, 10, 13),
                    "tool_calls"
                ),
            },
        };

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    Tools = new[]
                    {
                        Tool.Function("tool1", null, ValueSchema, null),
                        Tool.Function("tool2", null, ValueSchema, (_, _) =>
                        {
                            executed = true;
                            return Task.FromResult("result");
                        }),
                    },
                    ToolChoice = ToolChoice.Tool("tool1"),
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                }
            );

        await foreach (var _ in result.Stream()) { }

        var violation = Assert.IsType<ToolChoiceViolationException>(Assert.Single(errors));
        Assert.Equal("AI_ToolChoiceViolationError", violation.Name);
        Assert.Equal(
            "Model response did not contain a call to the required tool 'tool1'.",
            violation.Message
        );
        Assert.Equal("tool1", Assert.IsType<ToolChoice.NamedChoice>(violation.ToolChoice).ToolName);
        Assert.Equal(FinishReason.ToolCalls, violation.FinishReason);
        var call = Assert.IsType<GeneratedToolCall>(Assert.Single(violation.Content));
        Assert.Equal("call-1", call.ToolCallId);
        Assert.Equal("tool2", call.ToolName);
        Assert.Equal("{ \"value\": \"value\" }", call.ArgumentsJson);
        Assert.Equal(FinishReason.Error, await result.FinishReason);
        Assert.False(executed);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should enforce the tool choice returned by prepareStep",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_enforce_the_tool_choice_returned_by_prepareStep()
    {
        var errors = new List<Exception>();
        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = new TestLanguageModel { StreamParts = NoToolCallParts() },
                    Prompt = "test-input",
                    Tools = new[] { Tool.Function("tool1", null, ValueSchema, null) },
                    ToolChoice = ToolChoice.Auto,
                    PrepareStep = _ => new PrepareStepUpdate { ToolChoice = ToolChoice.Required },
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                }
            );

        await foreach (var _ in result.Stream()) { }

        var violation = Assert.IsType<ToolChoiceViolationException>(Assert.Single(errors));
        Assert.Equal("AI_ToolChoiceViolationError", violation.Name);
        Assert.Equal("required", violation.ToolChoice.Type);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not retry a tool choice violation",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_retry_a_tool_choice_violation()
    {
        var model = new TestLanguageModel { StreamParts = NoToolCallParts() };
        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    Tools = new[] { Tool.Function("tool1", null, ValueSchema, null) },
                    ToolChoice = ToolChoice.Required,
                    StreamRetries = 1,
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        await foreach (var _ in result.Stream()) { }

        Assert.Single(model.Calls);
    }
}
