// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Anthropic.AnthropicClaude56.Claude56Support;

namespace Vercel.AI.Tests.Upstream.Anthropic.AnthropicClaude56;

[Collection("AnthropicParity")]
public sealed class SchemaEnforcementTests
{
    private const string Suite = TestFile + "schema enforcement::";
    private const string Model = "claude-opus-5-6";
    private const string Call = """{"type":"tool_use","id":"tool","name":"lookup","input":{}}""";

    private static LanguageModelCallOptions Options(ToolChoice? toolChoice = null)
    {
        var options = AnthropicParity.Hello();
        options.Tools =
        [
            new LanguageModelTool(
                "lookup",
                null,
                AnthropicParity.Json(
                    """{"type":"object","properties":{"item":{"type":"string","nullable":false}},"additionalProperties":false}"""
                ),
                strict: true
            ),
        ];
        options.ToolChoice = toolChoice;
        return options;
    }

    [Fact]
    [UpstreamTest(
        Suite + "sanitizes strict tool schemas and discards failed text and calls",
        Coverage = UpstreamCoverage.Covered,
        Commit = Claude56Support.Commit
    )]
    public async Task Sanitizes_strict_tool_schemas_and_discards_failed_text_and_calls()
    {
        var handler = Respond(
            $$"""[{"type":"text","text":"{\"item\":"},{{Call}}]""",
            "schema_enforcement_failed"
        );
        var result = await Generate(handler, Model, Options(ToolChoice.Required));
        var body = Body(handler);

        AssertJson(
            """{"type":"string"}""",
            body["tools"]![0]!["input_schema"]!["properties"]!["item"]
        );
        AssertJson("""{"type":"auto"}""", body["tool_choice"]);
        Assert.Empty(result.Content);
        Assert.Equal(FinishReason.Error, result.FinishReason);
        Assert.Equal("schema_enforcement_failed", result.RawFinishReason);
    }

    [Theory]
    [InlineData("schema_enforcement_failed", FinishReason.Error, 0)]
    [InlineData("max_tokens", FinishReason.Length, 1)]
    [InlineData("tool_use", FinishReason.ToolCalls, 1)]
    [UpstreamTest(
        Suite + "checks %s before releasing a strict tool call",
        Coverage = UpstreamCoverage.Covered,
        Commit = Claude56Support.Commit
    )]
    public async Task Checks_before_releasing_a_strict_tool_call(
        string stopReason,
        FinishReason unified,
        int count
    )
    {
        var partialJson = stopReason == "max_tokens" ? "{\\\"item\\\":" : "{}";
        var handler = StreamBlock(
            Call,
            [$$"""{"type":"input_json_delta","partial_json":"{{partialJson}}"}"""],
            stopReason
        );
        var parts = await Stream(handler, Model, Options());

        Assert.Equal(count, parts.OfType<ToolCallStreamPart>().Count());
        var finish = Assert.IsType<FinishStreamPart>(parts[^1]);
        Assert.Equal(unified, finish.FinishReason);
        Assert.Equal(stopReason, finish.RawFinishReason);
    }
}
