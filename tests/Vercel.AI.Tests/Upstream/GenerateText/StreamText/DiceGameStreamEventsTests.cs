// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.GenerateText.DiceGameFixture;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>Port of <c>stream-text.test.ts</c> &gt; <c>streamText &gt; programmatic tool calling &gt; 5 steps: code_execution triggers client tool across multiple turns (dice game fixture) &gt; stream events</c>.</summary>
public sealed class DiceGameStreamEventsTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > programmatic tool calling > 5 steps: code_execution triggers client tool across multiple turns (dice game fixture) > stream events::";

    [Fact]
    [UpstreamTest(
        Prefix + "should emit correct stream parts including tool calls and deferred results",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_emit_correct_stream_parts_including_tool_calls_and_deferred_results()
    {
        var run = await RunStreamAsync();
        var parts = run.StreamParts;

        Assert.Equal(
            [
                "start",
                "start-step",
                "text-start",
                "text-delta",
                "text-end",
                "tool-call",
                "tool-call",
                "tool-result",
                "finish-step",
                "start-step",
                "tool-call",
                "tool-result",
                "finish-step",
                "start-step",
                "tool-call",
                "tool-result",
                "finish-step",
                "start-step",
                "tool-call",
                "tool-result",
                "finish-step",
                "start-step",
                "tool-result",
                "text-start",
                "text-delta",
                "text-end",
                "finish-step",
                "finish",
            ],
            parts.Select(part => part.Type)
        );
        foreach (var startStep in parts.OfType<StartStepPart>())
        {
            Assert.Null(startStep.Request.Body);
            Assert.Null(startStep.Request.Messages);
            Assert.Empty(startStep.Warnings);
        }

        Assert.Equal("1", Assert.IsType<TextStartPart>(parts[2]).Id);
        var intro = Assert.IsType<TextDeltaPart>(parts[3]);
        Assert.Equal("1", intro.Id);
        Assert.Equal(
            "I'll help you simulate this game between two players where one is using a loaded die.",
            intro.Text
        );
        Assert.Null(intro.ProviderMetadata);
        Assert.Equal("1", Assert.IsType<TextEndPart>(parts[4]).Id);

        var codeCall = Assert.IsType<ToolCallPart>(parts[5]).ToolCall;
        Assert.Equal(StreamCodeExecId, codeCall.ToolCallId);
        Assert.Equal("code_execution", codeCall.ToolName);
        Assert.True(codeCall.ProviderExecuted);
        Assert.Null(codeCall.ProviderMetadata);
        Assert.Null(codeCall.Title);
        Assert.True(
            JsonElement.DeepEquals(Json(codeCall.ArgumentsJson), Json("{\"code\":\"game_loop()\"}"))
        );

        AssertRoll(parts[6], parts[7], "toolu_019jKkXz4jAdwHweHBw92CVY", "player1", 6);
        AssertStepFinish(parts[8], 1, 3369, 725, 4094, "msg_01ERcBqAvLTHWQDk9c9qJLWC", 0);
        AssertRoll(parts[10], parts[11], "toolu_015dGLMbwBKv1ZRQr6KdJzeH", "player2", 3);
        AssertStepFinish(parts[12], 2, 0, 0, 0, "msg_01KSVw3xmXbMNJPNMt46BC5W", 1000);
        AssertRoll(parts[14], parts[15], "toolu_01YYqBNq5mk1wMtv3PAqY44m", "player1", 6);
        AssertStepFinish(parts[16], 3, 0, 0, 0, "msg_016fLapHzDx8DG2SUcsGKyPA", 2000);
        AssertRoll(parts[18], parts[19], "toolu_018WxjDkQG8h7i63poySGT2x", "player2", 3);
        AssertStepFinish(parts[20], 4, 0, 0, 0, "msg_01MQHz6AzmwmZoTry5nk5EQC", 3000);

        var deferred = Assert.IsType<ToolResultPart>(parts[22]).Result;
        Assert.Null(deferred.InputJson);
        Assert.True(deferred.ProviderExecuted);
        Assert.Equal(StreamCodeExecId, deferred.ToolCallId);
        Assert.Equal("code_execution", deferred.ToolName);
        var output = Json(deferred.OutputJson);
        Assert.Equal("code_execution_result", output.GetProperty("type").GetString());
        Assert.Equal(0, output.GetProperty("return_code").GetInt32());
        Assert.Equal("", output.GetProperty("stderr").GetString());
        Assert.Equal(0, output.GetProperty("content").GetArrayLength());
        Assert.StartsWith(
            "=== DICE GAME: First to 3 Wins ===\n\n--- Round 1 ---\n",
            output.GetProperty("stdout").GetString(),
            StringComparison.Ordinal
        );
        Assert.EndsWith(
            "📊 Analysis:\nTotal rounds played: 7\nPlayer 2 had better results - likely using the loaded die! 🎲\n",
            output.GetProperty("stdout").GetString(),
            StringComparison.Ordinal
        );

        Assert.Equal("2", Assert.IsType<TextStartPart>(parts[23]).Id);
        var summary = Assert.IsType<TextDeltaPart>(parts[24]);
        Assert.Equal("2", summary.Id);
        Assert.Equal(
            "## Game Results\n\n**Player 2 wins the game 3-2!** 🏆\n\nThe game lasted 7 rounds with the following breakdown:\n- **Player 1**: 2 round wins\n- **Player 2**: 3 round wins\n- **Draws**: 2 rounds (both rolling 6)\n\nBased on the results, **Player 2 appears to be the one using the loaded die**.",
            summary.Text
        );
        Assert.Equal("2", Assert.IsType<TextEndPart>(parts[25]).Id);

        var lastStep = Assert.IsType<StepFinishPart>(parts[26]);
        Assert.Equal(FinishReason.Stop, lastStep.Step.FinishReason);
        Assert.Equal("stop", lastStep.RawFinishReason);
        Assert.Null(lastStep.Step.ProviderMetadata);
        Assert.Equal("5", Assert.Single(lastStep.Response.Headers!).Value);
        Assert.Equal("msg_01CfmDducyrt61n4Q7QS8VFK", lastStep.Response.Id);
        Assert.Equal("claude-sonnet-4-5-20250929", lastStep.Response.ModelId);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(4000), lastStep.Response.Timestamp);
        Assert.Equal(4551, lastStep.Step.Usage.InputTokens);
        Assert.Equal(197, lastStep.Step.Usage.OutputTokens);
        Assert.Equal(4748, lastStep.Step.Usage.TotalTokens);
        Assert.Empty(lastStep.Step.Performance.ToolExecutionMs);

        var finish = Assert.IsType<FinishPart>(parts[27]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal(global::Vercel.AI.GenerateText.StoppedBy.Model, finish.StoppedBy);
        Assert.Equal(7920, finish.Usage.InputTokens);
        Assert.Equal(922, finish.Usage.OutputTokens);
        Assert.Equal(8842, finish.Usage.TotalTokens);
    }

    private static void AssertRoll(
        TextStreamPart callPart,
        TextStreamPart resultPart,
        string id,
        string player,
        int output
    )
    {
        var call = Assert.IsType<ToolCallPart>(callPart).ToolCall;
        Assert.Equal(id, call.ToolCallId);
        Assert.Equal("rollDie", call.ToolName);
        Assert.False(call.ProviderExecuted);
        Assert.Null(call.ProviderMetadata);
        Assert.Null(call.Title);
        Assert.True(
            JsonElement.DeepEquals(
                Json(call.ArgumentsJson),
                Json("{\"player\":\"" + player + "\"}")
            )
        );
        var result = Assert.IsType<ToolResultPart>(resultPart).Result;
        Assert.False(result.Dynamic);
        Assert.Equal(id, result.ToolCallId);
        Assert.Equal("rollDie", result.ToolName);
        Assert.True(
            JsonElement.DeepEquals(
                Json(result.InputJson!),
                Json("{\"player\":\"" + player + "\"}")
            )
        );
        Assert.Equal(output, Json(result.OutputJson).GetInt32());
    }

    private static void AssertStepFinish(
        TextStreamPart part,
        int call,
        int input,
        int output,
        int total,
        string responseId,
        long timestampMs
    )
    {
        var finishStep = Assert.IsType<StepFinishPart>(part);
        Assert.Equal(FinishReason.ToolCalls, finishStep.Step.FinishReason);
        Assert.Null(finishStep.RawFinishReason);
        Assert.Equal(
            StreamContainerId,
            finishStep
                .Step.ProviderMetadata!.Value.GetProperty("anthropic")
                .GetProperty("container")
                .GetProperty("id")
                .GetString()
        );
        Assert.Equal(
            call.ToString(System.Globalization.CultureInfo.InvariantCulture),
            Assert.Single(finishStep.Response.Headers!).Value
        );
        Assert.Equal(responseId, finishStep.Response.Id);
        Assert.Equal("claude-sonnet-4-5-20250929", finishStep.Response.ModelId);
        Assert.Equal(
            DateTimeOffset.FromUnixTimeMilliseconds(timestampMs),
            finishStep.Response.Timestamp
        );
        Assert.Equal(input, finishStep.Step.Usage.InputTokens);
        Assert.Equal(output, finishStep.Step.Usage.OutputTokens);
        Assert.Equal(total, finishStep.Step.Usage.TotalTokens);
        var performance = finishStep.Step.Performance;
        Assert.Equal(0, performance.EffectiveOutputTokensPerSecond);
        Assert.Equal(0, performance.EffectiveTotalTokensPerSecond);
        Assert.Equal(0, performance.InputTokensPerSecond);
        Assert.Equal(0, performance.OutputTokensPerSecond);
        Assert.Equal(0, performance.ResponseTimeMs);
        Assert.Equal(0, performance.StepTimeMs);
        Assert.Equal(0, performance.TimeToFirstOutputMs);
        Assert.Single(performance.ToolExecutionMs);
        Assert.All(performance.ToolExecutionMs.Values, value => Assert.Equal(0, value));
        if (call == 1)
        {
            var gaps = performance.TimeBetweenOutputChunksMs!;
            Assert.Equal(
                [0, 0, 0, 0, 0, 0],
                [gaps.Avg, gaps.Max, gaps.Median, gaps.Min, gaps.P10, gaps.P90]
            );
        }
        else
        {
            Assert.Null(performance.TimeBetweenOutputChunksMs);
        }
    }
}
