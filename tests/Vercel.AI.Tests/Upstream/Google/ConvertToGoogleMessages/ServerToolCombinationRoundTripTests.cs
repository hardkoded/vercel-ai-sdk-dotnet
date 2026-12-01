// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using static Vercel.AI.Tests.ConvertToGoogleMessages.ConvertSupport;

namespace Vercel.AI.Tests.ConvertToGoogleMessages;

/// <summary>Port of <c>convert-to-google-messages.test.ts</c> &gt; <c>server tool combination round-trip</c>.</summary>
public sealed class ServerToolCombinationRoundTripTests
{
    private const string Suite = TestFile + "server tool combination round-trip::";

    private static GoogleToolCallAssistantPart Server(
        string input,
        string id,
        string? signature = null
    ) =>
        Call(
            "server:GOOGLE_SEARCH_WEB",
            input,
            "tc-1",
            "{\"google\":{\"serverToolCallId\":\""
                + id
                + "\",\"serverToolType\":\"GOOGLE_SEARCH_WEB\""
                + (signature == null ? "" : ",\"thoughtSignature\":\"" + signature + "\"")
                + "}}"
        );

    [Fact]
    [UpstreamTest(
        Suite + "should parse stringified code execution input",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_parse_stringified_code_execution_input()
    {
        var prompt = Convert(
            new GoogleMessageOptions(),
            Assistant(
                new GoogleToolCallAssistantPart(
                    "code_execution",
                    "{\"language\":\"PYTHON\",\"code\":\"print(17 * 19)\"}"
                )
                {
                    ToolCallId = "code-call-1",
                    ProviderExecuted = true,
                }
            )
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]![0]!,
            "{\"executableCode\":{\"language\":\"PYTHON\",\"code\":\"print(17 * 19)\"}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should preserve code execution parts alongside a function tool call",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_preserve_code_execution_parts_alongside_a_function_tool_call()
    {
        var prompt = Convert(
            new GoogleMessageOptions { IsGemini3Model = true },
            Assistant(
                new GoogleToolCallAssistantPart(
                    "code_execution",
                    "{\"language\":\"PYTHON\",\"code\":\"print(17 * 19)\"}"
                )
                {
                    ToolCallId = "code-call-1",
                    ProviderExecuted = true,
                },
                Call(
                    "listItems",
                    "{}",
                    "function-call-1",
                    "{\"google\":{\"thoughtSignature\":\"function-signature\"}}"
                ),
                new GoogleToolResultAssistantPart(
                    "code_execution",
                    "json",
                    "{\"outcome\":\"OUTCOME_OK\",\"output\":\"323\\n\"}"
                )
            ),
            new GoogleToolTurn([
                new GoogleToolResultPart("listItems")
                {
                    ToolCallId = "function-call-1",
                    OutputKind = "json",
                    Output = "{\"items\":[\"a\",\"b\"]}",
                },
            ])
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents,
            "[{\"role\":\"model\",\"parts\":[{\"executableCode\":{\"language\":\"PYTHON\",\"code\":\"print(17 * 19)\"}},{\"functionCall\":{\"id\":\"function-call-1\",\"name\":\"listItems\",\"args\":{}},\"thoughtSignature\":\"function-signature\"},{\"codeExecutionResult\":{\"outcome\":\"OUTCOME_OK\",\"output\":\"323\\n\"}}]},{\"role\":\"user\",\"parts\":[{\"functionResponse\":{\"id\":\"function-call-1\",\"name\":\"listItems\",\"response\":{\"name\":\"listItems\",\"content\":{\"items\":[\"a\",\"b\"]}}}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert assistant tool-call with serverToolCallId to toolCall wire format",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_assistant_tool_call_with_serverToolCallId_to_toolCall_wire_format()
    {
        var prompt = Convert(
            new GoogleMessageOptions(),
            Assistant(Server("{\"query\":\"test\"}", "server-id-1", "sig-abc"))
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]![0]!,
            "{\"toolCall\":{\"toolType\":\"GOOGLE_SEARCH_WEB\",\"args\":{\"query\":\"test\"},\"id\":\"server-id-1\"},\"thoughtSignature\":\"sig-abc\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "should convert assistant tool-call without serverToolCallId to functionCall wire format",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_assistant_tool_call_without_serverToolCallId_to_functionCall_wire_format()
    {
        var prompt = Convert(
            new GoogleMessageOptions(),
            Assistant(Call("weather", "{\"location\":\"SF\"}", "tc-1"))
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]![0]!,
            "{\"functionCall\":{\"id\":\"tc-1\",\"name\":\"weather\",\"args\":{\"location\":\"SF\"}}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "should convert tool result with serverToolCallId to toolResponse on last model content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_tool_result_with_serverToolCallId_to_toolResponse_on_last_model_content()
    {
        var prompt = Convert(
            new GoogleMessageOptions(),
            Assistant(Server("{\"query\":\"test\"}", "server-id-1")),
            new GoogleToolTurn([
                new GoogleToolResultPart("server:GOOGLE_SEARCH_WEB")
                {
                    ToolCallId = "tc-1",
                    OutputKind = "json",
                    Output = "{\"results\":[\"a\"]}",
                    ProviderOptions = GoogleTestSupport.ProviderOptions(
                        "{\"google\":{\"serverToolCallId\":\"server-id-1\",\"serverToolType\":\"GOOGLE_SEARCH_WEB\",\"thoughtSignature\":\"sig-resp\"}}"
                    ),
                },
            ])
        );

        Assert.Equal("model", (string?)prompt.Contents[0]!["role"]);
        Assert.Equal(2, prompt.Contents[0]!["parts"]!.AsArray().Count);
        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]![0]!,
            "{\"toolCall\":{\"toolType\":\"GOOGLE_SEARCH_WEB\",\"args\":{\"query\":\"test\"},\"id\":\"server-id-1\"}}"
        );
        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]![1]!,
            "{\"toolResponse\":{\"toolType\":\"GOOGLE_SEARCH_WEB\",\"response\":{\"results\":[\"a\"]},\"id\":\"server-id-1\"},\"thoughtSignature\":\"sig-resp\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should parse string input for server tool call args",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_parse_string_input_for_server_tool_call_args()
    {
        var prompt = Convert(
            new GoogleMessageOptions(),
            Assistant(Server("{\"query\":\"hello\"}", "sid-1"))
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]![0]!,
            "{\"toolCall\":{\"toolType\":\"GOOGLE_SEARCH_WEB\",\"args\":{\"query\":\"hello\"},\"id\":\"sid-1\"}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should pass object input directly for server tool call args",
        Coverage = UpstreamCoverage.Covered,
        Note = "Tool-call input is JSON text in the port, so an object input and a string input are the same value."
    )]
    public void Should_pass_object_input_directly_for_server_tool_call_args()
    {
        var prompt = Convert(
            new GoogleMessageOptions(),
            Assistant(Server("{\"query\":\"hello\"}", "sid-1"))
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]![0]!,
            "{\"toolCall\":{\"toolType\":\"GOOGLE_SEARCH_WEB\",\"args\":{\"query\":\"hello\"},\"id\":\"sid-1\"}}"
        );
    }
}
