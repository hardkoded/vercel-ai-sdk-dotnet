// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Meta;
using Vercel.AI.Provider;
using Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;
using static Vercel.AI.Tests.MetaResponsesLanguageModel.Support;

namespace Vercel.AI.Tests.MetaResponsesLanguageModel;

/// <summary>Port of <c>meta-responses-language-model.test.ts</c> &gt; <c>MetaResponsesLanguageModel &gt; doGenerate</c>.</summary>
public sealed class DoGenerateTests
{
    private const string Id = Prefix + " > doGenerate::";

    private const string ReadSchema =
        """{"type":"object","properties":{"path":{"type":"string"}}}""";

    [Fact]
    [UpstreamTest(
        Id + "sends the request to the Meta Responses API",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_the_request_to_the_Meta_Responses_API()
    {
        var (body, _, capture) = await GenerateRequestBody(options =>
            options.Prompt = [new SystemModelMessage("You are helpful."), .. TestPrompt]
        );

        Assert.Equal(ResponsesUrl, capture.Uri);
        Assert.Equal("Bearer test-api-key", capture.Headers["Authorization"]);
        Assert.Contains("ai-sdk/meta/", capture.Headers["User-Agent"], StringComparison.Ordinal);
        AssertJson(
            """
            {
              "model": "muse-spark-1.3",
              "input": [
                { "type": "message", "role": "developer", "content": "You are helpful." },
                { "type": "message", "role": "user", "content": [{ "type": "input_text", "text": "Hello" }] }
              ],
              "reasoning": { "summary": "detailed" },
              "store": false,
              "include": ["reasoning.encrypted_content"]
            }
            """,
            body
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "passes temperature and topP through without warnings",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Passes_temperature_and_topP_through_without_warnings()
    {
        var (body, result, _) = await GenerateRequestBody(options =>
        {
            options.Temperature = 0.7;
            options.TopP = 0.9;
        });

        Assert.Equal(0.7, body["temperature"]!.GetValue<double>());
        Assert.Equal(0.9, body["top_p"]!.GetValue<double>());
        AssertNoWarnings(result);
    }

    [Fact]
    [UpstreamTest(
        Id + "sends promptCacheRetention and instructions via transformRequestBody",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_promptCacheRetention_and_instructions_via_transformRequestBody()
    {
        var (body, result, _) = await GenerateRequestBody(options =>
            options.ProviderOptions = new MetaLanguageModelResponsesOptions
            {
                Instructions = "Reply concisely.",
                PromptCacheKey = "cache-key",
                PromptCacheRetention = "24h",
            }.ToProviderOptions()
        );

        Assert.Equal("Reply concisely.", body["instructions"]!.GetValue<string>());
        Assert.Equal("cache-key", body["prompt_cache_key"]!.GetValue<string>());
        Assert.Equal("24h", body["prompt_cache_retention"]!.GetValue<string>());
        AssertNoWarnings(result);
    }

    [Fact]
    [UpstreamTest(
        Id + "accepts null values for formerly nullable Meta provider options",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Accepts_null_values_for_formerly_nullable_Meta_provider_options()
    {
        var (body, result, _) = await GenerateRequestBody(options =>
        {
            options.Prompt = [new SystemModelMessage("Be helpful."), .. TestPrompt];
            options.ProviderOptions = Options(
                """
                {
                  "meta": {
                    "previousResponseId": null,
                    "parallelToolCalls": null,
                    "promptCacheKey": null,
                    "promptCacheRetention": null,
                    "instructions": "Reply concisely.",
                    "include": null,
                    "maxToolCalls": null,
                    "metadata": null,
                    "safetyIdentifier": null,
                    "systemMessageMode": null
                  }
                }
                """
            );
        });

        Assert.False(body.ContainsKey("previous_response_id"));
        Assert.False(body.ContainsKey("parallel_tool_calls"));
        Assert.False(body.ContainsKey("prompt_cache_key"));
        Assert.False(body.ContainsKey("prompt_cache_retention"));
        Assert.Equal("Reply concisely.", body["instructions"]!.GetValue<string>());
        AssertJson(
            """{"type":"message","role":"developer","content":"Be helpful."}""",
            body["input"]![0]
        );
        AssertNoWarnings(result);
    }

    [Fact]
    [UpstreamTest(
        Id + "sends the reasoning effort with the detailed summary default",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_the_reasoning_effort_with_the_detailed_summary_default()
    {
        var (body, result, _) = await GenerateRequestBody(options => options.Reasoning = "high");

        AssertJson("""{"effort":"high","summary":"detailed"}""", body["reasoning"]);
        AssertNoWarnings(result);
    }

    [Fact]
    [UpstreamTest(
        Id + "sends the options from providerOptions.meta",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_the_options_from_providerOptions_meta()
    {
        var (body, _, _) = await GenerateRequestBody(options =>
            options.ProviderOptions = Options(
                """
                {
                  "meta": {
                    "reasoningEffort": "max",
                    "reasoningSummary": "auto",
                    "safetyIdentifier": "user-1",
                    "promptCacheKey": "cache-key"
                  }
                }
                """
            )
        );

        AssertJson("""{"effort":"max","summary":"auto"}""", body["reasoning"]);
        Assert.Equal("user-1", body["safety_identifier"]!.GetValue<string>());
        Assert.Equal("cache-key", body["prompt_cache_key"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Id + "falls back to the options from providerOptions.openai",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Falls_back_to_the_options_from_providerOptions_openai()
    {
        var (body, _, _) = await GenerateRequestBody(options =>
            options.ProviderOptions = Options("""{"openai":{"reasoningEffort":"low"}}""")
        );

        AssertJson("""{"effort":"low","summary":"detailed"}""", body["reasoning"]);
        Assert.False(body["store"]!.GetValue<bool>());
    }

    [Fact]
    [UpstreamTest(
        Id + "sends reasoning effort \"none\" as \"minimal\" with a warning",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_reasoning_effort_none_as_minimal_with_a_warning()
    {
        var (body, result, _) = await GenerateRequestBody(options =>
            options.ProviderOptions = Options("""{"meta":{"reasoningEffort":"none"}}""")
        );

        AssertJson("""{"effort":"minimal","summary":"detailed"}""", body["reasoning"]);
        AssertWarning(
            Assert.Single(result.Warnings),
            "compatibility",
            "reasoningEffort",
            "reasoningEffort \"none\" is not supported by Meta models. mapped to effort \"minimal\"."
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "sends top-level reasoning \"none\" as \"minimal\" with a warning",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_top_level_reasoning_none_as_minimal_with_a_warning()
    {
        var (body, result, _) = await GenerateRequestBody(options => options.Reasoning = "none");

        AssertJson("""{"effort":"minimal","summary":"detailed"}""", body["reasoning"]);
        AssertWarning(
            Assert.Single(result.Warnings),
            "compatibility",
            "reasoning",
            "reasoning \"none\" is not directly supported by this model. mapped to effort \"minimal\"."
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "keeps stored responses for server-managed history",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keeps_stored_responses_for_server_managed_history()
    {
        var (body, _, _) = await GenerateRequestBody(options =>
            options.ProviderOptions = Options("""{"meta":{"previousResponseId":"resp_previous"}}""")
        );

        Assert.Equal("resp_previous", body["previous_response_id"]!.GetValue<string>());
        Assert.False(body.ContainsKey("store"));
        Assert.False(body.ContainsKey("include"));
    }

    [Fact]
    [UpstreamTest(
        Id
            + "does not request encrypted reasoning when continuing from a stored response without storing",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Does_not_request_encrypted_reasoning_when_continuing_from_a_stored_response_without_storing()
    {
        var (body, _, _) = await GenerateRequestBody(options =>
            options.ProviderOptions = Options(
                """{"meta":{"previousResponseId":"resp_previous","store":false}}"""
            )
        );

        Assert.Equal("resp_previous", body["previous_response_id"]!.GetValue<string>());
        Assert.False(body["store"]!.GetValue<bool>());
        Assert.False(body.ContainsKey("include"));
    }

    [Fact]
    [UpstreamTest(
        Id + "marks assistant text before a tool call as commentary",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Marks_assistant_text_before_a_tool_call_as_commentary()
    {
        var (body, _, _) = await GenerateRequestBody(options =>
        {
            options.Prompt =
            [
                .. TestPrompt,
                Assistant(
                    new AssistantTextPart("Reading the file."),
                    new AssistantToolCallPart(
                        new GeneratedToolCall("call_1", "read", """{"path":"a.ts"}""")
                    )
                ),
                new ToolModelMessage("call_1", "read", "contents", false, "text"),
                Assistant(new AssistantTextPart("The file is fine.")),
            ];
            options.Tools = [FunctionTool("read", ReadSchema)];
        });

        AssertJson(
            """
            [
              {
                "type": "message",
                "role": "assistant",
                "content": "Reading the file.",
                "phase": "commentary"
              },
              {
                "type": "function_call",
                "call_id": "call_1",
                "name": "read",
                "arguments": "{\"path\":\"a.ts\"}"
              },
              { "type": "function_call_output", "call_id": "call_1", "output": "contents" },
              { "type": "message", "role": "assistant", "content": "The file is fine." }
            ]
            """,
            Slice(body["input"], 1)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "sends the web search tool",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_the_web_search_tool()
    {
        var (body, _, _) = await GenerateRequestBody(options =>
            options.Tools = [WebSearchTool("""{"searchContextSize":"low"}""")]
        );

        AssertJson("""[{"type":"web_search","search_context_size":"low"}]""", body["tools"]);
        AssertJson(
            """["web_search_call.action.sources","reasoning.encrypted_content"]""",
            body["include"]
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "replays web search results on the next turn",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Replays_web_search_results_on_the_next_turn()
    {
        var (body, result, _) = await GenerateRequestBody(options =>
        {
            options.Tools = [WebSearchTool("{}")];
            options.Prompt =
            [
                .. TestPrompt,
                Assistant(
                    new AssistantReasoningPart(
                        "",
                        Options(
                            """{"meta":{"itemId":"rs_1","reasoningEncryptedContent":"Q-PaDgfirst"}}"""
                        )
                    ),
                    new AssistantTextPart(
                        "Checking the latest release.",
                        Options("""{"meta":{"itemId":"msg_1","phase":"commentary"}}""")
                    ),
                    new AssistantToolCallPart(
                        new GeneratedToolCall("ws_call_1", "web_search", "{}")
                        {
                            ProviderExecuted = true,
                        }
                    ),
                    new AssistantToolResultPart(
                        "ws_call_1",
                        "web_search",
                        new ToolModelMessage(
                            "ws_call_1",
                            "web_search",
                            """
                            {
                              "action": { "type": "search", "query": "latest Node.js version" },
                              "sources": [{ "type": "url", "url": "https://nodejs.org/en" }]
                            }
                            """,
                            false,
                            "json"
                        )
                    ),
                    new AssistantReasoningPart(
                        "",
                        Options(
                            """{"meta":{"itemId":"rs_2","reasoningEncryptedContent":"Q-PaDgsecond"}}"""
                        )
                    ),
                    new AssistantTextPart(
                        "The latest version is 26.",
                        Options("""{"meta":{"itemId":"msg_2"}}""")
                    )
                ),
                new UserModelMessage("Which sources did you use?"),
            ];
        });

        AssertJson(
            """
            [
              {
                "type": "reasoning",
                "id": "rs_1",
                "encrypted_content": "Q-PaDgfirst",
                "summary": []
              },
              {
                "id": "msg_1",
                "type": "message",
                "status": "completed",
                "role": "assistant",
                "phase": "commentary",
                "content": [
                  {
                    "type": "output_text",
                    "text": "Checking the latest release.",
                    "annotations": [],
                    "logprobs": []
                  }
                ]
              },
              {
                "type": "web_search_call",
                "id": "ws_call_1",
                "status": "completed",
                "action": {
                  "type": "search",
                  "query": "latest Node.js version",
                  "sources": [{ "type": "url", "url": "https://nodejs.org/en" }]
                }
              },
              {
                "type": "reasoning",
                "id": "rs_2",
                "encrypted_content": "Q-PaDgsecond",
                "summary": []
              },
              {
                "id": "msg_2",
                "type": "message",
                "status": "completed",
                "role": "assistant",
                "content": [
                  { "type": "output_text", "text": "The latest version is 26.", "annotations": [], "logprobs": [] }
                ]
              },
              {
                "type": "message",
                "role": "user",
                "content": [{ "type": "input_text", "text": "Which sources did you use?" }]
              }
            ]
            """,
            Slice(body["input"], 1)
        );
        AssertNoWarnings(result);
    }

    [Fact]
    [UpstreamTest(
        Id + "replays legacy web search history even when tools are omitted on the follow-up turn",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Replays_legacy_web_search_history_even_when_tools_are_omitted_on_the_follow_up_turn()
    {
        var (body, result, _) = await GenerateRequestBody(options =>
            options.Prompt = [
                .. TestPrompt,
                Assistant(
                    new AssistantToolCallPart(
                        new GeneratedToolCall("ws_call_legacy", "web_search", "{}")
                        {
                            ProviderExecuted = true,
                        }
                    ),
                    new AssistantToolResultPart(
                        "ws_call_legacy",
                        "web_search",
                        new ToolModelMessage(
                            "ws_call_legacy",
                            "web_search",
                            """
                            {
                              "action": { "type": "search", "query": "latest Node.js version" },
                              "sources": [{ "type": "url", "url": "https://nodejs.org/en" }]
                            }
                            """,
                            false,
                            "json"
                        )
                    ),
                    new AssistantTextPart("The latest version is 26.")
                ),
                new UserModelMessage("Which sources did you use?"),
            ]
        );

        AssertJson(
            """
            [
              {
                "type": "web_search_call",
                "id": "ws_call_legacy",
                "status": "completed",
                "action": {
                  "type": "search",
                  "query": "latest Node.js version",
                  "sources": [{ "type": "url", "url": "https://nodejs.org/en" }]
                }
              },
              { "type": "message", "role": "assistant", "content": "The latest version is 26." },
              {
                "type": "message",
                "role": "user",
                "content": [{ "type": "input_text", "text": "Which sources did you use?" }]
              }
            ]
            """,
            Slice(body["input"], 1)
        );
        AssertNoWarnings(result);
    }

    [Fact]
    [UpstreamTest(
        Id
            + "replays legacy aliased web search history even when tools are omitted on the follow-up turn",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Replays_legacy_aliased_web_search_history_even_when_tools_are_omitted_on_the_follow_up_turn()
    {
        var (body, result, _) = await GenerateRequestBody(options =>
            options.Prompt = [
                .. TestPrompt,
                Assistant(
                    new AssistantToolCallPart(
                        new GeneratedToolCall("ws_call_aliased", "search", "{}")
                        {
                            ProviderExecuted = true,
                        }
                    ),
                    new AssistantToolResultPart(
                        "ws_call_aliased",
                        "search",
                        new ToolModelMessage(
                            "ws_call_aliased",
                            "search",
                            """
                            {
                              "action": { "type": "search", "query": "latest Node.js version" },
                              "sources": [{ "type": "url", "url": "https://nodejs.org/en" }]
                            }
                            """,
                            false,
                            "json"
                        )
                    ),
                    new AssistantTextPart("The latest version is 26.")
                ),
                new UserModelMessage("Which sources did you use?"),
            ]
        );

        AssertJson(
            """
            [
              {
                "type": "web_search_call",
                "id": "ws_call_aliased",
                "status": "completed",
                "action": {
                  "type": "search",
                  "query": "latest Node.js version",
                  "sources": [{ "type": "url", "url": "https://nodejs.org/en" }]
                }
              },
              { "type": "message", "role": "assistant", "content": "The latest version is 26." },
              {
                "type": "message",
                "role": "user",
                "content": [{ "type": "input_text", "text": "Which sources did you use?" }]
              }
            ]
            """,
            Slice(body["input"], 1)
        );
        AssertNoWarnings(result);
    }

    [Fact]
    [UpstreamTest(
        Id + "sends images and PDFs as URLs and as data",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_images_and_PDFs_as_URLs_and_as_data()
    {
        var (body, result, _) = await GenerateRequestBody(options =>
            options.Prompt = [
                new UserModelMessage([
                    new TextContentPart("Describe these files."),
                    new FileContentPart(
                        "application/pdf",
                        "https://example.com/document.pdf",
                        null,
                        null
                    ),
                    new FileContentPart(
                        "application/pdf",
                        null,
                        Convert.FromBase64String("AQIDBAU="),
                        "document.pdf"
                    ),
                    new FileContentPart("image/png", "https://example.com/image.png", null, null),
                    new FileContentPart(
                        "image/png",
                        null,
                        Convert.FromBase64String("AAECAw=="),
                        null
                    ),
                ]),
            ]
        );

        AssertJson(
            """
            [
              {
                "type": "message",
                "role": "user",
                "content": [
                  { "type": "input_text", "text": "Describe these files." },
                  { "type": "input_file", "file_url": "https://example.com/document.pdf" },
                  {
                    "type": "input_file",
                    "filename": "document.pdf",
                    "file_data": "data:application/pdf;base64,AQIDBAU="
                  },
                  {
                    "type": "input_image",
                    "image_url": "https://example.com/image.png",
                    "detail": "auto"
                  },
                  {
                    "type": "input_image",
                    "image_url": "data:image/png;base64,AAECAw==",
                    "detail": "auto"
                  }
                ]
              }
            ]
            """,
            body["input"]
        );
        AssertNoWarnings(result);
    }

    [Fact]
    [UpstreamTest(
        Id + "lets Meta download image and PDF URLs",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Lets_Meta_download_image_and_PDF_URLs()
    {
        var supportedUrls = Model(new OpenAICapture()).SupportedUrls;

        Assert.Equal(2, supportedUrls.Count);
        Assert.Equal("^https?://.*\\z", supportedUrls["image/*"]);
        Assert.Equal("^https?://.*\\z", supportedUrls["application/pdf"]);
    }

    [Fact]
    [UpstreamTest(
        Id + "sends an explicit include for stored responses",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_an_explicit_include_for_stored_responses()
    {
        var (body, result, _) = await GenerateRequestBody(options =>
            options.ProviderOptions = Options(
                """{"meta":{"store":true,"include":["reasoning.encrypted_content"]}}"""
            )
        );

        Assert.True(body["store"]!.GetValue<bool>());
        AssertJson("""["reasoning.encrypted_content"]""", body["include"]);
        AssertNoWarnings(result);
    }

    [Fact]
    [UpstreamTest(
        Id + "returns text and encrypted reasoning with meta provider metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Returns_text_and_encrypted_reasoning_with_meta_provider_metadata()
    {
        var (_, result, _) = await GenerateRequestBody();

        Assert.Equal(2, result.Content.Count);
        var reasoning = Assert.IsAssignableFrom<GeneratedReasoning>(result.Content[0]);
        Assert.Equal("", reasoning.Text);
        var meta = JsonNode.Parse(reasoning.ProviderMetadata!.Value.GetRawText())![
            "meta"
        ]!.AsObject();
        // expect.stringMatching(/^Q-PaDg/)
        Assert.StartsWith(
            "Q-PaDg",
            meta["reasoningEncryptedContent"]!.GetValue<string>(),
            StringComparison.Ordinal
        );
        meta.Remove("reasoningEncryptedContent");
        AssertJson(
            """{"itemId":"rs_6b19cade681651974c0b48e6:rs_01a25cc071827040bcad53fa9014b4dd","reasoningSummary":[],"reasoningContent":null}""",
            meta
        );
        var text = Assert.IsAssignableFrom<GeneratedText>(result.Content[1]);
        Assert.Equal("The capital of France is Paris.", text.Text);
        AssertJson(
            """{"meta":{"itemId":"msg_01a25cc073737182bb79ce739ba48371"}}""",
            MetadataOf(text)
        );
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Null(result.RawFinishReason);
        AssertJson(
            """{"meta":{"responseId":"resp_6b19cade681651974c0b48e6","serviceTier":"default"}}""",
            result.ProviderMetadata
        );
        Assert.Equal(20, result.Usage.InputTokens);
        Assert.Equal(20, result.Usage.NoCacheInputTokens);
        Assert.Equal(0, result.Usage.CacheReadTokens);
        Assert.Equal(202, result.Usage.OutputTokens);
        Assert.Equal(16, result.Usage.TextTokens);
        Assert.Equal(186, result.Usage.ReasoningTokens);
    }

    [Fact]
    [UpstreamTest(
        Id + "returns commentary and tool calls",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Returns_commentary_and_tool_calls()
    {
        var capture = JsonFixture("meta-tool-call.1");

        var result = await Model(capture).DoGenerateAsync(Call(), CancellationToken.None);

        OpenAIResponsesSupport.AssertContentSnapshot(result.Content, "Meta/meta-tool-call.1");
        var text = Assert.IsAssignableFrom<GeneratedText>(result.Content[1]);
        Assert.Equal(
            "I will check the weather in San Francisco and New York and compare them.",
            text.Text
        );
        AssertJson(
            """{"meta":{"itemId":"rs_01a25cc161c574f49af314bba0784290","phase":"commentary"}}""",
            MetadataOf(text)
        );
        Assert.Equal(FinishReason.ToolCalls, result.FinishReason);
    }

    [Fact]
    [UpstreamTest(
        Id + "returns web search calls, results, and sources",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Returns_web_search_calls_results_and_sources()
    {
        var capture = JsonFixture("meta-web-search-tool.1");

        var result = await Model(capture, "muse-ember-1.1")
            .DoGenerateAsync(
                Call(options => options.Tools = [WebSearchTool("""{"searchContextSize":"low"}""")]),
                CancellationToken.None
            );

        // Source IDs are generated, so the snapshot needs predictable IDs.
        var ids = new Dictionary<string, string>();
        OpenAIResponsesSupport.AssertContentSnapshot(
            result.Content,
            "Meta/meta-web-search-tool.1",
            includeCitations: true,
            sourceId: id =>
                ids.TryGetValue(id, out var mapped) ? mapped : ids[id] = "id-" + ids.Count
        );
        var types = result.Content.Select(part => part.Type).ToList();
        Assert.Contains("tool-call", types);
        Assert.Contains("tool-result", types);
        Assert.Contains("source", types);
        Assert.Equal(25, result.Content.OfType<GeneratedSource>().Count());
        var cited = result
            .Content.OfType<GeneratedText>()
            .First(text => text.Citations is { Count: > 0 });
        var citation = Assert.Single(cited.Citations!);
        Assert.Equal(0, citation.StartIndex);
        Assert.Equal(45, citation.EndIndex);
        var citedSource = Assert.IsType<GeneratedSource>(citation.Source);
        Assert.Equal("https://nodejs.org/en/about/releases", citedSource.Url);
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Null(result.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        Id + "preserves caller tool alias for meta.web_search",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Preserves_caller_tool_alias_for_meta_web_search()
    {
        var capture = JsonFixture("meta-web-search-tool.1");

        var result = await Model(capture, "muse-ember-1.1")
            .DoGenerateAsync(
                Call(options =>
                    options.Tools = [
                        LanguageModelTool.ProviderDefined(
                            "meta.web_search",
                            "search",
                            Json("""{"searchContextSize":"low"}""")
                        ),
                    ]
                ),
                CancellationToken.None
            );

        Assert.Contains(result.Content.OfType<GeneratedToolCall>(), call =>
            call.ToolName == "search" && call.ProviderExecuted == true
        );
        Assert.Contains(result.Content.OfType<GeneratedToolResult>(), toolResult =>
            toolResult.ToolName == "search"
        );
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Null(result.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        Id + "replays reasoning from provider metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Replays_reasoning_from_provider_metadata()
    {
        var (body, _, _) = await GenerateRequestBody(options =>
            options.Prompt = [
                .. TestPrompt,
                Assistant(
                    new AssistantReasoningPart(
                        "Recalling the capital.",
                        Options(
                            """{"meta":{"itemId":"rs_abc123","reasoningEncryptedContent":"Q-PaDgencrypted"}}"""
                        )
                    ),
                    new AssistantTextPart(
                        "Paris.",
                        Options("""{"meta":{"itemId":"msg_abc123:456"}}""")
                    )
                ),
                new UserModelMessage("And Spain?"),
            ]
        );

        AssertJson(
            """
            [
              {
                "type": "reasoning",
                "id": "rs_abc123",
                "encrypted_content": "Q-PaDgencrypted",
                "summary": [{ "type": "summary_text", "text": "Recalling the capital." }]
              },
              {
                "id": "msg_abc123:456",
                "type": "message",
                "status": "completed",
                "role": "assistant",
                "content": [
                  { "type": "output_text", "text": "Paris.", "annotations": [], "logprobs": [] }
                ]
              }
            ]
            """,
            Slice(body["input"], 1, 3)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "replays full assistant items when store is true without warnings",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Replays_full_assistant_items_when_store_is_true_without_warnings()
    {
        var (body, result, _) = await GenerateRequestBody(options =>
        {
            options.ProviderOptions = Options("""{"meta":{"store":true}}""");
            options.Prompt =
            [
                .. TestPrompt,
                Assistant(
                    new AssistantReasoningPart(
                        "Thinking.",
                        Options(
                            """{"meta":{"itemId":"rs_stored","reasoningEncryptedContent":"Q-PaDgstored"}}"""
                        )
                    ),
                    new AssistantTextPart("Paris.", Options("""{"meta":{"itemId":"msg_stored"}}"""))
                ),
                new UserModelMessage("And Spain?"),
            ];
        });

        Assert.True(body["store"]!.GetValue<bool>());
        AssertJson(
            """
            [
              {
                "type": "reasoning",
                "id": "rs_stored",
                "encrypted_content": "Q-PaDgstored",
                "summary": [{ "type": "summary_text", "text": "Thinking." }]
              },
              {
                "id": "msg_stored",
                "type": "message",
                "status": "completed",
                "role": "assistant",
                "content": [
                  { "type": "output_text", "text": "Paris.", "annotations": [], "logprobs": [] }
                ]
              }
            ]
            """,
            Slice(body["input"], 1, 3)
        );
        AssertNoWarnings(result);
    }

    [Fact]
    [UpstreamTest(
        Id + "replays a reasoning-only turn directly before the next user message",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Replays_a_reasoning_only_turn_directly_before_the_next_user_message()
    {
        var (body, result, _) = await GenerateRequestBody(options =>
            options.Prompt = [
                .. TestPrompt,
                Assistant(
                    new AssistantReasoningPart(
                        "",
                        Options(
                            """{"meta":{"itemId":"rs_abc123","reasoningEncryptedContent":"Q-PaDgencrypted"}}"""
                        )
                    )
                ),
                new UserModelMessage("Continue."),
            ]
        );

        // Meta accepts a reasoning item that is followed by a user message, for
        // example after a response that reached the output token limit.
        AssertJson(
            """
            [
              { "type": "message", "role": "user", "content": [{ "type": "input_text", "text": "Hello" }] },
              {
                "type": "reasoning",
                "id": "rs_abc123",
                "encrypted_content": "Q-PaDgencrypted",
                "summary": []
              },
              { "type": "message", "role": "user", "content": [{ "type": "input_text", "text": "Continue." }] }
            ]
            """,
            body["input"]
        );
        AssertNoWarnings(result);
    }

    [Fact]
    [UpstreamTest(
        Id + "replays Meta reasoning that was recorded under providerOptions.openai",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Replays_Meta_reasoning_that_was_recorded_under_providerOptions_openai()
    {
        var (body, result, _) = await GenerateRequestBody(options =>
            options.Prompt = [
                .. TestPrompt,
                Assistant(
                    new AssistantReasoningPart(
                        "",
                        Options("""{"openai":{"reasoningEncryptedContent":"Q-PaDglegacy"}}""")
                    ),
                    new AssistantReasoningPart(
                        "",
                        Options(
                            """{"openai":{"itemId":"rs_openai","reasoningEncryptedContent":"gAAAAopenai"}}"""
                        )
                    ),
                    new AssistantTextPart("Paris.")
                ),
                new UserModelMessage("And Spain?"),
            ]
        );

        AssertJson(
            """
            [
              { "type": "reasoning", "encrypted_content": "Q-PaDglegacy", "summary": [] },
              { "type": "message", "role": "assistant", "content": "Paris." }
            ]
            """,
            Slice(body["input"], 1, 3)
        );
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("other", warning.Type);
        Assert.Contains("Skipping reasoning part", warning.Message, StringComparison.Ordinal);
    }

    [Fact]
    [UpstreamTest(
        Id
            + "replays every summary part of streamed reasoning that was recorded under providerOptions.openai",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Replays_every_summary_part_of_streamed_reasoning_that_was_recorded_under_providerOptions_openai()
    {
        var (body, result, _) = await GenerateRequestBody(options =>
            options.Prompt = [
                .. TestPrompt,
                Assistant(
                    new AssistantReasoningPart(
                        "Applying river-crossing logic.",
                        Options("""{"openai":{"itemId":"rs_1"}}""")
                    ),
                    new AssistantReasoningPart(
                        "Multiplying the two numbers.",
                        Options(
                            """{"openai":{"itemId":"rs_1","reasoningEncryptedContent":"Q-PaDgstreamed"}}"""
                        )
                    ),
                    new AssistantTextPart("7, 391")
                ),
                new UserModelMessage("Thanks."),
            ]
        );

        AssertJson(
            """
            [
              {
                "type": "reasoning",
                "id": "rs_1",
                "encrypted_content": "Q-PaDgstreamed",
                "summary": [
                  { "type": "summary_text", "text": "Applying river-crossing logic." },
                  { "type": "summary_text", "text": "Multiplying the two numbers." }
                ]
              },
              { "type": "message", "role": "assistant", "content": "7, 391" }
            ]
            """,
            Slice(body["input"], 1, 3)
        );
        AssertNoWarnings(result);
    }

    [Fact]
    [UpstreamTest(
        Id + "sends a phase that was recorded under providerOptions.openai",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_a_phase_that_was_recorded_under_providerOptions_openai()
    {
        var (body, _, _) = await GenerateRequestBody(options =>
            options.Prompt = [
                .. TestPrompt,
                Assistant(
                    new AssistantTextPart(
                        "The file is fine.",
                        Options("""{"openai":{"phase":"final_answer"}}""")
                    ),
                    new AssistantToolCallPart(
                        new GeneratedToolCall("call_1", "readFile", """{"path":"a.ts"}""")
                    )
                ),
                new ToolModelMessage("call_1", "readFile", "content", false, "text"),
            ]
        );

        AssertJson(
            """{"type":"message","role":"assistant","content":"The file is fine.","phase":"final_answer"}""",
            body["input"]![1]
        );
    }
}
