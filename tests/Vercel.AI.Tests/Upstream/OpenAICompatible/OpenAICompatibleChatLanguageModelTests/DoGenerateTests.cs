// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.OpenAICompatibleChatTestSupport;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Port of <c>openai-compatible-chat-language-model.test.ts</c> &gt; <c>doGenerate</c>.</summary>
public sealed class DoGenerateTests
{
    private const string Prefix =
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doGenerate::";

    private const string HelloBody =
        "{\"messages\":[{\"content\":\"Hello\",\"role\":\"user\"}],\"model\":\"grok-3\"}";

    [Fact]
    [UpstreamTest(
        Prefix + "should reject a response without choices",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_a_response_without_choices()
    {
        var handler = JsonBody(
            """
            {"id":"chatcmpl-empty","object":"chat.completion","created":1711115037,"model":"grok-3","choices":[],"usage":{"prompt_tokens":4,"total_tokens":4,"completion_tokens":0}}
            """
        );

        var error = await Assert.ThrowsAsync<InvalidResponseDataException>(() =>
            Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None)
        );

        Assert.Equal("Response did not contain any choices.", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should generate distinct IDs for parallel tool calls with empty IDs",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_generate_distinct_IDs_for_parallel_tool_calls_with_empty_IDs()
    {
        var handler = JsonResponse(
            finishReason: "tool_calls",
            toolCalls: """
            [
              {"id":"","type":"function","function":{"name":"first","arguments":"{\"value\":1}"}},
              {"id":"","type":"function","function":{"name":"second","arguments":"{\"value\":2}"}}
            ]
            """
        );

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        var toolCallIds = result
            .Content.OfType<GeneratedToolCall>()
            .Select(part => part.ToolCallId)
            .ToList();
        Assert.Equal(2, toolCallIds.Count);
        Assert.All(toolCallIds, id => Assert.True(id.Length > 0));
        Assert.Equal(2, toolCallIds.Distinct().Count());
    }

    [Fact]
    [UpstreamTest(Prefix + "should extract usage", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_extract_usage()
    {
        var handler = JsonFixture("xai-text");

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
            """
            {
              "inputTokens": {"cacheRead": 2, "noCache": 10, "total": 12},
              "outputTokens": {"reasoning": 320, "text": 0, "total": 2},
              "raw": {
                "completion_tokens": 2,
                "completion_tokens_details": {
                  "accepted_prediction_tokens": 0,
                  "audio_tokens": 0,
                  "reasoning_tokens": 320,
                  "rejected_prediction_tokens": 0
                },
                "cost_in_usd_ticks": 1641500,
                "num_sources_used": 0,
                "prompt_tokens": 12,
                "prompt_tokens_details": {
                  "audio_tokens": 0,
                  "cached_tokens": 2,
                  "image_tokens": 0,
                  "text_tokens": 12
                },
                "total_tokens": 334
              }
            }
            """,
            UsageJson(result.Usage)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send additional response information",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_additional_response_information()
    {
        var handler = JsonFixture("xai-text");

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        Assert.Equal("edea4703-19aa-6d74-fedb-dc1c213543e0", result.ResponseId);
        Assert.Equal(
            new DateTimeOffset(2026, 2, 11, 1, 8, 10, TimeSpan.Zero),
            result.ResponseTimestamp
        );
        Assert.Equal("grok-3-mini", result.ResponseModelId);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose the raw response headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_the_raw_response_headers()
    {
        var handler = JsonFixture(
            "xai-text",
            new Dictionary<string, string> { ["test-header"] = "test-value" }
        );

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
            """
            {"content-length":"2053","content-type":"application/json","test-header":"test-value"}
            """,
            ResultJson(result)["response"]!["headers"]
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass user setting to requests",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_user_setting_to_requests()
    {
        var handler = JsonResponse(content: "\"Hello, World!\"");
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions("xai", "{\"user\":\"test-user-id\"}");

        await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        AssertJson(HelloBody, Body(handler.Body));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should extract reasoning from reasoning field when reasoning_content is not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_reasoning_from_reasoning_field_when_reasoning_content_is_not_provided()
    {
        var handler = JsonResponse(
            content: "\"Hello, World!\"",
            reasoning: "This is the reasoning from the reasoning field"
        );

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson("""[{"text":"Hello, World!","type":"text"}]""", ContentJson(result.Content));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should prefer reasoning_content over reasoning field when both are provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_prefer_reasoning_content_over_reasoning_field_when_both_are_provided()
    {
        var handler = JsonResponse(
            content: "\"Hello, World!\"",
            reasoningContent: "This is from reasoning_content",
            reasoning: "This is from reasoning field"
        );

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
            """
            [
              {"text":"This is from reasoning_content","type":"reasoning"},
              {"text":"Hello, World!","type":"text"}
            ]
            """,
            ContentJson(result.Content)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should normalize text and thinking content parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_normalize_text_and_thinking_content_parts()
    {
        var handler = JsonResponse(
            content: """
            [
              {"type":"thinking","thinking":[{"type":"text","text":"Let me think"},{"type":"text","text":" this through."}]},
              {"type":"text","text":"The answer is 391."}
            ]
            """
        );

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
            """
            [
              {"type":"reasoning","text":"Let me think this through."},
              {"type":"text","text":"The answer is 391."}
            ]
            """,
            ContentJson(result.Content)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should ignore unknown content parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_ignore_unknown_content_parts()
    {
        var handler = JsonResponse(
            content: """
            [
              {"type":"future-part","text":{"nested":true},"thinking":{"nested":true}},
              {"type":"text","text":"The answer is 391."}
            ]
            """
        );

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
            """[{"type":"text","text":"The answer is 391."}]""",
            ContentJson(result.Content)
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should support partial usage", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_support_partial_usage()
    {
        var handler = JsonResponse(usage: """{"prompt_tokens":20,"total_tokens":20}""");

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
            """
            {
              "inputTokens": {"cacheRead": 0, "noCache": 20, "total": 20},
              "outputTokens": {"reasoning": 0, "text": 0, "total": 0},
              "raw": {"prompt_tokens": 20, "total_tokens": 20}
            }
            """,
            UsageJson(result.Usage)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should support unknown finish reason",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_support_unknown_finish_reason()
    {
        var handler = JsonResponse(finishReason: "eos");

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
            """{"raw":"eos","unified":"other"}""",
            FinishReasonJson(result.FinishReason, result.RawFinishReason)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass the model and the messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_the_model_and_the_messages()
    {
        var handler = JsonResponse(content: "\"\"");

        await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(HelloBody, Body(handler.Body));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass video input as video_url in doGenerate",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_video_input_as_video_url_in_doGenerate()
    {
        var handler = JsonResponse(content: "\"\"");
        var options = TestPrompt();
        options.Prompt = new ModelMessage[]
        {
            new UserModelMessage(
                new UserContentPart[]
                {
                    new TextContentPart("Describe this video."),
                    new FileContentPart("video/mp4", null, new byte[] { 0, 1, 2, 3 }, null),
                }
            ),
        };

        await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        AssertMatchObject(
            """
            {
              "messages": [
                {
                  "role": "user",
                  "content": [
                    {"type": "text", "text": "Describe this video."},
                    {"type": "video_url", "video_url": {"url": "data:video/mp4;base64,AAECAw=="}}
                  ]
                }
              ]
            }
            """,
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass multi-part tool content when supported",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_multi_part_tool_content_when_supported()
    {
        var handler = JsonResponse(content: "\"\"");
        var options = TestPrompt();
        options.Prompt = new ModelMessage[]
        {
            new ToolModelMessage(
                "call-1",
                "useImage",
                new UserContentPart[]
                {
                    new TextContentPart("image result"),
                    new FileContentPart(
                        "image/png",
                        null,
                        Convert.FromBase64String("iVBORw0KGgo="),
                        null
                    ),
                }
            ),
        };

        await Model(handler, "grok-3", settings => settings.SupportsMultiPartToolContent = true)
            .DoGenerateAsync(options, CancellationToken.None);

        AssertMatchObject(
            """
            {
              "messages": [
                {
                  "role": "tool",
                  "tool_call_id": "call-1",
                  "content": [
                    {"type": "text", "text": "image result"},
                    {"type": "image_url", "image_url": {"url": "data:image/png;base64,iVBORw0KGgo="}}
                  ]
                }
              ]
            }
            """,
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should pass settings", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_settings()
    {
        var handler = JsonResponse();
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions(
            "openaiCompatible",
            "{\"user\":\"test-user-id\"}"
        );

        await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        AssertJson(
            """{"messages":[{"content":"Hello","role":"user"}],"model":"grok-3","user":"test-user-id"}""",
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass settings with deprecated openai-compatible key and emit warning",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_settings_with_deprecated_openai_compatible_key_and_emit_warning()
    {
        var handler = JsonResponse();
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions(
            "openai-compatible",
            "{\"user\":\"test-user-id\"}"
        );

        var result = await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        AssertJson(
            """{"messages":[{"content":"Hello","role":"user"}],"model":"grok-3","user":"test-user-id"}""",
            Body(handler.Body)
        );
        AssertJson(
            """
            [
              {
                "message": "Use 'openaiCompatible' instead.",
                "setting": "providerOptions key 'openai-compatible'",
                "type": "deprecated"
              }
            ]
            """,
            WarningsJson(result.Warnings)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include provider-specific options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_provider_specific_options()
    {
        var handler = JsonResponse();
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions(
            "test-provider",
            "{\"someCustomOption\":\"test-value\"}"
        );

        await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        AssertJson(
            """{"messages":[{"content":"Hello","role":"user"}],"model":"grok-3","someCustomOption":"test-value"}""",
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should serialize thought signatures using the custom provider metadata key",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_serialize_thought_signatures_using_the_custom_provider_metadata_key()
    {
        var handler = JsonResponse(content: "\"\"");
        var options = TestPrompt();
        options.Prompt = new ModelMessage[]
        {
            new AssistantModelMessage(
                new AssistantContentPart[]
                {
                    new AssistantToolCallPart(
                        new GeneratedToolCall("call-1", "test_tool", "{\"value\":\"test\"}"),
                        new Dictionary<string, JsonElement>
                        {
                            ["test-provider"] = ChatTestSupport.Json(
                                "{\"thoughtSignature\":\"<Signature A>\"}"
                            ),
                        }
                    ),
                }
            ),
        };

        await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        AssertMatchObject(
            """
            {
              "messages": [
                {
                  "role": "assistant",
                  "tool_calls": [
                    {"extra_content": {"google": {"thought_signature": "<Signature A>"}}}
                  ]
                }
              ]
            }
            """,
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not include provider-specific options for different provider",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_include_provider_specific_options_for_different_provider()
    {
        var handler = JsonResponse();
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions(
            "notThisProviderName",
            "{\"someCustomOption\":\"test-value\"}"
        );

        await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        AssertJson(HelloBody, Body(handler.Body));
    }

    [Fact]
    [UpstreamTest(Prefix + "should pass tools and toolChoice", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_tools_and_toolChoice()
    {
        var handler = JsonResponse(content: "\"\"");
        var options = TestPrompt();
        options.Tools = new[] { Tool("test-tool", ValueSchema) };
        options.ToolChoice = ToolChoice.Tool("test-tool");

        await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        AssertJson(
            """
            {
              "messages": [{"content": "Hello", "role": "user"}],
              "model": "grok-3",
              "tool_choice": {"function": {"name": "test-tool"}, "type": "function"},
              "tools": [
                {
                  "function": {
                    "name": "test-tool",
                    "parameters": {
                      "$schema": "http://json-schema.org/draft-07/schema#",
                      "additionalProperties": false,
                      "properties": {"value": {"type": "string"}},
                      "required": ["value"],
                      "type": "object"
                    }
                  },
                  "type": "function"
                }
              ]
            }
            """,
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should pass headers", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_headers()
    {
        var handler = JsonResponse(content: "\"\"");
        var model = Model(handler, "grok-3", settings =>
            settings.Headers["Custom-Provider-Header"] = "provider-header-value"
        );
        var options = TestPrompt();
        options.Headers = new Dictionary<string, string?>
        {
            ["Custom-Request-Header"] = "request-header-value",
        };

        await model.DoGenerateAsync(options, CancellationToken.None);

        AssertRequestHeaders(
            """
            {
              "authorization": "Bearer test-api-key",
              "content-type": "application/json",
              "custom-provider-header": "provider-header-value",
              "custom-request-header": "request-header-value"
            }
            """,
            handler.RequestHeaders
        );

        // Upstream's test server does not report the user-agent header, and the .NET HTTP client adds
        // content-length; check both instead of ignoring them (#2353).
        Assert.Contains(
            "ai-sdk-openai-compatible/" + AiSdkVersion.Version,
            handler.RequestHeaders["user-agent"]
        );
        Assert.Equal(
            (long)System.Text.Encoding.UTF8.GetByteCount(handler.Body),
            handler.RequestContentLength!.Value
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should send request body", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_request_body()
    {
        var handler = JsonResponse(content: "\"\"");

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        Assert.Equal(
            "{\"model\":\"grok-3\",\"messages\":[{\"role\":\"user\",\"content\":\"Hello\"}]}",
            result.Request!.Body!.Value.GetRawText()
        );
    }
}
