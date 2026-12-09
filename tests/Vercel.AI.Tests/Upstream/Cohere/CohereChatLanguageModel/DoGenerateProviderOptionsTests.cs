// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using static Vercel.AI.Tests.Upstream.Cohere.CohereTestSupport;

namespace Vercel.AI.Tests.Upstream.Cohere.CohereChatLanguageModel;

/// <summary>Port of <c>cohere-chat-language-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>provider options</c>.</summary>
public sealed class DoGenerateProviderOptionsTests
{
    private const string Suite =
        "packages/cohere/src/cohere-chat-language-model.test.ts::doGenerate > provider options::";

    [Fact]
    [UpstreamTest(
        Suite + "should not send provider option parameters by default",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5c49190864c434db3220173a3d7139256de71e5e"
    )]
    public async Task Should_not_send_provider_option_parameters_by_default()
    {
        var handler = JsonFixture("cohere-text");

        await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        var body = Json(handler.Calls[0].Text);
        Assert.False(body.TryGetProperty("safety_mode", out _));
        Assert.False(body.TryGetProperty("citation_options", out _));
        Assert.False(body.TryGetProperty("strict_tools", out _));
        Assert.False(body.TryGetProperty("logprobs", out _));
        Assert.False(body.TryGetProperty("priority", out _));
    }

    [Fact]
    [UpstreamTest(
        Suite + "should send the safety mode, citation options, strict tools and priority",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5c49190864c434db3220173a3d7139256de71e5e"
    )]
    public async Task Should_send_the_safety_mode_citation_options_strict_tools_and_priority()
    {
        var handler = JsonFixture("cohere-text");
        var options = TestPrompt();
        options.Tools = new[]
        {
            FunctionTool(
                "test-tool",
                "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"additionalProperties\":false}"
            ),
        };
        options.ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["cohere"] = Json(
                "{\"safetyMode\":\"STRICT\",\"citationOptions\":{\"mode\":\"FAST\"},\"strictTools\":true,\"priority\":5}"
            ),
        };

        await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        var body = Json(handler.Calls[0].Text);
        Assert.Equal("STRICT", body.GetProperty("safety_mode").GetString());
        Assert.Equal("FAST", body.GetProperty("citation_options").GetProperty("mode").GetString());
        Assert.True(body.GetProperty("strict_tools").GetBoolean());
        Assert.Equal(5, body.GetProperty("priority").GetInt32());
    }
}
