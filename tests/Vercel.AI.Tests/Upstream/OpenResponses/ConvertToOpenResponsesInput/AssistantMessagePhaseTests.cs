// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenResponses;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenResponses.ConvertToOpenResponsesInput.ConvertToOpenResponsesInputSupport;

namespace Vercel.AI.Tests.Upstream.OpenResponses.ConvertToOpenResponsesInput;

/// <summary>Port of <c>convert-to-open-responses-input.test.ts</c> &gt; <c>custom tool results</c> &gt; <c>assistant message phase</c>.</summary>
public sealed class AssistantMessagePhaseTests
{
    private const string Prefix =
        "packages/open-responses/src/responses/convert-to-open-responses-input.test.ts::custom tool results > assistant message phase::";

    private static IReadOnlyDictionary<string, JsonElement> Options(string providerData) =>
        ChatTestSupport.Bag("test-provider", providerData);

    private static AssistantTextPart Text(string text, string providerData) =>
        new(text, Options(providerData));

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve phase on assistant messages and split when phase changes",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public void Should_preserve_phase_on_assistant_messages_and_split_when_phase_changes()
    {
        var result = OpenResponsesInput.Convert(
            [
                Assistant(
                    Text("Checking...", """{"phase":"commentary"}"""),
                    Text("Done.", """{"phase":"final_answer"}""")
                ),
            ],
            "test-provider"
        );

        JsonAssert.Equal(
            result.Input,
            """[{"type":"message","role":"assistant","phase":"commentary","content":[{"type":"output_text","text":"Checking..."}]},{"type":"message","role":"assistant","phase":"final_answer","content":[{"type":"output_text","text":"Done."}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve phase under strictResponseInput",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public void Should_preserve_phase_under_strictResponseInput()
    {
        var result = OpenResponsesInput.Convert(
            [Assistant(Text("Checking...", """{"phase":"commentary"}"""))],
            "test-provider",
            strictResponseInput: true
        );

        JsonAssert.Equal(
            result.Input,
            """[{"type":"message","role":"assistant","phase":"commentary","content":"Checking..."}]"""
        );
    }
}
