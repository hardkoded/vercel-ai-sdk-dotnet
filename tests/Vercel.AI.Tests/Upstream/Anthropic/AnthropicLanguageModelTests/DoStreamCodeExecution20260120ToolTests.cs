// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Anthropic;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.AnthropicLanguageModelTests;

/// <summary>Port of <c>anthropic-language-model.test.ts</c> &gt; <c>AnthropicLanguageModel &gt; doStream &gt; code execution 20260120 tool</c>.</summary>
public sealed class DoStreamCodeExecution20260120ToolTests
{
    private const string Prefix =
        "packages/anthropic/src/anthropic-language-model.test.ts::AnthropicLanguageModel > doStream > code execution 20260120 tool::";

    [Fact]
    [UpstreamTest(
        Prefix + "should stream code execution tool results without beta header",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_code_execution_tool_results_without_beta_header()
    {
        var options = AnthropicParity.Hello();
        options.Tools = new[]
        {
            LanguageModelTool.ProviderDefined(
                "anthropic.code_execution_20260120",
                "code_execution",
                AnthropicParity.Json("""{}""")
            ),
        };
        var parts = await DoStreamSupport.Collect(
            DoStreamSupport.Provider(
                DoStreamSupport.FixtureStream("anthropic-code-execution-20250825.1")
            ),
            "claude-3-haiku-20240307",
            options
        );

        DoStreamSupport.AssertStreamSnapshot(parts, "code-execution-20260120-stream");
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should preserve the complete code execution transcript when replaying streamed output",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_the_complete_code_execution_transcript_when_replaying_streamed_output()
    {
        var live = DoStreamSupport.FixtureStream(
            "anthropic-code-execution-20260120-prompt-cache.1"
        );
        var replay = DoStreamSupport.FixtureStream("anthropic-refusal");
        var provider = DoStreamSupport.Provider(new SequenceHandler(live, replay));
        var tools = new[]
        {
            LanguageModelTool.ProviderDefined(
                "anthropic.code_execution_20260120",
                "code_execution",
                AnthropicParity.Json("""{}""")
            ),
        };
        var liveOptions = AnthropicParity.Hello();
        liveOptions.Tools = tools;
        var parts = await DoStreamSupport.Collect(provider, "claude-sonnet-5", liveOptions);
        var toolCalls = parts
            .OfType<ToolCallStreamPart>()
            .Where(part => part.ToolName == "code_execution")
            .ToList();
        var toolResults = parts
            .OfType<ToolResultStreamPart>()
            .Where(part => part.ToolName == "code_execution")
            .ToList();
        var text = string.Concat(parts.OfType<TextDeltaStreamPart>().Select(part => part.Delta));

        Assert.Equal(2, toolCalls.Count);
        Assert.Equal(2, toolResults.Count);

        AssistantContentPart Call(int index) =>
            new AssistantToolCallPart(
                new GeneratedToolCall(
                    toolCalls[index].ToolCallId,
                    toolCalls[index].ToolName,
                    toolCalls[index].ArgumentsJson
                )
                {
                    ProviderExecuted = true,
                }
            );
        AssistantContentPart Result(int index) =>
            new AssistantToolResultPart(
                toolResults[index].ToolCallId,
                toolResults[index].ToolName,
                new ToolModelMessage(
                    toolResults[index].ToolCallId,
                    toolResults[index].ToolName,
                    toolResults[index].Result.GetRawText(),
                    false
                )
            );

        var replayOptions = AnthropicParity.Hello();
        replayOptions.Tools = tools;
        replayOptions.Prompt = new ModelMessage[]
        {
            new UserModelMessage("Hello"),
            new AssistantModelMessage(
                new AssistantContentPart[]
                {
                    Call(0),
                    Result(0),
                    Call(1),
                    Result(1),
                    new AssistantTextPart(text),
                }
            ),
        };
        await DoStreamSupport.Collect(provider, "claude-sonnet-5", replayOptions);

        var replayRequest = JsonNode.Parse(replay.Body)!;
        var expected = JsonNode.Parse(
            """
            [
              {"type":"server_tool_use","id":"srvtoolu_011fxGj786xCAh2kPk9GMxQw","name":"bash_code_execution","input":{"command":"for n in $(seq 1 12); do echo \"$n: $((n*n))\"; done"}},
              {"type":"bash_code_execution_tool_result","tool_use_id":"srvtoolu_011fxGj786xCAh2kPk9GMxQw","content":{"type":"bash_code_execution_result","stdout":"1: 1\n2: 4\n3: 9\n4: 16\n5: 25\n6: 36\n7: 49\n8: 64\n9: 81\n10: 100\n11: 121\n12: 144\n","stderr":"","return_code":0,"content":[]}},
              {"type":"server_tool_use","id":"srvtoolu_013eUksWZnfcjFk1iarJsYgM","name":"bash_code_execution","input":{"command":"sum=0; for n in $(seq 1 12); do sum=$((sum + n*n)); done; echo \"Sum: $sum\""}},
              {"type":"bash_code_execution_tool_result","tool_use_id":"srvtoolu_013eUksWZnfcjFk1iarJsYgM","content":{"type":"bash_code_execution_result","stdout":"Sum: 650\n","stderr":"","return_code":0,"content":[]}},
              {"type":"text","text":"The sum of the squares of the numbers 1 through 12 is **650**."}
            ]
            """
        )!;
        var replayedTranscript = replayRequest["messages"]![1]!["content"]!;

        Assert.True(JsonNode.DeepEquals(expected, replayedTranscript));
        Assert.Equal(expected.ToJsonString(), replayedTranscript.ToJsonString());
    }

    /// <summary>Answers each request with the next handler, like the upstream test server's successive responses.</summary>
    private sealed class SequenceHandler(params SseStreamHandler[] handlers) : HttpMessageHandler
    {
        private int _next;

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            var handler = handlers[Math.Min(_next++, handlers.Length - 1)];
            var invoker = new HttpMessageInvoker(handler, disposeHandler: false);
            return invoker.SendAsync(request, cancellationToken);
        }
    }
}
