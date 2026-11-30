// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GoogleLanguageModelTests;

/// <summary>Port of <c>google-language-model.test.ts</c> &gt; <c>doGenerate</c> (the tests added for AUDIO response modalities and thought signatures on text).</summary>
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
        var ok = Assert.IsType<GoogleToolResult>(result.Content[1]);
        Assert.Equal(
            ("test-id", "CodeExecutionTool", "OUTCOME_OK", "ok\n"),
            (ok.ToolCallId, ok.ToolName, ok.Outcome, ok.Output)
        );
        var failed = Assert.IsType<GoogleToolResult>(result.Content[2]);
        Assert.Equal(
            (
                "test-id",
                "CodeExecutionTool",
                "OUTCOME_FAILED",
                "ZeroDivisionError: division by zero\n"
            ),
            (failed.ToolCallId, failed.ToolName, failed.Outcome, failed.Output)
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

    private static ILanguageModel ContinuationModel(SequencedHandler handler)
    {
        var provider = GoogleProvider.Create(
            new GoogleOptions { ApiKey = "test-api-key" },
            handler
        );
        return provider.LanguageModel("gemini-pro");
    }
}
