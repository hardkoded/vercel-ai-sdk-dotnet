// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Tools = Vercel.AI.OpenAICompatible.OpenAICompatiblePrepareTools;

namespace Vercel.AI.Tests.Upstream.OpenAICompatible.OpenAICompatiblePrepareTools;

/// <summary>Port of <c>openai-compatible-prepare-tools.test.ts</c> &gt; <c>prepareTools</c>.</summary>
public sealed class PrepareToolsTests
{
    private const string Prefix =
        "packages/openai-compatible/src/chat/openai-compatible-prepare-tools.test.ts::prepareTools::";

    private static JsonElement Json(string json) => JsonDocument.Parse(json).RootElement.Clone();

    private static LanguageModelTool Tool(string description, string schema) =>
        new("testFunction", description, Json(schema));

    [Fact]
    [UpstreamTest(
        Prefix + "should return undefined tools and toolChoice when tools are null",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_return_undefined_tools_and_toolChoice_when_tools_are_null()
    {
        var result = Tools.PrepareTools(null, null);

        Assert.Null(result.Tools);
        Assert.Null(result.ToolChoice);
        Assert.Empty(result.ToolWarnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return undefined tools and toolChoice when tools are empty",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_return_undefined_tools_and_toolChoice_when_tools_are_empty()
    {
        var result = Tools.PrepareTools(Array.Empty<LanguageModelTool>(), null);

        Assert.Null(result.Tools);
        Assert.Null(result.ToolChoice);
        Assert.Empty(result.ToolWarnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should correctly prepare function tools",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_correctly_prepare_function_tools()
    {
        var result = Tools.PrepareTools(
            new[] { Tool("A test function", "{\"type\":\"object\",\"properties\":{}}") },
            null
        );

        Assert.Null(result.ToolChoice);
        Assert.Empty(result.ToolWarnings);
        Assert.True(
            JsonNode.DeepEquals(
                result.Tools,
                JsonNode.Parse(
                    "[{\"function\":{\"description\":\"A test function\",\"name\":\"testFunction\",\"parameters\":{\"properties\":{},\"type\":\"object\"}},\"type\":\"function\"}]"
                )
            ),
            result.Tools?.ToJsonString()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should add warnings for unsupported provider-defined tools",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_warnings_for_unsupported_provider_defined_tools()
    {
        var result = Tools.PrepareTools(
            new[]
            {
                LanguageModelTool.ProviderDefined(
                    "some.unsupported_tool",
                    "unsupported_tool",
                    Json("{}")
                ),
            },
            null
        );

        Assert.NotNull(result.Tools);
        Assert.Empty(result.Tools);
        Assert.Null(result.ToolChoice);
        var warning = Assert.Single(result.ToolWarnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("provider-defined tool some.unsupported_tool", warning.Feature);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle tool choice \"auto\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_tool_choice_auto()
    {
        var result = Tools.PrepareTools(new[] { Tool("Test", "{}") }, ToolChoice.Auto);

        Assert.Equal("auto", result.ToolChoice!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle tool choice \"required\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_tool_choice_required()
    {
        var result = Tools.PrepareTools(new[] { Tool("Test", "{}") }, ToolChoice.Required);

        Assert.Equal("required", result.ToolChoice!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle tool choice \"none\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_tool_choice_none()
    {
        var result = Tools.PrepareTools(new[] { Tool("Test", "{}") }, ToolChoice.None);

        Assert.Equal("none", result.ToolChoice!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle tool choice \"tool\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_tool_choice_tool()
    {
        var result = Tools.PrepareTools(
            new[] { Tool("Test", "{}") },
            ToolChoice.Tool("testFunction")
        );

        Assert.True(
            JsonNode.DeepEquals(
                result.ToolChoice,
                JsonNode.Parse("{\"type\":\"function\",\"function\":{\"name\":\"testFunction\"}}")
            ),
            result.ToolChoice?.ToJsonString()
        );
    }
}
