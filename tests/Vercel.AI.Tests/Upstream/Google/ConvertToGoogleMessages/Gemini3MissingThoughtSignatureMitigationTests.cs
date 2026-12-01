// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using static Vercel.AI.Tests.ConvertToGoogleMessages.ConvertSupport;

namespace Vercel.AI.Tests.ConvertToGoogleMessages;

/// <summary>Port of <c>convert-to-google-messages.test.ts</c> &gt; <c>Gemini 3 missing thoughtSignature mitigation</c>.</summary>
public sealed class Gemini3MissingThoughtSignatureMitigationTests
{
    private const string Suite = TestFile + "Gemini 3 missing thoughtSignature mitigation::";

    private static GoogleMessageOptions Gemini3() => new() { IsGemini3Model = true };

    private static GoogleMessageOptions Gemini3Vertex() =>
        new() { IsGemini3Model = true, ProviderOptionNames = ["googleVertex", "vertex"] };

    private static GoogleTurn[] PromptWithToolCallMissingSignature() =>
        [
            User("hi"),
            Assistant(Call("weather", "{\"location\":\"SF\"}", "tc_1")),
            new GoogleToolTurn([
                new GoogleToolResultPart("weather")
                {
                    ToolCallId = "tc_1",
                    OutputKind = "json",
                    Output = "{\"temperature\":72}",
                },
            ]),
        ];

    private static GoogleToolCallAssistantPart Server(string signature) =>
        Call(
            "server:GOOGLE_SEARCH_WEB",
            "{\"query\":\"weather\"}",
            "server_call",
            "{\"google\":{\"serverToolCallId\":\"server_call\",\"serverToolType\":\"GOOGLE_SEARCH_WEB\",\"thoughtSignature\":\""
                + signature
                + "\"}}"
        );

    [Fact]
    [UpstreamTest(
        Suite
            + "injects skip_thought_signature_validator and emits a warning for Gemini 3 when a tool-call has no signature",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Injects_skip_thought_signature_validator_and_emits_a_warning_for_Gemini_3_when_a_tool_call_has_no_signature()
    {
        var options = Gemini3();
        var prompt = GoogleMessages.Convert(PromptWithToolCallMissingSignature(), options);

        var assistant = prompt.Contents.First(c => (string?)c!["role"] == "model")!;
        GoogleTestSupport.JsonEqual(
            assistant["parts"]![0]!,
            "{\"functionCall\":{\"id\":\"tc_1\",\"name\":\"weather\",\"args\":{\"location\":\"SF\"}},\"thoughtSignature\":\"skip_thought_signature_validator\"}"
        );
        var warning = Assert.Single(options.Warnings);
        Assert.Equal("other", warning.Type);
        Assert.Contains("skip_thought_signature_validator", warning.Message);
        Assert.Contains("`weather`", warning.Message);
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "does NOT inject the sentinel or warn for unsigned parallel calls after a signed call",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Does_NOT_inject_the_sentinel_or_warn_for_unsigned_parallel_calls_after_a_signed_call()
    {
        var options = Gemini3Vertex();
        var prompt = Convert(
            options,
            Assistant(
                Call(
                    "get_weather",
                    "{\"city\":\"Paris\"}",
                    "tc_paris",
                    "{\"vertex\":{\"thoughtSignature\":\"parallel_batch_signature\"}}"
                ),
                Call("get_weather", "{\"city\":\"Tokyo\"}", "tc_tokyo"),
                Call("get_weather", "{\"city\":\"New York\"}", "tc_new_york")
            )
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]!,
            "[{\"functionCall\":{\"id\":\"tc_paris\",\"name\":\"get_weather\",\"args\":{\"city\":\"Paris\"}},\"thoughtSignature\":\"parallel_batch_signature\"},{\"functionCall\":{\"id\":\"tc_tokyo\",\"name\":\"get_weather\",\"args\":{\"city\":\"Tokyo\"}}},{\"functionCall\":{\"id\":\"tc_new_york\",\"name\":\"get_weather\",\"args\":{\"city\":\"New York\"}}}]"
        );
        Assert.Empty(options.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "does NOT inject the sentinel when other response parts separate parallel function calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Does_NOT_inject_the_sentinel_when_other_response_parts_separate_parallel_function_calls()
    {
        var options = Gemini3();
        var prompt = Convert(
            options,
            Assistant(
                Call(
                    "weather",
                    "{\"location\":\"SF\"}",
                    "tc_signed",
                    "{\"google\":{\"thoughtSignature\":\"signed_batch\"}}"
                ),
                new GoogleTextAssistantPart("Checking another city in the same response."),
                Call("weather", "{\"location\":\"NYC\"}", "tc_unsigned")
            )
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]![2]!,
            "{\"functionCall\":{\"id\":\"tc_unsigned\",\"name\":\"weather\",\"args\":{\"location\":\"NYC\"}}}"
        );
        Assert.Empty(options.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "does NOT inject the sentinel when server tool parts separate parallel function calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Does_NOT_inject_the_sentinel_when_server_tool_parts_separate_parallel_function_calls()
    {
        var options = Gemini3();
        var prompt = Convert(
            options,
            Assistant(
                Call(
                    "weather",
                    "{\"location\":\"SF\"}",
                    "signed_function_call",
                    "{\"google\":{\"thoughtSignature\":\"function_signature\"}}"
                ),
                Server("server_call_signature"),
                new GoogleToolResultAssistantPart(
                    "server:GOOGLE_SEARCH_WEB",
                    "json",
                    "{\"results\":[]}"
                )
                {
                    ProviderOptions = GoogleTestSupport.ProviderOptions(
                        "{\"google\":{\"serverToolCallId\":\"server_call\",\"serverToolType\":\"GOOGLE_SEARCH_WEB\",\"thoughtSignature\":\"server_response_signature\"}}"
                    ),
                },
                Call("weather", "{\"location\":\"NYC\"}", "unsigned_function_call")
            )
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]![3]!,
            "{\"functionCall\":{\"id\":\"unsigned_function_call\",\"name\":\"weather\",\"args\":{\"location\":\"NYC\"}}}"
        );
        Assert.Empty(options.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "injects the sentinel when a signed server tool call precedes an unsigned function call",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Injects_the_sentinel_when_a_signed_server_tool_call_precedes_an_unsigned_function_call()
    {
        var options = Gemini3();
        var prompt = Convert(
            options,
            Assistant(
                Server("server_signature"),
                Call("weather", "{\"location\":\"NYC\"}", "function_call")
            )
        );

        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]!,
            "[{\"toolCall\":{\"toolType\":\"GOOGLE_SEARCH_WEB\",\"args\":{\"query\":\"weather\"},\"id\":\"server_call\"},\"thoughtSignature\":\"server_signature\"},{\"functionCall\":{\"id\":\"function_call\",\"name\":\"weather\",\"args\":{\"location\":\"NYC\"}},\"thoughtSignature\":\"skip_thought_signature_validator\"}]"
        );
        var warning = Assert.Single(options.Warnings);
        Assert.Contains("`weather`", warning.Message);
    }

    [Fact]
    [UpstreamTest(
        Suite + "does NOT inject the sentinel for non-Gemini-3 models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Does_NOT_inject_the_sentinel_for_non_Gemini_3_models()
    {
        var options = new GoogleMessageOptions { IsGemini3Model = false };
        var prompt = GoogleMessages.Convert(PromptWithToolCallMissingSignature(), options);

        var assistant = prompt.Contents.First(c => (string?)c!["role"] == "model")!;
        GoogleTestSupport.JsonEqual(
            assistant["parts"]![0]!,
            "{\"functionCall\":{\"id\":\"tc_1\",\"name\":\"weather\",\"args\":{\"location\":\"SF\"}}}"
        );
        Assert.Empty(options.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Suite + "does NOT inject the sentinel when a real signature is present under `google`",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Does_NOT_inject_the_sentinel_when_a_real_signature_is_present_under_google()
    {
        var options = Gemini3();
        var prompt = Convert(
            options,
            User("hi"),
            Assistant(
                Call(
                    "weather",
                    "{\"location\":\"SF\"}",
                    "tc_1",
                    "{\"google\":{\"thoughtSignature\":\"real_sig\"}}"
                )
            )
        );

        var assistant = prompt.Contents.First(c => (string?)c!["role"] == "model")!;
        Assert.Equal("real_sig", (string?)assistant["parts"]![0]!["thoughtSignature"]);
        Assert.Empty(options.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Suite + "does NOT inject the sentinel when a real signature is present under `vertex`",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Does_NOT_inject_the_sentinel_when_a_real_signature_is_present_under_vertex()
    {
        var options = Gemini3Vertex();
        var prompt = Convert(
            options,
            User("hi"),
            Assistant(
                Call(
                    "weather",
                    "{\"location\":\"SF\"}",
                    "tc_1",
                    "{\"vertex\":{\"thoughtSignature\":\"vertex_sig\"}}"
                )
            )
        );

        var assistant = prompt.Contents.First(c => (string?)c!["role"] == "model")!;
        Assert.Equal("vertex_sig", (string?)assistant["parts"]![0]!["thoughtSignature"]);
        Assert.Empty(options.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "does NOT inject the sentinel when a real signature is present under `googleVertex`",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Does_NOT_inject_the_sentinel_when_a_real_signature_is_present_under_googleVertex()
    {
        var options = Gemini3();
        var prompt = Convert(
            options,
            User("hi"),
            Assistant(
                Call(
                    "weather",
                    "{\"location\":\"SF\"}",
                    "tc_1",
                    "{\"googleVertex\":{\"thoughtSignature\":\"google_vertex_sig\"}}"
                )
            )
        );

        var assistant = prompt.Contents.First(c => (string?)c!["role"] == "model")!;
        Assert.Equal("google_vertex_sig", (string?)assistant["parts"]![0]!["thoughtSignature"]);
        Assert.Empty(options.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Suite + "emits one warning per request listing each affected tool name",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Emits_one_warning_per_request_listing_each_affected_tool_name()
    {
        var options = Gemini3();
        Convert(
            options,
            User("hi"),
            Assistant(
                Call("weather", "{\"location\":\"SF\"}", "tc_1"),
                Call("weather", "{\"location\":\"NYC\"}", "tc_2"),
                Call("search", "{\"query\":\"q\"}", "tc_3")
            )
        );

        var warning = Assert.Single(options.Warnings);
        Assert.Contains("3 ", warning.Message);
        Assert.Contains("`weather`", warning.Message);
        Assert.Contains("`search`", warning.Message);
    }
}
