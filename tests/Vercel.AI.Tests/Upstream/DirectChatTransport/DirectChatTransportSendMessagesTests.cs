// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.AspNetCore;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.GenerateTextSteering;
using Vercel.AI.Ui;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.DirectChatTransport.DirectChatTransportSupport;
using Transport = Vercel.AI.Ui.DirectChatTransport;

namespace Vercel.AI.Tests.Upstream.DirectChatTransport;

/// <summary>Port of <c>direct-chat-transport.test.ts</c> &gt; <c>DirectChatTransport</c> &gt; <c>sendMessages</c>.</summary>
public sealed class DirectChatTransportSendMessagesTests
{
    private const string Prefix =
        "packages/ai/src/ui/direct-chat-transport.test.ts::DirectChatTransport > sendMessages::";

    [Fact]
    [UpstreamTest(
        Prefix + "should stream text response from agent",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_text_response_from_agent()
    {
        var transport = new Transport(
            new DirectChatTransportOptions { Agent = CreateAgent(MockModel()) }
        );

        var chunks = await ToList(
            await transport.SendMessagesAsync(Send([UserText("msg-1", "Hello!")]))
        );

        // Check for text streaming chunks
        Assert.Contains(chunks, chunk =>
            (string?)chunk["type"] is "text-start" or "text-delta" or "text-end"
        );

        // Check we got text deltas with content
        var textDeltas = chunks
            .Where(chunk => (string?)chunk["type"] == "text-delta")
            .Select(chunk => (string?)chunk["delta"])
            .ToList();
        Assert.Equal(["Hello", ", ", "world!"], textDeltas);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose UI step snapshots through shared stream options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_UI_step_snapshots_through_shared_stream_options()
    {
        var events = new List<UIMessageStreamOnStepEndEvent>();
        var transport = new Transport(
            new DirectChatTransportOptions
            {
                Agent = CreateAgent(MockModel()),
                UIMessageStreamOptions = new UIMessageStreamOptions
                {
                    GenerateMessageId = () => "assistant-1",
                    MessageMetadata = part =>
                        part is StepFinishPart finish
                            ? Json(
                                JsonSerializer.Serialize(
                                    new { totalTokens = finish.Step.Usage.TotalTokens }
                                )
                            )
                            : null,
                    OnStepEnd = e =>
                    {
                        events.Add(e);
                        return Task.CompletedTask;
                    },
                },
            }
        );

        await ToList(await transport.SendMessagesAsync(Send([UserText("user-1", "Hello")])));

        var call = Assert.Single(events);
        Assert.False(call.IsContinuation);
        Assert.Equal("assistant-1", call.ResponseMessage.Id);
        Assert.Equal(
            13,
            call.ResponseMessage.Metadata!.Value.GetProperty("totalTokens").GetInt32()
        );
        Assert.Equal(2, call.ResponseMessage.Parts.Count);
        Assert.IsType<StepStartUIPart>(call.ResponseMessage.Parts[0]);
        var text = Assert.IsType<TextUIPart>(call.ResponseMessage.Parts[1]);
        Assert.Equal("Hello, world!", text.Text);
        Assert.Equal("done", text.State);
    }

    [Fact]
    [UpstreamTest(Prefix + "should pass abortSignal to agent", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_abortSignal_to_agent()
    {
        var model = SimpleModel("test");
        var transport = new Transport(
            new DirectChatTransportOptions { Agent = CreateAgent(model) }
        );
        var abortController = new AbortController();

        await ToList(
            await transport.SendMessagesAsync(
                Send([UserText("msg-1", "Hello!")], abortSignal: abortController.Signal)
            )
        );

        Assert.Same(abortController.Signal, Assert.Single(model.Calls).AbortSignal);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass agent options to agent",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_agent_options_to_agent()
    {
        var model = SimpleModel("test");
        var agent = new Agent<CustomOptions>(
            new AgentOptions<CustomOptions>
            {
                Model = model,
                PrepareCall = (call, options) =>
                {
                    call.ProviderOptions = new Dictionary<string, JsonElement>
                    {
                        ["custom"] = Json(
                            JsonSerializer.Serialize(new { value = options.CustomOption })
                        ),
                    };
                    return call;
                },
            },
            SteeringTestSupport.Client()
        );
        var transport = new DirectChatTransport<CustomOptions>(
            new DirectChatTransportOptions<CustomOptions>
            {
                Agent = agent,
                Options = new CustomOptions("test-value"),
            }
        );

        await ToList(await transport.SendMessagesAsync(Send([UserText("msg-1", "Hello!")])));

        var providerOptions = Assert.Single(model.Calls).ProviderOptions!;
        Assert.Equal("test-value", providerOptions["custom"].GetProperty("value").GetString());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should apply UIMessageStreamOptions",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_apply_UIMessageStreamOptions()
    {
        var model = new Vercel.AI.Testing.TestLanguageModel
        {
            StreamParts =
            [
                new StreamStartStreamPart([]),
                new ResponseMetadataStreamPart("id-0", "mock-model-id", DateTimeOffset.UnixEpoch),
                new ReasoningStartStreamPart("r1"),
                new ReasoningDeltaStreamPart("r1", "thinking..."),
                new ReasoningEndStreamPart("r1"),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "result"),
                new TextEndStreamPart("1"),
                new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(1, 1, 2), "stop"),
            ],
        };

        // Test with sendReasoning: true
        var transportWithReasoning = new Transport(
            new DirectChatTransportOptions
            {
                Agent = CreateAgent(model),
                UIMessageStreamOptions = new UIMessageStreamOptions { SendReasoning = true },
            }
        );

        var chunks = await ToList(
            await transportWithReasoning.SendMessagesAsync(Send([UserText("msg-1", "Hello!")]))
        );

        // With sendReasoning: true, we should see reasoning chunks
        Assert.Contains(chunks, chunk =>
            (string?)chunk["type"] is "reasoning-start" or "reasoning-delta" or "reasoning-end"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should convert UI messages to model messages correctly",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_convert_UI_messages_to_model_messages_correctly()
    {
        var model = SimpleModel("response");
        var transport = new Transport(
            new DirectChatTransportOptions { Agent = CreateAgent(model) }
        );

        await ToList(
            await transport.SendMessagesAsync(
                Send([
                    UserText("msg-1", "First message"),
                    new UIMessage(UIMessageRole.Assistant, [new TextUIPart("Assistant reply")])
                    {
                        Id = "msg-2",
                    },
                    UserText("msg-3", "Second message"),
                ])
            )
        );

        var prompt = Assert.Single(model.Calls).Prompt;
        Assert.Equal(3, prompt.Count);
        Assert.Equal(
            "First message",
            Assert
                .IsType<TextContentPart>(
                    Assert.Single(Assert.IsType<UserModelMessage>(prompt[0]).Content)
                )
                .Text
        );
        Assert.Equal("Assistant reply", Assert.IsType<AssistantModelMessage>(prompt[1]).Text);
        Assert.Equal(
            "Second message",
            Assert
                .IsType<TextContentPart>(
                    Assert.Single(Assert.IsType<UserModelMessage>(prompt[2]).Content)
                )
                .Text
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw error for invalid messages",
        Coverage = UpstreamCoverage.Covered,
        Note = "UIMessage.Id cannot be missing in C#, so the invalid message is one without parts."
    )]
    public async Task Should_throw_error_for_invalid_messages()
    {
        var transport = new Transport(
            new DirectChatTransportOptions { Agent = CreateAgent(MockModel()) }
        );

        await Assert.ThrowsAnyAsync<Exception>(() =>
            transport.SendMessagesAsync(
                Send([
                    // Missing id cannot be expressed on a typed message - a message without parts is invalid too
                    new UIMessage(UIMessageRole.User, []) { Id = "msg-1" },
                ])
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should reject stale terminal input for a currently available tool",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_stale_terminal_input_for_a_currently_available_tool()
    {
        var transport = new Transport(
            new DirectChatTransportOptions { Agent = CreateAgent(MockModel(), [CurrentTool()]) }
        );

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            transport.SendMessagesAsync(
                Send([
                    new UIMessage(
                        UIMessageRole.Assistant,
                        [
                            new ToolUIPart("current", "call-1", ToolUIPartState.OutputAvailable)
                            {
                                Input = Json("""{"previous":"value"}"""),
                                Output = Json("""{"result":"done"}"""),
                            },
                        ]
                    )
                    {
                        Id = "assistant-1",
                    },
                ])
            )
        );

        Assert.Contains("Type validation failed for messages[0].parts[0].input", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should continue with terminal tool history without exposing output when tools are omitted",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_continue_with_terminal_tool_history_without_exposing_output_when_tools_are_omitted()
    {
        var model = MockModel();
        var transport = new Transport(
            new DirectChatTransportOptions { Agent = CreateAgent(model) }
        );

        var stream = await transport.SendMessagesAsync(
            Send([
                new UIMessage(
                    UIMessageRole.Assistant,
                    [
                        new ToolUIPart("removed", "call-1", ToolUIPartState.OutputAvailable)
                        {
                            Input = Json("""{"previous":"value"}"""),
                            Output = Json("""{"result":"done"}"""),
                        },
                    ]
                )
                {
                    Id = "assistant-1",
                },
                UserText("user-1", "continue"),
            ])
        );

        await ToList(stream);

        var prompt = Assert.Single(model.Calls).Prompt;
        Assert.Equal(3, prompt.Count);
        var call = Assert.Single(Assert.IsType<AssistantModelMessage>(prompt[0]).ToolCalls);
        Assert.Equal("call-1", call.ToolCallId);
        Assert.Equal("removed", call.ToolName);
        Assert.Equal("value", Json(call.ArgumentsJson).GetProperty("previous").GetString());
        var result = Assert.IsType<ToolModelMessage>(prompt[1]);
        Assert.Equal("call-1", result.ToolCallId);
        Assert.Equal("removed", result.ToolName);
        Assert.Equal("text", result.OutputType);
        Assert.Equal(
            "Tool output omitted because the tool is no longer available.",
            result.OutputJson
        );
        Assert.Equal(
            "continue",
            Assert
                .IsType<TextContentPart>(
                    Assert.Single(Assert.IsType<UserModelMessage>(prompt[2]).Content)
                )
                .Text
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should continue an approved tool call when onEnd is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_continue_an_approved_tool_call_when_onEnd_is_provided()
    {
        var executions = 0;
        UIMessage? responseMessage = null;
        bool? isContinuation = null;

        var lookup = new Tool(
            "lookup",
            null,
            Json("""{"type":"object","properties":{}}"""),
            (input, _) =>
            {
                executions++;
                return Task.FromResult("ok");
            }
        )
        {
            NeedsApproval = true,
        };
        var transport = new Transport(
            new DirectChatTransportOptions
            {
                Agent = CreateAgent(MockModel(), [lookup]),
                UIMessageStreamOptions = new UIMessageStreamOptions
                {
                    OnEnd = e =>
                    {
                        responseMessage = e.ResponseMessage;
                        isContinuation = e.IsContinuation;
                        return Task.CompletedTask;
                    },
                },
            }
        );

        var chunks = await ToList(
            await transport.SendMessagesAsync(
                Send(
                    [
                        UserText("user-1", "Run the lookup."),
                        new UIMessage(
                            UIMessageRole.Assistant,
                            [
                                new ToolUIPart(
                                    "lookup",
                                    "call-1",
                                    ToolUIPartState.ApprovalResponded
                                )
                                {
                                    Input = Json("{}"),
                                    Approval = new ToolUIApproval("approval-1") { Approved = true },
                                },
                            ]
                        )
                        {
                            Id = "assistant-1",
                        },
                    ],
                    messageId: "assistant-1"
                )
            )
        );

        Assert.Equal(1, executions);
        Assert.Contains(chunks, chunk =>
            (string?)chunk["type"] == "tool-output-available"
            && (string?)chunk["toolCallId"] == "call-1"
            && (string?)chunk["output"] == "ok"
        );
        Assert.True(isContinuation);
        Assert.Equal("assistant-1", responseMessage!.Id);
        var tool = Assert.Single(responseMessage.Parts.OfType<ToolUIPart>());
        Assert.Equal("lookup", tool.ToolName);
        Assert.Equal("call-1", tool.ToolCallId);
        Assert.Equal(ToolUIPartState.OutputAvailable, tool.State);
        Assert.Equal("ok", tool.Output!.Value.GetString());
        Assert.Contains(responseMessage.Parts.OfType<TextUIPart>(), part =>
            part.Text == "Hello, world!"
        );
    }

    private sealed record CustomOptions(string CustomOption);

    private static Tool CurrentTool() =>
        new(
            "current",
            null,
            Json(
                """{"type":"object","properties":{"current":{"type":"string"}},"required":["current"]}"""
            ),
            null
        )
        {
            OutputSchema = Json(
                """{"type":"object","properties":{"result":{"type":"string"}},"required":["result"]}"""
            ),
        };
}
