// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenResponses;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.OpenResponsesLanguageModelTests.OpenResponsesLanguageModelSupport;

namespace Vercel.AI.Tests.OpenResponsesLanguageModelTests;

/// <summary>Port of <c>open-responses-language-model.test.ts</c> &gt; <c>doStream</c> &gt; <c>spec parity options and features</c>.</summary>
public sealed class DoStreamSpecParityOptionsAndFeaturesTests
{
    private const string Prefix =
        "packages/open-responses/src/responses/open-responses-language-model.test.ts::OpenResponsesLanguageModel > doStream > spec parity options and features::";

    [Fact]
    [UpstreamTest(
        Prefix + "should pass through Open Responses CreateResponseBody options in doGenerate",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public async Task Should_pass_through_Open_Responses_CreateResponseBody_options_in_doGenerate()
    {
        var capture = JsonFixture("lmstudio-basic.1");
        var options = ChatTestSupport.Prompt();
        options.Prompt =
        [
            new SystemModelMessage("System rule."),
            new UserModelMessage([new TextContentPart("Hello")]),
        ];
        options.JsonSchema = ChatTestSupport.Json(
            """{"type":"object","properties":{"answer":{"type":"string"}}}"""
        );
        options.Tools =
        [
            new LanguageModelTool(
                "lookup",
                null,
                ChatTestSupport.Json("""{"type":"object","properties":{}}""")
            ),
        ];
        options.ProviderOptions = ChatTestSupport.Bag(
            "lmstudio",
            """{"systemMessageMode":"developer","store":false,"include":["reasoning.encrypted_content","message.output_text.logprobs"],"previousResponseId":"resp_prev","metadata":{"env":"test"},"parallelToolCalls":false,"maxToolCalls":3,"safetyIdentifier":"user-123","promptCacheKey":"cache-1","truncation":"disabled","serviceTier":"priority","topLogprobs":2,"textVerbosity":"low","strictJsonSchema":false}"""
        );

        await Model(capture).DoGenerateAsync(options, CancellationToken.None);

        var body = ChatTestSupport.Body(capture);
        JsonAssert.Equal(
            body["input"]!,
            """[{"type":"message","role":"developer","content":"System rule."},{"type":"message","role":"user","content":[{"type":"input_text","text":"Hello"}]}]"""
        );
        JsonAssert.Equal(
            new JsonArray(
                new[]
                {
                    "store",
                    "include",
                    "previous_response_id",
                    "metadata",
                    "parallel_tool_calls",
                    "max_tool_calls",
                    "safety_identifier",
                    "prompt_cache_key",
                    "truncation",
                    "service_tier",
                    "top_logprobs",
                }
                    .Select(name => body[name]!.DeepClone())
                    .ToArray()
            ),
            """[false,["reasoning.encrypted_content","message.output_text.logprobs"],"resp_prev",{"env":"test"},false,3,"user-123","cache-1","disabled","priority",2]"""
        );
        var tool = Assert.Single(body["tools"]!.AsArray())!;
        Assert.Equal("function", (string?)tool["type"]);
        Assert.Equal("lookup", (string?)tool["name"]);
        Assert.False((bool?)tool["strict"]);
        Assert.Equal("low", (string?)body["text"]!["verbosity"]);
        Assert.Equal("json_schema", (string?)body["text"]!["format"]!["type"]);
        Assert.False((bool?)body["text"]!["format"]!["strict"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send stream_options in doStream",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public async Task Should_send_stream_options_in_doStream()
    {
        var capture = ChunksFixture("lmstudio-basic.1");
        var options = ChatTestSupport.Prompt("Hello");
        options.ProviderOptions = ChatTestSupport.Bag(
            "lmstudio",
            """{"streamOptions":{"includeObfuscation":false}}"""
        );

        await Collect(Model(capture), options);

        var body = ChatTestSupport.Body(capture);
        Assert.True((bool?)body["stream"]);
        JsonAssert.Equal(body["stream_options"]!, """{"include_obfuscation":false}""");
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should return responseId, serviceTier, and logprobs (only when requested) in providerMetadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public async Task Should_return_responseId_serviceTier_and_logprobs_only_when_requested_in_providerMetadata()
    {
        var capture = new RequestCaptureHandler
        {
            ResponseBody =
                """{"id":"resp_meta_1","object":"response","created_at":0,"model":"test-model","status":"completed","service_tier":"priority","output":[{"id":"msg_1","type":"message","role":"assistant","status":"completed","phase":"commentary","content":[{"type":"output_text","text":"Hi","annotations":[],"logprobs":[{"token":"Hi","logprob":-0.1,"bytes":[72,105],"top_logprobs":[]}]}]}],"usage":{"input_tokens":1,"output_tokens":1,"total_tokens":2}}""",
        };

        var withoutLogprobs = await Model(capture)
            .DoGenerateAsync(ChatTestSupport.Prompt("Hello"), CancellationToken.None);

        JsonAssert.Equal(
            withoutLogprobs.ProviderMetadata!.Value,
            """{"lmstudio":{"responseId":"resp_meta_1","serviceTier":"priority"}}"""
        );
        var text = Assert.IsType<GeneratedText>(withoutLogprobs.Content[0]);
        Assert.Equal("Hi", text.Text);
        JsonAssert.Equal(
            text.ProviderMetadata!.Value,
            """{"lmstudio":{"itemId":"msg_1","phase":"commentary"}}"""
        );

        var options = ChatTestSupport.Prompt("Hello");
        options.ProviderOptions = ChatTestSupport.Bag("lmstudio", """{"topLogprobs":1}""");
        var withLogprobs = await Model(capture).DoGenerateAsync(options, CancellationToken.None);

        var body = JsonNode.Parse(capture.Requests[1].Body)!;
        Assert.Equal(1, (int?)body["top_logprobs"]);
        JsonAssert.Equal(body["include"]!, """["message.output_text.logprobs"]""");
        JsonAssert.Equal(
            withLogprobs.ProviderMetadata!.Value,
            """{"lmstudio":{"responseId":"resp_meta_1","serviceTier":"priority","logprobs":[[{"token":"Hi","logprob":-0.1,"bytes":[72,105],"top_logprobs":[]}]]}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should stream phase, function_call input deltas, and deduplicated url_citation sources",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public async Task Should_stream_phase_function_call_input_deltas_and_deduplicated_url_citation_sources()
    {
        var capture = StreamResponse(
            """{"type":"response.created","sequence_number":0,"response":{"id":"resp_stream_1","object":"response","created_at":0,"model":"test-model","status":"in_progress","service_tier":"default","output":[]}}""",
            """{"type":"response.output_item.added","sequence_number":1,"output_index":0,"item":{"id":"msg_1","type":"message","role":"assistant","status":"in_progress","phase":"commentary","content":[]}}""",
            """{"type":"response.output_text.delta","sequence_number":2,"item_id":"msg_1","output_index":0,"content_index":0,"delta":"Checking"}""",
            """{"type":"response.output_text.annotation.added","sequence_number":3,"item_id":"msg_1","output_index":0,"content_index":0,"annotation_index":0,"annotation":{"type":"url_citation","start_index":0,"end_index":8,"url":"https://example.com","title":"Example"}}""",
            """{"type":"response.output_item.done","sequence_number":4,"output_index":0,"item":{"id":"msg_1","type":"message","role":"assistant","status":"completed","phase":"commentary","content":[{"type":"output_text","text":"Checking","annotations":[{"type":"url_citation","start_index":0,"end_index":8,"url":"https://example.com","title":"Example"}]}]}}""",
            """{"type":"response.output_item.added","sequence_number":5,"output_index":1,"item":{"id":"fc_1","type":"function_call","call_id":"call_1","name":"weather","arguments":"","status":"in_progress"}}""",
            """{"type":"response.function_call_arguments.delta","sequence_number":6,"item_id":"fc_1","output_index":1,"call_id":"call_1","delta":"{\"city\":\"SF\"}"}""",
            """{"type":"response.output_item.done","sequence_number":7,"output_index":1,"item":{"id":"fc_1","type":"function_call","call_id":"call_1","name":"weather","arguments":"{\"city\":\"SF\"}","status":"completed"}}""",
            """{"type":"response.completed","sequence_number":8,"response":{"id":"resp_stream_1","object":"response","created_at":0,"model":"test-model","status":"completed","service_tier":"default","output":[],"usage":{"input_tokens":5,"output_tokens":3,"total_tokens":8}}}"""
        );

        var parts = await Collect(
            Model(capture, generateId: MockId()),
            ChatTestSupport.Prompt("Hello")
        );

        JsonAssert.Equal(
            ToJson(parts.OfType<TextStartStreamPart>().Single()),
            """{"type":"text-start","id":"msg_1","providerMetadata":{"lmstudio":{"itemId":"msg_1","phase":"commentary"}}}"""
        );
        JsonAssert.Equal(
            ToJson(parts.OfType<TextEndStreamPart>().Single()),
            """{"type":"text-end","id":"msg_1","citations":[{"source":{"type":"source","sourceType":"url","id":"https://example.com","url":"https://example.com","title":"Example"},"startIndex":0,"endIndex":8}],"providerMetadata":{"lmstudio":{"itemId":"msg_1","phase":"commentary","annotations":[{"type":"url_citation","start_index":0,"end_index":8,"url":"https://example.com","title":"Example"}]}}}"""
        );
        JsonAssert.Equal(
            ToJson(parts.Where(part => part is SourceStreamPart)),
            """[{"type":"source","sourceType":"url","id":"id-0","url":"https://example.com","title":"Example"}]"""
        );
        JsonAssert.Equal(
            ToJson(
                parts.Where(part =>
                    part
                        is ToolInputStartStreamPart
                            or ToolInputDeltaStreamPart
                            or ToolInputEndStreamPart
                )
            ),
            """[{"type":"tool-input-start","id":"call_1","toolName":"weather"},{"type":"tool-input-delta","id":"call_1","delta":"{\"city\":\"SF\"}"},{"type":"tool-input-end","id":"call_1"}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should support configurable supportedUrls and transformRequestBody",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public async Task Should_support_configurable_supportedUrls_and_transformRequestBody()
    {
        var capture = JsonFixture("lmstudio-basic.1");
        var supportedUrls = new Dictionary<string, string>
        {
            ["image/*"] = "^https?://.*\\z",
            ["application/pdf"] = "^https?://.*\\z",
        };
        var model = Model(capture, configure: options =>
        {
            options.SupportedUrls = supportedUrls;
            options.TransformRequestBody = (body, context) =>
            {
                context.Warnings.Add(new CallWarning("other", "transformed"));
                body["custom_field"] = context
                    .ProviderOptions!["lmstudio"]
                    .GetProperty("customField")
                    .GetString();
                return body;
            };
        });

        Assert.Equal(supportedUrls, model.SupportedUrls);

        var call = ChatTestSupport.Prompt("Hello");
        call.ProviderOptions = ChatTestSupport.Bag("lmstudio", """{"customField":"hello"}""");
        var result = await model.DoGenerateAsync(call, CancellationToken.None);

        Assert.Equal("hello", (string?)ChatTestSupport.Body(capture)["custom_field"]);
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "other" && warning.Message == "transformed"
        );
        var error = Assert.Throws<SerializationError>(() => model.Serialize());
        Assert.Contains(
            "Open Responses models with a transformRequestBody hook cannot be serialized across workflow boundaries.",
            error.Message,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should restore generateId and static supportedUrls across workflow serialization",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public async Task Should_restore_generateId_and_static_supportedUrls_across_workflow_serialization()
    {
        var supportedUrls = new Dictionary<string, string>
        {
            ["image/*"] = "(?i)^https?://.*\\z",
            ["application/pdf"] = "^https?://.*\\z",
        };
        var original = Model(
            new RequestCaptureHandler(),
            generateId: MockId(),
            configure: options =>
            {
                options.ApiKey = null;
                options.ApiKeyEnvironmentVariable = string.Empty;
                options.Headers = Resolvable<IReadOnlyDictionary<string, string?>>.From(() =>
                    new Dictionary<string, string?> { ["Authorization"] = "Bearer test-key" }
                );
                options.SupportedUrls = supportedUrls;
            }
        );
        var serialized = original.Serialize();
        var roundTripped = new SerializedModelOptions(
            serialized.ModelId,
            JsonSerializer.Deserialize<Dictionary<string, object?>>(
                JsonSerializer.Serialize(serialized.Config)
            )!
        );
        var capture = new RequestCaptureHandler
        {
            ResponseBody =
                """{"id":"resp_wf_1","object":"response","created_at":0,"model":"test-model","status":"completed","output":[{"id":"msg_wf","type":"message","role":"assistant","status":"completed","content":[{"type":"output_text","text":"Cited","annotations":[{"type":"url_citation","start_index":0,"end_index":5,"url":"https://example.com","title":"Example"}]}]}],"usage":{"input_tokens":1,"output_tokens":1,"total_tokens":2}}""",
        };

        var restored = OpenResponsesLanguageModel.Deserialize(roundTripped, handler: capture);

        Assert.Equal(supportedUrls, restored.SupportedUrls);

        var result = await restored.DoGenerateAsync(
            ChatTestSupport.Prompt("Hello"),
            CancellationToken.None
        );

        var source = Assert.Single(result.Content.OfType<GeneratedSource>());
        Assert.NotEmpty(source.Id);
        Assert.Equal("https://example.com", source.Url);
        Assert.Equal("Example", source.Title);
        Assert.Equal("https://localhost:1234/v1/responses", capture.Requests[0].Uri!.AbsoluteUri);
        Assert.Equal("Bearer test-key", capture.Requests[0].Headers["Authorization"]);

        var withCallbackSupportedUrls = Model(new RequestCaptureHandler(), configure: options =>
            options.SupportedUrlsProvider = () => supportedUrls
        );
        var error = Assert.Throws<SerializationError>(() => withCallbackSupportedUrls.Serialize());
        Assert.Contains(
            "Open Responses models with a supportedUrls callback cannot be serialized across workflow boundaries.",
            error.Message,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass caller-registered toolName and generateId to extension decodeItem",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public async Task Should_pass_caller_registered_toolName_and_generateId_to_extension_decodeItem()
    {
        var extension = new OpenResponsesExtension
        {
            Id = "acme.search",
            AllowBareTypes = true,
            BareToolType = "web_search",
            BareItemTypes = ["web_search_call"],
            EncodeTool = _ => new JsonObject(),
            DecodeItem = context =>
                [
                    new GeneratedToolCall(
                        (string)context.Item["id"]!,
                        context.ToolName ?? "web_search",
                        "{}"
                    )
                    {
                        ProviderExecuted = true,
                    },
                    new GeneratedSource(
                        context.GenerateId?.Invoke() ?? "fallback",
                        "https://example.com/retrieved",
                        null
                    ),
                ],
        };
        var capture = new RequestCaptureHandler
        {
            ResponseBody =
                """{"id":"resp_alias_1","object":"response","created_at":0,"model":"test-model","status":"completed","output":[{"id":"ws_1","type":"web_search_call","status":"completed"}],"usage":{"input_tokens":1,"output_tokens":1,"total_tokens":2}}""",
        };
        var call = ChatTestSupport.Prompt("Hello");
        call.Tools =
        [
            LanguageModelTool.ProviderDefined(
                "acme.search",
                "myCustomSearch",
                ChatTestSupport.Json("{}")
            ),
        ];

        var result = await Model(capture, generateId: MockId(), configure: options =>
                options.Extensions = [extension]
            )
            .DoGenerateAsync(call, CancellationToken.None);

        var toolCall = Assert.Single(result.Content.OfType<GeneratedToolCall>());
        Assert.Equal("ws_1", toolCall.ToolCallId);
        Assert.Equal("myCustomSearch", toolCall.ToolName);
        Assert.True(toolCall.ProviderExecuted);
        var source = Assert.Single(result.Content.OfType<GeneratedSource>());
        Assert.Equal("id-0", source.Id);
        Assert.Equal("https://example.com/retrieved", source.Url);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should handle large provider-supplied content_index in streamed citation fallback without blocking",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public async Task Should_handle_large_provider_supplied_content_index_in_streamed_citation_fallback_without_blocking()
    {
        var capture = StreamResponse(
            """{"type":"response.output_item.added","sequence_number":0,"output_index":0,"item":{"id":"msg_large_idx","type":"message","role":"assistant","status":"in_progress","content":[]}}""",
            """{"type":"response.output_text.delta","sequence_number":1,"item_id":"msg_large_idx","output_index":0,"content_index":0,"delta":"Alpha "}""",
            """{"type":"response.output_text.annotation.added","sequence_number":2,"item_id":"msg_large_idx","output_index":0,"content_index":1000000000,"annotation_index":0,"annotation":{"type":"url_citation","start_index":0,"end_index":4,"url":"https://example.com/huge-index","title":"Huge Index Source"}}""",
            """{"type":"response.output_item.done","sequence_number":3,"output_index":0,"item":{"id":"msg_large_idx","type":"message","role":"assistant","status":"completed","content":[]}}""",
            """{"type":"response.completed","sequence_number":4,"response":{"id":"resp_large_idx","object":"response","created_at":0,"model":"test-model","status":"completed","output":[],"usage":{"input_tokens":1,"output_tokens":1,"total_tokens":2}}}"""
        );

        var parts = await Collect(Model(capture), ChatTestSupport.Prompt("Hello"));

        JsonAssert.Equal(
            ToJson(parts.OfType<TextEndStreamPart>().Single()),
            """{"type":"text-end","id":"msg_large_idx","citations":[{"source":{"type":"source","sourceType":"url","id":"https://example.com/huge-index","url":"https://example.com/huge-index","title":"Huge Index Source"},"startIndex":6,"endIndex":10}],"providerMetadata":{"lmstudio":{"itemId":"msg_large_idx","annotations":[{"type":"url_citation","start_index":6,"end_index":10,"url":"https://example.com/huge-index","title":"Huge Index Source"}]}}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should offset streamed citations when combining multiple output_text content parts",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public async Task Should_offset_streamed_citations_when_combining_multiple_output_text_content_parts()
    {
        var capture = StreamResponse(
            """{"type":"response.output_item.added","sequence_number":0,"output_index":0,"item":{"id":"msg_multi","type":"message","role":"assistant","status":"in_progress","content":[]}}""",
            """{"type":"response.output_text.delta","sequence_number":1,"item_id":"msg_multi","output_index":0,"content_index":0,"delta":"Alpha "}""",
            """{"type":"response.output_text.delta","sequence_number":2,"item_id":"msg_multi","output_index":0,"content_index":1,"delta":"Beta"}""",
            """{"type":"response.output_item.done","sequence_number":3,"output_index":0,"item":{"id":"msg_multi","type":"message","role":"assistant","status":"completed","content":[{"type":"output_text","text":"Alpha ","annotations":[]},{"type":"output_text","text":"Beta","annotations":[{"type":"url_citation","start_index":0,"end_index":4,"url":"https://example.com/beta","title":"Beta Source"}]}]}}""",
            """{"type":"response.completed","sequence_number":4,"response":{"id":"resp_multi","object":"response","created_at":0,"model":"test-model","status":"completed","output":[],"usage":{"input_tokens":1,"output_tokens":1,"total_tokens":2}}}"""
        );

        var parts = await Collect(Model(capture), ChatTestSupport.Prompt("Hello"));

        JsonAssert.Equal(
            ToJson(parts.OfType<TextEndStreamPart>().Single()),
            """{"type":"text-end","id":"msg_multi","citations":[{"source":{"type":"source","sourceType":"url","id":"https://example.com/beta","url":"https://example.com/beta","title":"Beta Source"},"startIndex":6,"endIndex":10}],"providerMetadata":{"lmstudio":{"itemId":"msg_multi","annotations":[{"type":"url_citation","start_index":6,"end_index":10,"url":"https://example.com/beta","title":"Beta Source"}]}}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should collect streamed logprobs from output_text.delta when output_item.done omits them",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public async Task Should_collect_streamed_logprobs_from_output_text_delta_when_output_item_done_omits_them()
    {
        var capture = StreamResponse(
            """{"type":"response.created","sequence_number":0,"response":{"id":"resp_lp","object":"response","created_at":0,"model":"test-model","status":"in_progress","output":[]}}""",
            """{"type":"response.output_item.added","sequence_number":1,"output_index":0,"item":{"id":"msg_lp","type":"message","role":"assistant","status":"in_progress","content":[]}}""",
            """{"type":"response.output_text.delta","sequence_number":2,"item_id":"msg_lp","output_index":0,"content_index":0,"delta":"Hi","logprobs":[{"token":"Hi","logprob":-0.2,"bytes":[72,105],"top_logprobs":[]}]}""",
            """{"type":"response.output_item.done","sequence_number":3,"output_index":0,"item":{"id":"msg_lp","type":"message","role":"assistant","status":"completed","content":[{"type":"output_text","text":"Hi","annotations":[]}]}}""",
            """{"type":"response.completed","sequence_number":4,"response":{"id":"resp_lp","object":"response","created_at":0,"model":"test-model","status":"completed","output":[],"usage":{"input_tokens":1,"output_tokens":1,"total_tokens":2}}}"""
        );
        var options = ChatTestSupport.Prompt("Hello");
        options.ProviderOptions = ChatTestSupport.Bag("lmstudio", """{"topLogprobs":1}""");

        var parts = await Collect(Model(capture), options);

        var body = ChatTestSupport.Body(capture);
        Assert.Equal(1, (int?)body["top_logprobs"]);
        JsonAssert.Equal(body["include"]!, """["message.output_text.logprobs"]""");
        JsonAssert.Equal(
            Assert.IsType<FinishStreamPart>(parts[^1]).ProviderMetadata!.Value,
            """{"lmstudio":{"responseId":"resp_lp","logprobs":[[{"token":"Hi","logprob":-0.2,"bytes":[72,105],"top_logprobs":[]}]]}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle refusal content in doGenerate with content-filter finish reason",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public async Task Should_handle_refusal_content_in_doGenerate_with_content_filter_finish_reason()
    {
        var capture = new RequestCaptureHandler
        {
            ResponseBody =
                """{"id":"resp_refusal","object":"response","created_at":0,"model":"test-model","status":"completed","output":[{"id":"msg_refusal","type":"message","role":"assistant","status":"completed","content":[{"type":"refusal","refusal":"I cannot help."}]}],"usage":{"input_tokens":1,"output_tokens":1,"total_tokens":2}}""",
        };

        var result = await Model(capture)
            .DoGenerateAsync(ChatTestSupport.Prompt("Hello"), CancellationToken.None);

        JsonAssert.Equal(
            ToJson(result.Content),
            """[{"type":"text","text":"I cannot help.","providerMetadata":{"lmstudio":{"itemId":"msg_refusal"}}}]"""
        );
        Assert.Equal(FinishReason.ContentFilter, result.FinishReason);
        Assert.Null(result.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should handle refusal streaming events in doStream with content-filter finish reason",
        Coverage = UpstreamCoverage.Covered,
        Commit = "127c573e873093e768295ae93e3b59565d8e5e49"
    )]
    public async Task Should_handle_refusal_streaming_events_in_doStream_with_content_filter_finish_reason()
    {
        var capture = StreamResponse(
            """{"type":"response.created","sequence_number":0,"response":{"id":"resp_refusal_stream","object":"response","created_at":0,"model":"test-model","status":"in_progress","output":[]}}""",
            """{"type":"response.output_item.added","sequence_number":1,"output_index":0,"item":{"id":"msg_refusal_stream","type":"message","role":"assistant","status":"in_progress","content":[]}}""",
            """{"type":"response.refusal.delta","sequence_number":2,"item_id":"msg_refusal_stream","output_index":0,"content_index":0,"delta":"I cannot "}""",
            """{"type":"response.refusal.delta","sequence_number":3,"item_id":"msg_refusal_stream","output_index":0,"content_index":0,"delta":"help."}""",
            """{"type":"response.refusal.done","sequence_number":4,"item_id":"msg_refusal_stream","output_index":0,"content_index":0,"refusal":"I cannot help."}""",
            """{"type":"response.output_item.done","sequence_number":5,"output_index":0,"item":{"id":"msg_refusal_stream","type":"message","role":"assistant","status":"completed","content":[{"type":"refusal","refusal":"I cannot help."}]}}""",
            """{"type":"response.completed","sequence_number":6,"response":{"id":"resp_refusal_stream","object":"response","created_at":0,"model":"test-model","status":"completed","output":[],"usage":{"input_tokens":1,"output_tokens":1,"total_tokens":2}}}"""
        );

        var parts = await Collect(Model(capture), ChatTestSupport.Prompt("Hello"));

        JsonAssert.Equal(
            ToJson(
                parts.Where(part =>
                    part is TextStartStreamPart or TextDeltaStreamPart or TextEndStreamPart
                )
            ),
            """[{"type":"text-start","id":"msg_refusal_stream"},{"type":"text-delta","id":"msg_refusal_stream","delta":"I cannot "},{"type":"text-delta","id":"msg_refusal_stream","delta":"help."},{"type":"text-end","id":"msg_refusal_stream","providerMetadata":{"lmstudio":{"itemId":"msg_refusal_stream"}}}]"""
        );
        var finish = Assert.IsType<FinishStreamPart>(parts[^1]);
        Assert.Equal(FinishReason.ContentFilter, finish.FinishReason);
        Assert.Null(finish.RawFinishReason);
    }
}
