// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.AnthropicLanguageModelTests;

/// <summary>Port of <c>anthropic-language-model.test.ts</c> &gt; <c>AnthropicLanguageModel &gt; %s conditional sampling</c>.</summary>
public sealed class ConditionalSamplingTests
{
    public static TheoryData<string, string> Cases()
    {
        var data = new TheoryData<string, string>();
        foreach (
            var model in new[]
            {
                "claude-opus-4-5",
                "claude-opus-4-6",
                "claude-sonnet-4-6",
                "claude-haiku-4-5",
                "claude-sonnet-4-5",
            }
        )
        {
            foreach (var parameter in new[] { "temperature", "top_p", "top_k" })
            {
                data.Add(model, parameter);
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    [UpstreamTest(
        AnthropicLanguageModelTestSupport.Prefix
            + "%s conditional sampling::forwards $parameter when thinking is disabled",
        Coverage = UpstreamCoverage.Covered,
        Commit = "13b242c3dec7b92a78fd7b29fb4d1b9461338dd3"
    )]
    public async Task Forwards_parameter_when_thinking_is_disabled(string modelId, string parameter)
    {
        var options = AnthropicParity.WithProvider("{\"thinking\":{\"type\":\"disabled\"}}");
        switch (parameter)
        {
            case "temperature":
                options.Temperature = 0.3;
                break;
            case "top_p":
                options.TopP = 0.8;
                break;
            default:
                options.TopK = 20;
                break;
        }

        var handler = LanguageModelTestSupport.JsonFixture("anthropic-text");
        var result = await AnthropicParity
            .Client(handler)
            .LanguageModel(modelId)
            .DoGenerateAsync(options, CancellationToken.None);

        var body = JsonNode.Parse(handler.Body)!;
        var expected = parameter switch
        {
            "temperature" => 0.3,
            "top_p" => 0.8,
            _ => 20,
        };
        Assert.Equal(expected, body[parameter]!.GetValue<double>());
        Assert.Equal("{\"type\":\"disabled\"}", body["thinking"]!.ToJsonString());
        Assert.Empty(result.Warnings);
    }
}
