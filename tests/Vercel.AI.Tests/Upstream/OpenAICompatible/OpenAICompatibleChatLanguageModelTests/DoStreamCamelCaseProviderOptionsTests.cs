// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.OpenAICompatibleChatTestSupport;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Port of <c>openai-compatible-chat-language-model.test.ts</c> &gt; <c>doStream &gt; camelCase provider options</c>.</summary>
public sealed class DoStreamCamelCaseProviderOptionsTests
{
    private const string Prefix =
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doStream > camelCase provider options::";

    private static LanguageModelCallOptions Options(
        string key,
        string json,
        string? secondKey = null,
        string? secondJson = null
    )
    {
        var options = TestPrompt();
        var providerOptions = new Dictionary<string, JsonElement>
        {
            [key] = ChatTestSupport.Json(json),
        };
        if (secondKey != null)
        {
            providerOptions[secondKey] = ChatTestSupport.Json(secondJson!);
        }

        options.ProviderOptions = providerOptions;
        return options;
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should accept camelCase provider options key for hyphenated provider name",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_accept_camelCase_provider_options_key_for_hyphenated_provider_name()
    {
        var handler = StreamResponse();

        await using var result = await Model(handler)
            .DoStreamAsync(
                Options("testProvider", "{\"someCustomOption\":\"test-value\"}"),
                CancellationToken.None
            );

        AssertMatchObject("""{"someCustomOption":"test-value"}""", Body(handler.Body));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should prefer camelCase options over raw-name options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_prefer_camelCase_options_over_raw_name_options()
    {
        var handler = StreamResponse();

        await using var result = await Model(handler)
            .DoStreamAsync(
                Options(
                    "test-provider",
                    "{\"someCustomOption\":\"raw-value\"}",
                    "testProvider",
                    "{\"someCustomOption\":\"camel-value\"}"
                ),
                CancellationToken.None
            );

        AssertMatchObject("""{"someCustomOption":"camel-value"}""", Body(handler.Body));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should emit deprecated warning when raw provider options key is used",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_emit_deprecated_warning_when_raw_provider_options_key_is_used()
    {
        var handler = StreamResponse(["Hello"]);

        var parts = await Stream(
            Model(handler),
            Options("test-provider", "{\"reasoningEffort\":\"high\"}")
        );

        var streamStart = parts.OfType<StreamStartStreamPart>().First();
        AssertJson(
            """
            [
              {
                "message": "Use 'testProvider' instead.",
                "setting": "providerOptions key 'test-provider'",
                "type": "deprecated"
              }
            ]
            """,
            WarningsJson(streamStart.Warnings)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not emit deprecated warning when camelCase provider options key is used",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_emit_deprecated_warning_when_camelCase_provider_options_key_is_used()
    {
        var handler = StreamResponse(["Hello"]);

        var parts = await Stream(
            Model(handler),
            Options("testProvider", "{\"reasoningEffort\":\"high\"}")
        );

        var streamStart = parts.OfType<StreamStartStreamPart>().First();
        AssertJson("[]", WarningsJson(streamStart.Warnings));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should use camelCase metadata key in finish event when camelCase options are used",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_camelCase_metadata_key_in_finish_event_when_camelCase_options_are_used()
    {
        var handler = StreamResponse(["Hello"]);

        var parts = await Stream(Model(handler), Options("testProvider", "{}"));

        var finish = parts.OfType<FinishStreamPart>().First();
        var metadata = Node(finish.ProviderMetadata)!.AsObject();
        Assert.True(metadata.ContainsKey("testProvider"));
        Assert.False(metadata.ContainsKey("test-provider"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use raw metadata key in finish event when raw options are used",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_raw_metadata_key_in_finish_event_when_raw_options_are_used()
    {
        var handler = StreamResponse(["Hello"]);

        var parts = await Stream(Model(handler), Options("test-provider", "{}"));

        var finish = parts.OfType<FinishStreamPart>().First();
        Assert.True(Node(finish.ProviderMetadata)!.AsObject().ContainsKey("test-provider"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use raw metadata key in finish event when no provider options are passed",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_raw_metadata_key_in_finish_event_when_no_provider_options_are_passed()
    {
        var handler = StreamResponse(["Hello"]);

        var parts = await Stream(Model(handler), TestPrompt());

        var finish = parts.OfType<FinishStreamPart>().First();
        Assert.True(Node(finish.ProviderMetadata)!.AsObject().ContainsKey("test-provider"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use camelCase metadata key for thought signatures in streamed tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_camelCase_metadata_key_for_thought_signatures_in_streamed_tool_calls()
    {
        var handler = Chunks(
            """{"id":"chat-id","choices":[{"index":0,"delta":{"role":"assistant","tool_calls":[{"index":0,"id":"call-1","type":"function","function":{"name":"test_tool","arguments":"{\"a\":1}"},"extra_content":{"google":{"thought_signature":"<Sig>"}}}]},"finish_reason":null}]}""",
            """{"id":"chat-id","choices":[{"index":0,"delta":{},"finish_reason":"tool_calls"}],"usage":{"prompt_tokens":10,"completion_tokens":5,"total_tokens":15}}"""
        );

        var parts = await Stream(Model(handler), Options("testProvider", "{}"));

        AssertMatchObject(
            """{"type":"tool-call","providerMetadata":{"testProvider":{"thoughtSignature":"<Sig>"}}}""",
            PartJson(parts.First(part => part.Type == "tool-call"))
        );
    }
}
