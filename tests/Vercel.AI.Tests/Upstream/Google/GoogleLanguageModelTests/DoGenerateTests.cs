// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GoogleLanguageModelTests;

/// <summary>Port of <c>google-language-model.test.ts</c> &gt; <c>doGenerate</c> (the tests added for AUDIO response modalities and thought signatures on text).</summary>
[Collection("DownloadFetch")]
public sealed class DoGenerateTests
{
    private const string StopResponse =
        "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"test response\"}],\"role\":\"model\"},\"finishReason\":\"STOP\",\"index\":0}]}";

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate::should include the prompt block reason message in provider metadata",
        Commit = "a4de3a2148f0187dd8e2bc111c9b8ffb7cb4895e",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_the_prompt_block_reason_message_in_provider_metadata()
    {
        var handler = new SequencedHandler().Json(
            "{\"promptFeedback\":{\"blockReason\":\"PROHIBITED_CONTENT\",\"blockReasonMessage\":\"The prompt is blocked due to prohibited contents\"},\"usageMetadata\":{\"promptTokenCount\":9,\"totalTokenCount\":9}}"
        );
        var provider = GoogleProvider.Create(
            new GoogleOptions { ApiKey = "test-api-key" },
            handler
        );
        var result = await provider
            .LanguageModel("gemini-pro")
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);

        var feedback = result
            .ProviderMetadata!.Value.GetProperty("google")
            .GetProperty("promptFeedback");
        Assert.Equal(
            """{"blockReason":"PROHIBITED_CONTENT","blockReasonMessage":"The prompt is blocked due to prohibited contents"}""",
            feedback.GetRawText()
        );
    }

    [Theory]
    [InlineData("HARM_CATEGORY_IMAGE_HATE")]
    [InlineData("HARM_CATEGORY_IMAGE_DANGEROUS_CONTENT")]
    [InlineData("HARM_CATEGORY_IMAGE_HARASSMENT")]
    [InlineData("HARM_CATEGORY_IMAGE_SEXUALLY_EXPLICIT")]
    [InlineData("HARM_CATEGORY_JAILBREAK")]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate::should pass the %s safety category",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_the_category_safety_category(string category)
    {
        var handler = new SequencedHandler().Json(StopResponse);
        var provider = GoogleProvider.Create(
            new GoogleOptions { ApiKey = "test-api-key" },
            handler
        );
        var call = GoogleTestSupport.Hello();
        call.ProviderOptions = GoogleTestSupport.ProviderOptions(
            "{\"google\":{\"safetySettings\":[{\"category\":\""
                + category
                + "\",\"threshold\":\"BLOCK_ONLY_HIGH\"}]}}"
        );

        await provider.LanguageModel("gemini-pro").DoGenerateAsync(call, CancellationToken.None);

        GoogleTestSupport.JsonEqual(
            JsonNode.Parse(handler.Bodies[0])!["safetySettings"]!,
            "[{\"category\":\"" + category + "\",\"threshold\":\"BLOCK_ONLY_HIGH\"}]"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate::should use the custom code execution tool name for generated and streamed results",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_the_custom_code_execution_tool_name_for_generated_and_streamed_results()
    {
        const string response =
            """{"candidates":[{"content":{"parts":[{"executableCode":{"language":"PYTHON","code":"print('ok')\nprint(1/0)"}},{"codeExecutionResult":{"outcome":"OUTCOME_OK","output":"ok\n"}},{"codeExecutionResult":{"outcome":"OUTCOME_FAILED","output":"ZeroDivisionError: division by zero\n"}}],"role":"model"},"finishReason":"STOP"}]}""";
        var handler = new SequencedHandler().Json(response).Sse("data: " + response + "\n\n");
        var provider = GoogleProvider.Create(
            new GoogleOptions { ApiKey = "test-api-key", GenerateId = () => "test-id" },
            handler
        );
        var model = provider.LanguageModel("gemini-2.0-pro");
        var options = GoogleTestSupport.Hello();
        options.ProviderOptions = GoogleTestSupport.ProviderOptions(
            """{"google":{"providerTools":[{"id":"google.code_execution","name":"CodeExecutionTool","args":{}}]}}"""
        );

        var result = await model.DoGenerateAsync(options, CancellationToken.None);

        Assert.Single(handler.Bodies);
        Assert.Equal(3, result.Content.Count);
        var call = Assert.IsType<GoogleToolCall>(result.Content[0]);
        GoogleTestSupport.JsonEqual(
            GoogleTestSupport.Element(call.ArgumentsJson),
            """{"language":"PYTHON","code":"print('ok')\nprint(1/0)"}"""
        );
        Assert.True(call.ProviderExecuted);
        Assert.Equal("test-id", call.ToolCallId);
        Assert.Equal("CodeExecutionTool", call.ToolName);
        var ok = Assert.IsType<GeneratedToolResult>(result.Content[1]);
        Assert.Equal(("test-id", "CodeExecutionTool"), (ok.ToolCallId, ok.ToolName));
        GoogleTestSupport.JsonEqual(
            GoogleTestSupport.Element(ok.ResultJson),
            """{"outcome":"OUTCOME_OK","output":"ok\n"}"""
        );
        var failed = Assert.IsType<GeneratedToolResult>(result.Content[2]);
        Assert.Equal(("test-id", "CodeExecutionTool"), (failed.ToolCallId, failed.ToolName));
        GoogleTestSupport.JsonEqual(
            GoogleTestSupport.Element(failed.ResultJson),
            """{"outcome":"OUTCOME_FAILED","output":"ZeroDivisionError: division by zero\n"}"""
        );

        var streamed = await GoogleTestSupport.Collect(
            (await model.DoStreamAsync(options, CancellationToken.None)).Stream
        );
        Assert.Equal(2, handler.Bodies.Count);
        var streamCall = Assert.Single(streamed.OfType<ToolCallStreamPart>());
        GoogleTestSupport.JsonEqual(
            GoogleTestSupport.Element(streamCall.ArgumentsJson),
            """{"language":"PYTHON","code":"print('ok')\nprint(1/0)"}"""
        );
        Assert.Equal("CodeExecutionTool", streamCall.ToolName);
        Assert.Equal("test-id", streamCall.ToolCallId);
        var results = streamed.OfType<ToolResultStreamPart>().ToList();
        Assert.Equal(2, results.Count);
        Assert.All(results, r => Assert.Equal("CodeExecutionTool", r.ToolName));
        Assert.All(results, r => Assert.Equal("test-id", r.ToolCallId));
        Assert.Equal("OUTCOME_OK", results[0].Result.GetProperty("outcome").GetString());
        Assert.Equal("ok\n", results[0].Result.GetProperty("output").GetString());
        Assert.Equal("OUTCOME_FAILED", results[1].Result.GetProperty("outcome").GetString());
        Assert.Equal(
            "ZeroDivisionError: division by zero\n",
            results[1].Result.GetProperty("output").GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate::should pass thinkingLevel in provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_pass_thinkingLevel_in_provider_options()
    {
        AssertThinkingLevel("high");
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate::should pass thinkingLevel \"minimal\" in provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_pass_thinkingLevel_minimal_in_provider_options()
    {
        AssertThinkingLevel("minimal");
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate::should pass thinkingLevel \"medium\" in provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_pass_thinkingLevel_medium_in_provider_options()
    {
        AssertThinkingLevel("medium");
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate::should send videoMetadata on video file parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_videoMetadata_on_video_file_parts()
    {
        var handler = new RecordingHandler();
        var model = GoogleTestSupport.Client(handler).LanguageModel("gemini-2.5-flash");
        var file = new FileContentPart(
            "video/mp4",
            "https://www.youtube.com/watch?v=example",
            null,
            null
        )
        {
            ProviderOptions = GoogleTestSupport.ProviderOptions(
                """{"google":{"videoMetadata":{"startOffset":"0s","endOffset":"10.5s","fps":0.5}}}"""
            ),
        };

        await model.DoGenerateAsync(
            GoogleTestSupport.Prompt(new UserModelMessage(new UserContentPart[] { file })),
            CancellationToken.None
        );

        using var body = JsonDocument.Parse(handler.Body);
        GoogleTestSupport.JsonEqual(
            body.RootElement.GetProperty("contents"),
            """[{"role":"user","parts":[{"fileData":{"mimeType":"video/mp4","fileUri":"https://www.youtube.com/watch?v=example"},"videoMetadata":{"startOffset":"0s","endOffset":"10.5s","fps":0.5}}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate::should send mediaProcessing on video file parts",
        Coverage = UpstreamCoverage.Covered,
        Commit = "688b0f50a1a1de7a980adfb18247fff98949f0a2"
    )]
    public async Task Should_send_mediaProcessing_on_video_file_parts()
    {
        var handler = new RecordingHandler();
        var model = GoogleTestSupport.Client(handler).LanguageModel("gemini-2.5-flash");
        var file = new FileContentPart(
            "video/mp4",
            "https://www.youtube.com/watch?v=example",
            null,
            null
        )
        {
            ProviderOptions = GoogleTestSupport.ProviderOptions(
                """{"google":{"mediaProcessing":"AGENTIC"}}"""
            ),
        };

        await model.DoGenerateAsync(
            GoogleTestSupport.Prompt(new UserModelMessage(new UserContentPart[] { file })),
            CancellationToken.None
        );

        using var body = JsonDocument.Parse(handler.Body);
        GoogleTestSupport.JsonEqual(
            body.RootElement.GetProperty("contents"),
            """[{"role":"user","parts":[{"fileData":{"mimeType":"video/mp4","fileUri":"https://www.youtube.com/watch?v=example"},"mediaProcessing":"AGENTIC"}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate::should pass AUDIO responseModalities in provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_pass_AUDIO_responseModalities_in_provider_options()
    {
        var options = GoogleTestSupport.Hello();
        options.ProviderOptions = GoogleTestSupport.ProviderOptions(
            "{\"google\":{\"responseModalities\":[\"TEXT\",\"AUDIO\"]}}"
        );

        var prepared = GoogleRequest.Prepare("gemini-pro", "google.generative-ai", options, false);

        GoogleTestSupport.JsonEqual(
            prepared.Body["generationConfig"]!["responseModalities"],
            "[\"TEXT\",\"AUDIO\"]"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate::should include audio inlineData parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_include_audio_inlineData_parts()
    {
        var result = GoogleTestSupport.Parse(
            "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Here is audio:\"},{\"inlineData\":{\"mimeType\":\"audio/wav\",\"data\":\"YXVkaW9kYXRh\"}}],\"role\":\"model\"},\"finishReason\":\"STOP\",\"index\":0}]}"
        );

        Assert.Equal(2, result.Content.Count);
        Assert.Equal(
            "Here is audio:",
            Assert.IsAssignableFrom<GeneratedText>(result.Content[0]).Text
        );
        var file = Assert.IsAssignableFrom<GeneratedFile>(result.Content[1]);
        Assert.Equal("audio/wav", file.MediaType);
        Assert.Equal("audiodata", System.Text.Encoding.UTF8.GetString(file.Data));
    }

    [Fact]
    public void Should_throw_on_inlineData_that_is_not_valid_base64()
    {
        var ex = Assert.Throws<InvalidResponseDataException>(() =>
            GoogleTestSupport.Parse(
                "{\"candidates\":[{\"content\":{\"parts\":[{\"inlineData\":{\"mimeType\":\"audio/wav\",\"data\":\"audiodata\"}}],\"role\":\"model\"},\"finishReason\":\"STOP\",\"index\":0}]}"
            )
        );

        Assert.Contains("base64", ex.Message);
    }

    [Fact]
    public void Should_throw_on_inlineData_without_data()
    {
        Assert.Throws<InvalidResponseDataException>(() =>
            GoogleTestSupport.Parse(
                "{\"candidates\":[{\"content\":{\"parts\":[{\"inlineData\":{\"mimeType\":\"audio/wav\"}}],\"role\":\"model\"},\"finishReason\":\"STOP\",\"index\":0}]}"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate::should correctly parse thought signatures with reasoning parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_correctly_parse_thought_signatures_with_reasoning_parts()
    {
        var result = GoogleTestSupport.Parse(
            "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Visible text part 1. \",\"thoughtSignature\":\"sig1\"},{\"text\":\"This is a thought process.\",\"thought\":true,\"thoughtSignature\":\"sig2\"},{\"text\":\"Visible text part 2.\",\"thoughtSignature\":\"sig3\"}],\"role\":\"model\"},\"finishReason\":\"STOP\",\"index\":0}],\"usageMetadata\":{\"promptTokenCount\":10,\"candidatesTokenCount\":20,\"totalTokenCount\":30}}"
        );

        Assert.Equal(
            new[] { "text", "reasoning", "text" },
            result.Content.Select(part => part.Type).ToArray()
        );
        var first = Assert.IsAssignableFrom<GeneratedText>(result.Content[0]);
        Assert.Equal("Visible text part 1. ", first.Text);
        GoogleTestSupport.JsonEqual(
            first.ProviderMetadata!.Value,
            "{\"google\":{\"thoughtSignature\":\"sig1\"}}"
        );
        var reasoning = Assert.IsAssignableFrom<GeneratedReasoning>(result.Content[1]);
        Assert.Equal("This is a thought process.", reasoning.Text);
        GoogleTestSupport.JsonEqual(
            reasoning.ProviderMetadata!.Value,
            "{\"google\":{\"thoughtSignature\":\"sig2\"}}"
        );
        var last = Assert.IsAssignableFrom<GeneratedText>(result.Content[2]);
        Assert.Equal("Visible text part 2.", last.Text);
        GoogleTestSupport.JsonEqual(
            last.ProviderMetadata!.Value,
            "{\"google\":{\"thoughtSignature\":\"sig3\"}}"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate::"
            + "should send providerOptions.google.continuationToken as a top-level body field",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_providerOptions_google_continuationToken_as_a_top_level_body_field()
    {
        var handler = new SequencedHandler().Json(StopResponse);
        var options = GoogleTestSupport.Hello();
        options.MaxOutputTokens = 600;
        options.ProviderOptions = GoogleTestSupport.ProviderOptions(
            "{\"google\":{\"continuationToken\":\"token-1\"}}"
        );

        await ContinuationModel(handler).DoGenerateAsync(options, CancellationToken.None);

        var body = JsonNode.Parse(handler.Bodies[0])!;
        Assert.Equal("token-1", (string?)body["continuationToken"]);
        Assert.Equal(600, (int?)body["generationConfig"]!["maxOutputTokens"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate::"
            + "should omit continuationToken from the request body when not set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_omit_continuationToken_from_the_request_body_when_not_set()
    {
        var handler = new SequencedHandler().Json(StopResponse);

        await ContinuationModel(handler)
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);

        Assert.False(
            ((JsonObject)JsonNode.Parse(handler.Bodies[0])!).ContainsKey("continuationToken")
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate::"
            + "should expose the candidate continuationToken on a MAX_TOKENS response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_the_candidate_continuationToken_on_a_MAX_TOKENS_response()
    {
        var handler = new SequencedHandler().Json(
            "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Partial\"}],\"role\":\"model\"},\"finishReason\":\"MAX_TOKENS\",\"index\":0,\"continuationToken\":\"token-2\"}],\"usageMetadata\":{\"promptTokenCount\":1,\"candidatesTokenCount\":2,\"totalTokenCount\":3}}"
        );

        var result = await ContinuationModel(handler)
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);

        Assert.Equal(FinishReason.Length, result.FinishReason);
        Assert.Equal("MAX_TOKENS", result.RawFinishReason);
        Assert.Equal(
            "token-2",
            result
                .ProviderMetadata!.Value.GetProperty("google")
                .GetProperty("continuationToken")
                .GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate::"
            + "should not expose continuationToken in provider metadata when absent",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_expose_continuationToken_in_provider_metadata_when_absent()
    {
        var handler = new SequencedHandler().Json(StopResponse);

        var result = await ContinuationModel(handler)
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);

        Assert.False(
            result
                .ProviderMetadata!.Value.GetProperty("google")
                .TryGetProperty("continuationToken", out _)
        );
    }

    private static void AssertThinkingLevel(string level)
    {
        var options = GoogleTestSupport.Hello();
        options.ProviderOptions = GoogleTestSupport.ProviderOptions(
            "{\"google\":{\"thinkingConfig\":{\"thinkingLevel\":\"" + level + "\"}}}"
        );

        var prepared = GoogleRequest.Prepare("gemini-pro", "google.generative-ai", options, false);

        GoogleTestSupport.JsonEqual(
            prepared.Body["generationConfig"]!["thinkingConfig"],
            "{\"thinkingLevel\":\"" + level + "\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate::should preserve thought flag on file parts in providerMetadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_preserve_thought_flag_on_file_parts_in_providerMetadata()
    {
        var result = GoogleTestSupport.Parse(
            "{\"candidates\":[{\"content\":{\"parts\":[{\"inlineData\":{\"mimeType\":\"image/png\",\"data\":\"thoughtimagedata\"},\"thought\":true,\"thoughtSignature\":\"img_sig1\"},{\"inlineData\":{\"mimeType\":\"image/jpeg\",\"data\":\"regularimagedata\"}}],\"role\":\"model\"},\"finishReason\":\"STOP\",\"index\":0}],\"usageMetadata\":{\"promptTokenCount\":10,\"candidatesTokenCount\":20,\"totalTokenCount\":30}}"
        );

        Assert.Equal(
            new[] { "reasoning-file", "file" },
            result.Content.Select(part => part.Type).ToArray()
        );
        var reasoningFile = Assert.IsType<GeneratedReasoningFile>(result.Content[0]);
        Assert.Equal("image/png", reasoningFile.MediaType);
        Assert.Equal(Convert.FromBase64String("thoughtimagedata"), reasoningFile.Data);
        GoogleTestSupport.JsonEqual(
            reasoningFile.ProviderMetadata!.Value,
            "{\"google\":{\"thoughtSignature\":\"img_sig1\"}}"
        );
        var file = Assert.IsAssignableFrom<GeneratedFile>(result.Content[1]);
        Assert.Equal("image/jpeg", file.MediaType);
        Assert.Equal(Convert.FromBase64String("regularimagedata"), file.Data);
        Assert.Null(Assert.IsType<GoogleGeneratedFile>(file).ProviderMetadata);
    }

    private const string TestId = "packages/google/src/google-language-model.test.ts::doGenerate::";

    private const string SafetyRatings =
        """[{"category":"HARM_CATEGORY_SEXUALLY_EXPLICIT","probability":"NEGLIGIBLE"},{"category":"HARM_CATEGORY_HATE_SPEECH","probability":"NEGLIGIBLE"},{"category":"HARM_CATEGORY_HARASSMENT","probability":"NEGLIGIBLE"},{"category":"HARM_CATEGORY_DANGEROUS_CONTENT","probability":"NEGLIGIBLE"}]""";

    private static string JsonResponse(string content, string? groundingMetadata = null)
    {
        var grounding = groundingMetadata is null
            ? string.Empty
            : ",\"groundingMetadata\":" + groundingMetadata;
        return "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":"
            + JsonSerializer.Serialize(content)
            + "}],\"role\":\"model\"},\"finishReason\":\"STOP\",\"index\":0,\"safetyRatings\":"
            + SafetyRatings
            + grounding
            + "}],\"promptFeedback\":{\"safetyRatings\":"
            + SafetyRatings
            + "},\"usageMetadata\":{\"promptTokenCount\":1,\"candidatesTokenCount\":2,\"totalTokenCount\":3}}";
    }

    private static async Task<LanguageModelGenerateResult> GenerateAsync(
        string body,
        string modelId = "gemini-pro"
    )
    {
        var provider = GoogleProvider.Create(
            new GoogleOptions { ApiKey = "test-api-key", GenerateId = () => "test-id" },
            new SequencedHandler().Json(body)
        );
        return await provider
            .LanguageModel(modelId)
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);
    }

    private static void AssertUrlSource(GeneratedContent part, string url, string? title)
    {
        var source = Assert.IsType<GeneratedSource>(part);
        Assert.Equal(("test-id", url, title), (source.Id, source.Url, source.Title));
    }

    private static void AssertDocumentSource(
        GeneratedContent part,
        string filename,
        string mediaType,
        string title
    )
    {
        var source = Assert.IsType<GeneratedDocumentSource>(part);
        Assert.Equal(
            ("test-id", filename, mediaType, title),
            (source.Id, source.Filename, source.MediaType, source.Title)
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should extract sources from grounding metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_sources_from_grounding_metadata()
    {
        var result = await GenerateAsync(
            JsonResponse(
                "test response",
                """{"groundingChunks":[{"web":{"uri":"https://source.example.com","title":"Source Title"}}]}"""
            )
        );

        Assert.Equal(2, result.Content.Count);
        Assert.Equal("test response", Assert.IsType<GoogleText>(result.Content[0]).Text);
        AssertUrlSource(result.Content[1], "https://source.example.com", "Source Title");
    }

    [Fact]
    [UpstreamTest(
        TestId + "should extract sources from RAG retrievedContext chunks",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_sources_from_RAG_retrievedContext_chunks()
    {
        var result = await GenerateAsync(
            JsonResponse(
                "test response with RAG",
                """{"groundingChunks":[{"web":{"uri":"https://web.example.com","title":"Web Source"}},{"retrievedContext":{"uri":"gs://rag-corpus/document.pdf","title":"RAG Document","text":"Retrieved context..."}},{"retrievedContext":{"uri":"https://external-rag-source.com/page","title":"External RAG Source","text":"External retrieved context..."}}]}"""
            )
        );

        Assert.Equal(4, result.Content.Count);
        Assert.Equal("test response with RAG", Assert.IsType<GoogleText>(result.Content[0]).Text);
        AssertUrlSource(result.Content[1], "https://web.example.com", "Web Source");
        AssertDocumentSource(result.Content[2], "document.pdf", "application/pdf", "RAG Document");
        AssertUrlSource(
            result.Content[3],
            "https://external-rag-source.com/page",
            "External RAG Source"
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should extract sources from File Search retrievedContext (new format)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_sources_from_File_Search_retrievedContext_new_format()
    {
        var result = await GenerateAsync(
            JsonResponse(
                "test response with File Search",
                """{"groundingChunks":[{"retrievedContext":{"text":"Sample content for testing...","fileSearchStore":"fileSearchStores/test-store-xyz","title":"Test Document"}},{"retrievedContext":{"text":"Another document content...","fileSearchStore":"fileSearchStores/another-store-abc"}}]}"""
            )
        );

        Assert.Equal(3, result.Content.Count);
        Assert.Equal(
            "test response with File Search",
            Assert.IsType<GoogleText>(result.Content[0]).Text
        );
        AssertDocumentSource(
            result.Content[1],
            "test-store-xyz",
            "application/octet-stream",
            "Test Document"
        );
        AssertDocumentSource(
            result.Content[2],
            "another-store-abc",
            "application/octet-stream",
            "Unknown Document"
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should handle URL sources with undefined title correctly",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_URL_sources_with_undefined_title_correctly()
    {
        var result = await GenerateAsync(
            JsonResponse(
                "test response with URLs",
                """{"groundingChunks":[{"web":{"uri":"https://example.com/page1"}},{"retrievedContext":{"uri":"https://example.com/page2"}}]}"""
            )
        );

        Assert.Equal(3, result.Content.Count);
        Assert.Equal("test response with URLs", Assert.IsType<GoogleText>(result.Content[0]).Text);
        AssertUrlSource(result.Content[1], "https://example.com/page1", null);
        AssertUrlSource(result.Content[2], "https://example.com/page2", null);
    }

    [Fact]
    [UpstreamTest(
        TestId + "should extract sources from maps grounding metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_sources_from_maps_grounding_metadata()
    {
        var result = await GenerateAsync(
            JsonResponse(
                "test response with Maps",
                """{"groundingChunks":[{"maps":{"uri":"https://maps.google.com/maps?cid=12345","title":"Best Italian Restaurant","placeId":"ChIJ12345"}},{"maps":{"uri":"https://maps.google.com/maps?cid=67890"}}]}"""
            )
        );

        Assert.Equal(3, result.Content.Count);
        Assert.Equal("test response with Maps", Assert.IsType<GoogleText>(result.Content[0]).Text);
        AssertUrlSource(
            result.Content[1],
            "https://maps.google.com/maps?cid=12345",
            "Best Italian Restaurant"
        );
        AssertUrlSource(result.Content[2], "https://maps.google.com/maps?cid=67890", null);
    }

    [Fact]
    [UpstreamTest(
        TestId + "should extract sources from image grounding metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_sources_from_image_grounding_metadata()
    {
        var result = await GenerateAsync(
            JsonResponse(
                "test response with image search",
                """{"groundingChunks":[{"image":{"sourceUri":"https://example.com/article","imageUri":"https://example.com/image.jpg","title":"Image Result","domain":"example.com"}},{"image":{"sourceUri":"https://other.example.com/page","imageUri":"https://other.example.com/photo.png"}}]}"""
            )
        );

        Assert.Equal(3, result.Content.Count);
        Assert.Equal(
            "test response with image search",
            Assert.IsType<GoogleText>(result.Content[0]).Text
        );
        AssertUrlSource(result.Content[1], "https://example.com/article", "Image Result");
        AssertUrlSource(result.Content[2], "https://other.example.com/page", null);
    }

    [Fact]
    [UpstreamTest(
        TestId + "should handle mixed source types with correct title defaults",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_mixed_source_types_with_correct_title_defaults()
    {
        var result = await GenerateAsync(
            JsonResponse(
                "test response with mixed sources",
                """{"groundingChunks":[{"web":{"uri":"https://web.example.com"}},{"retrievedContext":{"uri":"https://external.example.com"}},{"retrievedContext":{"uri":"gs://bucket/document.pdf"}},{"retrievedContext":{"fileSearchStore":"fileSearchStores/store-123"}}]}"""
            )
        );

        Assert.Equal(5, result.Content.Count);
        Assert.Equal(
            "test response with mixed sources",
            Assert.IsType<GoogleText>(result.Content[0]).Text
        );
        AssertUrlSource(result.Content[1], "https://web.example.com", null);
        AssertUrlSource(result.Content[2], "https://external.example.com", null);
        AssertDocumentSource(
            result.Content[3],
            "document.pdf",
            "application/pdf",
            "Unknown Document"
        );
        AssertDocumentSource(
            result.Content[4],
            "store-123",
            "application/octet-stream",
            "Unknown Document"
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should expose safety ratings in provider metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_safety_ratings_in_provider_metadata()
    {
        var result = await GenerateAsync(
            """{"candidates":[{"content":{"parts":[{"text":"test response"}],"role":"model"},"finishReason":"STOP","index":0,"safetyRatings":[{"category":"HARM_CATEGORY_DANGEROUS_CONTENT","probability":"NEGLIGIBLE","probabilityScore":0.1,"severity":"LOW","severityScore":0.2,"blocked":false}]}],"promptFeedback":{"safetyRatings":"""
                + SafetyRatings
                + "}}"
        );

        GoogleTestSupport.JsonEqual(
            result.ProviderMetadata!.Value.GetProperty("google").GetProperty("safetyRatings"),
            """[{"blocked":false,"category":"HARM_CATEGORY_DANGEROUS_CONTENT","probability":"NEGLIGIBLE","probabilityScore":0.1,"severity":"LOW","severityScore":0.2}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should expose PromptFeedback in provider metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_PromptFeedback_in_provider_metadata()
    {
        var result = await GenerateAsync(
            """{"candidates":[{"content":{"parts":[{"text":"No"}],"role":"model"},"finishReason":"SAFETY","index":0,"safetyRatings":"""
                + SafetyRatings
                + """}],"promptFeedback":{"blockReason":"SAFETY","safetyRatings":"""
                + SafetyRatings
                + "}}"
        );

        GoogleTestSupport.JsonEqual(
            result.ProviderMetadata!.Value.GetProperty("google").GetProperty("promptFeedback"),
            """{"blockReason":"SAFETY","safetyRatings":""" + SafetyRatings + "}"
        );
    }

    [Fact]
    [UpstreamTest(TestId + "should pass response format", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_response_format()
    {
        var handler = new SequencedHandler().Json(JsonResponse("ok"));
        var provider = GoogleProvider.Create(
            new GoogleOptions { ApiKey = "test-api-key" },
            handler
        );
        var call = GoogleTestSupport.Hello();
        call.JsonResponse = true;
        call.JsonSchema = GoogleTestSupport.Element(
            """{"type":"object","properties":{"text":{"type":"string"}},"required":["text"]}"""
        );

        await provider.LanguageModel("gemini-pro").DoGenerateAsync(call, CancellationToken.None);

        GoogleTestSupport.JsonEqual(
            JsonNode.Parse(handler.Bodies[0]),
            """{"contents":[{"role":"user","parts":[{"text":"Hello"}]}],"generationConfig":{"responseJsonSchema":{"type":"object","properties":{"text":{"type":"string"}},"required":["text"]},"responseMimeType":"application/json"}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should preserve distinct toolResponse.id for parallel server-side tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_distinct_toolResponse_id_for_parallel_server_side_tool_calls()
    {
        static string Call(string id, string query, string signature) =>
            "{\"toolCall\":{\"toolType\":\"GOOGLE_SEARCH_WEB\",\"args\":{\"query\":\""
            + query
            + "\"},\"id\":\""
            + id
            + "\"},\"thoughtSignature\":\""
            + signature
            + "\"}";
        static string Response(string id, string title) =>
            "{\"toolResponse\":{\"toolType\":\"GOOGLE_SEARCH_WEB\",\"response\":{\"results\":[{\"title\":\""
            + title
            + "\"}]},\"id\":\""
            + id
            + "\"}}";
        var body =
            "{\"candidates\":[{\"content\":{\"parts\":["
            + string.Join(
                ",",
                Call("call-a1", "Tokyo population", "sig-a1"),
                Call("call-b1", "Lisbon population", "sig-b1"),
                Response("call-a1", "Tokyo"),
                Response("call-b1", "Lisbon"),
                Call("call-a2", "Reykjavik population", "sig-a2"),
                Call("call-b2", "Oslo population", "sig-b2"),
                Response("call-a2", "Reykjavik"),
                Response("call-b2", "Oslo")
            )
            + "],\"role\":\"model\"},\"finishReason\":\"STOP\"}],\"usageMetadata\":{\"promptTokenCount\":10,\"candidatesTokenCount\":20,\"totalTokenCount\":30}}";
        var handler = new SequencedHandler().Json(body);
        var provider = GoogleProvider.Create(
            new GoogleOptions { ApiKey = "test-api-key" },
            handler
        );
        var options = GoogleTestSupport.Hello();
        options.ProviderOptions = GoogleTestSupport.ProviderOptions(
            """{"google":{"providerTools":[{"id":"google.google_search","name":"google_search","args":{}}]}}"""
        );

        var result = await provider
            .LanguageModel("gemini-3-pro-preview")
            .DoGenerateAsync(options, CancellationToken.None);

        var expected = new[] { "call-a1", "call-b1", "call-a2", "call-b2" };
        Assert.Equal(
            expected,
            result.Content.OfType<GoogleToolCall>().Select(call => call.ToolCallId)
        );
        var results = result.Content.OfType<GeneratedToolResult>().ToList();
        Assert.Equal(expected, results.Select(r => r.ToolCallId));
        Assert.Equal(
            expected,
            results.Select(r =>
                r.ProviderMetadata!.Value.GetProperty("google")
                    .GetProperty("serverToolCallId")
                    .GetString()
            )
        );
    }

    private const string DoneResponse =
        """{"candidates":[{"content":{"parts":[{"text":"done"}],"role":"model"},"finishReason":"STOP","index":0}]}""";

    private static ILanguageModel VertexModel(
        SequencedHandler handler,
        string modelId,
        Vercel.AI.Util.DownloadFetch? fetch = null
    )
    {
        var provider = GoogleVertexProvider.Create(
            new VertexOptions
            {
                Project = "test-project",
                Region = "us-central1",
                GenerateAuthToken = _ => Task.FromResult("test-token"),
                GenerateId = () => "test-id",
                DownloadFetch = fetch,
                ToolResultDownloads = new ToolResultDownloads { MaxBytes = 7 * 1024 * 1024 },
            },
            handler
        );
        return provider.LanguageModel(modelId);
    }

    private static LanguageModelCallOptions ToolResult(
        string toolName,
        params UserContentPart[] content
    ) => GoogleTestSupport.Prompt(new ToolModelMessage("testCallId", toolName, content));

    [Fact]
    [UpstreamTest(
        TestId + "should forward supported Vertex tool result URLs as function response file data",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_forward_supported_Vertex_tool_result_URLs_as_function_response_file_data()
    {
        var handler = new SequencedHandler().Json(DoneResponse);
        var model = VertexModel(handler, "gemini-3.7-flash");

        await model.DoGenerateAsync(
            ToolResult(
                "viewFiles",
                new TextContentPart("hero.png activated"),
                new FileContentPart(
                    "image/png",
                    "gs://example-bucket/renditions/hero.png",
                    null,
                    null
                )
            ),
            CancellationToken.None
        );

        var contents = JsonNode.Parse(handler.Bodies[0])!["contents"]!;
        GoogleTestSupport.JsonEqual(
            contents[0],
            """{"role":"user","parts":[{"functionResponse":{"name":"viewFiles","response":{"name":"viewFiles","content":"hero.png activated"},"parts":[{"fileData":{"mimeType":"image/png","fileUri":"gs://example-bucket/renditions/hero.png"}}]}}]}"""
        );
    }

    [Theory]
    [InlineData("image/png")]
    [InlineData("image/jpeg")]
    [InlineData("image/webp")]
    [InlineData("application/pdf")]
    [InlineData("text/plain")]
    [UpstreamTest(
        TestId
            + "should forward supported Vertex %s tool result URLs as function response file data",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_forward_supported_Vertex_mediaType_tool_result_URLs_as_function_response_file_data(
        string mediaType
    )
    {
        var handler = new SequencedHandler().Json(DoneResponse);
        var model = VertexModel(handler, "gemini-3.7-flash");

        await model.DoGenerateAsync(
            ToolResult(
                "viewFiles",
                new FileContentPart(mediaType, "gs://example-bucket/result", null, null)
            ),
            CancellationToken.None
        );

        var parts = JsonNode.Parse(handler.Bodies[0])!["contents"]![0]!["parts"]![0]![
            "functionResponse"
        ]!["parts"]!;
        GoogleTestSupport.JsonEqual(
            parts,
            "[{\"fileData\":{\"mimeType\":\""
                + mediaType
                + "\",\"fileUri\":\"gs://example-bucket/result\"}}]"
        );
    }

    [Theory]
    [InlineData("video/mp4")]
    [InlineData("image/png-not-supported")]
    [InlineData("application/pdf-not-supported")]
    [UpstreamTest(
        TestId + "should not forward unsupported Vertex %s tool result URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_forward_unsupported_Vertex_mediaType_tool_result_URLs(
        string mediaType
    )
    {
        var handler = new SequencedHandler().Json(DoneResponse);
        var model = VertexModel(handler, "gemini-3.7-flash");

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            model.DoGenerateAsync(
                ToolResult(
                    "viewFiles",
                    new FileContentPart(mediaType, "gs://example-bucket/result", null, null)
                ),
                CancellationToken.None
            )
        );

        Assert.Contains("URL scheme must be http, https, or data, got gs:", error.Message);
        Assert.Empty(handler.Uris);
    }

    [Fact]
    [UpstreamTest(
        TestId + "should preserve Vertex tool result URL handling across workflow serialization",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_Vertex_tool_result_URL_handling_across_workflow_serialization()
    {
        const string toolResultFileUrl = "https://example.com/tool-result-image.jpg";
        var downloads = new List<string>();
        var previous = Vercel.AI.Util.Download.Fetch;
        Vercel.AI.Util.Download.Fetch = (url, request) =>
        {
            downloads.Add(url);
            return Task.FromResult(
                Vercel.AI.Util.DownloadResponse.Bytes(new byte[] { 0xff, 0xd8, 0xff }, "image/jpeg")
            );
        };
        try
        {
            var handler = new SequencedHandler().Json(DoneResponse);
            var provider = GoogleProvider.Create(
                new GoogleOptions { ApiKey = "test-api-key", GenerateId = () => "test-id" },
                handler
            );
            var originalModel = new GoogleLanguageModel(
                provider,
                "gemini-3.7-flash",
                new GoogleLanguageModelConfig(
                    "google.vertex.chat",
                    "https://generativelanguage.googleapis.com/v1beta",
                    _ =>
                        Task.FromResult<IReadOnlyDictionary<string, string?>>(
                            new Dictionary<string, string?> { ["x-goog-api-key"] = "test-api-key" }
                        )
                )
                {
                    DownloadToolResultFiles = new DownloadToolResultFilesConfig(
                        7 * 1024 * 1024,
                        supportsGoogleCloudStorageUrls: true
                    ),
                }
            );

            var serialized = originalModel.Serialize();

            var serializedDownloads = Assert.IsAssignableFrom<IDictionary<string, object?>>(
                serialized.Config["downloadToolResultFiles"]
            );
            Assert.Equal(2, serializedDownloads.Count);
            Assert.Equal(7L * 1024 * 1024, serializedDownloads["maxBytes"]);
            Assert.Equal(true, serializedDownloads["supportsGoogleCloudStorageUrls"]);

            var restoredModel = GoogleLanguageModel.Deserialize(
                serialized,
                new HttpClient(handler)
            );

            await restoredModel.DoGenerateAsync(
                ToolResult(
                    "viewFiles",
                    new FileContentPart("image/png", "gs://example-bucket/result.png", null, null),
                    new FileContentPart("image/jpeg", toolResultFileUrl, null, null)
                ),
                CancellationToken.None
            );

            Assert.Equal(new[] { toolResultFileUrl }, downloads);
            Assert.Single(handler.Uris);
            Assert.Equal(
                "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.7-flash:generateContent",
                handler.Uris[0]
            );
            var contents = JsonNode.Parse(handler.Bodies[0])!["contents"]!;
            var parts = contents[0]!["parts"]![0]!["functionResponse"]!["parts"]!;
            GoogleTestSupport.JsonEqual(
                parts,
                """[{"fileData":{"mimeType":"image/png","fileUri":"gs://example-bucket/result.png"}},{"inlineData":{"mimeType":"image/jpeg","data":"/9j/"}}]"""
            );
        }
        finally
        {
            Vercel.AI.Util.Download.Fetch = previous;
        }
    }

    [Fact]
    [UpstreamTest(
        TestId
            + "should send PDF tool result data as inlineData for Gemini 2.5 legacy tool results",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_PDF_tool_result_data_as_inlineData_for_Gemini_2_5_legacy_tool_results()
    {
        var handler = new SequencedHandler().Json(DoneResponse);
        var provider = GoogleProvider.Create(
            new GoogleOptions { ApiKey = "test-api-key" },
            handler
        );

        await provider
            .LanguageModel("gemini-2.5-flash-lite")
            .DoGenerateAsync(
                ToolResult(
                    "catalogSearch",
                    new TextContentPart("metadata"),
                    new FileContentPart(
                        "application/pdf",
                        null,
                        Convert.FromBase64String("JVBERi0xLjQK"),
                        null
                    )
                ),
                CancellationToken.None
            );

        var parts = JsonNode.Parse(handler.Bodies[0])!["contents"]![0]!["parts"]!;
        Assert.DoesNotContain(
            parts.AsArray().Select(part => part!["text"]?.GetValue<string>()),
            text => text != null && text.Contains("JVBERi0xLjQK")
        );
        GoogleTestSupport.JsonEqual(
            parts,
            """[{"functionResponse":{"id":"testCallId","name":"catalogSearch","response":{"name":"catalogSearch","content":"metadata"}}},{"inlineData":{"mimeType":"application/pdf","data":"JVBERi0xLjQK"}},{"text":"Tool executed successfully and returned this file as a response"}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should use newest request behavior for an unknown future Gemini model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_newest_request_behavior_for_an_unknown_future_Gemini_model()
    {
        var handler = new SequencedHandler().Json(DoneResponse);
        var provider = GoogleProvider.Create(
            new GoogleOptions { ApiKey = "test-api-key" },
            handler
        );
        var options = GoogleTestSupport.Prompt(
            new UserModelMessage("Create a weather chart."),
            new AssistantModelMessage(
                null,
                new[]
                {
                    new GeneratedToolCall(
                        "testCallId",
                        "createWeatherChart",
                        """{"location":"San Francisco"}"""
                    ),
                },
                null
            ),
            new ToolModelMessage(
                "testCallId",
                "createWeatherChart",
                new UserContentPart[]
                {
                    new TextContentPart("Weather chart"),
                    new FileContentPart(
                        "image/png",
                        null,
                        Convert.FromBase64String("iVBORw0KGgo="),
                        null
                    ),
                }
            )
        );
        options.Reasoning = "high";

        await provider
            .LanguageModel("gemini-99-pro-preview")
            .DoGenerateAsync(options, CancellationToken.None);

        var body = JsonNode.Parse(handler.Bodies[0])!;
        GoogleTestSupport.JsonEqual(
            body["generationConfig"]!["thinkingConfig"],
            """{"thinkingLevel":"high"}"""
        );
        var call = body["contents"]![1]!["parts"]![0]!;
        GoogleTestSupport.JsonEqual(
            call["functionCall"],
            """{"id":"testCallId","name":"createWeatherChart","args":{"location":"San Francisco"}}"""
        );
        Assert.Equal(
            "skip_thought_signature_validator",
            call["thoughtSignature"]!.GetValue<string>()
        );
        GoogleTestSupport.JsonEqual(
            body["contents"]![2]!["parts"],
            """[{"functionResponse":{"id":"testCallId","name":"createWeatherChart","response":{"name":"createWeatherChart","content":"Weather chart"},"parts":[{"inlineData":{"mimeType":"image/png","data":"iVBORw0KGgo="}}]}}]"""
        );
    }

    private static async Task<(
        LanguageModelGenerateResult Result,
        SequencedHandler Handler
    )> RunAsync(
        string body,
        LanguageModelCallOptions? options = null,
        string modelId = "gemini-pro",
        Action<SequencedHandler>? configure = null
    )
    {
        var handler = new SequencedHandler().Json(body);
        configure?.Invoke(handler);
        var result = await GoogleTestSupport
            .Model(handler, modelId)
            .DoGenerateAsync(options ?? GoogleTestSupport.Hello(), CancellationToken.None);
        return (result, handler);
    }

    private static LanguageModelCallOptions WithProviderOptions(string json)
    {
        var options = GoogleTestSupport.Hello();
        options.ProviderOptions = GoogleTestSupport.ProviderOptions(json);
        return options;
    }

    private static string Candidate(string parts, string finishReason = "STOP") =>
        "{\"candidates\":[{\"content\":{\"parts\":["
        + parts
        + "],\"role\":\"model\"},\"finishReason\":\""
        + finishReason
        + "\",\"index\":0}],\"usageMetadata\":{\"promptTokenCount\":10,\"candidatesTokenCount\":20,\"totalTokenCount\":30}}";

    private static LanguageModelCallOptions CodeExecution(params LanguageModelTool[] tools)
    {
        var options = WithProviderOptions(
            """{"google":{"providerTools":[{"id":"google.code_execution","name":"code_execution","args":{}}]}}"""
        );
        options.Tools = tools;
        return options;
    }

    [Theory]
    [InlineData("""{"toolUsePromptTokenCount":"65"}""")]
    [InlineData("""{"cacheTokensDetails":[{"modality":"TEXT","tokenCount":"4"}]}""")]
    [InlineData("""{"toolUsePromptTokensDetails":[{"modality":1,"tokenCount":65}]}""")]
    [UpstreamTest(
        TestId + "should reject invalid usage metadata values: %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_invalid_usage_metadata_values(string invalidUsage)
    {
        var usage = JsonNode.Parse(invalidUsage)!.AsObject();
        usage["promptTokenCount"] = 12;
        var body =
            """{"candidates":[{"content":{"parts":[{"text":"Blue."}],"role":"model"},"finishReason":"STOP"}],"usageMetadata":"""
            + usage.ToJsonString()
            + "}";

        await Assert.ThrowsAnyAsync<Exception>(() => RunAsync(body));
    }

    [Theory]
    [InlineData("flex")]
    [InlineData("priority")]
    [UpstreamTest(
        TestId
            + "should read serviceTier %s from the response header when absent from usageMetadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_read_serviceTier_from_the_response_header_when_absent_from_usageMetadata(
        string serviceTier
    )
    {
        var (result, _) = await RunAsync(JsonResponse("test response"), configure: handler =>
            handler.ResponseHeaders["x-gemini-service-tier"] = serviceTier
        );

        Assert.Equal(
            serviceTier,
            result
                .ProviderMetadata!.Value.GetProperty("google")
                .GetProperty("serviceTier")
                .GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should expose the raw response headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_the_raw_response_headers()
    {
        var fixture = GoogleTestSupport.Fixture("google-text");

        var (result, _) = await RunAsync(fixture, configure: handler =>
            handler.ResponseHeaders["test-header"] = "test-value"
        );

        Assert.Equal("test-value", result.ResponseHeaders["test-header"]);
        Assert.Equal(
            "application/json",
            result
                .ResponseHeaders.First(h => h.Key.ToLowerInvariant() == "content-type")
                .Value.Split(';')[0]
        );
        Assert.Equal(
            Encoding
                .UTF8.GetByteCount(fixture)
                .ToString(System.Globalization.CultureInfo.InvariantCulture),
            result.ResponseHeaders.First(h => h.Key.ToLowerInvariant() == "content-length").Value
        );
    }

    [Theory]
    [InlineData("Gemini Developer API", false)]
    [InlineData("Vertex AI", true)]
    [UpstreamTest(
        TestId + "should preserve local JSON Schema references in $name tool requests",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_local_JSON_Schema_references_in_name_tool_requests(
        string name,
        bool vertex
    )
    {
        const string schema =
            """{"type":"object","properties":{"locale":{"$ref":"#/$defs/Locale","description":"Locale for formatting"}},"required":["locale"],"additionalProperties":false,"$defs":{"Locale":{"type":"string","enum":["de","en"]}}}""";
        var handler = new SequencedHandler().Json(GoogleTestSupport.Fixture("google-text"));
        var model = vertex
            ? GoogleVertexProvider
                .Create(
                    new VertexOptions
                    {
                        ApiKey = "test-api-key",
                        UpstreamRoutes = true,
                        GenerateId = () => "test-id",
                    },
                    handler
                )
                .LanguageModel("gemini-pro")
            : GoogleTestSupport.Model(handler);
        var options = GoogleTestSupport.Hello();
        options.Tools = new[]
        {
            GoogleTestSupport.Function("format-date", schema, "Format a date"),
        };

        await model.DoGenerateAsync(options, CancellationToken.None);

        Assert.False(string.IsNullOrEmpty(name));
        GoogleTestSupport.JsonEqual(
            JsonNode.Parse(handler.Bodies[0])!["tools"]![0]!["functionDeclarations"]![0]![
                "parametersJsonSchema"
            ],
            schema
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should send recursive tool schemas as JSON Schema",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_recursive_tool_schemas_as_JSON_Schema()
    {
        const string schema =
            """{"type":"object","properties":{"condition":{"$ref":"#/$defs/Condition"}},"required":["condition"],"$defs":{"Condition":{"type":"object","properties":{"children":{"type":"array","items":{"$ref":"#/$defs/Condition"}}}}}}""";
        var options = GoogleTestSupport.Hello();
        options.Tools = new[]
        {
            GoogleTestSupport.Function("search", schema, "Search with a condition tree"),
        };

        var (_, handler) = await RunAsync(GoogleTestSupport.Fixture("google-text"), options);

        Assert.Single(handler.Bodies);
        GoogleTestSupport.JsonEqual(
            JsonNode.Parse(handler.Bodies[0])!["tools"]![0]!["functionDeclarations"]![0],
            "{\"name\":\"search\",\"description\":\"Search with a condition tree\",\"parametersJsonSchema\":"
                + schema
                + "}"
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should pass propertyOrdering in response schemas",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_propertyOrdering_in_response_schemas()
    {
        var options = GoogleTestSupport.Hello();
        options.JsonResponse = true;
        options.JsonSchema = GoogleTestSupport.Element(
            """{"type":"object","properties":{"zebra":{"type":"string","const":"striped"},"apple":{"type":"object","properties":{"yellow":{"type":"string"},"banana":{"type":"string"}},"propertyOrdering":["banana","yellow"]},"items":{"type":"array","items":{"type":"object","properties":{"tango":{"type":"string"},"alpha":{"type":"number"}},"propertyOrdering":["alpha","tango"]}}},"propertyOrdering":["apple","items","zebra"]}"""
        );

        var (_, handler) = await RunAsync(GoogleTestSupport.Fixture("google-text"), options);

        GoogleTestSupport.JsonEqual(
            JsonNode.Parse(handler.Bodies[0])!["generationConfig"]!["responseJsonSchema"],
            """{"type":"object","properties":{"zebra":{"type":"string","enum":["striped"]},"apple":{"type":"object","properties":{"yellow":{"type":"string"},"banana":{"type":"string"}},"propertyOrdering":["banana","yellow"]},"items":{"type":"array","items":{"type":"object","properties":{"tango":{"type":"string"},"alpha":{"type":"number"}},"propertyOrdering":["alpha","tango"]}}},"propertyOrdering":["apple","items","zebra"]}"""
        );
    }

    [Fact]
    [UpstreamTest(TestId + "should send request body", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_request_body()
    {
        var (_, handler) = await RunAsync(GoogleTestSupport.Fixture("google-text"));

        GoogleTestSupport.JsonEqual(
            JsonNode.Parse(handler.Bodies[0]),
            """{"contents":[{"role":"user","parts":[{"text":"Hello"}]}],"generationConfig":{}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should preserve File Search custom metadata in provider metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_File_Search_custom_metadata_in_provider_metadata()
    {
        const string grounding =
            """{"groundingChunks":[{"retrievedContext":{"title":"I, Claudius","text":"A historical novel about the Roman emperor Claudius.","fileSearchStore":"fileSearchStores/test-store","customMetadata":[{"key":"author","stringValue":"Robert Graves"},{"key":"year","numericValue":1934},{"key":"genres","stringListValue":{"values":["historical fiction","novel"]}},{"key":"page","numericValue":0},{"key":"description","stringValue":""},{"key":"tags","stringListValue":{"values":[]}}]}}]}""";

        var (result, _) = await RunAsync(JsonResponse("test response", grounding));

        GoogleTestSupport.JsonEqual(
            result.ProviderMetadata!.Value.GetProperty("google").GetProperty("groundingMetadata"),
            grounding
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should expose grounding metadata in provider metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_grounding_metadata_in_provider_metadata()
    {
        const string grounding =
            """{"webSearchQueries":["What's the weather in Chicago this weekend?"],"searchEntryPoint":{"renderedContent":"Sample rendered content for search results"},"groundingChunks":[{"web":{"uri":"https://example.com/weather","title":"Chicago Weather Forecast"}}],"groundingSupports":[{"segment":{"startIndex":0,"endIndex":65,"text":"Chicago weather changes rapidly, so layers let you adjust easily."},"groundingChunkIndices":[0],"confidenceScores":[0.99]}],"retrievalMetadata":{"webDynamicRetrievalScore":0.96879}}""";

        var (result, _) = await RunAsync(JsonResponse("test response", grounding));

        GoogleTestSupport.JsonEqual(
            result.ProviderMetadata!.Value.GetProperty("google").GetProperty("groundingMetadata"),
            grounding
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should handle code execution tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_code_execution_tool_calls()
    {
        var (result, handler) = await RunAsync(
            Candidate(
                """{"executableCode":{"language":"PYTHON","code":"print(1+1)"}},{"codeExecutionResult":{"outcome":"OUTCOME_OK","output":"2"}}"""
            ),
            CodeExecution(),
            "gemini-2.0-pro"
        );

        GoogleTestSupport.JsonEqual(
            JsonNode.Parse(handler.Bodies[0])!["tools"],
            """[{"codeExecution":{}}]"""
        );
        Assert.Equal(2, result.Content.Count);
        var call = Assert.IsType<GoogleToolCall>(result.Content[0]);
        GoogleTestSupport.JsonEqual(
            GoogleTestSupport.Element(call.ArgumentsJson),
            """{"language":"PYTHON","code":"print(1+1)"}"""
        );
        Assert.True(call.ProviderExecuted);
        Assert.Equal(("test-id", "code_execution"), (call.ToolCallId, call.ToolName));
        var toolResult = Assert.IsType<GeneratedToolResult>(result.Content[1]);
        Assert.Equal(("test-id", "code_execution"), (toolResult.ToolCallId, toolResult.ToolName));
        GoogleTestSupport.JsonEqual(
            GoogleTestSupport.Element(toolResult.ResultJson),
            """{"outcome":"OUTCOME_OK","output":"2"}"""
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should handle code execution result with missing output field",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_code_execution_result_with_missing_output_field()
    {
        var (result, _) = await RunAsync(
            Candidate(
                """{"executableCode":{"language":"PYTHON","code":"import PIL.Image\nimg = PIL.Image.open('input.png')\nimg.save('output.png')\n"}},{"codeExecutionResult":{"outcome":"OUTCOME_OK"}}"""
            ),
            CodeExecution(),
            "gemini-2.0-pro"
        );

        Assert.Equal(2, result.Content.Count);
        var call = Assert.IsType<GoogleToolCall>(result.Content[0]);
        GoogleTestSupport.JsonEqual(
            GoogleTestSupport.Element(call.ArgumentsJson),
            """{"language":"PYTHON","code":"import PIL.Image\nimg = PIL.Image.open('input.png')\nimg.save('output.png')\n"}"""
        );
        Assert.True(call.ProviderExecuted);
        Assert.Equal(("test-id", "code_execution"), (call.ToolCallId, call.ToolName));
        var toolResult = Assert.IsType<GeneratedToolResult>(result.Content[1]);
        Assert.Equal(("test-id", "code_execution"), (toolResult.ToolCallId, toolResult.ToolName));
        GoogleTestSupport.JsonEqual(
            GoogleTestSupport.Element(toolResult.ResultJson),
            """{"outcome":"OUTCOME_OK","output":""}"""
        );
    }

    [Fact]
    [UpstreamTest(
        TestId
            + "should return stop finish reason for code execution with text response (structured output scenario)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_stop_finish_reason_for_code_execution_with_text_response_structured_output_scenario()
    {
        var (result, _) = await RunAsync(
            Candidate(
                """{"executableCode":{"language":"PYTHON","code":"primes = [2, 3, 5, 7, 11]\nprint(sum(primes))"}},{"codeExecutionResult":{"outcome":"OUTCOME_OK","output":"28"}},{"text":"{\"answer\": 28, \"explanation\": \"Sum of first 5 primes\"}"}"""
            ),
            CodeExecution(),
            "gemini-2.0-pro"
        );

        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal("STOP", result.RawFinishReason);
        var text = result.Content.OfType<GeneratedText>().First();
        Assert.Equal("{\"answer\": 28, \"explanation\": \"Sum of first 5 primes\"}", text.Text);
    }

    [Fact]
    [UpstreamTest(
        TestId
            + "should return tool-calls finish reason when code execution is combined with function tools",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_tool_calls_finish_reason_when_code_execution_is_combined_with_function_tools()
    {
        var (result, _) = await RunAsync(
            Candidate(
                """{"executableCode":{"language":"PYTHON","code":"print(1+1)"}},{"codeExecutionResult":{"outcome":"OUTCOME_OK","output":"2"}},{"functionCall":{"name":"test-tool","args":{"value":"test"}}}"""
            ),
            CodeExecution(
                GoogleTestSupport.Function(
                    "test-tool",
                    """{"type":"object","properties":{"value":{"type":"string"}}}""",
                    null
                )
            ),
            "gemini-2.0-pro"
        );

        Assert.Equal(FinishReason.ToolCalls, result.FinishReason);
        Assert.Equal("STOP", result.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        TestId + "should return stop finish reason for server tool calls (provider-executed)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_stop_finish_reason_for_server_tool_calls_provider_executed()
    {
        var options = WithProviderOptions(
            """{"google":{"providerTools":[{"id":"google.google_search","name":"google_search","args":{}}]}}"""
        );

        var (result, _) = await RunAsync(
            Candidate(
                """{"toolCall":{"toolType":"GOOGLE_SEARCH_WEB","args":{},"id":"sc-1"}},{"toolResponse":{"toolType":"GOOGLE_SEARCH_WEB","response":{"results":[]},"id":"sc-1"}}"""
            ),
            options,
            "gemini-3-pro-preview"
        );

        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal("STOP", result.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        TestId + "should extract image file outputs",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_image_file_outputs()
    {
        var (result, _) = await RunAsync(
            Candidate(
                """{"text":"Here is an image:"},{"inlineData":{"mimeType":"image/jpeg","data":"YmFzZTY0ZW5jb2RlZGltYWdlZGF0YQ=="}},{"text":"And another image:"},{"inlineData":{"mimeType":"image/png","data":"YW5vdGhlcmJhc2U2NGVuY29kZWRpbWFnZWRhdGE="}}"""
            )
        );

        Assert.Equal(
            new[] { "text", "file", "text", "file" },
            result.Content.Select(part => part.Type).ToArray()
        );
        Assert.Equal(
            "Here is an image:",
            Assert.IsAssignableFrom<GeneratedText>(result.Content[0]).Text
        );
        var first = Assert.IsType<GoogleGeneratedFile>(result.Content[1]);
        Assert.Equal("image/jpeg", first.MediaType);
        Assert.Equal("base64encodedimagedata", Encoding.UTF8.GetString(first.Data));
        Assert.Null(first.ProviderMetadata);
        Assert.Equal(
            "And another image:",
            Assert.IsAssignableFrom<GeneratedText>(result.Content[2]).Text
        );
        var second = Assert.IsType<GoogleGeneratedFile>(result.Content[3]);
        Assert.Equal("image/png", second.MediaType);
        Assert.Equal("anotherbase64encodedimagedata", Encoding.UTF8.GetString(second.Data));
        Assert.Null(second.ProviderMetadata);
    }

    [Fact]
    [UpstreamTest(
        TestId + "should handle responses with only images and no text",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_responses_with_only_images_and_no_text()
    {
        var (result, _) = await RunAsync(
            Candidate(
                """{"inlineData":{"mimeType":"image/jpeg","data":"aW1hZ2VkYXRhMQ=="}},{"inlineData":{"mimeType":"image/png","data":"aW1hZ2VkYXRhMg=="}}"""
            )
        );

        Assert.Equal(2, result.Content.Count);
        var first = Assert.IsType<GoogleGeneratedFile>(result.Content[0]);
        Assert.Equal("image/jpeg", first.MediaType);
        Assert.Equal("imagedata1", Encoding.UTF8.GetString(first.Data));
        Assert.Null(first.ProviderMetadata);
        var second = Assert.IsType<GoogleGeneratedFile>(result.Content[1]);
        Assert.Equal("image/png", second.MediaType);
        Assert.Equal("imagedata2", Encoding.UTF8.GetString(second.Data));
        Assert.Null(second.ProviderMetadata);
    }

    [Fact]
    [UpstreamTest(
        TestId + "should pass responseModalities in provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_responseModalities_in_provider_options()
    {
        var (_, handler) = await RunAsync(
            GoogleTestSupport.Fixture("google-text"),
            WithProviderOptions("""{"google":{"responseModalities":["TEXT","IMAGE"]}}""")
        );

        GoogleTestSupport.JsonEqual(
            JsonNode.Parse(handler.Bodies[0])!["generationConfig"]!["responseModalities"],
            """["TEXT","IMAGE"]"""
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should pass mediaResolution in provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_mediaResolution_in_provider_options()
    {
        var (_, handler) = await RunAsync(
            GoogleTestSupport.Fixture("google-text"),
            WithProviderOptions("""{"google":{"mediaResolution":"MEDIA_RESOLUTION_LOW"}}""")
        );

        Assert.Equal(
            "MEDIA_RESOLUTION_LOW",
            JsonNode.Parse(handler.Bodies[0])!["generationConfig"]![
                "mediaResolution"
            ]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should pass imageConfig.aspectRatio in provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_imageConfig_aspectRatio_in_provider_options()
    {
        await AssertImageConfigAsync("""{"aspectRatio":"16:9"}""");
    }

    [Fact]
    [UpstreamTest(
        TestId + "should pass imageConfig.imageSize in provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_imageConfig_imageSize_in_provider_options()
    {
        await AssertImageConfigAsync("""{"imageSize":"4K"}""");
    }

    [Fact]
    [UpstreamTest(
        TestId + "should pass imageConfig.background, imageConfig.task and an 8K imageSize",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a0e23c477efa60cc50f1c9e6fff1d92ea58b0b2d"
    )]
    public async Task Should_pass_imageConfig_background_imageConfig_task_and_an_8K_imageSize()
    {
        const string imageConfig =
            """{"imageSize":"8K","background":"TRANSPARENT","task":"UPSCALE"}""";
        var (result, handler) = await RunAsync(
            GoogleTestSupport.Fixture("google-text"),
            WithProviderOptions("{\"google\":{\"imageConfig\":" + imageConfig + "}}")
        );

        GoogleTestSupport.JsonEqual(
            JsonNode.Parse(handler.Bodies[0])!["generationConfig"]!["imageConfig"],
            imageConfig
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        TestId + "should pass imageConfig with both aspectRatio and imageSize",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_imageConfig_with_both_aspectRatio_and_imageSize()
    {
        await AssertImageConfigAsync("""{"aspectRatio":"16:9","imageSize":"2K"}""");
    }

    private static async Task AssertImageConfigAsync(string imageConfig)
    {
        var (_, handler) = await RunAsync(
            GoogleTestSupport.Fixture("google-text"),
            WithProviderOptions("{\"google\":{\"imageConfig\":" + imageConfig + "}}")
        );

        GoogleTestSupport.JsonEqual(
            JsonNode.Parse(handler.Bodies[0])!["generationConfig"]!["imageConfig"],
            imageConfig
        );
    }

    [Fact]
    [UpstreamTest(
        TestId
            + "should pass imageConfig.personGeneration, imageConfig.prominentPeople and imageConfig.imageOutputOptions on Vertex",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_imageConfig_personGeneration_prominentPeople_and_imageOutputOptions_on_Vertex()
    {
        const string imageConfig =
            """{"aspectRatio":"16:9","personGeneration":"ALLOW_ADULT","prominentPeople":"BLOCK_PROMINENT_PEOPLE","imageOutputOptions":{"mimeType":"image/jpeg","compressionQuality":75}}""";
        var handler = new SequencedHandler().Json(GoogleTestSupport.Fixture("google-text"));
        var model = GoogleVertexProvider
            .Create(new VertexOptions { ApiKey = "test-api-key", UpstreamRoutes = true }, handler)
            .LanguageModel("gemini-pro");

        var result = await model.DoGenerateAsync(
            WithProviderOptions("{\"google\":{\"imageConfig\":" + imageConfig + "}}"),
            CancellationToken.None
        );

        GoogleTestSupport.JsonEqual(
            JsonNode.Parse(handler.Bodies[0])!["generationConfig"]!["imageConfig"],
            imageConfig
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        TestId + "should warn and drop Vertex-only imageConfig fields on the Gemini API",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_warn_and_drop_Vertex_only_imageConfig_fields_on_the_Gemini_API()
    {
        var (result, handler) = await RunAsync(
            GoogleTestSupport.Fixture("google-text"),
            WithProviderOptions(
                """{"google":{"imageConfig":{"aspectRatio":"16:9","prominentPeople":"BLOCK_PROMINENT_PEOPLE"}}}"""
            )
        );

        GoogleTestSupport.JsonEqual(
            JsonNode.Parse(handler.Bodies[0])!["generationConfig"]!["imageConfig"],
            """{"aspectRatio":"16:9"}"""
        );
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("other", warning.Type);
        Assert.Equal(
            "'imageConfig.prominentPeople' is a Vertex AI option and is ignored with the current Google provider (google.generative-ai).",
            warning.Message
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should pass retrievalConfig in provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_retrievalConfig_in_provider_options()
    {
        var (_, handler) = await RunAsync(
            GoogleTestSupport.Fixture("google-text"),
            WithProviderOptions(
                """{"google":{"providerTools":[{"id":"google.google_maps","name":"google_maps","args":{}}],"retrievalConfig":{"latLng":{"latitude":34.090199,"longitude":-117.881081}}}}"""
            ),
            "gemini-2.0-flash-exp"
        );

        var body = JsonNode.Parse(handler.Bodies[0])!;
        GoogleTestSupport.JsonEqual(body["tools"], """[{"googleMaps":{}}]""");
        GoogleTestSupport.JsonEqual(
            body["toolConfig"]!["retrievalConfig"],
            """{"latLng":{"latitude":34.090199,"longitude":-117.881081}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should include non-image inlineData parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_non_image_inlineData_parts()
    {
        var (result, _) = await RunAsync(
            Candidate(
                """{"text":"Here is content:"},{"inlineData":{"mimeType":"image/jpeg","data":"dmFsaWRpbWFnZWRhdGE="}},{"inlineData":{"mimeType":"application/pdf","data":"cGRmZGF0YQ=="}}"""
            )
        );

        Assert.Equal(3, result.Content.Count);
        Assert.Equal(
            "Here is content:",
            Assert.IsAssignableFrom<GeneratedText>(result.Content[0]).Text
        );
        var image = Assert.IsType<GoogleGeneratedFile>(result.Content[1]);
        Assert.Equal("image/jpeg", image.MediaType);
        Assert.Equal("validimagedata", Encoding.UTF8.GetString(image.Data));
        Assert.Null(image.ProviderMetadata);
        var pdf = Assert.IsType<GoogleGeneratedFile>(result.Content[2]);
        Assert.Equal("application/pdf", pdf.MediaType);
        Assert.Equal("pdfdata", Encoding.UTF8.GetString(pdf.Data));
        Assert.Null(pdf.ProviderMetadata);
    }

    [Fact]
    [UpstreamTest(
        TestId + "should correctly parse and separate reasoning parts from text output",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_correctly_parse_and_separate_reasoning_parts_from_text_output()
    {
        var (result, _) = await RunAsync(
            Candidate(
                """{"text":"Visible text part 1. "},{"text":"This is a thought process.","thought":true},{"text":"Visible text part 2."},{"text":"Another internal thought.","thought":true}"""
            )
        );

        Assert.Equal(
            new[] { "text", "reasoning", "text", "reasoning" },
            result.Content.Select(part => part.Type).ToArray()
        );
        Assert.Equal(
            new[]
            {
                "Visible text part 1. ",
                "This is a thought process.",
                "Visible text part 2.",
                "Another internal thought.",
            },
            result.Content.Select(part =>
                part is GeneratedReasoning reasoning ? reasoning.Text : ((GeneratedText)part).Text
            )
        );
        Assert.All(result.Content, part => Assert.Null(MetadataOf(part)));
    }

    private static JsonElement? MetadataOf(GeneratedContent part) =>
        part switch
        {
            GeneratedReasoning reasoning => reasoning.ProviderMetadata,
            GeneratedText text => text.ProviderMetadata,
            _ => null,
        };

    [Fact]
    [UpstreamTest(
        TestId + "should correctly parse thought signatures with function calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_correctly_parse_thought_signatures_with_function_calls()
    {
        var (result, _) = await RunAsync(
            Candidate(
                """{"functionCall":{"name":"test-tool","args":{"value":"test"}},"thoughtSignature":"func_sig1"}"""
            )
        );

        var call = Assert.IsAssignableFrom<GeneratedToolCall>(Assert.Single(result.Content));
        Assert.Equal(("test-id", "test-tool"), (call.ToolCallId, call.ToolName));
        GoogleTestSupport.JsonEqual(
            GoogleTestSupport.Element(call.ArgumentsJson),
            """{"value":"test"}"""
        );
        GoogleTestSupport.JsonEqual(
            call.ProviderMetadata!.Value,
            """{"google":{"thoughtSignature":"func_sig1"}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should support includeThoughts with google generative ai provider",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_support_includeThoughts_with_google_generative_ai_provider()
    {
        const string body =
            """{"candidates":[{"content":{"parts":[{"text":"let me think about this problem","thought":true,"thoughtSignature":"reasoning_sig"},{"text":"the answer is 42"}],"role":"model"},"finishReason":"STOP"}],"usageMetadata":{"promptTokenCount":10,"candidatesTokenCount":15,"totalTokenCount":25,"thoughtsTokenCount":8}}""";

        var (result, _) = await RunAsync(
            body,
            WithProviderOptions(
                """{"google":{"thinkingConfig":{"includeThoughts":true,"thinkingBudget":1024}}}"""
            )
        );

        Assert.Equal(2, result.Content.Count);
        var reasoning = Assert.IsAssignableFrom<GeneratedReasoning>(result.Content[0]);
        Assert.Equal("let me think about this problem", reasoning.Text);
        GoogleTestSupport.JsonEqual(
            reasoning.ProviderMetadata!.Value,
            """{"google":{"thoughtSignature":"reasoning_sig"}}"""
        );
        var text = Assert.IsAssignableFrom<GeneratedText>(result.Content[1]);
        Assert.Equal("the answer is 42", text.Text);
        Assert.Null(text.ProviderMetadata);
        var usage = result.Usage;
        Assert.Equal(10, usage.InputTokens);
        Assert.Equal(10, usage.NoCacheInputTokens);
        Assert.Equal(0, usage.CacheReadTokens);
        Assert.Null(usage.CacheWriteTokens);
        Assert.Equal(23, usage.OutputTokens);
        Assert.Equal(15, usage.TextTokens);
        Assert.Equal(8, usage.ReasoningTokens);
        GoogleTestSupport.JsonEqual(
            usage.Raw!.Value,
            """{"promptTokenCount":10,"candidatesTokenCount":15,"totalTokenCount":25,"thoughtsTokenCount":8}"""
        );
    }

    private static ILanguageModel ContinuationModel(SequencedHandler handler)
    {
        var provider = GoogleProvider.Create(
            new GoogleOptions { ApiKey = "test-api-key" },
            handler
        );
        return provider.LanguageModel("gemini-pro");
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate::should pass headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_headers()
    {
        var handler = new SequencedHandler().Json(GoogleTestSupport.Fixture("google-text"));
        var options = new GoogleOptions { ApiKey = "test-api-key" };
        options.Headers["Custom-Provider-Header"] = "provider-header-value";
        var provider = GoogleProvider.Create(options, handler);

        var call = GoogleTestSupport.Hello();
        call.Headers = new Dictionary<string, string?>
        {
            ["Custom-Request-Header"] = "request-header-value",
        };
        await provider.LanguageModel("gemini-pro").DoGenerateAsync(call, CancellationToken.None);

        // The complete header set, like upstream's inline snapshot (the User-Agent value is checked separately
        // below). The test handler records request headers only, so the content headers upstream lists are not part
        // of the set.
        var headers = handler.RequestHeaders[0];
        Assert.Equal(
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "custom-provider-header",
                "custom-request-header",
                "x-goog-api-key",
                "user-agent",
            },
            new HashSet<string>(headers.Keys, StringComparer.OrdinalIgnoreCase)
        );
        Assert.Equal("provider-header-value", headers["custom-provider-header"]);
        Assert.Equal("request-header-value", headers["custom-request-header"]);
        Assert.Equal("test-api-key", headers["x-goog-api-key"]);
        Assert.Contains("ai-sdk-google/" + AiSdkVersion.Version, headers["user-agent"]);
    }
}
