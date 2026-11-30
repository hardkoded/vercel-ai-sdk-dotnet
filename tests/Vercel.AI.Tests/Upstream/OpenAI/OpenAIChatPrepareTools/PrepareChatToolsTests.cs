// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.OpenAI.OpenAIChatPrepareTools;

/// <summary>Port of <c>openai-chat-prepare-tools.test.ts</c> &gt; <c>prepareChatTools</c>.</summary>
public sealed class PrepareChatToolsTests
{
    private const string Id =
        "packages/openai/src/chat/openai-chat-prepare-tools.test.ts::prepareChatTools::";

    [Fact]
    [UpstreamTest(
        Id + "should return undefined tools and toolChoice when tools are null",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_return_undefined_tools_and_toolChoice_when_tools_are_null()
    {
        var result = OpenAIChatTools.Prepare(null, null);

        Assert.Null(result.Tools);
        Assert.Null(result.ToolChoice);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Id + "should return undefined tools and toolChoice when tools are empty",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_return_undefined_tools_and_toolChoice_when_tools_are_empty()
    {
        var result = OpenAIChatTools.Prepare(Array.Empty<LanguageModelTool>(), null);

        Assert.Null(result.Tools);
        Assert.Null(result.ToolChoice);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Id + "should correctly prepare function tools",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_correctly_prepare_function_tools()
    {
        var result = OpenAIChatTools.Prepare(
            new[] { OpenAITestSupport.Tool("testFunction", "A test function") },
            null
        );

        Assert.Null(result.ToolChoice);
        Assert.Empty(result.Warnings);
        OpenAITestSupport.Equal(
            result.Tools,
            """[{"type":"function","function":{"name":"testFunction","description":"A test function","parameters":{"type":"object","properties":{}}}}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should remove string propertyNames from function tools and warn",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_remove_string_propertyNames_from_function_tools_and_warn()
    {
        var result = OpenAIChatTools.Prepare(
            new[]
            {
                OpenAITestSupport.Tool(
                    "testFunction",
                    null,
                    schema: """{"type":"object","properties":{"values":{"type":"object","propertyNames":{"type":"string","pattern":"^[A-Z_]+$"}}}}"""
                ),
            },
            null
        );

        Assert.Null(result.ToolChoice);
        OpenAITestSupport.Equal(
            result.Tools,
            """[{"type":"function","function":{"name":"testFunction","parameters":{"type":"object","properties":{"values":{"type":"object"}}}}}]"""
        );
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("compatibility", warning.Type);
        Assert.Equal("JSON Schema propertyNames", warning.Feature);
        Assert.Equal(
            "OpenAI does not support JSON Schema propertyNames. It was removed before sending the schema, so OpenAI will not enforce property-name constraints.",
            warning.Details
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should remove regex lookaround patterns from function tools and warn",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_remove_regex_lookaround_patterns_from_function_tools_and_warn()
    {
        var result = OpenAIChatTools.Prepare(
            new[]
            {
                OpenAITestSupport.Tool(
                    "createContact",
                    null,
                    schema: """{"type":"object","properties":{"email":{"type":"string","format":"email","pattern":"^(?!\\.).+@.+$"},"username":{"type":"string","pattern":"^@[a-zA-Z0-9_]+$"}}}"""
                ),
            },
            null
        );

        Assert.Null(result.ToolChoice);
        OpenAITestSupport.Equal(
            result.Tools,
            """[{"type":"function","function":{"name":"createContact","parameters":{"type":"object","properties":{"email":{"type":"string","format":"email"},"username":{"type":"string","pattern":"^@[a-zA-Z0-9_]+$"}}}}}]"""
        );
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("compatibility", warning.Type);
        Assert.Equal("JSON Schema pattern with regex lookaround", warning.Feature);
        Assert.Equal(
            "OpenAI does not support regex lookaround in JSON Schema patterns. The pattern was removed before sending the schema, so OpenAI will not enforce that constraint.",
            warning.Details
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should add warnings for unsupported tools",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_warnings_for_unsupported_tools()
    {
        var result = OpenAIChatTools.Prepare(
            Array.Empty<LanguageModelTool>(),
            new[] { new OpenAIUnsupportedTool("provider", "unsupported_tool") },
            null
        );

        Assert.NotNull(result.Tools);
        Assert.Empty(result.Tools);
        Assert.Null(result.ToolChoice);
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("tool type: provider", warning.Feature);
    }

    [Fact]
    [UpstreamTest(Id + "should handle tool choice \"auto\"", Coverage = UpstreamCoverage.Covered)]
    public void Should_handle_tool_choice_auto()
    {
        var result = OpenAIChatTools.Prepare(
            new[] { OpenAITestSupport.Tool("testFunction", "Test", schema: "{}") },
            ToolChoice.Auto
        );

        OpenAITestSupport.Equal(result.ToolChoice, "\"auto\"");
    }

    [Fact]
    [UpstreamTest(
        Id + "should handle tool choice \"required\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_tool_choice_required()
    {
        var result = OpenAIChatTools.Prepare(
            new[] { OpenAITestSupport.Tool("testFunction", "Test", schema: "{}") },
            ToolChoice.Required
        );

        OpenAITestSupport.Equal(result.ToolChoice, "\"required\"");
    }

    [Fact]
    [UpstreamTest(Id + "should handle tool choice \"none\"", Coverage = UpstreamCoverage.Covered)]
    public void Should_handle_tool_choice_none()
    {
        var result = OpenAIChatTools.Prepare(
            new[] { OpenAITestSupport.Tool("testFunction", "Test", schema: "{}") },
            ToolChoice.None
        );

        OpenAITestSupport.Equal(result.ToolChoice, "\"none\"");
    }

    [Fact]
    [UpstreamTest(Id + "should handle tool choice \"tool\"", Coverage = UpstreamCoverage.Covered)]
    public void Should_handle_tool_choice_tool()
    {
        var result = OpenAIChatTools.Prepare(
            new[] { OpenAITestSupport.Tool("testFunction", "Test", schema: "{}") },
            ToolChoice.Tool("testFunction")
        );

        OpenAITestSupport.Equal(
            result.ToolChoice,
            """{"type":"function","function":{"name":"testFunction"}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should pass through strict mode when strict is true",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_pass_through_strict_mode_when_strict_is_true()
    {
        var result = OpenAIChatTools.Prepare(
            new[] { OpenAITestSupport.Tool("testFunction", "A test function", strict: true) },
            null
        );

        Assert.Null(result.ToolChoice);
        Assert.Empty(result.Warnings);
        OpenAITestSupport.Equal(
            result.Tools,
            """[{"type":"function","function":{"name":"testFunction","description":"A test function","parameters":{"type":"object","properties":{}},"strict":true}}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should pass through strict mode when strict is false",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_pass_through_strict_mode_when_strict_is_false()
    {
        var result = OpenAIChatTools.Prepare(
            new[] { OpenAITestSupport.Tool("testFunction", "A test function", strict: false) },
            null
        );

        Assert.Null(result.ToolChoice);
        Assert.Empty(result.Warnings);
        OpenAITestSupport.Equal(
            result.Tools,
            """[{"type":"function","function":{"name":"testFunction","description":"A test function","parameters":{"type":"object","properties":{}},"strict":false}}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should not include strict mode when strict is undefined",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_not_include_strict_mode_when_strict_is_undefined()
    {
        var result = OpenAIChatTools.Prepare(
            new[] { OpenAITestSupport.Tool("testFunction", "A test function") },
            null
        );

        Assert.Null(result.ToolChoice);
        Assert.Empty(result.Warnings);
        OpenAITestSupport.Equal(
            result.Tools,
            """[{"type":"function","function":{"name":"testFunction","description":"A test function","parameters":{"type":"object","properties":{}}}}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should pass through strict mode for multiple tools with different strict settings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_pass_through_strict_mode_for_multiple_tools_with_different_strict_settings()
    {
        var result = OpenAIChatTools.Prepare(
            new[]
            {
                OpenAITestSupport.Tool("strictTool", "A strict tool", strict: true),
                OpenAITestSupport.Tool("nonStrictTool", "A non-strict tool", strict: false),
                OpenAITestSupport.Tool("defaultTool", "A tool without strict setting"),
            },
            null
        );

        Assert.Null(result.ToolChoice);
        Assert.Empty(result.Warnings);
        OpenAITestSupport.Equal(
            result.Tools,
            """[{"type":"function","function":{"name":"strictTool","description":"A strict tool","parameters":{"type":"object","properties":{}},"strict":true}},{"type":"function","function":{"name":"nonStrictTool","description":"A non-strict tool","parameters":{"type":"object","properties":{}},"strict":false}},{"type":"function","function":{"name":"defaultTool","description":"A tool without strict setting","parameters":{"type":"object","properties":{}}}}]"""
        );
    }
}
