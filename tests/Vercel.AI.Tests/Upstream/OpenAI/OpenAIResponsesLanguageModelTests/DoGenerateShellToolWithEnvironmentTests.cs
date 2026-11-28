// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.OpenAIResponsesLanguageModelTests.OpenAIResponsesGenerateSupport;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doGenerate &gt; shell tool with environment</c>.</summary>
public sealed class DoGenerateShellToolWithEnvironmentTests
{
    private const string Id = DoGenerate + " > shell tool with environment::";

    private static Task<(LanguageModelGenerateResult Result, OpenAICapture Capture)> Run() =>
        RunFixture(
            "gpt-5.2",
            "openai-shell-skills.1",
            [ProviderTool("openai.shell", "shell", """{"environment":{"type":"containerAuto"}}""")]
        );

    [Fact]
    [UpstreamTest(
        Id + "should send request body with shell tool and environment",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_request_body_with_shell_tool_and_environment()
    {
        var (_, capture) = await Run();

        AssertRequestBody(
            capture,
            "{\"input\":"
                + HelloInput
                + ",\"model\":\"gpt-5.2\",\"tools\":[{\"environment\":{\"type\":\"container_auto\"},\"type\":\"shell\"}]}"
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should include shell tool call and server-executed result in content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_shell_tool_call_and_server_executed_result_in_content()
    {
        var (result, _) = await Run();

        var responseText = string.Join(
            "  \n\n",
            "Build a STOP huge signal STOP on the STOP beach using STOP rocks or STOP logs.",
            "Light a STOP smoky fire STOP when ships STOP appear; burn STOP green leaves STOP to make STOP thick smoke STOP.",
            "Create a STOP distress flag STOP on a STOP tall pole STOP (shirt or STOP sailcloth), and STOP wave it STOP.",
            "Set up STOP three fires STOP in a STOP triangle (international distress). STOP Keep dry STOP tinder ready STOP.",
            "Write “SOS” STOP in large STOP letters on STOP sand or STOP grass, at least STOP 30 meters STOP across.",
            "If you STOP find a STOP bottle, write STOP your location, date, and STOP “NEED RESCUE,” then STOP cast it STOP into the current.",
            "Move to STOP higher ground STOP daily; scan STOP horizon at dawn and STOP dusk. Use a STOP mirror-like object (polished metal, glass) to flash STOP sunlight toward ships.",
            "Ration water STOP; collect rain STOP with leaves, shells, or cloth. Build a STOP simple shelter STOP near resources but above storm tide. Keep yourself healthy so you can signal quickly."
        );

        Assert.Equal(responseText, result.Content.OfType<GeneratedText>().First().Text);
        var expected = JsonNode
            .Parse(OpenAIResponsesSupport.Fixture("openai-shell-skills.1.generate.snap.json"))!
            .AsArray();
        foreach (var part in expected)
        {
            if (part!["type"]!.GetValue<string>() == "text")
            {
                // Upstream replaces the response text with a placeholder in the snapshot.
                part["text"] = responseText;
            }
        }

        OpenAIResponsesSupport.AssertContent(result.Content, expected, includeCitations: true);
    }
}
