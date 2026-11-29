// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Tests.ConvertToOpenAIResponsesInput;
using static Vercel.AI.Tests.ConvertToOpenAIResponsesInput.ConvertToOpenAIResponsesInputSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIResponsesInputToolSearch;

/// <summary>Port of the <c>convert-to-openai-responses-input-tool-search.test.ts</c> tests that sit outside any <c>describe</c>.</summary>
public sealed class ConvertToOpenAIResponsesInputToolSearchTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input-tool-search.test.ts::preserves distinct hosted tool search item references from provider metadata",
        Coverage = UpstreamCoverage.Covered,
        Note = "The port keeps provider metadata as provider options: the call's metadata is its options, and the result's metadata is set on the tool message."
    )]
    public void Preserves_distinct_hosted_tool_search_item_references_from_provider_metadata()
    {
        var call = new GeneratedToolCall(
            "tsc_hosted_123",
            "tool_search",
            """{"arguments":{"paths":["get_weather"]},"call_id":null}""",
            OpenAITestSupport.Json("""{"openai":{"itemId":"tsc_hosted_123"}}""")
        )
        {
            ProviderExecuted = true,
        };
        var output = new ToolModelMessage(
            "tsc_hosted_123",
            "tool_search",
            """{"tools":[{"name":"get_weather","type":"function"}]}""",
            false,
            "json",
            OpenAITestSupport.Json("""{"openai":{"itemId":"tso_hosted_456"}}""")
        );

        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    new AssistantToolCallPart(call),
                    new AssistantToolResultPart("tsc_hosted_123", "tool_search", output)
                ),
            },
            store: true
        );

        AssertInput(
            """
            [
              { "type": "item_reference", "id": "tsc_hosted_123" },
              { "type": "item_reference", "id": "tso_hosted_456" }
            ]
            """,
            result.Input
        );
    }
}
