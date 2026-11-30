// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.OpenAIChatLanguageModelTests;

public sealed partial class DoStreamTests
{
    private const string ToolCallsPrefix =
        "packages/openai/src/chat/openai-chat-language-model.test.ts::doStream::";

    private const string ToolSchema =
        "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}";

    private const string SparkleHead =
        "{\"id\":\"chatcmpl-96aZqmeDpA9IPD6tACY8djkMsJCMP\",\"object\":\"chat.completion.chunk\",\"created\":1711357598,\"model\":\"gpt-3.5-turbo-0125\",\"system_fingerprint\":\"fp_3bc1b5746c\",\"choices\":[{\"index\":0,\"delta\":";

    private const string SparkleUsage =
        "{\"id\":\"chatcmpl-96aZqmeDpA9IPD6tACY8djkMsJCMP\",\"object\":\"chat.completion.chunk\",\"created\":1711357598,\"model\":\"gpt-3.5-turbo-0125\",\"system_fingerprint\":\"fp_3bc1b5746c\",\"choices\":[],\"usage\":{\"prompt_tokens\":53,\"completion_tokens\":17,\"total_tokens\":70}}";

    private const string SparkleFinish =
        "finish:ToolCalls|raw=tool_calls|metadata={\"openai\":{}}|input(total=53,noCache=53,cacheRead=0,cacheWrite=)|output(total=17,text=17,reasoning=0)|raw={\"prompt_tokens\":53,\"completion_tokens\":17,\"total_tokens\":70}";

    private static Action<LanguageModelCallOptions> WithTool(string name) =>
        call => call.Tools = new[] { OpenAITestSupport.Tool(name, null, schema: ToolSchema) };

    private static string SparkleChunk(string delta) =>
        SparkleHead + delta + ",\"logprobs\":null,\"finish_reason\":null}]}";

    private static string[] SparkleChunks(string firstArguments, params string[] argumentDeltas)
    {
        var chunks = new List<string>
        {
            SparkleChunk(
                "{\"role\":\"assistant\",\"content\":null,\"tool_calls\":[{\"index\":0,\"id\":\"call_O17Uplv4lJvD6DVdIvFFeRMw\",\"type\":\"function\",\"function\":{\"name\":\"test-tool\",\"arguments\":"
                    + JsonSerializer.Serialize(firstArguments)
                    + "}}]}"
            ),
        };
        foreach (var argumentDelta in argumentDeltas)
        {
            chunks.Add(
                SparkleChunk(
                    "{\"tool_calls\":[{\"index\":0,\"function\":{\"arguments\":"
                        + JsonSerializer.Serialize(argumentDelta)
                        + "}}]}"
                )
            );
        }

        chunks.Add(SparkleHead + "{},\"logprobs\":null,\"finish_reason\":\"tool_calls\"}]}");
        chunks.Add(SparkleUsage);
        return chunks.ToArray();
    }

    private static string[] SparkleHeader() =>
        new[]
        {
            "stream-start:warnings=0",
            "response-metadata:chatcmpl-96aZqmeDpA9IPD6tACY8djkMsJCMP|gpt-3.5-turbo-0125|2024-03-25T09:06:38.000Z",
            "tool-input-start:call_O17Uplv4lJvD6DVdIvFFeRMw:test-tool",
        };

    [Fact]
    [UpstreamTest(
        ToolCallsPrefix + "should stream tool deltas",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_tool_deltas()
    {
        var (parts, _) = await OpenAIChatStreamSnapshot.Run(
            SparkleChunks(string.Empty, "{\"", "value", "\":\"", "Spark", "le", " Day", "\"}"),
            "gpt-3.5-turbo",
            WithTool("test-tool")
        );

        Assert.Equal(
            SparkleHeader()
                .Concat(
                    new[]
                    {
                        "tool-input-delta:call_O17Uplv4lJvD6DVdIvFFeRMw:{\"",
                        "tool-input-delta:call_O17Uplv4lJvD6DVdIvFFeRMw:value",
                        "tool-input-delta:call_O17Uplv4lJvD6DVdIvFFeRMw:\":\"",
                        "tool-input-delta:call_O17Uplv4lJvD6DVdIvFFeRMw:Spark",
                        "tool-input-delta:call_O17Uplv4lJvD6DVdIvFFeRMw:le",
                        "tool-input-delta:call_O17Uplv4lJvD6DVdIvFFeRMw: Day",
                        "tool-input-delta:call_O17Uplv4lJvD6DVdIvFFeRMw:\"}",
                        "tool-input-end:call_O17Uplv4lJvD6DVdIvFFeRMw",
                        "tool-call:call_O17Uplv4lJvD6DVdIvFFeRMw:test-tool:{\"value\":\"Sparkle Day\"}",
                        SparkleFinish,
                    }
                ),
            OpenAIChatStreamSnapshot.Describe(parts)
        );
    }

    [Fact]
    [UpstreamTest(
        ToolCallsPrefix
            + "should stream tool call deltas when tool call arguments are passed in the first chunk",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_tool_call_deltas_when_tool_call_arguments_are_passed_in_the_first_chunk()
    {
        var (parts, _) = await OpenAIChatStreamSnapshot.Run(
            SparkleChunks("{\"", "va", "lue", "\":\"", "Spark", "le", " Day", "\"}"),
            "gpt-3.5-turbo",
            WithTool("test-tool")
        );

        Assert.Equal(
            SparkleHeader()
                .Concat(
                    new[]
                    {
                        "tool-input-delta:call_O17Uplv4lJvD6DVdIvFFeRMw:{\"",
                        "tool-input-delta:call_O17Uplv4lJvD6DVdIvFFeRMw:va",
                        "tool-input-delta:call_O17Uplv4lJvD6DVdIvFFeRMw:lue",
                        "tool-input-delta:call_O17Uplv4lJvD6DVdIvFFeRMw:\":\"",
                        "tool-input-delta:call_O17Uplv4lJvD6DVdIvFFeRMw:Spark",
                        "tool-input-delta:call_O17Uplv4lJvD6DVdIvFFeRMw:le",
                        "tool-input-delta:call_O17Uplv4lJvD6DVdIvFFeRMw: Day",
                        "tool-input-delta:call_O17Uplv4lJvD6DVdIvFFeRMw:\"}",
                        "tool-input-end:call_O17Uplv4lJvD6DVdIvFFeRMw",
                        "tool-call:call_O17Uplv4lJvD6DVdIvFFeRMw:test-tool:{\"value\":\"Sparkle Day\"}",
                        SparkleFinish,
                    }
                ),
            OpenAIChatStreamSnapshot.Describe(parts)
        );
    }

    [Fact]
    [UpstreamTest(
        ToolCallsPrefix
            + "should not duplicate tool calls when there is an additional empty chunk after the tool call has been completed",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_duplicate_tool_calls_when_there_is_an_additional_empty_chunk_after_the_tool_call_has_been_completed()
    {
        const string Head =
            "{\"id\":\"chat-2267f7e2910a4254bac0650ba74cfc1c\",\"object\":\"chat.completion.chunk\",\"created\":1733162241,\"model\":\"meta/llama-3.1-8b-instruct:fp8\",\"choices\":[{\"index\":0,\"delta\":";
        const string Tail = ",\"logprobs\":null,\"finish_reason\":null}]";
        var (parts, _) = await OpenAIChatStreamSnapshot.Run(
            new[]
            {
                Head
                    + "{\"role\":\"assistant\",\"content\":\"\"}"
                    + Tail
                    + ",\"usage\":{\"prompt_tokens\":226,\"total_tokens\":226,\"completion_tokens\":0}}",
                Head
                    + "{\"tool_calls\":[{\"id\":\"chatcmpl-tool-b3b307239370432d9910d4b79b4dbbaa\",\"type\":\"function\",\"index\":0,\"function\":{\"name\":\"searchGoogle\"}}]}"
                    + Tail
                    + ",\"usage\":{\"prompt_tokens\":226,\"total_tokens\":233,\"completion_tokens\":7}}",
                Head
                    + "{\"tool_calls\":[{\"index\":0,\"function\":{\"arguments\":\"{\\\"query\\\": \\\"\"}}]}"
                    + Tail
                    + ",\"usage\":{\"prompt_tokens\":226,\"total_tokens\":241,\"completion_tokens\":15}}",
                Head
                    + "{\"tool_calls\":[{\"index\":0,\"function\":{\"arguments\":\"latest\"}}]}"
                    + Tail
                    + ",\"usage\":{\"prompt_tokens\":226,\"total_tokens\":242,\"completion_tokens\":16}}",
                Head
                    + "{\"tool_calls\":[{\"index\":0,\"function\":{\"arguments\":\" news\"}}]}"
                    + Tail
                    + ",\"usage\":{\"prompt_tokens\":226,\"total_tokens\":243,\"completion_tokens\":17}}",
                Head
                    + "{\"tool_calls\":[{\"index\":0,\"function\":{\"arguments\":\" on\"}}]}"
                    + Tail
                    + ",\"usage\":{\"prompt_tokens\":226,\"total_tokens\":244,\"completion_tokens\":18}}",
                Head
                    + "{\"tool_calls\":[{\"index\":0,\"function\":{\"arguments\":\" ai\\\"}\"}}]}"
                    + Tail
                    + ",\"usage\":{\"prompt_tokens\":226,\"total_tokens\":245,\"completion_tokens\":19}}",
                // empty arguments chunk after the tool call has already been finished:
                Head
                    + "{\"tool_calls\":[{\"index\":0,\"function\":{\"arguments\":\"\"}}]},\"logprobs\":null,\"finish_reason\":\"tool_calls\",\"stop_reason\":128008}],\"usage\":{\"prompt_tokens\":226,\"total_tokens\":246,\"completion_tokens\":20}}",
                "{\"id\":\"chat-2267f7e2910a4254bac0650ba74cfc1c\",\"object\":\"chat.completion.chunk\",\"created\":1733162241,\"model\":\"meta/llama-3.1-8b-instruct:fp8\",\"choices\":[],\"usage\":{\"prompt_tokens\":226,\"total_tokens\":246,\"completion_tokens\":20}}",
            },
            "gpt-3.5-turbo",
            WithTool("searchGoogle")
        );

        const string Id = "chatcmpl-tool-b3b307239370432d9910d4b79b4dbbaa";
        Assert.Equal(
            new[]
            {
                "stream-start:warnings=0",
                "response-metadata:chat-2267f7e2910a4254bac0650ba74cfc1c|meta/llama-3.1-8b-instruct:fp8|2024-12-02T17:57:21.000Z",
                "text-start:0",
                "text-delta:0:",
                "tool-input-start:" + Id + ":searchGoogle",
                "tool-input-delta:" + Id + ":{\"query\": \"",
                "tool-input-delta:" + Id + ":latest",
                "tool-input-delta:" + Id + ": news",
                "tool-input-delta:" + Id + ": on",
                "tool-input-delta:" + Id + ": ai\"}",
                "tool-input-delta:" + Id + ":",
                "text-end:0",
                "tool-input-end:" + Id,
                "tool-call:" + Id + ":searchGoogle:{\"query\": \"latest news on ai\"}",
                "finish:ToolCalls|raw=tool_calls|metadata={\"openai\":{}}|input(total=226,noCache=226,cacheRead=0,cacheWrite=)|output(total=20,text=20,reasoning=0)|raw={\"prompt_tokens\":226,\"total_tokens\":246,\"completion_tokens\":20}",
            },
            OpenAIChatStreamSnapshot.Describe(parts)
        );
    }

    [Fact]
    [UpstreamTest(
        ToolCallsPrefix
            + "should stream tool call with missing type field (Azure AI Foundry / Mistral)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_tool_call_with_missing_type_field_Azure_AI_Foundry_Mistral()
    {
        // Azure AI Foundry and Mistral omit the `type` field in streaming tool call deltas.
        // The parser should accept null/undefined type as equivalent to "function".
        const string Head =
            "{\"id\":\"chatcmpl-azure-001\",\"object\":\"chat.completion.chunk\",\"created\":1711357598,\"model\":\"mistral-large\",\"choices\":[{\"index\":0,\"delta\":";
        var (parts, _) = await OpenAIChatStreamSnapshot.Run(
            new[]
            {
                Head
                    + "{\"role\":\"assistant\",\"content\":null,\"tool_calls\":[{\"index\":0,\"id\":\"call_abc123\",\"function\":{\"name\":\"test-tool\",\"arguments\":\"\"}}]},\"finish_reason\":null}]}",
                Head
                    + "{\"tool_calls\":[{\"index\":0,\"function\":{\"arguments\":\"{\\\"value\\\"\"}}]},\"finish_reason\":null}]}",
                Head
                    + "{\"tool_calls\":[{\"index\":0,\"function\":{\"arguments\":\":\\\"hello\\\"}\"}}]},\"finish_reason\":\"tool_calls\"}],\"usage\":{\"prompt_tokens\":10,\"completion_tokens\":5,\"total_tokens\":15}}",
            },
            "gpt-3.5-turbo",
            WithTool("test-tool")
        );

        var inputStart = Assert.Single(parts.OfType<ToolInputStartStreamPart>());
        Assert.Equal("call_abc123", inputStart.Id);
        Assert.Equal("test-tool", inputStart.ToolName);
        var toolCall = Assert.Single(parts.OfType<ToolCallStreamPart>());
        Assert.Equal("call_abc123", toolCall.ToolCallId);
        Assert.Equal("test-tool", toolCall.ToolName);
        Assert.Equal("{\"value\":\"hello\"}", toolCall.ArgumentsJson);
    }

    [Fact]
    [UpstreamTest(
        ToolCallsPrefix + "should stream tool call that is sent in one chunk",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_tool_call_that_is_sent_in_one_chunk()
    {
        var (parts, _) = await OpenAIChatStreamSnapshot.Run(
            new[]
            {
                SparkleChunk(
                    "{\"role\":\"assistant\",\"content\":null,\"tool_calls\":[{\"index\":0,\"id\":\"call_O17Uplv4lJvD6DVdIvFFeRMw\",\"type\":\"function\",\"function\":{\"name\":\"test-tool\",\"arguments\":\"{\\\"value\\\":\\\"Sparkle Day\\\"}\"}}]}"
                ),
                SparkleHead + "{},\"logprobs\":null,\"finish_reason\":\"tool_calls\"}]}",
                SparkleUsage,
            },
            "gpt-3.5-turbo",
            WithTool("test-tool")
        );

        Assert.Equal(
            SparkleHeader()
                .Concat(
                    new[]
                    {
                        "tool-input-delta:call_O17Uplv4lJvD6DVdIvFFeRMw:{\"value\":\"Sparkle Day\"}",
                        "tool-input-end:call_O17Uplv4lJvD6DVdIvFFeRMw",
                        "tool-call:call_O17Uplv4lJvD6DVdIvFFeRMw:test-tool:{\"value\":\"Sparkle Day\"}",
                        SparkleFinish,
                    }
                ),
            OpenAIChatStreamSnapshot.Describe(parts)
        );
    }
}
