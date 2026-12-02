// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.GenerateText.ToolExecutionCallbackSupport;

namespace Vercel.AI.Tests.StreamText;

/// <summary>Port of <c>stream-text.test.ts</c> &gt; <c>options.onToolExecutionEnd</c>.</summary>
public sealed class OptionsOnToolExecutionEndTests
{
    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.onToolExecutionEnd::should use experimental_onToolCallFinish as a fallback"
    )]
    public async Task Should_use_experimental_onToolCallFinish_as_a_fallback()
    {
        var callOrder = new List<string>();
#pragma warning disable CS0618 // the Experimental* callbacks are the deprecated aliases
        await ConsumeAsync(
            Client()
                .StreamTextAsync(
                    new StreamTextOptions
                    {
                        Model = StreamModel(("call-1", "{ \"value\": \"test\" }")),
                        Prompt = "test-input",
                        Tools = new[] { Tool1() },
                        ExperimentalOnToolCallFinish = (_, _) =>
                        {
                            callOrder.Add("experimental_onToolCallFinish");
                            return Task.CompletedTask;
                        },
                    }
                )
        );
#pragma warning restore CS0618

        Assert.Equal(new[] { "experimental_onToolCallFinish" }, callOrder);
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.onToolExecutionEnd::should prefer onToolExecutionEnd over experimental_onToolCallFinish"
    )]
    public async Task Should_prefer_onToolExecutionEnd_over_experimental_onToolCallFinish()
    {
        var callOrder = new List<string>();
#pragma warning disable CS0618 // the Experimental* callbacks are the deprecated aliases
        await ConsumeAsync(
            Client()
                .StreamTextAsync(
                    new StreamTextOptions
                    {
                        Model = StreamModel(("call-1", "{ \"value\": \"test\" }")),
                        Prompt = "test-input",
                        Tools = new[] { Tool1() },
                        ExperimentalOnToolCallFinish = (_, _) =>
                        {
                            callOrder.Add("experimental_onToolCallFinish");
                            return Task.CompletedTask;
                        },
                        OnToolExecutionEnd = (_, _) =>
                        {
                            callOrder.Add("onToolExecutionEnd");
                            return Task.CompletedTask;
                        },
                    }
                )
        );
#pragma warning restore CS0618

        Assert.Equal(new[] { "onToolExecutionEnd" }, callOrder);
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.onToolExecutionEnd::should be called with correct data on success",
        Coverage = UpstreamCoverage.Partial,
        Note = "The port uses a real clock, so upstream's toolExecutionMs of 0 is not checked (the positive toolExecutionMs test covers the field), and ExecutedTool has no input, so toolOutput.input is not checked."
    )]
    public async Task Should_be_called_with_correct_data_on_success()
    {
        var events = new List<ToolExecutionEndEvent>();
        await ConsumeAsync(
            Client()
                .StreamTextAsync(
                    new StreamTextOptions
                    {
                        Model = StreamModel(("call-1", "{ \"value\": \"test-arg\" }")),
                        Prompt = "test-input",
                        GenerateCallId = () => "test-telemetry-call-id",
                        Tools = new[] { Tool1() },
                        OnToolExecutionEnd = (e, _) =>
                        {
                            events.Add(e);
                            return Task.CompletedTask;
                        },
                    }
                )
        );

        var end = Assert.Single(events);
        Assert.Equal("call-1", end.ToolCall.ToolCallId);
        Assert.Equal("tool1", end.ToolCall.ToolName);
        Assert.Equal(
            "test-input",
            Assert
                .IsType<TextContentPart>(
                    Assert.Single(
                        Assert.IsType<UserModelMessage>(Assert.Single(end.Messages)).Content
                    )
                )
                .Text
        );
        Assert.False(end.ToolOutput.IsError);
        Assert.Equal("call-1", end.ToolOutput.ToolCallId);
        Assert.Equal("test-arg-result", end.ToolOutput.OutputJson);
        Assert.All(events, e =>
        {
            Assert.Equal("test-telemetry-call-id", e.CallId);
            Assert.Null(e.ToolContext);
        });
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.onToolExecutionEnd::should be called with error data when tool execution fails",
        Coverage = UpstreamCoverage.Partial,
        Note = "The port uses a real clock, so upstream's toolExecutionMs of 0 is not checked (the positive toolExecutionMs test covers the field), and ExecutedTool has no input, so toolOutput.input is not checked."
    )]
    public async Task Should_be_called_with_error_data_when_tool_execution_fails()
    {
        var events = new List<ToolExecutionEndEvent>();
        await ConsumeAsync(
            Client()
                .StreamTextAsync(
                    new StreamTextOptions
                    {
                        Model = StreamModel(("call-1", "{ \"value\": \"test\" }")),
                        Prompt = "test-input",
                        GenerateCallId = () => "test-telemetry-call-id",
                        Tools = new[]
                        {
                            Tool1(
                                (_, _) =>
                                    throw new InvalidOperationException("Tool execution failed")
                            ),
                        },
                        OnToolExecutionEnd = (e, _) =>
                        {
                            events.Add(e);
                            return Task.CompletedTask;
                        },
                    }
                )
        );

        var end = Assert.Single(events);
        Assert.Equal("call-1", end.ToolCall.ToolCallId);
        Assert.True(end.ToolOutput.IsError);
        Assert.Contains("Tool execution failed", end.ToolOutput.OutputJson);
        Assert.All(events, e =>
        {
            Assert.Equal("test-telemetry-call-id", e.CallId);
            Assert.Null(e.ToolContext);
        });
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.onToolExecutionEnd::should have a positive toolExecutionMs",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_have_a_positive_toolExecutionMs()
    {
        var events = new List<ToolExecutionEndEvent>();
        await ConsumeAsync(
            Client()
                .StreamTextAsync(
                    new StreamTextOptions
                    {
                        Model = StreamModel(("call-1", "{ \"value\": \"test\" }")),
                        Prompt = "test-input",
                        Tools = new[]
                        {
                            Tool1(
                                async (_, token) =>
                                {
                                    await Task.Delay(20, token);
                                    return "result";
                                }
                            ),
                        },
                        OnToolExecutionEnd = (e, _) =>
                        {
                            events.Add(e);
                            return Task.CompletedTask;
                        },
                    }
                )
        );

        Assert.True(Assert.Single(events).ToolExecutionTime > TimeSpan.Zero);
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.onToolExecutionEnd::should not break generation when callback throws",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_break_generation_when_callback_throws()
    {
        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = StreamModel(("call-1", "{ \"value\": \"test\" }")),
                    Prompt = "test-input",
                    Tools = new[] { Tool1() },
                    OnToolExecutionEnd = (_, _) =>
                        throw new InvalidOperationException("callback error"),
                }
            );
        await ConsumeAsync(result);
        var steps = await result.Steps;

        var toolResult = Assert.Single(steps[0].ToolResults);
        Assert.Equal("test-result", toolResult.OutputJson);
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.onToolExecutionEnd::should not fire for tools without execute",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_fire_for_tools_without_execute()
    {
        var events = new List<ToolExecutionEndEvent>();
        await ConsumeAsync(
            Client()
                .StreamTextAsync(
                    new StreamTextOptions
                    {
                        Model = StreamModel(("call-1", "{ \"value\": \"test\" }")),
                        Prompt = "test-input",
                        Tools = new[] { Tool1(withExecute: false) },
                        OnToolExecutionEnd = (e, _) =>
                        {
                            events.Add(e);
                            return Task.CompletedTask;
                        },
                    }
                )
        );

        Assert.Empty(events);
    }
}
