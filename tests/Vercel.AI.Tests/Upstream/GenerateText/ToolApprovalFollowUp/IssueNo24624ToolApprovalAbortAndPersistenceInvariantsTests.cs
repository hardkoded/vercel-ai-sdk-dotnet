// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.GenerateText;
using Vercel.AI.Provider;
using Vercel.AI.Testing;
using static Vercel.AI.Tests.Upstream.GenerateText.GenerateText.ToolExecutionApprovalSupport;

namespace Vercel.AI.Tests.Upstream.GenerateText.ToolApprovalFollowUp;

/// <summary>Port of <c>tool-approval-follow-up.test.ts</c> &gt; <c>issue #24624: tool approval abort and persistence invariants</c>. The <see cref="CancellationToken"/> stands in for <c>abortSignal</c>.</summary>
public sealed class IssueNo24624ToolApprovalAbortAndPersistenceInvariantsTests
{
    private const string Id =
        "packages/ai/src/generate-text/tool-approval-follow-up.test.ts::issue #24624: tool approval abort and persistence invariants::";

    private const string AmountSchema =
        "{\"type\":\"object\",\"properties\":{\"amount\":{\"type\":\"number\"}},\"required\":[\"amount\"]}";

    // Maps to approvedRefundMessages.
    private static List<ModelMessage> ApprovedRefundMessages(
        string callId = "call_1",
        string approvalId = "app_1"
    ) =>
        [
            new AssistantModelMessage(
                new AssistantContentPart[]
                {
                    new AssistantToolCallPart(
                        new GeneratedToolCall(callId, "refund", "{\"amount\":50}")
                    ),
                    new AssistantToolApprovalRequestPart(approvalId, callId),
                }
            ),
            new ToolApprovalResponseModelMessage(approvalId, true),
        ];

    private static TestLanguageModel TextModel() =>
        new()
        {
            OnGenerate = _ => Text("Should not run"),
            StreamParts = new LanguageModelStreamPart[]
            {
                new StreamStartStreamPart(null),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "Should not run"),
                new TextEndStreamPart("1"),
                new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(3, 10, 13), null),
            },
        };

    private static Tool RefundTool(Func<CancellationToken, Task<string>> execute) =>
        Tool.Function("refund", "Issue refund", AmountSchema, (_, token) => execute(token));

    [Fact]
    [UpstreamTest(
        Id
            + "VT-A1: generateText must reject and not execute approved tool when signal is already aborted",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0d9be5248f6c0cb4cb1ee6661b1380edfc4438c5"
    )]
    public async Task VT_A1_generateText_must_reject_and_not_execute_approved_tool_when_signal_is_already_aborted()
    {
        var toolExecuted = false;
        using var abort = new CancellationTokenSource();
        abort.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Client()
                .GenerateTextAsync(
                    new GenerateTextOptions
                    {
                        Model = TextModel(),
                        Messages = ApprovedRefundMessages(),
                        Tools =
                        [
                            RefundTool(_ =>
                            {
                                toolExecuted = true;
                                return Task.FromResult("{\"success\":true}");
                            }),
                        ],
                    },
                    abort.Token
                )
        );

        Assert.False(toolExecuted);
    }

    [Fact]
    [UpstreamTest(
        Id
            + "VT-A2: streamText must reject and not execute approved tool when signal is already aborted",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0d9be5248f6c0cb4cb1ee6661b1380edfc4438c5"
    )]
    public async Task VT_A2_streamText_must_reject_and_not_execute_approved_tool_when_signal_is_already_aborted()
    {
        var toolExecuted = false;
        using var abort = new CancellationTokenSource();
        abort.Cancel();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = TextModel(),
                    Messages = ApprovedRefundMessages(),
                    Tools =
                    [
                        RefundTool(_ =>
                        {
                            toolExecuted = true;
                            return Task.FromResult("{\"success\":true}");
                        }),
                    ],
                },
                abort.Token
            );

        await Assert.ThrowsAnyAsync<Exception>(() => result.Text);
        // Allow any pending work to settle.
        await Task.Delay(50);
        Assert.False(toolExecuted);
    }

    [Fact]
    [UpstreamTest(
        Id + "VT-A3: generateText must reject if abort occurs during pre-step tool execution",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0d9be5248f6c0cb4cb1ee6661b1380edfc4438c5"
    )]
    public async Task VT_A3_generateText_must_reject_if_abort_occurs_during_pre_step_tool_execution()
    {
        using var abort = new CancellationTokenSource();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Client()
                .GenerateTextAsync(
                    new GenerateTextOptions
                    {
                        Model = TextModel(),
                        Messages = ApprovedRefundMessages(),
                        Tools =
                        [
                            RefundTool(_ =>
                            {
                                abort.Cancel();
                                return Task.FromResult("{\"success\":true}");
                            }),
                        ],
                    },
                    abort.Token
                )
        );
    }

    [Fact]
    [UpstreamTest(
        Id
            + "VT-A4: streamText must reject and not start Step 0 if abort occurs during pre-step tool execution",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0d9be5248f6c0cb4cb1ee6661b1380edfc4438c5"
    )]
    public async Task VT_A4_streamText_must_reject_and_not_start_Step_0_if_abort_occurs_during_pre_step_tool_execution()
    {
        using var abort = new CancellationTokenSource();
        var errors = new List<Exception>();
        var model = TextModel();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Messages = ApprovedRefundMessages(),
                    Tools =
                    [
                        RefundTool(_ =>
                        {
                            abort.Cancel();
                            return Task.FromResult("{\"success\":true}");
                        }),
                    ],
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                },
                abort.Token
            );

        await Assert.ThrowsAnyAsync<Exception>(() => result.Text);
        // Allow any pending work to settle.
        await Task.Delay(50);
        Assert.Empty(model.Calls);
        Assert.Empty(errors);
    }

    [Fact]
    [UpstreamTest(
        Id
            + "VT-A5: streamText must not execute approved tool or run downstream policy when signal aborts during revalidation",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0d9be5248f6c0cb4cb1ee6661b1380edfc4438c5"
    )]
    public async Task VT_A5_streamText_must_not_execute_approved_tool_or_run_downstream_policy_when_signal_aborts_during_revalidation()
    {
        using var abort = new CancellationTokenSource();
        var executes = 0;
        var refines = 0;
        var policies = 0;
        var toolExecutionStarts = 0;
        var errors = new List<Exception>();
        var model = TextModel();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Messages = ApprovedRefundMessages(),
                    Tools =
                    [
                        RefundTool(_ =>
                        {
                            executes++;
                            return Task.FromResult("{\"success\":true}");
                        }),
                    ],
                    ToolApproval = new ToolApprovalConfiguration
                    {
                        {
                            "refund",
                            (SingleToolApprovalFunction)(
                                (_, _) =>
                                {
                                    policies++;
                                    return Task.FromResult<ToolApprovalStatus?>(
                                        ToolApprovalStatus.Approved
                                    );
                                }
                            )
                        },
                    },
                    RefineToolInput = new Dictionary<
                        string,
                        Func<JsonElement, CancellationToken, Task<JsonElement>>
                    >
                    {
                        ["refund"] = (input, _) =>
                        {
                            refines++;
                            abort.Cancel();
                            return Task.FromResult(input);
                        },
                    },
                    OnToolExecutionStart = (_, _) =>
                    {
                        toolExecutionStarts++;
                        return Task.CompletedTask;
                    },
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                },
                abort.Token
            );

        var partTypes = new List<string>();
        await foreach (var part in result.Stream())
        {
            partTypes.Add(part.Type);
        }

        await Assert.ThrowsAnyAsync<Exception>(() => result.Text);
        Assert.Equal(1, refines);
        Assert.Equal(0, policies);
        Assert.Equal(0, executes);
        Assert.Equal(0, toolExecutionStarts);
        Assert.Empty(model.Calls);
        Assert.Empty(errors);
        Assert.Equal(["start", "abort"], partTypes);
    }

    [Fact]
    [UpstreamTest(
        Id
            + "VT-A6: generateText must skip revalidation when pre-aborted and not execute approved tool when aborted during revalidation",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0d9be5248f6c0cb4cb1ee6661b1380edfc4438c5"
    )]
    public async Task VT_A6_generateText_must_skip_revalidation_when_pre_aborted_and_not_execute_approved_tool_when_aborted_during_revalidation()
    {
        var model = TextModel();

        int executes = 0,
            refines = 0,
            policies = 0;
        GenerateTextOptions Options(Action onRefine, Action onExecute, Action onPolicy) =>
            new()
            {
                Model = model,
                Messages = ApprovedRefundMessages(),
                Tools =
                [
                    RefundTool(_ =>
                    {
                        onExecute();
                        return Task.FromResult("{\"success\":true}");
                    }),
                ],
                ToolApproval = new ToolApprovalConfiguration
                {
                    {
                        "refund",
                        (SingleToolApprovalFunction)(
                            (_, _) =>
                            {
                                onPolicy();
                                return Task.FromResult<ToolApprovalStatus?>(
                                    ToolApprovalStatus.Approved
                                );
                            }
                        )
                    },
                },
                RefineToolInput = new Dictionary<
                    string,
                    Func<JsonElement, CancellationToken, Task<JsonElement>>
                >
                {
                    ["refund"] = (input, _) =>
                    {
                        onRefine();
                        return Task.FromResult(input);
                    },
                },
            };

        using var preAborted = new CancellationTokenSource();
        preAborted.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Client()
                .GenerateTextAsync(
                    Options(() => refines++, () => executes++, () => policies++),
                    preAborted.Token
                )
        );

        Assert.Equal(0, refines);
        Assert.Equal(0, policies);
        Assert.Equal(0, executes);

        using var inRefine = new CancellationTokenSource();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Client()
                .GenerateTextAsync(
                    Options(
                        () =>
                        {
                            refines++;
                            inRefine.Cancel();
                        },
                        () => executes++,
                        () => policies++
                    ),
                    inRefine.Token
                )
        );

        Assert.Equal(1, refines);
        Assert.Equal(0, policies);
        Assert.Equal(0, executes);
    }

    [Fact]
    [UpstreamTest(
        Id
            + "VT-B1: invariant verification: responseMessages contains pre-step tool result exactly once",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0d9be5248f6c0cb4cb1ee6661b1380edfc4438c5"
    )]
    public async Task VT_B1_invariant_verification_responseMessages_contains_pre_step_tool_result_exactly_once()
    {
        IReadOnlyList<ModelMessage> onStepStartMessages = [];
        StepResult? onStepEndStepResult = null;
        var model = new TestLanguageModel
        {
            OnGenerate = _ => Text("Refund processed successfully."),
        };

        var result = await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = model,
                    Messages = ApprovedRefundMessages("call_refund_1", "app_refund_1"),
                    Tools = [RefundTool(_ => Task.FromResult("{\"status\":\"refunded_50\"}"))],
                    OnStepStart = (start, _) =>
                    {
                        onStepStartMessages = start.Messages;
                        return Task.CompletedTask;
                    },
                    OnStepEnd = (step, _) =>
                    {
                        onStepEndStepResult = step;
                        return Task.CompletedTask;
                    },
                }
            );

        // 1. result.responseMessages contains the tool result exactly once:
        Assert.Single(result.ResponseMessages, message => message.Role == "tool");

        // 2. onStepStart.messages contains the tool result before Step 0 model call:
        // approval response + tool result
        Assert.Equal(2, onStepStartMessages.Count(message => message.Role == "tool"));

        // 3. step.response.messages contains ONLY the assistant response (SDK 7.0 invariant):
        var stepMessage = Assert.Single(onStepEndStepResult!.Response.Messages);
        Assert.IsType<AssistantModelMessage>(stepMessage);
    }
}
