// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.OpenAICompatibleChatTestSupport;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Port of <c>openai-compatible-chat-language-model.test.ts</c> &gt; <c>doGenerate &gt; response format</c>.</summary>
public sealed class DoGenerateResponseFormatTests
{
    private const string UpstreamCommit = "5006d83c4e72125ac13c54ccb4ac157766fc521d";
    private const string RefusalCommit = "71aa4dd03a840c9a98bc7426402a96fb9fe147c2";
    private const string Prefix =
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doGenerate > response format::";

    private const string ResponseSchema =
        "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}";

    private const string JsonSchemaFormat = """
        {
          "json_schema": {
            "name": "response",
            "schema": {
              "$schema": "http://json-schema.org/draft-07/schema#",
              "additionalProperties": false,
              "properties": {"value": {"type": "string"}},
              "required": ["value"],
              "type": "object"
            },
            "strict": true
          },
          "type": "json_schema"
        }
        """;

    private static OpenAICompatibleLanguageModel Structured(
        JsonValueHandler handler,
        bool supportsStructuredOutputs,
        string modelId = "gpt-4o-2024-08-06"
    ) =>
        Model(handler, modelId, options =>
            options.SupportsStructuredOutputs = supportsStructuredOutputs
        );

    [Fact]
    [UpstreamTest(
        Prefix + "should not send a response_format when response format is text",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_send_a_response_format_when_response_format_is_text()
    {
        var handler = JsonResponse(content: "\"{\\\"value\\\":\\\"Spark\\\"}\"");

        await Structured(handler, false).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
            """
            {"messages":[{"content":"Hello","role":"user"}],"model":"gpt-4o-2024-08-06"}
            """,
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should forward json response format as \"json_object\" without schema",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_forward_json_response_format_as_json_object_without_schema()
    {
        var handler = JsonResponse(content: "\"{\\\"value\\\":\\\"Spark\\\"}\"");
        var options = TestPrompt();
        options.JsonResponse = true;

        await Model(handler, "gpt-4o-2024-08-06").DoGenerateAsync(options, CancellationToken.None);

        AssertJson(
            """
            {
              "messages": [{"content": "Hello", "role": "user"}],
              "model": "gpt-4o-2024-08-06",
              "response_format": {"type": "json_object"}
            }
            """,
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should forward json response format as \"json_object\" and omit schema when structuredOutputs are disabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_forward_json_response_format_as_json_object_and_omit_schema_when_structuredOutputs_are_disabled()
    {
        var handler = JsonResponse(content: "\"{\\\"value\\\":\\\"Spark\\\"}\"");
        var options = TestPrompt();
        options.JsonResponse = true;
        options.JsonSchema = ChatTestSupport.Json(ResponseSchema);

        var result = await Structured(handler, false)
            .DoGenerateAsync(options, CancellationToken.None);

        AssertJson(
            """
            {
              "messages": [{"content": "Hello", "role": "user"}],
              "model": "gpt-4o-2024-08-06",
              "response_format": {"type": "json_object"}
            }
            """,
            Body(handler.Body)
        );
        AssertJson(
            """
            [
              {
                "details": "JSON response format schema is only supported with structuredOutputs",
                "feature": "responseFormat",
                "type": "unsupported"
              }
            ]
            """,
            WarningsJson(result.Warnings)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should forward json response format as \"json_object\" and include schema when structuredOutputs are enabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_forward_json_response_format_as_json_object_and_include_schema_when_structuredOutputs_are_enabled()
    {
        var handler = JsonResponse(content: "\"{\\\"value\\\":\\\"Spark\\\"}\"");
        var options = TestPrompt();
        options.JsonResponse = true;
        options.JsonSchema = ChatTestSupport.Json(ResponseSchema);

        var result = await Structured(handler, true)
            .DoGenerateAsync(options, CancellationToken.None);

        AssertJson(
            """
            {
              "messages": [{"content": "Hello", "role": "user"}],
              "model": "gpt-4o-2024-08-06",
              "response_format": __FORMAT__
            }
            """.Replace("__FORMAT__", JsonSchemaFormat),
            Body(handler.Body)
        );
        AssertJson("[]", WarningsJson(result.Warnings));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass reasoningEffort setting from providerOptions",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_reasoningEffort_setting_from_providerOptions()
    {
        var handler = JsonResponse(content: "\"{\\\"value\\\":\\\"test\\\"}\"");
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions(
            "test-provider",
            "{\"reasoningEffort\":\"high\"}"
        );

        await Model(handler, "gpt-5").DoGenerateAsync(options, CancellationToken.None);

        AssertJson(
            """
            {
              "messages": [{"content": "Hello", "role": "user"}],
              "model": "gpt-5",
              "reasoning_effort": "high"
            }
            """,
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not duplicate reasoningEffort in request body",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_duplicate_reasoningEffort_in_request_body()
    {
        var handler = JsonResponse(content: "\"{\\\"value\\\":\\\"test\\\"}\"");
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions(
            "test-provider",
            "{\"reasoningEffort\":\"high\",\"customOption\":\"should-be-included\"}"
        );

        await Model(handler, "gpt-5").DoGenerateAsync(options, CancellationToken.None);

        var body = Body(handler.Body).AsObject();
        Assert.Equal("high", body["reasoning_effort"]!.GetValue<string>());
        Assert.False(body.ContainsKey("reasoningEffort"));
        Assert.Equal("should-be-included", body["customOption"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass top-level reasoning as reasoning_effort",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_top_level_reasoning_as_reasoning_effort()
    {
        var handler = JsonResponse(content: "\"test\"");
        var options = TestPrompt();
        options.Reasoning = "medium";

        await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("medium", Body(handler.Body)["reasoning_effort"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass top-level reasoning none as reasoning_effort",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_top_level_reasoning_none_as_reasoning_effort()
    {
        var handler = JsonResponse(content: "\"test\"");
        var options = TestPrompt();
        options.Reasoning = "none";

        await Model(handler).DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("none", Body(handler.Body)["reasoning_effort"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should prefer providerOptions reasoningEffort over top-level reasoning",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_prefer_providerOptions_reasoningEffort_over_top_level_reasoning()
    {
        var handler = JsonResponse(content: "\"test\"");
        var options = TestPrompt();
        options.Reasoning = "medium";
        options.ProviderOptions = ProviderOptions(
            "test-provider",
            "{\"reasoningEffort\":\"high\"}"
        );

        await Model(handler, "gpt-5").DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("high", Body(handler.Body)["reasoning_effort"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass textVerbosity setting from providerOptions",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_textVerbosity_setting_from_providerOptions()
    {
        var handler = JsonResponse(content: "\"{\\\"value\\\":\\\"test\\\"}\"");
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions("test-provider", "{\"textVerbosity\":\"low\"}");

        await Model(handler, "gpt-5").DoGenerateAsync(options, CancellationToken.None);

        AssertJson(
            """
            {
              "messages": [{"content": "Hello", "role": "user"}],
              "model": "gpt-5",
              "verbosity": "low"
            }
            """,
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not duplicate textVerbosity in request body",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_duplicate_textVerbosity_in_request_body()
    {
        var handler = JsonResponse(content: "\"{\\\"value\\\":\\\"test\\\"}\"");
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions(
            "test-provider",
            "{\"textVerbosity\":\"medium\",\"customOption\":\"should-be-included\"}"
        );

        await Model(handler, "gpt-5").DoGenerateAsync(options, CancellationToken.None);

        var body = Body(handler.Body).AsObject();
        Assert.Equal("medium", body["verbosity"]!.GetValue<string>());
        Assert.False(body.ContainsKey("textVerbosity"));
        Assert.Equal("should-be-included", body["customOption"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass raw verbosity through when textVerbosity is not set",
        Coverage = UpstreamCoverage.Covered,
        Commit = RefusalCommit
    )]
    public async Task Should_pass_raw_verbosity_through_when_textVerbosity_is_not_set()
    {
        var handler = JsonResponse(content: "\"{\\\"value\\\":\\\"test\\\"}\"");
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions("test-provider", "{\"verbosity\":\"low\"}");

        await Model(handler, "gpt-5").DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("low", Body(handler.Body)["verbosity"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should prefer textVerbosity over raw verbosity",
        Coverage = UpstreamCoverage.Covered,
        Commit = RefusalCommit
    )]
    public async Task Should_prefer_textVerbosity_over_raw_verbosity()
    {
        var handler = JsonResponse(content: "\"{\\\"value\\\":\\\"test\\\"}\"");
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions(
            "test-provider",
            "{\"verbosity\":\"low\",\"textVerbosity\":\"high\"}"
        );

        await Model(handler, "gpt-5").DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("high", Body(handler.Body)["verbosity"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should use json_schema & strict with responseFormat json when structuredOutputs are enabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_json_schema_and_strict_with_responseFormat_json_when_structuredOutputs_are_enabled()
    {
        var handler = JsonResponse(content: "\"{\\\"value\\\":\\\"Spark\\\"}\"");
        var options = TestPrompt();
        options.JsonResponse = true;
        options.JsonSchema = ChatTestSupport.Json(ResponseSchema);

        await Structured(handler, true).DoGenerateAsync(options, CancellationToken.None);

        AssertJson(
            """
            {
              "messages": [{"content": "Hello", "role": "user"}],
              "model": "gpt-4o-2024-08-06",
              "response_format": __FORMAT__
            }
            """.Replace("__FORMAT__", JsonSchemaFormat),
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should set name & description with responseFormat json when structuredOutputs are enabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_set_name_and_description_with_responseFormat_json_when_structuredOutputs_are_enabled()
    {
        var handler = JsonResponse(content: "\"{\\\"value\\\":\\\"Spark\\\"}\"");
        var options = TestPrompt();
        options.JsonResponse = true;
        options.JsonSchemaName = "test-name";
        options.JsonSchemaDescription = "test description";
        options.JsonSchema = ChatTestSupport.Json(ResponseSchema);

        await Structured(handler, true).DoGenerateAsync(options, CancellationToken.None);

        AssertJson(
            """
            {
              "messages": [{"content": "Hello", "role": "user"}],
              "model": "gpt-4o-2024-08-06",
              "response_format": {
                "json_schema": {
                  "description": "test description",
                  "name": "test-name",
                  "schema": {
                    "$schema": "http://json-schema.org/draft-07/schema#",
                    "additionalProperties": false,
                    "properties": {"value": {"type": "string"}},
                    "required": ["value"],
                    "type": "object"
                  },
                  "strict": true
                },
                "type": "json_schema"
              }
            }
            """,
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send strict: false when strictJsonSchema is explicitly disabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_strict_false_when_strictJsonSchema_is_explicitly_disabled()
    {
        var handler = JsonResponse(content: "\"{\\\"value\\\":\\\"Spark\\\"}\"");
        var options = TestPrompt();
        options.JsonResponse = true;
        options.JsonSchemaName = "test-name";
        options.JsonSchemaDescription = "test description";
        options.JsonSchema = ChatTestSupport.Json(ResponseSchema);
        options.ProviderOptions = ProviderOptions("test-provider", "{\"strictJsonSchema\":false}");

        await Structured(handler, true).DoGenerateAsync(options, CancellationToken.None);

        AssertJson(
            """
            {
              "messages": [{"content": "Hello", "role": "user"}],
              "model": "gpt-4o-2024-08-06",
              "response_format": {
                "json_schema": {
                  "description": "test description",
                  "name": "test-name",
                  "schema": {
                    "$schema": "http://json-schema.org/draft-07/schema#",
                    "additionalProperties": false,
                    "properties": {"value": {"type": "string"}},
                    "required": ["value"],
                    "type": "object"
                  },
                  "strict": false
                },
                "type": "json_schema"
              }
            }
            """,
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should allow for undefined schema with responseFormat json when structuredOutputs are enabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_allow_for_undefined_schema_with_responseFormat_json_when_structuredOutputs_are_enabled()
    {
        var handler = JsonResponse(content: "\"{\\\"value\\\":\\\"Spark\\\"}\"");
        var options = TestPrompt();
        options.JsonResponse = true;
        options.JsonSchemaName = "test-name";
        options.JsonSchemaDescription = "test description";

        await Structured(handler, true).DoGenerateAsync(options, CancellationToken.None);

        AssertJson(
            """
            {
              "messages": [{"content": "Hello", "role": "user"}],
              "model": "gpt-4o-2024-08-06",
              "response_format": {"type": "json_object"}
            }
            """,
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doGenerate > response format::should pass top-level max reasoning as reasoning_effort",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_top_level_max_reasoning_as_reasoning_effort()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "max";

        await ChatTestSupport.Model(capture).DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("max", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doGenerate > response format::should send reasoningEffort null as reasoning_effort null",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_send_reasoningEffort_null_as_reasoning_effort_null()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.ProviderOptions = ChatTestSupport.Bag(
            "test-provider",
            "{\"reasoningEffort\":null}"
        );

        await ChatTestSupport
            .Model(capture, "test-provider", "gpt-5")
            .DoGenerateAsync(options, CancellationToken.None);

        var body = ChatTestSupport.Body(capture);
        Assert.True(body.ContainsKey("reasoning_effort"));
        Assert.Null(body["reasoning_effort"]);
        Assert.False(body.ContainsKey("reasoningEffort"));
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doGenerate > response format::should prefer providerOptions reasoningEffort null over top-level reasoning",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_prefer_providerOptions_reasoningEffort_null_over_top_level_reasoning()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "medium";
        options.ProviderOptions = ChatTestSupport.Bag(
            "test-provider",
            "{\"reasoningEffort\":null}"
        );

        await ChatTestSupport
            .Model(capture, "test-provider", "gpt-5")
            .DoGenerateAsync(options, CancellationToken.None);

        var body = ChatTestSupport.Body(capture);
        Assert.True(body.ContainsKey("reasoning_effort"));
        Assert.Null(body["reasoning_effort"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doGenerate > response format::should map top-level reasoning with mapReasoning",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public async Task Should_map_top_level_reasoning_with_mapReasoning()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "xhigh";

        var result = await ChatTestSupport
            .Model(capture, "test-provider", "gpt-5", configure: settings => settings.MapReasoning =
                    (_, reasoning, warnings) =>
                    {
                        warnings.Add(new CallWarning("compatibility", "reasoning", null));
                        return "mapped-" + reasoning;
                    })
            .DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal(
            "mapped-xhigh",
            ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>()
        );
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "compatibility" && warning.Feature == "reasoning"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doGenerate > response format::should not apply mapReasoning to providerOptions reasoningEffort",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public async Task Should_not_apply_mapReasoning_to_providerOptions_reasoningEffort()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "medium";
        options.ProviderOptions = ChatTestSupport.Bag(
            "test-provider",
            "{\"reasoningEffort\":\"max\"}"
        );
        var calls = 0;

        await ChatTestSupport
            .Model(capture, "test-provider", "gpt-5", configure: settings => settings.MapReasoning =
                    (_, _, _) =>
                    {
                        calls++;
                        return "mapped";
                    })
            .DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("max", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
        Assert.Equal(0, calls);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doGenerate > response format::should omit reasoning_effort when no reasoning effort is set",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_omit_reasoning_effort_when_no_reasoning_effort_is_set()
    {
        var capture = new RequestCaptureHandler();

        await ChatTestSupport
            .Model(capture)
            .DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None);

        Assert.False(ChatTestSupport.Body(capture).ContainsKey("reasoning_effort"));
    }

    [Fact]
    [UpstreamTest(
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doGenerate > response format::should not overwrite a raw reasoning_effort provider option",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_not_overwrite_a_raw_reasoning_effort_provider_option()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.ProviderOptions = ChatTestSupport.Bag(
            "test-provider",
            "{\"reasoning_effort\":null}"
        );

        await ChatTestSupport
            .Model(capture, "test-provider", "gpt-5")
            .DoGenerateAsync(options, CancellationToken.None);

        var body = ChatTestSupport.Body(capture);
        Assert.True(body.ContainsKey("reasoning_effort"));
        Assert.Null(body["reasoning_effort"]);
    }
}
