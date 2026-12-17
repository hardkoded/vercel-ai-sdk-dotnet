// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.ConvertToOpenAIChatMessages.ConvertToOpenAIChatMessagesSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIChatMessages;

/// <summary>Port of <c>convert-to-openai-chat-messages.test.ts</c> &gt; <c>prompt cache breakpoint provider options keys</c>.</summary>
public sealed class PromptCacheBreakpointProviderOptionsKeysTests
{
    private const string Prefix =
        "packages/openai/src/chat/convert-to-openai-chat-messages.test.ts::prompt cache breakpoint provider options keys::";

    private static IReadOnlyDictionary<string, System.Text.Json.JsonElement> Azure(
        string optionsJson
    ) =>
        new Dictionary<string, System.Text.Json.JsonElement>
        {
            ["azure"] = OpenAITestSupport.Json(optionsJson),
        };

    [Fact]
    [UpstreamTest(
        Prefix + "should read breakpoints under every given key",
        Coverage = UpstreamCoverage.Covered,
        Commit = "96cfeda1018583706a5deb9a68bcdaf357ca6b3e"
    )]
    public void Should_read_breakpoints_under_every_given_key()
    {
        var providerOptions = Azure("""{"promptCacheBreakpoint":{"mode":"explicit"}}""");

        var result = OpenAIChatMessages.Convert(
            new ModelMessage[]
            {
                new SystemModelMessage("You are a helpful assistant.", providerOptions),
                User(new TextContentPart("Hello") { ProviderOptions = providerOptions }),
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantTextPart("Cached assistant content", providerOptions),
                    }
                ),
                new ToolModelMessage(
                    "cached-tool",
                    "cached-tool",
                    "Cached tool content",
                    isError: false,
                    outputType: "text"
                )
                {
                    ProviderOptions = providerOptions,
                },
            },
            "system",
            new[] { "openai", "azure" }
        );

        OpenAITestSupport.Equal(
            result.Messages,
            """
            [
              {"role":"system","content":[{"type":"text","text":"You are a helpful assistant.","prompt_cache_breakpoint":{"mode":"explicit"}}]},
              {"role":"user","content":[{"type":"text","text":"Hello","prompt_cache_breakpoint":{"mode":"explicit"}}]},
              {"role":"assistant","content":[{"type":"text","text":"Cached assistant content","prompt_cache_breakpoint":{"mode":"explicit"}}]},
              {"role":"tool","content":[{"type":"text","text":"Cached tool content","prompt_cache_breakpoint":{"mode":"explicit"}}],"tool_call_id":"cached-tool"}
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should prefer the later key when several keys set a breakpoint",
        Coverage = UpstreamCoverage.Covered,
        Commit = "96cfeda1018583706a5deb9a68bcdaf357ca6b3e"
    )]
    public void Should_prefer_the_later_key_when_several_keys_set_a_breakpoint()
    {
        var providerOptions = new Dictionary<string, System.Text.Json.JsonElement>
        {
            ["azure"] = OpenAITestSupport.Json(
                """{"promptCacheBreakpoint":{"mode":"explicit","ttl":"12h"}}"""
            ),
            ["openai"] = OpenAITestSupport.Json(
                """{"promptCacheBreakpoint":{"mode":"explicit"}}"""
            ),
        };

        var result = OpenAIChatMessages.Convert(
            new ModelMessage[]
            {
                new SystemModelMessage("You are a helpful assistant.", providerOptions),
            },
            "system",
            new[] { "openai", "azure" }
        );

        OpenAITestSupport.Equal(
            result.Messages,
            """[{"role":"system","content":[{"type":"text","text":"You are a helpful assistant.","prompt_cache_breakpoint":{"mode":"explicit","ttl":"12h"}}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should read breakpoints under the openai key only by default",
        Coverage = UpstreamCoverage.Covered,
        Commit = "96cfeda1018583706a5deb9a68bcdaf357ca6b3e"
    )]
    public void Should_read_breakpoints_under_the_openai_key_only_by_default()
    {
        var result = Convert(
            new SystemModelMessage(
                "You are a helpful assistant.",
                Azure("""{"promptCacheBreakpoint":{"mode":"explicit"}}""")
            )
        );

        OpenAITestSupport.Equal(
            result.Messages,
            """[{"role":"system","content":"You are a helpful assistant."}]"""
        );
    }
}
