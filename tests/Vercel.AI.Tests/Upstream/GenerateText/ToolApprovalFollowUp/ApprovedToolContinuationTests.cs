// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.GenerateText;
using Vercel.AI.Provider;
using Vercel.AI.Testing;
using Vercel.AI.Ui;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.GenerateText.GenerateText.ToolExecutionApprovalSupport;

namespace Vercel.AI.Tests.Upstream.GenerateText.ToolApprovalFollowUp;

/// <summary>Port of <c>tool-approval-follow-up.test.ts</c> &gt; <c>%s approved tool continuation</c>, </summary>
public sealed class ApprovedToolContinuationTests
{
    private const string Id =
        "packages/ai/src/generate-text/tool-approval-follow-up.test.ts::%s approved tool continuation::";

    [Theory]
    [InlineData("generateText", false)]
    [InlineData("generateText", true)]
    [InlineData("streamText", false)]
    [InlineData("streamText", true)]
    [UpstreamTest(
        Id
            + "should isolate in-place refinement during signed approval replay (schema input supplied: %s)",
        Commit = "3c09e0011c718c33f9287c5487c1f95190aeb772",
        Coverage = UpstreamCoverage.Partial,
        Note = "A JsonElement is immutable, so a refineToolInput function cannot change its input in place. It returns a changed input instead, which has the same effect on the comparison with the approved input."
    )]
    public async Task Should_isolate_in_place_refinement_during_signed_approval_replay(
        string api,
        bool hasInputSchemaInput
    )
    {
        const string secret = "test-secret";
        const string input = "{\"counter\":{\"value\":2}}";
        var executed = new List<string>();
        var signature = ToolApprovalSignatures.SignToolApproval(
            secret,
            "approval",
            "call",
            "record",
            JsonDocument.Parse(input).RootElement
        );
        var messages = new List<ModelMessage>
        {
            new AssistantModelMessage(
                new AssistantContentPart[]
                {
                    new AssistantToolCallPart(new GeneratedToolCall("call", "record", input)),
                    new AssistantToolApprovalRequestPart("approval", "call")
                    {
                        Signature = signature,
                        InputSchemaInput = hasInputSchemaInput
                            ? JsonDocument.Parse("{\"counter\":{\"value\":1}}").RootElement.Clone()
                            : null,
                    },
                }
            ),
            new ToolApprovalResponseModelMessage("approval", true),
        };
        var originalCount = messages.Count;
        var model = new TestLanguageModel
        {
            OnGenerate = _ => Text("OK"),
            StreamParts = new LanguageModelStreamPart[]
            {
                new StreamStartStreamPart(null),
                new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(3, 10, 13), null),
            },
        };
        var tool = Tool.Function("record", null, "{\"type\":\"object\"}", (arguments, _) =>
        {
            executed.Add(arguments.GetRawText());
            return Task.FromResult("recorded");
        });
        var refine = new Dictionary<string, Func<JsonElement, CancellationToken, Task<JsonElement>>>
        {
            ["record"] = (value, _) =>
            {
                var bumped = value.GetProperty("counter").GetProperty("value").GetInt32() + 1;
                using var document = JsonDocument.Parse("{\"counter\":{\"value\":" + bumped + "}}");
                return Task.FromResult(document.RootElement.Clone());
            },
        };

        var responseMessages = await RunAsync(
            api,
            new GenerateTextOptions
            {
                Model = model,
                Tools = new[] { tool },
                ExperimentalToolApprovalSecret = secret,
                RefineToolInput = refine,
                ToolApproval = new ToolApprovalConfiguration { { "record", "user-approval" } },
                Messages = messages,
            }
        );

        Assert.Equal(hasInputSchemaInput ? 1 : 0, executed.Count);
        if (hasInputSchemaInput)
        {
            Assert.Equal(
                "{\"counter\":{\"value\":2}}",
                Assert.Single(executed).Replace(" ", string.Empty)
            );
        }

        Assert.Equal(originalCount, messages.Count);
        var assistant = Assert.IsType<AssistantModelMessage>(messages[0]);
        Assert.Equal(
            input,
            Assert.IsType<AssistantToolCallPart>(assistant.Parts[0]).ToolCall.ArgumentsJson
        );
        var results = responseMessages.OfType<ToolModelMessage>().ToList();
        var toolResult = Assert.Single(results);
        if (hasInputSchemaInput)
        {
            Assert.Equal("text", toolResult.OutputType);
            Assert.Equal("recorded", toolResult.OutputJson);
        }
        else
        {
            Assert.Equal("error-text", toolResult.OutputType);
            Assert.Contains("does not match the validated schema output", toolResult.OutputJson);
        }
    }

    [Theory]
    [InlineData("generateText", "toolMetadata", false)]
    [InlineData("generateText", "toolMetadata", true)]
    [InlineData("generateText", "dynamic", false)]
    [InlineData("generateText", "dynamic", true)]
    [InlineData("generateText", "title", false)]
    [InlineData("generateText", "title", true)]
    [InlineData("streamText", "toolMetadata", false)]
    [InlineData("streamText", "toolMetadata", true)]
    [InlineData("streamText", "dynamic", false)]
    [InlineData("streamText", "dynamic", true)]
    [InlineData("streamText", "title", false)]
    [InlineData("streamText", "title", true)]
    [UpstreamTest(
        Id + "should enforce the current $field policy on continuation (secret: $secret)",
        Commit = "3c09e0011c718c33f9287c5487c1f95190aeb772",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_enforce_the_current_field_policy_on_continuation(
        string api,
        string field,
        bool withSecret
    )
    {
        string? secret = withSecret ? "test-secret" : null;
        var executed = 0;
        var tool = Tool.Function("readTheme", null, "{\"type\":\"object\"}", (_, _) =>
        {
            executed++;
            return Task.FromResult("dark");
        });
        tool.Title = "Read theme";
        tool.Metadata = new Dictionary<string, JsonElement>
        {
            ["restricted"] = JsonDocument.Parse("true").RootElement.Clone(),
        };
        tool.IsDynamic = field == "dynamic";
        var emptyInput = JsonDocument.Parse("{}").RootElement.Clone();
        var signature = secret is null
            ? null
            : ToolApprovalSignatures.SignToolApproval(
                secret,
                "approval",
                "call",
                "readTheme",
                emptyInput
            );
        var messages = UIMessageConversion.ConvertToModelMessages(
            new[]
            {
                new UIMessage(
                    UIMessageRole.Assistant,
                    new UIMessagePart[]
                    {
                        new ToolUIPart(
                            "readTheme",
                            "call",
                            ToolUIPartState.ApprovalResponded,
                            tool.IsDynamic
                        )
                        {
                            Input = emptyInput,
                            Approval = new ToolUIApproval("approval")
                            {
                                Approved = true,
                                Signature = signature,
                            },
                        },
                    }
                ),
            },
            new ConvertToModelMessagesOptions
            {
                Tools = new Dictionary<string, Tool> { ["readTheme"] = tool },
            }
        );
        var originalCount = messages.Count;
        var model = new TestLanguageModel
        {
            OnGenerate = _ => Text("OK"),
            StreamParts = FinishStreamParts(),
        };
        var approvalCalls = 0;

        var responseMessages = await RunAsync(
            api,
            new GenerateTextOptions
            {
                Model = model,
                Tools = new[] { tool },
                Messages = messages,
                ExperimentalToolApprovalSecret = secret,
                ToolApproval = new ToolApprovalConfiguration(options =>
                {
                    approvalCalls++;
                    var call = options.ToolCall;
                    var denied = field switch
                    {
                        "toolMetadata" => call.ToolMetadata?.ContainsKey("restricted") == true,
                        "dynamic" => call.Dynamic,
                        _ => call.Title == "Read theme",
                    };
                    return Task.FromResult<ToolApprovalStatus?>(
                        denied
                            ? new ToolApprovalStatus(
                                ToolApprovalStatus.DeniedType,
                                "Current policy denies this tool"
                            )
                            : ToolApprovalStatus.UserApproval
                    );
                }),
            }
        );

        Assert.Equal(0, executed);
        Assert.Equal(1, approvalCalls);
        Assert.Equal(originalCount, messages.Count);
        var toolResult = Assert.Single(responseMessages.OfType<ToolModelMessage>());
        Assert.Equal("call", toolResult.ToolCallId);
        Assert.Equal("execution-denied", toolResult.OutputType);
        Assert.Contains("Current policy denies this tool", toolResult.OutputJson ?? string.Empty);
    }

    [Theory]
    [InlineData("generateText", true, true)]
    [InlineData("generateText", false, false)]
    [InlineData("generateText", true, false)]
    [InlineData("generateText", false, true)]
    [InlineData("streamText", true, true)]
    [InlineData("streamText", false, false)]
    [InlineData("streamText", true, false)]
    [InlineData("streamText", false, true)]
    [UpstreamTest(
        Id + "should process only the first of repeated approval responses: %j",
        Commit = "3c09e0011c718c33f9287c5487c1f95190aeb772",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_process_only_the_first_of_repeated_approval_responses(
        string api,
        bool approved,
        bool replayApproved
    )
    {
        var executed = 0;
        var tool = Tool.Function("set_theme", null, "{\"type\":\"object\"}", (_, _) =>
        {
            Interlocked.Increment(ref executed);
            return Task.FromResult("saved");
        });
        var messages = new List<ModelMessage>
        {
            new AssistantModelMessage(
                new AssistantContentPart[]
                {
                    new AssistantToolCallPart(new GeneratedToolCall("call", "set_theme", "{}")),
                    new AssistantToolApprovalRequestPart("approval", "call"),
                }
            ),
            new ToolApprovalResponseModelMessage("approval", approved, "test-reason"),
            new ToolApprovalResponseModelMessage("approval", replayApproved, "test-reason"),
        };
        var originalCount = messages.Count;
        var model = new TestLanguageModel
        {
            OnGenerate = _ => Text("OK"),
            StreamParts = new LanguageModelStreamPart[]
            {
                new StreamStartStreamPart(null),
                new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(3, 10, 13), null),
            },
        };
        var options = new GenerateTextOptions
        {
            Model = model,
            Messages = messages,
            Tools = new[] { tool },
            ToolApproval = new ToolApprovalConfiguration { { "set_theme", "user-approval" } },
        };

        var responseMessages = await RunAsync(api, options);

        Assert.Equal(approved ? 1 : 0, executed);
        Assert.Equal(originalCount, messages.Count);
        var toolResult = Assert.Single(responseMessages.OfType<ToolModelMessage>());
        if (approved)
        {
            Assert.Equal("text", toolResult.OutputType);
            Assert.Equal("saved", toolResult.OutputJson);
        }
        else
        {
            Assert.Equal("execution-denied", toolResult.OutputType);
            Assert.Contains("test-reason", toolResult.OutputJson ?? string.Empty);
        }

        var call = Assert.Single(model.Calls);
        Assert.Single(call.Prompt.OfType<ToolModelMessage>());
    }

    [Theory]
    [InlineData("generateText", "unresolved-follow-up")]
    [InlineData("generateText", "immediate")]
    [InlineData("generateText", "completed-follow-up")]
    [InlineData("streamText", "unresolved-follow-up")]
    [InlineData("streamText", "immediate")]
    [InlineData("streamText", "completed-follow-up")]
    [UpstreamTest(
        Id + "should validate %s before calling the provider",
        Commit = "3c09e0011c718c33f9287c5487c1f95190aeb772",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_validate_sequence_before_calling_the_provider(
        string api,
        string sequence
    )
    {
        var executed = 0;
        var tool = Tool.Function("set_theme", null, "{\"type\":\"object\"}", (_, _) =>
        {
            executed++;
            return Task.FromResult("saved");
        });
        var model = new TestLanguageModel
        {
            OnGenerate = _ => Text("OK"),
            StreamParts = FinishStreamParts(),
        };
        var part = new ToolUIPart(
            "set_theme",
            "call",
            sequence == "completed-follow-up"
                ? ToolUIPartState.OutputAvailable
                : ToolUIPartState.ApprovalResponded
        )
        {
            Input = JsonDocument.Parse("{}").RootElement.Clone(),
            Approval = new ToolUIApproval("approval") { Approved = true },
            Output =
                sequence == "completed-follow-up"
                    ? JsonDocument.Parse("\"saved\"").RootElement.Clone()
                    : null,
        };
        var uiMessages = new List<UIMessage>
        {
            new(UIMessageRole.Assistant, new UIMessagePart[] { part }) { Id = "assistant" },
        };
        if (sequence != "immediate")
        {
            uiMessages.Add(
                new UIMessage(
                    UIMessageRole.User,
                    new UIMessagePart[] { new TextUIPart("Reply with OK.") }
                )
                {
                    Id = "user",
                }
            );
        }

        var options = new GenerateTextOptions
        {
            Model = model,
            Tools = new[] { tool },
            ToolApproval = new ToolApprovalConfiguration { { "set_theme", "user-approval" } },
            Messages = UIMessageConversion.ConvertToModelMessages(
                uiMessages,
                new ConvertToModelMessagesOptions
                {
                    Tools = new Dictionary<string, Tool> { ["set_theme"] = tool },
                    IgnoreIncompleteToolCalls = true,
                }
            ),
        };
        var shouldReject = sequence == "unresolved-follow-up";

        if (api == "generateText")
        {
            if (shouldReject)
            {
                var error = await Assert.ThrowsAsync<MissingToolResultsError>(() =>
                    Client().GenerateTextAsync(options)
                );
                Assert.Equal("AI_MissingToolResultsError", error.ErrorName);
                Assert.Equal(new[] { "call" }, error.ToolCallIds);
            }
            else
            {
                await Client().GenerateTextAsync(options);
            }
        }
        else
        {
            var errors = new List<Exception>();
            options.OnError = (error, _) =>
            {
                errors.Add(error);
                return Task.CompletedTask;
            };
            await StreamAsync(options).ConsumeStreamAsync();
            if (shouldReject)
            {
                var error = Assert.IsType<MissingToolResultsError>(Assert.Single(errors));
                Assert.Equal(new[] { "call" }, error.ToolCallIds);
            }
            else
            {
                Assert.Empty(errors);
            }
        }

        Assert.Equal(sequence == "immediate" ? 1 : 0, executed);
        Assert.Equal(shouldReject ? 0 : 1, model.Calls.Count);
        if (!shouldReject)
        {
            var prompt = model.Calls[0].Prompt;
            // The prompt is [assistant, tool, ...]. Upstream: calls[0].prompt[1] is the tool message with the result.
            var toolMessage = Assert.IsType<ToolModelMessage>(prompt[1]);
            Assert.Equal("call", toolMessage.ToolCallId);
        }
    }

    private static LanguageModelStreamPart[] FinishStreamParts() =>
        new LanguageModelStreamPart[]
        {
            new StreamStartStreamPart(null),
            new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(3, 10, 13), null),
        };

    private static StreamTextResult StreamAsync(GenerateTextOptions options) =>
        Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = options.Model,
                    Messages = options.Messages,
                    Tools = options.Tools,
                    ToolApproval = options.ToolApproval,
                    ExperimentalToolApprovalSecret = options.ExperimentalToolApprovalSecret,
                    RefineToolInput = options.RefineToolInput,
                    OnError = options.OnError,
                }
            );

    private static async Task<IReadOnlyList<ModelMessage>> RunAsync(
        string api,
        GenerateTextOptions options
    )
    {
        if (api == "generateText")
        {
            return (await Client().GenerateTextAsync(options)).ResponseMessages;
        }

        var errors = new List<Exception>();
        options.OnError = (error, _) =>
        {
            errors.Add(error);
            return Task.CompletedTask;
        };
        var result = StreamAsync(options);
        await result.ConsumeStreamAsync();
        Assert.Empty(errors);
        return await result.ResponseMessages;
    }
}
