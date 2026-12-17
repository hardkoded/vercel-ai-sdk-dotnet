// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.ConvertToOpenAIResponsesInput.ConvertToOpenAIResponsesInputSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIResponsesInput;

/// <summary>Port of <c>convert-to-openai-responses-input.test.ts</c> &gt; <c>convertToOpenAIResponsesInput &gt; prompt cache breakpoint provider options keys</c>.</summary>
public sealed class PromptCacheBreakpointProviderOptionsKeysTests
{
    private const string P =
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > prompt cache breakpoint provider options keys::";

    private const string Breakpoint = """{"promptCacheBreakpoint":{"mode":"explicit"}}""";

    private static JsonElement NamespacedBreakpoint() =>
        JsonDocument.Parse("""{"openai":""" + Breakpoint + "}").RootElement.Clone();

    [Fact]
    [UpstreamTest(
        P + "should read breakpoints under the openai key for Azure",
        Coverage = UpstreamCoverage.Covered,
        Commit = "96cfeda1018583706a5deb9a68bcdaf357ca6b3e"
    )]
    public void Should_read_breakpoints_under_the_openai_key_for_Azure()
    {
        var providerOptions = Options("openai", Breakpoint);

        var result = ConvertInput(
            new ModelMessage[]
            {
                new SystemModelMessage("Instructions", providerOptions),
                new UserModelMessage(
                    new UserContentPart[]
                    {
                        new TextContentPart("Hello") { ProviderOptions = providerOptions },
                        new FileContentPart(
                            "image/png",
                            "https://example.com/image.png",
                            null,
                            null
                        )
                        {
                            ProviderOptions = providerOptions,
                        },
                    }
                ),
                new ToolModelMessage(
                    "call_scalar",
                    "lookup",
                    "stable tool output",
                    isError: false,
                    outputType: "text",
                    providerMetadata: NamespacedBreakpoint()
                ),
                new ToolModelMessage(
                    "call_content",
                    "lookup",
                    new UserContentPart[]
                    {
                        new TextContentPart("stable tool content")
                        {
                            ProviderOptions = providerOptions,
                        },
                    }
                ),
            },
            store: true,
            systemMessageMode: "developer",
            providerOptionsName: "azure"
        );

        AssertInput(
            """
            [
              {"role":"developer","content":[{"type":"input_text","text":"Instructions","prompt_cache_breakpoint":{"mode":"explicit"}}]},
              {"role":"user","content":[
                {"type":"input_text","text":"Hello","prompt_cache_breakpoint":{"mode":"explicit"}},
                {"type":"input_image","image_url":"https://example.com/image.png","prompt_cache_breakpoint":{"mode":"explicit"}}
              ]},
              {"type":"function_call_output","call_id":"call_scalar","output":[{"type":"input_text","text":"stable tool output","prompt_cache_breakpoint":{"mode":"explicit"}}]},
              {"type":"function_call_output","call_id":"call_content","output":[{"type":"input_text","text":"stable tool content","prompt_cache_breakpoint":{"mode":"explicit"}}]}
            ]
            """,
            result.Input
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should prefer the azure key over the openai key for Azure",
        Coverage = UpstreamCoverage.Covered,
        Commit = "96cfeda1018583706a5deb9a68bcdaf357ca6b3e"
    )]
    public void Should_prefer_the_azure_key_over_the_openai_key_for_Azure()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                new UserModelMessage(
                    new UserContentPart[]
                    {
                        new TextContentPart("Hello")
                        {
                            ProviderOptions = new Dictionary<string, JsonElement>
                            {
                                ["azure"] = JsonDocument
                                    .Parse(
                                        """{"promptCacheBreakpoint":{"mode":"explicit","ttl":"12h"}}"""
                                    )
                                    .RootElement.Clone(),
                                ["openai"] = JsonDocument.Parse(Breakpoint).RootElement.Clone(),
                            },
                        },
                    }
                ),
            },
            store: true,
            providerOptionsName: "azure"
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_text","text":"Hello","prompt_cache_breakpoint":{"mode":"explicit","ttl":"12h"}}]}]""",
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should read a breakpoint under the openai key when the azure key has other options",
        Coverage = UpstreamCoverage.Covered,
        Commit = "96cfeda1018583706a5deb9a68bcdaf357ca6b3e"
    )]
    public void Should_read_a_breakpoint_under_the_openai_key_when_the_azure_key_has_other_options()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                new UserModelMessage(
                    new UserContentPart[]
                    {
                        new FileContentPart(
                            "image/png",
                            "https://example.com/image.png",
                            null,
                            null
                        )
                        {
                            ProviderOptions = new Dictionary<string, JsonElement>
                            {
                                ["azure"] = JsonDocument
                                    .Parse("""{"imageDetail":"low"}""")
                                    .RootElement.Clone(),
                                ["openai"] = JsonDocument.Parse(Breakpoint).RootElement.Clone(),
                            },
                        },
                    }
                ),
            },
            store: true,
            providerOptionsName: "azure"
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_image","image_url":"https://example.com/image.png","detail":"low","prompt_cache_breakpoint":{"mode":"explicit"}}]}]""",
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should not read breakpoints under the openai key for other provider options names",
        Coverage = UpstreamCoverage.Covered,
        Commit = "96cfeda1018583706a5deb9a68bcdaf357ca6b3e"
    )]
    public void Should_not_read_breakpoints_under_the_openai_key_for_other_provider_options_names()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                new UserModelMessage(
                    new UserContentPart[]
                    {
                        new TextContentPart("Hello")
                        {
                            ProviderOptions = Options("openai", Breakpoint),
                        },
                    }
                ),
            },
            store: true,
            providerOptionsName: "meta"
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_text","text":"Hello"}]}]""",
            result.Input
        );
    }
}
