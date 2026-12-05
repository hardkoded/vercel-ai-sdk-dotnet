// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Subquadratic.SubquadraticChatLanguageModel.SubquadraticChatLanguageModelSupport;

namespace Vercel.AI.Tests.Upstream.Subquadratic.SubquadraticChatLanguageModel;

/// <summary>Port of <c>subquadratic-chat-language-model.test.ts</c> &gt; <c>request body</c>.</summary>
public sealed class RequestBodyTests
{
    private const string Prefix =
        "packages/subquadratic/src/subquadratic-chat-language-model.test.ts::request body::";
    private const string Commit = "5af5999435bfe5fbfc84931e92533c67854df99e";

    public static TheoryData<string, string> ReasoningEfforts =>
        new()
        {
            { "minimal", "low" },
            { "low", "low" },
            { "medium", "high" },
            { "high", "high" },
            { "xhigh", "max" },
            { "max", "max" },
            { "none", "low" },
        };

    public static TheoryData<string> AutoAndNone => new() { "auto", "none" };

    [Fact]
    [UpstreamTest(
        Prefix + "omits a temperature other than 1 with a warning and keeps 1",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Omits_a_temperature_other_than_1_with_a_warning_and_keeps_1()
    {
        var omitted = await Prepare(options => options.Temperature = 0.2);
        Assert.False(omitted.Body.ContainsKey("temperature"));
        var warning = Assert.Single(omitted.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("temperature", warning.Feature);
        Assert.Equal(
            "SubQ only supports a temperature of 1. temperature is omitted.",
            warning.Message
        );

        var kept = await Prepare(options => options.Temperature = 1);
        Assert.Equal(1, kept.Body["temperature"]!.GetValue<double>());
        Assert.Empty(kept.Warnings);
    }

    [Theory]
    [MemberData(nameof(ReasoningEfforts))]
    [UpstreamTest(
        Prefix + "maps reasoning %s to effort %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Maps_reasoning_to_effort(string reasoning, string effort)
    {
        var (body, warnings) = await Prepare(options => options.Reasoning = reasoning);
        Assert.Equal(effort, body["reasoning_effort"]!.GetValue<string>());
        if (reasoning == effort)
        {
            Assert.Empty(warnings);
        }
        else
        {
            var warning = Assert.Single(warnings);
            Assert.Equal("compatibility", warning.Type);
            Assert.Equal("reasoning", warning.Feature);
            Assert.Equal(
                "reasoning \""
                    + reasoning
                    + "\" is not directly supported by this model. mapped to effort \""
                    + effort
                    + "\".",
                warning.Message
            );
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "omits reasoning effort by default and sends the provider option unchanged",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Omits_reasoning_effort_by_default_and_sends_the_provider_option_unchanged()
    {
        Assert.False((await Prepare()).Body.ContainsKey("reasoning_effort"));
        var (body, _) = await Prepare(options =>
        {
            options.Reasoning = "max";
            options.ProviderOptions = ChatTestSupport.Bag(
                "subquadratic",
                "{\"reasoningEffort\":\"medium\"}"
            );
        });
        Assert.Equal("medium", body["reasoning_effort"]!.GetValue<string>());

        // The typed options builder sends the same provider option.
        var typed = new Vercel.AI.Subquadratic.SubquadraticLanguageModelChatOptions
        {
            User = "end-user",
            ReasoningEffort = "medium",
            TextVerbosity = "low",
            StrictJsonSchema = false,
        }.ToProviderOptions();
        var typedBag = typed["subquadratic"];
        Assert.Equal("end-user", typedBag.GetProperty("user").GetString());
        Assert.Equal("medium", typedBag.GetProperty("reasoningEffort").GetString());
        Assert.Equal("low", typedBag.GetProperty("textVerbosity").GetString());
        Assert.False(typedBag.GetProperty("strictJsonSchema").GetBoolean());
        var (typedBody, _) = await Prepare(options =>
        {
            options.Reasoning = "max";
            options.ProviderOptions = typed;
        });
        Assert.Equal("medium", typedBody["reasoning_effort"]!.GetValue<string>());
    }

    [Theory]
    [MemberData(nameof(AutoAndNone))]
    [UpstreamTest(
        Prefix + "keeps auto and none tool choice unchanged",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keeps_auto_and_none_tool_choice_unchanged(string type)
    {
        var (body, warnings) = await Prepare(options =>
        {
            options.Tools = Tools;
            options.ToolChoice = type == "auto" ? ToolChoice.Auto : ToolChoice.None;
        });
        Assert.Equal(type, body["tool_choice"]!.GetValue<string>());
        Assert.Equal(2, body["tools"]!.AsArray().Count);
        Assert.Empty(warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends required tool choice as auto with a warning",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_required_tool_choice_as_auto_with_a_warning()
    {
        var (body, warnings) = await Prepare(options =>
        {
            options.Tools = Tools;
            options.ToolChoice = ToolChoice.Required;
        });
        Assert.Equal("auto", body["tool_choice"]!.GetValue<string>());
        Assert.Equal(2, body["tools"]!.AsArray().Count);
        var warning = Assert.Single(warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("toolChoice", warning.Feature);
        Assert.Contains("Using 'auto' instead.", warning.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends only the named tool with auto tool choice and a warning",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_only_the_named_tool_with_auto_tool_choice_and_a_warning()
    {
        var (body, warnings) = await Prepare(options =>
        {
            options.Tools = Tools;
            options.ToolChoice = ToolChoice.Tool("time");
        });
        Assert.Equal("auto", body["tool_choice"]!.GetValue<string>());
        var tool = Assert.Single(body["tools"]!.AsArray());
        Assert.Equal("function", tool!["type"]!.GetValue<string>());
        Assert.Equal("time", tool["function"]!["name"]!.GetValue<string>());
        var warning = Assert.Single(warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("toolChoice", warning.Feature);
        Assert.Contains("Only the 'time' tool is sent with 'auto' tool choice.", warning.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends a strict JSON schema response format",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_a_strict_JSON_schema_response_format()
    {
        const string schema =
            "{\"type\":\"object\",\"properties\":{\"answer\":{\"type\":\"number\"}},\"required\":[\"answer\"],\"additionalProperties\":false}";
        var (body, _) = await Prepare(options =>
        {
            options.JsonResponse = true;
            options.JsonSchema = ChatTestSupport.Json(schema);
        });
        JsonAssert.Equal(
            body["response_format"],
            "{\"type\":\"json_schema\",\"json_schema\":{\"schema\":"
                + schema
                + ",\"strict\":true,\"name\":\"response\"}}"
        );
    }
}
