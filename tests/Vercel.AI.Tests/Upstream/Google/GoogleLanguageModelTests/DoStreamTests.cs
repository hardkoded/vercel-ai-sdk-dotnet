// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GoogleLanguageModelTests;

/// <summary>Port of <c>google-language-model.test.ts</c> &gt; <c>doStream</c> (the tests added for AUDIO response modalities and thought signatures on text).</summary>
public sealed class DoStreamTests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doStream::should send videoMetadata on video file parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_videoMetadata_on_video_file_parts()
    {
        var handler = new RecordingHandler
        {
            MediaType = "text/event-stream",
            ResponseText =
                "data: {\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"done\"}]},\"finishReason\":\"STOP\"}]}\n\n",
        };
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

        await GoogleTestSupport.Collect(
            await model.DoStreamAsync(
                GoogleTestSupport.Prompt(new UserModelMessage(new UserContentPart[] { file })),
                CancellationToken.None
            )
        );

        using var body = JsonDocument.Parse(handler.Body);
        GoogleTestSupport.JsonEqual(
            body.RootElement.GetProperty("contents"),
            """[{"role":"user","parts":[{"fileData":{"mimeType":"video/mp4","fileUri":"https://www.youtube.com/watch?v=example"},"videoMetadata":{"startOffset":"0s","endOffset":"10.5s","fps":0.5}}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doStream::should send mediaProcessing on video file parts",
        Coverage = UpstreamCoverage.Covered,
        Commit = "688b0f50a1a1de7a980adfb18247fff98949f0a2"
    )]
    public async Task Should_send_mediaProcessing_on_video_file_parts()
    {
        var handler = new RecordingHandler
        {
            MediaType = "text/event-stream",
            ResponseText =
                "data: {\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"done\"}]},\"finishReason\":\"STOP\"}]}\n\n",
        };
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

        await GoogleTestSupport.Collect(
            await model.DoStreamAsync(
                GoogleTestSupport.Prompt(new UserModelMessage(new UserContentPart[] { file })),
                CancellationToken.None
            )
        );

        using var body = JsonDocument.Parse(handler.Body);
        GoogleTestSupport.JsonEqual(
            body.RootElement.GetProperty("contents"),
            """[{"role":"user","parts":[{"fileData":{"mimeType":"video/mp4","fileUri":"https://www.youtube.com/watch?v=example"},"mediaProcessing":"AGENTIC"}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doStream::should only pass valid provider options with AUDIO responseModalities",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_only_pass_valid_provider_options_with_AUDIO_responseModalities()
    {
        var options = GoogleTestSupport.Hello();
        options.ProviderOptions = GoogleTestSupport.ProviderOptions(
            "{\"google\":{\"foo\":\"bar\",\"responseModalities\":[\"TEXT\",\"AUDIO\"]}}"
        );

        var prepared = GoogleRequest.Prepare("gemini-pro", "google.generative-ai", options, true);

        GoogleTestSupport.JsonEqual(
            prepared.Body["contents"]!,
            "[{\"role\":\"user\",\"parts\":[{\"text\":\"Hello\"}]}]"
        );
        GoogleTestSupport.JsonEqual(
            prepared.Body["generationConfig"]!,
            "{\"responseModalities\":[\"TEXT\",\"AUDIO\"]}"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doStream::should stream thought signatures with reasoning and text parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_thought_signatures_with_reasoning_and_text_parts()
    {
        var safetyRatings =
            "[{\"category\":\"HARM_CATEGORY_SEXUALLY_EXPLICIT\",\"probability\":\"NEGLIGIBLE\"},{\"category\":\"HARM_CATEGORY_HATE_SPEECH\",\"probability\":\"NEGLIGIBLE\"},{\"category\":\"HARM_CATEGORY_HARASSMENT\",\"probability\":\"NEGLIGIBLE\"},{\"category\":\"HARM_CATEGORY_DANGEROUS_CONTENT\",\"probability\":\"NEGLIGIBLE\"}]";
        var handler = new RecordingHandler
        {
            MediaType = "text/event-stream",
            ResponseText =
                "data: {\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"I need to think about this.\",\"thought\":true,\"thoughtSignature\":\"reasoning_sig1\"}],\"role\":\"model\"},\"index\":0}]}\n\n"
                + "data: {\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Here is the answer.\",\"thoughtSignature\":\"text_sig1\"}],\"role\":\"model\"},\"index\":0,\"finishReason\":\"STOP\",\"safetyRatings\":"
                + safetyRatings
                + "}]}\n\n",
        };
        var model = GoogleTestSupport.Client(handler).LanguageModel("gemini-pro");

        var parts = await GoogleTestSupport.Collect(
            await model.DoStreamAsync(GoogleTestSupport.Hello(), CancellationToken.None)
        );

        Assert.Equal(
            new[]
            {
                "stream-start",
                "reasoning-start",
                "reasoning-delta",
                "reasoning-end",
                "text-start",
                "text-delta",
                "text-end",
                "finish",
            },
            parts.Select(part => part.Type).ToArray()
        );
        Assert.Empty(Assert.IsType<StreamStartStreamPart>(parts[0]).Warnings);
        var reasoningStart = Assert.IsType<ReasoningStartStreamPart>(parts[1]);
        var reasoningId = reasoningStart.Id;
        Assert.Equal("0", reasoningId);
        GoogleTestSupport.JsonEqual(
            reasoningStart.ProviderMetadata!.Value,
            "{\"google\":{\"thoughtSignature\":\"reasoning_sig1\"}}"
        );
        var reasoningDelta = Assert.IsType<ReasoningDeltaStreamPart>(parts[2]);
        Assert.Equal(reasoningId, reasoningDelta.Id);
        Assert.Equal("I need to think about this.", reasoningDelta.Delta);
        GoogleTestSupport.JsonEqual(
            reasoningDelta.ProviderMetadata!.Value,
            "{\"google\":{\"thoughtSignature\":\"reasoning_sig1\"}}"
        );
        var reasoningEnd = Assert.IsType<ReasoningEndStreamPart>(parts[3]);
        Assert.Equal(reasoningId, reasoningEnd.Id);
        Assert.Null(reasoningEnd.ProviderMetadata);
        var textStart = Assert.IsType<TextStartStreamPart>(parts[4]);
        var textId = textStart.Id;
        Assert.Equal("1", textId);
        GoogleTestSupport.JsonEqual(
            textStart.ProviderMetadata!.Value,
            "{\"google\":{\"thoughtSignature\":\"text_sig1\"}}"
        );
        var textDelta = Assert.IsType<TextDeltaStreamPart>(parts[5]);
        Assert.Equal(textId, textDelta.Id);
        Assert.Equal("Here is the answer.", textDelta.Delta);
        GoogleTestSupport.JsonEqual(
            textDelta.ProviderMetadata!.Value,
            "{\"google\":{\"thoughtSignature\":\"text_sig1\"}}"
        );
        var textEnd = Assert.IsType<TextEndStreamPart>(parts[6]);
        Assert.Equal(textId, textEnd.Id);
        Assert.Null(textEnd.ProviderMetadata);
        var finish = Assert.IsType<FinishStreamPart>(parts[7]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal("STOP", finish.RawFinishReason);
        Assert.Null(finish.Usage.InputTokens);
        Assert.Null(finish.Usage.OutputTokens);
        Assert.Null(finish.Usage.TotalTokens);
        Assert.Null(finish.Usage.ReasoningTokens);
        Assert.Null(finish.Usage.CacheReadTokens);
        Assert.Null(finish.Usage.CacheWriteTokens);
        Assert.Null(finish.Usage.NoCacheInputTokens);
        Assert.Null(finish.Usage.TextTokens);
        Assert.Null(finish.Usage.Raw);
        GoogleTestSupport.JsonEqual(
            finish.ProviderMetadata!.Value,
            "{\"google\":{\"promptFeedback\":null,\"groundingMetadata\":null,\"urlContextMetadata\":null,\"safetyRatings\":"
                + safetyRatings
                + ",\"usageMetadata\":null,\"finishMessage\":null,\"serviceTier\":null}}"
        );
    }

    private const string Prefix = "packages/google/src/google-language-model.test.ts::doStream::";

    private const string ContinuationChunk =
        "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Hello\"}]},\"finishReason\":\"CONTINUATION\",\"continuationToken\":\"token-1\"}]}";

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doStream::"
            + "should expose the continuationToken from the final chunk on finish",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_the_continuationToken_from_the_final_chunk_on_finish()
    {
        var handler = new SequencedHandler().Sse(
            Sse(
                "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Partial\"}],\"role\":\"model\"},\"index\":0}]}"
            )
                + Sse(
                    "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"\"}],\"role\":\"model\"},\"finishReason\":\"MAX_TOKENS\",\"index\":0,\"continuationToken\":\"token-3\"}],\"usageMetadata\":{\"promptTokenCount\":10,\"candidatesTokenCount\":300,\"totalTokenCount\":310}}"
                )
        );
        var options = GoogleTestSupport.Hello();
        options.ProviderOptions = GoogleTestSupport.ProviderOptions(
            "{\"google\":{\"continuationToken\":\"token-prev\"}}"
        );

        var events = await Stream(handler, options);

        var finish = events.OfType<FinishStreamPart>().First();
        Assert.Equal(FinishReason.Length, finish.FinishReason);
        Assert.Equal("MAX_TOKENS", finish.RawFinishReason);
        Assert.Equal(
            "token-3",
            finish
                .ProviderMetadata!.Value.GetProperty("google")
                .GetProperty("continuationToken")
                .GetString()
        );
        Assert.Equal(
            "token-prev",
            (string?)JsonNode.Parse(handler.Bodies[0])!["continuationToken"]
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doStream::"
            + "should not expose continuationToken on finish when absent",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_expose_continuationToken_on_finish_when_absent()
    {
        var handler = new SequencedHandler().Sse(
            Sse(
                "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Hello\"}],\"role\":\"model\"},\"finishReason\":\"STOP\",\"index\":0}]}"
            )
        );

        var events = await Stream(handler, GoogleTestSupport.Hello());

        var finish = events.OfType<FinishStreamPart>().First();
        Assert.False(
            finish
                .ProviderMetadata!.Value.GetProperty("google")
                .TryGetProperty("continuationToken", out _)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doStream::"
            + "should continue the stream automatically on CONTINUATION",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_continue_the_stream_automatically_on_CONTINUATION()
    {
        var handler = new SequencedHandler()
            .Sse(
                Sse(
                    "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Hello\"}],\"role\":\"model\"},\"index\":0}]}"
                )
                    + Sse(
                        "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"\"}],\"role\":\"model\"},\"index\":0,\"continuationToken\":\"checkpoint-1\"}]}"
                    )
                    + Sse(
                        "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"\"}],\"role\":\"model\"},\"finishReason\":\"CONTINUATION\",\"index\":0,\"continuationToken\":\"token-1\"}],\"usageMetadata\":{\"promptTokenCount\":10,\"candidatesTokenCount\":5,\"thoughtsTokenCount\":20,\"totalTokenCount\":35}}"
                    )
            )
            .Sse(
                Sse(
                    "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\", world\"}],\"role\":\"model\"},\"finishReason\":\"STOP\",\"index\":0}],\"usageMetadata\":{\"promptTokenCount\":35,\"candidatesTokenCount\":7,\"totalTokenCount\":42}}"
                )
            );
        var options = GoogleTestSupport.Hello();
        options.MaxOutputTokens = 100_000;

        var events = await Stream(handler, options);

        Assert.Equal(2, handler.Bodies.Count);
        var expected = (JsonObject)JsonNode.Parse(handler.Bodies[0])!;
        expected["continuationToken"] = "token-1";
        Assert.True(JsonNode.DeepEquals(expected, JsonNode.Parse(handler.Bodies[1])));

        Assert.Equal(
            new[] { "Hello", ", world" },
            events.OfType<TextDeltaStreamPart>().Select(part => part.Delta).ToArray()
        );
        Assert.Single(events.OfType<TextStartStreamPart>());

        var finish = events.OfType<FinishStreamPart>().First();
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal("STOP", finish.RawFinishReason);
        Assert.Equal(45, finish.Usage.InputTokens);
        Assert.Equal(32, finish.Usage.OutputTokens);
        var google = finish.ProviderMetadata!.Value.GetProperty("google");
        Assert.Equal(10, google.GetProperty("initialPromptTokenCount").GetInt32());
        Assert.False(google.TryGetProperty("continuationToken", out _));
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doStream::"
            + "should not expose checkpoint tokens or initialPromptTokenCount on a stream that finishes in one request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_expose_checkpoint_tokens_or_initialPromptTokenCount_on_a_stream_that_finishes_in_one_request()
    {
        var handler = new SequencedHandler().Sse(
            Sse(
                "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Hello\"}],\"role\":\"model\"},\"index\":0,\"continuationToken\":\"checkpoint-1\"}]}"
            )
                + Sse(
                    "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\", world\"}],\"role\":\"model\"},\"finishReason\":\"STOP\",\"index\":0}],\"usageMetadata\":{\"promptTokenCount\":10,\"candidatesTokenCount\":40000,\"totalTokenCount\":40010}}"
                )
        );

        var events = await Stream(handler, GoogleTestSupport.Hello());

        var google = events
            .OfType<FinishStreamPart>()
            .First()
            .ProviderMetadata!.Value.GetProperty("google");
        Assert.False(google.TryGetProperty("continuationToken", out _));
        Assert.False(google.TryGetProperty("initialPromptTokenCount", out _));
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doStream::"
            + "should finish with the last continuation token when continuing the stream fails",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_finish_with_the_last_continuation_token_when_continuing_the_stream_fails()
    {
        var handler = new SequencedHandler()
            .Sse(
                Sse(
                    "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Hello\"}],\"role\":\"model\"},\"finishReason\":\"CONTINUATION\",\"index\":0,\"continuationToken\":\"token-1\"}]}"
                )
            )
            .Json(
                "{\"error\":{\"code\":400,\"message\":\"Invalid continuation token\",\"status\":\"INVALID_ARGUMENT\"}}",
                HttpStatusCode.BadRequest
            );

        var events = await Stream(handler, GoogleTestSupport.Hello());

        Assert.Contains(events, part => part is ErrorStreamPart);
        var finish = events.OfType<FinishStreamPart>().First();
        Assert.Equal(FinishReason.Length, finish.FinishReason);
        Assert.Equal("CONTINUATION", finish.RawFinishReason);
        Assert.Equal(
            "token-1",
            finish
                .ProviderMetadata!.Value.GetProperty("google")
                .GetProperty("continuationToken")
                .GetString()
        );
    }

    private static string Sse(string json)
    {
        return "data: " + json + "\n\n";
    }

    private static async Task<List<LanguageModelStreamPart>> Stream(
        SequencedHandler handler,
        LanguageModelCallOptions options
    )
    {
        var provider = GoogleProvider.Create(
            new GoogleOptions { ApiKey = "test-api-key" },
            handler
        );
        return await GoogleTestSupport.Collect(
            await provider
                .LanguageModel("gemini-pro")
                .DoStreamAsync(options, CancellationToken.None)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include the streamed prompt block reason message in provider metadata",
        Commit = "a4de3a2148f0187dd8e2bc111c9b8ffb7cb4895e",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_the_streamed_prompt_block_reason_message_in_provider_metadata()
    {
        var handler = new SequencedHandler().Sse(
            Sse(
                "{\"promptFeedback\":{\"blockReason\":\"PROHIBITED_CONTENT\",\"blockReasonMessage\":\"The prompt is blocked due to prohibited contents\"},\"usageMetadata\":{\"promptTokenCount\":9,\"totalTokenCount\":9}}"
            )
        );

        var parts = await Stream(handler, GoogleTestSupport.Hello());

        var finish = parts.OfType<FinishStreamPart>().First();
        var feedback = finish
            .ProviderMetadata!.Value.GetProperty("google")
            .GetProperty("promptFeedback");
        Assert.Equal(
            """{"blockReason":"PROHIBITED_CONTENT","blockReasonMessage":"The prompt is blocked due to prohibited contents"}""",
            feedback.GetRawText()
        );
    }

    [Theory]
    [InlineData("")]
    [InlineData("BLOCK_REASON_UNSPECIFIED")]
    [InlineData("BLOCKED_REASON_UNSPECIFIED")]
    [UpstreamTest(
        Prefix + "should not classify the default prompt block reason %j as a content filter",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_classify_the_default_prompt_block_reason_as_a_content_filter(
        string blockReason
    )
    {
        var handler = new SequencedHandler().Sse(
            Sse(
                "{\"candidates\":[],\"promptFeedback\":{\"blockReason\":"
                    + JsonSerializer.Serialize(blockReason)
                    + "},\"usageMetadata\":{\"promptTokenCount\":9,\"totalTokenCount\":9}}"
            )
        );

        var parts = await Stream(handler, GoogleTestSupport.Hello());

        var finish = parts.OfType<FinishStreamPart>().First();
        Assert.Equal(FinishReason.Interrupted, finish.FinishReason);
        Assert.Null(finish.RawFinishReason);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        Prefix + "preserves grounding per streamed request (terminal grounding: %s)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_grounding_per_streamed_request(bool terminalGrounding)
    {
        var first = (JsonObject)
            JsonNode.Parse(
                File.ReadAllText(
                    Path.Combine(
                        AppContext.BaseDirectory,
                        "Fixtures",
                        "google-continuation-grounding-1.json"
                    )
                )
            )!;
        var last = (JsonObject)
            JsonNode.Parse(
                File.ReadAllText(
                    Path.Combine(
                        AppContext.BaseDirectory,
                        "Fixtures",
                        "google-continuation-grounding-2.json"
                    )
                )
            )!;
        var firstGrounding = first["candidates"]![0]!["groundingMetadata"]!.DeepClone();
        if (terminalGrounding)
        {
            last["candidates"]![0]!["groundingMetadata"] = firstGrounding.DeepClone();
        }

        var handler = new SequencedHandler()
            .Sse(Sse(first.ToJsonString()))
            .Sse(Sse(last.ToJsonString()));
        var options = GoogleTestSupport.Hello();
        options.MaxOutputTokens = 33_280;

        var parts = await Stream(handler, options);
        var finish = parts.OfType<FinishStreamPart>().First();

        Assert.Equal(2, handler.Bodies.Count);
        var expected = new JsonArray(
            firstGrounding.DeepClone(),
            last["candidates"]![0]!["groundingMetadata"]?.DeepClone()
        );
        Assert.True(
            JsonNode.DeepEquals(
                expected,
                JsonNode.Parse(
                    finish
                        .ProviderMetadata!.Value.GetProperty("google")
                        .GetProperty("groundingMetadataPerRequest")
                        .GetRawText()
                )
            )
        );
        Assert.Equal(33_246, finish.Usage.InputTokens);
        Assert.Equal(33_306, finish.Usage.OutputTokens);
    }

    [Theory]
    [InlineData(null, FinishReason.Interrupted)]
    [InlineData("STOP", FinishReason.Stop)]
    [InlineData("MAX_TOKENS", FinishReason.Length)]
    [InlineData("SAFETY", FinishReason.ContentFilter)]
    [InlineData("unknown_reason", FinishReason.Other)]
    [UpstreamTest(
        Prefix + "maps a stream ending with finishReason %j to %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Maps_a_stream_ending_with_finishReason(string? raw, FinishReason unified)
    {
        var candidate = new JsonObject
        {
            ["content"] = new JsonObject
            {
                ["role"] = "model",
                ["parts"] = new JsonArray(new JsonObject { ["text"] = "Partial answer" }),
            },
            ["index"] = 0,
        };
        if (raw != null)
        {
            candidate["finishReason"] = raw;
        }

        var handler = new SequencedHandler().Sse(
            Sse(new JsonObject { ["candidates"] = new JsonArray(candidate) }.ToJsonString())
        );

        var parts = await Stream(handler, GoogleTestSupport.Hello());

        Assert.Contains(parts.OfType<TextDeltaStreamPart>(), part =>
            part.Delta == "Partial answer"
        );
        Assert.Empty(parts.OfType<ErrorStreamPart>());
        var finish = Assert.Single(parts.OfType<FinishStreamPart>());
        Assert.Equal(unified, finish.FinishReason);
        Assert.Equal(raw, finish.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "reports interruption when an automatically continued stream ends without a finish reason",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reports_interruption_when_an_automatically_continued_stream_ends_without_a_finish_reason()
    {
        var handler = new SequencedHandler()
            .Sse(Sse(ContinuationChunk))
            .Sse(Sse("{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\", partial\"}]}}]}"));

        var parts = await Stream(handler, GoogleTestSupport.Hello());

        Assert.Equal(2, handler.Bodies.Count);
        Assert.Equal(
            new[] { "Hello", ", partial" },
            parts.OfType<TextDeltaStreamPart>().Select(part => part.Delta).ToArray()
        );
        Assert.Empty(parts.OfType<ErrorStreamPart>());
        var finish = Assert.Single(parts.OfType<FinishStreamPart>());
        Assert.Equal(FinishReason.Interrupted, finish.FinishReason);
        Assert.Null(finish.RawFinishReason);
    }

    [Theory]
    [InlineData("empty")]
    [InlineData("partial")]
    [InlineData("complete")]
    [InlineData("request-error")]
    [UpstreamTest(
        Prefix + "tracks a %s continuation in stream order under backpressure",
        Coverage = UpstreamCoverage.Partial,
        Note = "The stream is pull-based, so the first response's CONTINUATION chunk is never buffered ahead of the new response and the test does not wait for the second request before reading."
    )]
    public async Task Tracks_a_continuation_in_stream_order_under_backpressure(string ending)
    {
        var firstChunk =
            "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Hello\"}]},\"finishReason\":\"CONTINUATION\",\"continuationToken\":\"token-1\"}],\"usageMetadata\":{\"promptTokenCount\":10,\"candidatesTokenCount\":5}}";
        var continuedChunks = new List<string>();
        if (ending is "partial" or "complete")
        {
            var finishReason = ending == "complete" ? ",\"finishReason\":\"STOP\"" : string.Empty;
            continuedChunks.Add(
                "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\", world\"}]}"
                    + finishReason
                    + "}],\"usageMetadata\":{\"promptTokenCount\":20,\"candidatesTokenCount\":2}}"
            );
        }

        var handler = new SequencedHandler().Sse(Sse(firstChunk));
        if (ending == "request-error")
        {
            handler.Json(
                "{\"error\":{\"code\":400,\"message\":\"Invalid continuation token\"}}",
                HttpStatusCode.BadRequest
            );
        }
        else
        {
            handler.Sse(string.Concat(continuedChunks.Select(Sse)));
        }

        var options = GoogleTestSupport.Hello();
        options.IncludeRawChunks = true;
        var parts = await Stream(handler, options);

        Assert.Equal(2, handler.Bodies.Count);
        Assert.Equal(
            continuedChunks.Count > 0 ? new[] { "Hello", ", world" } : new[] { "Hello" },
            parts.OfType<TextDeltaStreamPart>().Select(part => part.Delta).ToArray()
        );
        Assert.Equal(ending == "request-error" ? 1 : 0, parts.OfType<ErrorStreamPart>().Count());
        var raw = parts
            .OfType<RawStreamPart>()
            .Select(part => JsonNode.Parse(part.RawJson))
            .ToList();
        var expectedRaw = new[] { firstChunk }
            .Concat(continuedChunks)
            .Select(chunk => JsonNode.Parse(chunk))
            .ToList();
        Assert.Equal(expectedRaw.Count, raw.Count);
        for (var index = 0; index < raw.Count; index++)
        {
            Assert.True(JsonNode.DeepEquals(expectedRaw[index], raw[index]));
        }

        var finish = parts.OfType<FinishStreamPart>().First();
        var (expectedReason, expectedRawReason) = ending switch
        {
            "complete" => (FinishReason.Stop, "STOP"),
            "request-error" => (FinishReason.Length, "CONTINUATION"),
            _ => (FinishReason.Interrupted, (string?)null),
        };
        Assert.Equal(expectedReason, finish.FinishReason);
        Assert.Equal(expectedRawReason, finish.RawFinishReason);
        Assert.Equal(continuedChunks.Count > 0 ? 30 : 10, finish.Usage.InputTokens);
        Assert.Equal(continuedChunks.Count > 0 ? 7 : 5, finish.Usage.OutputTokens);
        if (ending == "request-error")
        {
            Assert.Equal(
                "token-1",
                finish
                    .ProviderMetadata!.Value.GetProperty("google")
                    .GetProperty("continuationToken")
                    .GetString()
            );
        }
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doStream::should stream file parts with thought flag in providerMetadata",
        Coverage = UpstreamCoverage.Covered
    )]
    // Upstream passes "thoughtimg" and "regularimg" through as opaque strings. The port decodes base64, so the data is valid base64 here.
    public async Task Should_stream_file_parts_with_thought_flag_in_providerMetadata()
    {
        var handler = new RecordingHandler
        {
            MediaType = "text/event-stream",
            ResponseText =
                "data: {\"candidates\":[{\"content\":{\"parts\":[{\"inlineData\":{\"data\":\"thoughtimage\",\"mimeType\":\"image/png\"},\"thought\":true,\"thoughtSignature\":\"stream_sig\"},{\"inlineData\":{\"data\":\"regularimage\",\"mimeType\":\"image/jpeg\"}}],\"role\":\"model\"},\"finishReason\":\"STOP\",\"index\":0}],\"usageMetadata\":{\"promptTokenCount\":10,\"candidatesTokenCount\":20,\"totalTokenCount\":30}}\n\n",
        };
        var model = GoogleTestSupport.Client(handler).LanguageModel("gemini-pro");

        var parts = await GoogleTestSupport.Collect(
            await model.DoStreamAsync(GoogleTestSupport.Hello(), CancellationToken.None)
        );

        var fileParts = parts.Where(part => part.Type is "file" or "reasoning-file").ToArray();
        Assert.Equal(new[] { "reasoning-file", "file" }, fileParts.Select(p => p.Type).ToArray());
        var reasoningFile = Assert.IsType<ReasoningFileStreamPart>(fileParts[0]);
        Assert.Equal("image/png", reasoningFile.MediaType);
        Assert.Equal(Convert.FromBase64String("thoughtimage"), reasoningFile.Data);
        GoogleTestSupport.JsonEqual(
            reasoningFile.ProviderMetadata!.Value,
            "{\"google\":{\"thoughtSignature\":\"stream_sig\"}}"
        );
        var file = Assert.IsType<FileStreamPart>(fileParts[1]);
        Assert.Equal("image/jpeg", file.MediaType);
        Assert.Equal(Convert.FromBase64String("regularimage"), file.Data);
        Assert.Null(file.ProviderMetadata);
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doStream::should preserve distinct toolResponse.id when streaming parallel server-side tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_distinct_toolResponse_id_when_streaming_parallel_server_side_tool_calls()
    {
        static string Chunk(string parts) =>
            "data: {\"candidates\":[{\"content\":{\"parts\":[" + parts + "]}}]}\n\n";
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
        var handler = new RecordingHandler
        {
            MediaType = "text/event-stream",
            ResponseText =
                Chunk(
                    Call("sc-a1", "Tokyo population", "sig-a1")
                        + ","
                        + Call("sc-b1", "Lisbon population", "sig-b1")
                )
                + Chunk(Response("sc-a1", "Tokyo") + "," + Response("sc-b1", "Lisbon"))
                + "data: {\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Done.\"}]},\"finishReason\":\"STOP\"}],\"usageMetadata\":{\"promptTokenCount\":10,\"candidatesTokenCount\":20,\"totalTokenCount\":30}}\n\n",
        };
        var model = GoogleTestSupport.Client(handler).LanguageModel("gemini-3-pro-preview");
        var options = GoogleTestSupport.Hello();
        options.ProviderOptions = GoogleTestSupport.ProviderOptions(
            """{"google":{"providerTools":[{"id":"google.google_search","name":"google_search","args":{}}]}}"""
        );

        var events = await GoogleTestSupport.Collect(
            (await model.DoStreamAsync(options, CancellationToken.None)).Stream
        );

        var expected = new[] { "sc-a1", "sc-b1" };
        Assert.Equal(expected, events.OfType<ToolCallStreamPart>().Select(call => call.ToolCallId));
        var results = events.OfType<ToolResultStreamPart>().ToList();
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

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve File Search custom metadata in provider metadata on finish",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_File_Search_custom_metadata_in_provider_metadata_on_finish()
    {
        var handler = DoStreamSupport.PrepareStreamResponse(
            ["test"],
            groundingMetadata: DoStreamSupport.FileSearchGroundingMetadata
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        GoogleTestSupport.JsonEqual(
            DoStreamSupport.FinishMetadata(events, "groundingMetadata"),
            DoStreamSupport.FileSearchGroundingMetadata
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose grounding metadata in provider metadata on finish",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_grounding_metadata_in_provider_metadata_on_finish()
    {
        const string grounding = """
            {"webSearchQueries":["What's the weather in Chicago this weekend?"],"searchEntryPoint":{"renderedContent":"Sample rendered content for search results"},"groundingChunks":[{"web":{"uri":"https://example.com/weather","title":"Chicago Weather Forecast"}}],"groundingSupports":[{"segment":{"startIndex":0,"endIndex":65,"text":"Chicago weather changes rapidly, so layers let you adjust easily."},"groundingChunkIndices":[0],"confidenceScores":[0.99]}],"retrievalMetadata":{"webDynamicRetrievalScore":0.96879}}
            """;
        var handler = DoStreamSupport.PrepareStreamResponse(["test"], groundingMetadata: grounding);

        var events = await DoStreamSupport.StreamAsync(handler);

        GoogleTestSupport.JsonEqual(
            DoStreamSupport.FinishMetadata(events, "groundingMetadata"),
            grounding
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve grounding metadata when it arrives before the finishReason chunk",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_grounding_metadata_when_it_arrives_before_the_finishReason_chunk()
    {
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{"parts":[{"text":"hello"}],"role":"model"},"index":0,"groundingMetadata":{"webSearchQueries":["super bowl 2026 halftime show"],"groundingChunks":[{"web":{"uri":"https://example.com/superbowl","title":"Super Bowl 2026"}}]}}]}""",
            """{"candidates":[{"content":{"parts":[{"text":" world"}],"role":"model"},"finishReason":"STOP","index":0}],"usageMetadata":{"promptTokenCount":38,"candidatesTokenCount":1335,"totalTokenCount":1890}}"""
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        GoogleTestSupport.JsonEqual(
            DoStreamSupport.FinishMetadata(events, "groundingMetadata"),
            """{"webSearchQueries":["super bowl 2026 halftime show"],"groundingChunks":[{"web":{"uri":"https://example.com/superbowl","title":"Super Bowl 2026"}}]}"""
        );
        Assert.Single(events.OfType<SourceStreamPart>());
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should preserve url context metadata when it arrives before the finishReason chunk",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_url_context_metadata_when_it_arrives_before_the_finishReason_chunk()
    {
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{"parts":[{"text":"hello"}],"role":"model"},"index":0,"urlContextMetadata":{"urlMetadata":[{"retrievedUrl":"https://example.com/page","urlRetrievalStatus":"URL_RETRIEVAL_STATUS_SUCCESS"}]}}]}""",
            """{"candidates":[{"content":{"parts":[{"text":" world"}],"role":"model"},"finishReason":"STOP","index":0}],"usageMetadata":{"promptTokenCount":10,"candidatesTokenCount":5,"totalTokenCount":15}}"""
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        GoogleTestSupport.JsonEqual(
            DoStreamSupport.FinishMetadata(events, "urlContextMetadata"),
            """{"urlMetadata":[{"retrievedUrl":"https://example.com/page","urlRetrievalStatus":"URL_RETRIEVAL_STATUS_SUCCESS"}]}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose url context metadata in provider metadata on finish",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_url_context_metadata_in_provider_metadata_on_finish()
    {
        const string urlContext =
            """{"urlMetadata":[{"retrievedUrl":"https://example.com/weather","urlRetrievalStatus":"URL_RETRIEVAL_STATUS_SUCCESS"}]}""";
        var handler = DoStreamSupport.PrepareStreamResponse(
            ["test"],
            urlContextMetadata: urlContext
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        GoogleTestSupport.JsonEqual(
            DoStreamSupport.FinishMetadata(events, "urlContextMetadata"),
            urlContext
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose url context metadata when urlRetrievalStatus is omitted",
        Coverage = UpstreamCoverage.Covered,
        Commit = "36df944722a5b86cdc866b724e9560d63fa736c3"
    )]
    public async Task Should_expose_url_context_metadata_when_urlRetrievalStatus_is_omitted()
    {
        const string urlContext =
            """{"urlMetadata":[{"retrievedUrl":"https://example.com/weather"}]}""";
        var handler = DoStreamSupport.PrepareStreamResponse(
            ["test"],
            urlContextMetadata: urlContext
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        GoogleTestSupport.JsonEqual(
            DoStreamSupport.FinishMetadata(events, "urlContextMetadata"),
            urlContext
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose safety ratings in provider metadata on finish",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_safety_ratings_in_provider_metadata_on_finish()
    {
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{"parts":[{"text":"test"}],"role":"model"},"finishReason":"STOP","index":0,"safetyRatings":[{"category":"HARM_CATEGORY_DANGEROUS_CONTENT","probability":"NEGLIGIBLE","probabilityScore":0.1,"severity":"LOW","severityScore":0.2,"blocked":false}]}]}"""
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        GoogleTestSupport.JsonEqual(
            DoStreamSupport.FinishMetadata(events, "safetyRatings"),
            """[{"blocked":false,"category":"HARM_CATEGORY_DANGEROUS_CONTENT","probability":"NEGLIGIBLE","probabilityScore":0.1,"severity":"LOW","severityScore":0.2}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose PromptFeedback in provider metadata on finish",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_PromptFeedback_in_provider_metadata_on_finish()
    {
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{"parts":[{"text":"No"}],"role":"model"},"finishReason":"PROHIBITED_CONTENT","index":0}],"promptFeedback":{"blockReason":"PROHIBITED_CONTENT","safetyRatings":[{"category":"HARM_CATEGORY_SEXUALLY_EXPLICIT","probability":"NEGLIGIBLE"},{"category":"HARM_CATEGORY_HATE_SPEECH","probability":"NEGLIGIBLE"},{"category":"HARM_CATEGORY_HARASSMENT","probability":"NEGLIGIBLE"},{"category":"HARM_CATEGORY_DANGEROUS_CONTENT","probability":"NEGLIGIBLE"}]}}"""
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        GoogleTestSupport.JsonEqual(
            DoStreamSupport.FinishMetadata(events, "promptFeedback"),
            """{"blockReason":"PROHIBITED_CONTENT","safetyRatings":[{"category":"HARM_CATEGORY_SEXUALLY_EXPLICIT","probability":"NEGLIGIBLE"},{"category":"HARM_CATEGORY_HATE_SPEECH","probability":"NEGLIGIBLE"},{"category":"HARM_CATEGORY_HARASSMENT","probability":"NEGLIGIBLE"},{"category":"HARM_CATEGORY_DANGEROUS_CONTENT","probability":"NEGLIGIBLE"}]}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should surface streamed prompt-level blocks without candidates",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_surface_streamed_prompt_level_blocks_without_candidates()
    {
        var handler = DoStreamSupport.Chunks(
            """{"promptFeedback":{"blockReason":"PROHIBITED_CONTENT"},"usageMetadata":{"promptTokenCount":9,"totalTokenCount":9,"serviceTier":"standard"},"responseId":"blocked-response-id"}"""
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        Assert.Contains(events.OfType<ResponseMetadataStreamPart>(), part =>
            part.Id == "blocked-response-id"
        );
        var finish = DoStreamSupport.Finish(events);
        Assert.Equal(FinishReason.ContentFilter, finish.FinishReason);
        Assert.Equal("PROHIBITED_CONTENT", finish.RawFinishReason);
        GoogleTestSupport.JsonEqual(
            finish.ProviderMetadata!.Value,
            """{"google":{"promptFeedback":{"blockReason":"PROHIBITED_CONTENT"},"groundingMetadata":null,"urlContextMetadata":null,"safetyRatings":null,"usageMetadata":{"promptTokenCount":9,"totalTokenCount":9,"serviceTier":"standard"},"finishMessage":null,"serviceTier":"standard"}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve prompt feedback and trailing usage from separate chunks",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_prompt_feedback_and_trailing_usage_from_separate_chunks()
    {
        const string promptFeedback =
            """{"blockReason":"BLOCK_REASON_UNSPECIFIED","safetyRatings":[]}""";
        const string usageMetadata =
            """{"promptTokenCount":10,"candidatesTokenCount":3,"totalTokenCount":13}""";
        var handler = DoStreamSupport.Chunks(
            "{\"promptFeedback\":" + promptFeedback + "}",
            """{"candidates":[{"content":{"role":"model","parts":[{"text":"Fixture text."}]},"finishReason":"STOP"}]}""",
            "{\"usageMetadata\":" + usageMetadata + "}"
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        var finish = DoStreamSupport.Finish(events);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal("STOP", finish.RawFinishReason);
        Assert.Equal(3, finish.Usage.OutputTokens);
        GoogleTestSupport.JsonEqual(
            DoStreamSupport.FinishMetadata(events, "promptFeedback"),
            promptFeedback
        );
        GoogleTestSupport.JsonEqual(
            DoStreamSupport.FinishMetadata(events, "usageMetadata"),
            usageMetadata
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep a confirmed prompt block terminal across later chunks",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_keep_a_confirmed_prompt_block_terminal_across_later_chunks()
    {
        const string usageMetadata =
            """{"promptTokenCount":10,"candidatesTokenCount":0,"totalTokenCount":10}""";
        var handler = DoStreamSupport.Chunks(
            """{"promptFeedback":{"blockReason":"SAFETY"}}""",
            """{"candidates":[{"content":{"role":"model","parts":[{"text":"Fixture text."}]},"finishReason":"STOP"}]}""",
            "{\"promptFeedback\":{\"blockReason\":\"BLOCK_REASON_UNSPECIFIED\"},\"usageMetadata\":"
                + usageMetadata
                + "}"
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        Assert.Empty(events.OfType<TextDeltaStreamPart>());
        var finish = DoStreamSupport.Finish(events);
        Assert.Equal(FinishReason.ContentFilter, finish.FinishReason);
        Assert.Equal("SAFETY", finish.RawFinishReason);
        GoogleTestSupport.JsonEqual(
            DoStreamSupport.FinishMetadata(events, "promptFeedback"),
            """{"blockReason":"SAFETY"}"""
        );
        GoogleTestSupport.JsonEqual(
            DoStreamSupport.FinishMetadata(events, "usageMetadata"),
            usageMetadata
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose finishMessage in provider metadata on finish",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_finishMessage_in_provider_metadata_on_finish()
    {
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{},"finishReason":"MALFORMED_FUNCTION_CALL","finishMessage":"Malformed function call: print(default_api.create(name='test'))"}],"usageMetadata":{"promptTokenCount":130,"totalTokenCount":130,"promptTokensDetails":[{"modality":"TEXT","tokenCount":130}]}}"""
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        Assert.Equal(
            "Malformed function call: print(default_api.create(name='test'))",
            DoStreamSupport.FinishMetadata(events, "finishMessage").GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose null finishMessage in provider metadata on finish when not present",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_null_finishMessage_in_provider_metadata_on_finish_when_not_present()
    {
        var events = await DoStreamSupport.StreamAsync(
            DoStreamSupport.PrepareStreamResponse(["test"])
        );

        Assert.Equal(
            JsonValueKind.Null,
            DoStreamSupport.FinishMetadata(events, "finishMessage").ValueKind
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should read serviceTier from chunk usageMetadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_read_serviceTier_from_chunk_usageMetadata()
    {
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{"parts":[{"text":"Blue"}],"role":"model"},"finishReason":"STOP","index":0}],"usageMetadata":{"promptTokenCount":10,"candidatesTokenCount":1,"totalTokenCount":11,"serviceTier":"priority"}}"""
        );
        handler.ResponseHeaders["x-gemini-service-tier"] = "standard";

        var events = await DoStreamSupport.StreamAsync(handler);

        Assert.Equal("priority", DoStreamSupport.FinishMetadata(events, "serviceTier").GetString());
    }

    [Theory]
    [InlineData("flex")]
    [InlineData("priority")]
    [UpstreamTest(
        Prefix
            + "should read serviceTier %s from the stream response header when absent from usageMetadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_read_serviceTier_from_the_stream_response_header_when_absent_from_usageMetadata(
        string serviceTier
    )
    {
        var handler = DoStreamSupport.PrepareStreamResponse(
            ["test"],
            headers: new Dictionary<string, string> { ["x-gemini-service-tier"] = serviceTier }
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        Assert.Equal(
            serviceTier,
            DoStreamSupport.FinishMetadata(events, "serviceTier").GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve the final complete raw usage metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_the_final_complete_raw_usage_metadata()
    {
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{"parts":[{"text":"Blue"}],"role":"model"}}],"usageMetadata":{"promptTokenCount":1,"candidatesTokenCount":1,"totalTokenCount":2}}""",
            "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\".\"}],\"role\":\"model\"},\"finishReason\":\"STOP\"}],\"usageMetadata\":"
                + DoStreamSupport.CompleteUsageMetadata
                + "}"
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        var usage = DoStreamSupport.Finish(events).Usage;
        Assert.Equal(77, usage.InputTokens);
        Assert.Equal(73, usage.NoCacheInputTokens);
        Assert.Equal(4, usage.CacheReadTokens);
        Assert.Null(usage.CacheWriteTokens);
        Assert.Equal(160, usage.OutputTokens);
        Assert.Equal(71, usage.TextTokens);
        Assert.Equal(89, usage.ReasoningTokens);
        GoogleTestSupport.JsonEqual(usage.Raw!.Value, DoStreamSupport.CompleteUsageMetadata);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose null serviceTier in provider metadata on finish when not present",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_null_serviceTier_in_provider_metadata_on_finish_when_not_present()
    {
        var events = await DoStreamSupport.StreamAsync(
            DoStreamSupport.PrepareStreamResponse(["test"])
        );

        Assert.Equal(
            JsonValueKind.Null,
            DoStreamSupport.FinishMetadata(events, "serviceTier").ValueKind
        );
    }

    private static LanguageModelCallOptions CodeExecutionOptions()
    {
        var options = GoogleTestSupport.Hello();
        options.ProviderOptions = GoogleTestSupport.ProviderOptions(
            """{"google":{"providerTools":[{"id":"google.code_execution","name":"code_execution","args":{}}]}}"""
        );
        return options;
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream code execution tool calls and results",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_code_execution_tool_calls_and_results()
    {
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{"parts":[{"executableCode":{"language":"PYTHON","code":"print(\"hello\")"}}]}}]}""",
            """{"candidates":[{"content":{"parts":[{"codeExecutionResult":{"outcome":"OUTCOME_OK","output":"hello\n"}}]},"finishReason":"STOP"}]}"""
        );

        // Ids differ, unlike upstream's constant mock, so the result must reuse the id of its call.
        var id = 0;
        var events = await DoStreamSupport.StreamAsync(
            handler,
            "gemini-2.0-pro",
            CodeExecutionOptions(),
            () => $"test-id-{id++}"
        );

        var call = Assert.Single(events.OfType<ToolCallStreamPart>());
        Assert.Equal("""{"language":"PYTHON","code":"print(\"hello\")"}""", call.ArgumentsJson);
        Assert.True(call.ProviderExecuted);
        Assert.StartsWith("test-id", call.ToolCallId);
        Assert.Equal("code_execution", call.ToolName);
        var result = Assert.Single(events.OfType<ToolResultStreamPart>());
        GoogleTestSupport.JsonEqual(
            result.Result,
            """{"outcome":"OUTCOME_OK","output":"hello\n"}"""
        );
        Assert.Equal(call.ToolCallId, result.ToolCallId);
        Assert.Equal("code_execution", result.ToolName);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream code execution result with missing output field",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_code_execution_result_with_missing_output_field()
    {
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{"parts":[{"executableCode":{"language":"PYTHON","code":"img = PIL.Image.open('input.png')\nimg.save('output.png')\n"}}]}}]}""",
            """{"candidates":[{"content":{"parts":[{"codeExecutionResult":{"outcome":"OUTCOME_OK"}}]},"finishReason":"STOP"}]}"""
        );

        // Ids differ, unlike upstream's constant mock, so the result must reuse the id of its call.
        var id = 0;
        var events = await DoStreamSupport.StreamAsync(
            handler,
            "gemini-2.0-pro",
            CodeExecutionOptions(),
            () => $"test-id-{id++}"
        );

        var call = Assert.Single(events.OfType<ToolCallStreamPart>());
        Assert.Equal(
            """{"language":"PYTHON","code":"img = PIL.Image.open('input.png')\nimg.save('output.png')\n"}""",
            call.ArgumentsJson
        );
        Assert.True(call.ProviderExecuted);
        Assert.StartsWith("test-id", call.ToolCallId);
        Assert.Equal("code_execution", call.ToolName);
        var result = Assert.Single(events.OfType<ToolResultStreamPart>());
        GoogleTestSupport.JsonEqual(result.Result, """{"outcome":"OUTCOME_OK","output":""}""");
        Assert.Equal(call.ToolCallId, result.ToolCallId);
        Assert.Equal("code_execution", result.ToolName);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should return stop finish reason for streamed code execution (provider-executed tool)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_stop_finish_reason_for_streamed_code_execution_provider_executed_tool()
    {
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{"parts":[{"executableCode":{"language":"PYTHON","code":"print(\"hello\")"}}]}}]}""",
            """{"candidates":[{"content":{"parts":[{"codeExecutionResult":{"outcome":"OUTCOME_OK","output":"hello\n"}},{"text":"{\"result\": \"hello\"}"}]},"finishReason":"STOP"}]}"""
        );

        var events = await DoStreamSupport.StreamAsync(
            handler,
            "gemini-2.0-pro",
            CodeExecutionOptions()
        );

        // Provider-executed tools should not trigger 'tool-calls' finish reason
        var finish = DoStreamSupport.Finish(events);
        Assert.Equal("STOP", finish.RawFinishReason);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
    }

    [Fact]
    [UpstreamTest(Prefix + "should stream source events", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_stream_source_events()
    {
        var handler = DoStreamSupport.PrepareStreamResponse(
            ["Some initial text"],
            groundingMetadata: """{"groundingChunks":[{"web":{"uri":"https://source.example.com","title":"Source Title"}}]}"""
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        var source = Assert.Single(events.OfType<SourceStreamPart>());
        Assert.Equal(
            ("test-id", "https://source.example.com", "Source Title"),
            (source.Id, source.Url, source.Title)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream source events from image grounding metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_source_events_from_image_grounding_metadata()
    {
        var handler = DoStreamSupport.PrepareStreamResponse(
            ["image search response"],
            groundingMetadata: """{"groundingChunks":[{"image":{"sourceUri":"https://example.com/article","imageUri":"https://example.com/image.jpg","title":"Image Source","domain":"example.com"}}]}"""
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        var source = Assert.Single(events.OfType<SourceStreamPart>());
        Assert.Equal(
            ("test-id", "https://example.com/article", "Image Source"),
            (source.Id, source.Url, source.Title)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream sources during intermediate chunks",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_sources_during_intermediate_chunks()
    {
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{"parts":[{"text":"text"}],"role":"model"},"index":0,"safetyRatings":"""
                + DoStreamSupport.SafetyRatings
                + ""","groundingMetadata":{"groundingChunks":[{"web":{"uri":"https://a.com","title":"A"}},{"web":{"uri":"https://b.com","title":"B"}}]}}]}""",
            """{"candidates":[{"content":{"parts":[{"text":"more"}],"role":"model"},"finishReason":"STOP","index":0,"safetyRatings":"""
                + DoStreamSupport.SafetyRatings
                + "}]}"
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        Assert.Equal(
            [("test-id", "https://a.com", "A"), ("test-id", "https://b.com", "B")],
            events.OfType<SourceStreamPart>().Select(s => (s.Id, s.Url, s.Title)).ToArray()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should deduplicate sources across chunks",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_deduplicate_sources_across_chunks()
    {
        var safety = DoStreamSupport.SafetyRatings;
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{"parts":[{"text":"first chunk"}],"role":"model"},"index":0,"safetyRatings":"""
                + safety
                + ""","groundingMetadata":{"groundingChunks":[{"web":{"uri":"https://example.com","title":"Example"}},{"web":{"uri":"https://unique.com","title":"Unique"}}]}}]}""",
            """{"candidates":[{"content":{"parts":[{"text":"second chunk"}],"role":"model"},"index":0,"safetyRatings":"""
                + safety
                + ""","groundingMetadata":{"groundingChunks":[{"web":{"uri":"https://example.com","title":"Example Duplicate"}},{"web":{"uri":"https://another.com","title":"Another"}}]}}]}""",
            """{"candidates":[{"content":{"parts":[{"text":"final chunk"}],"role":"model"},"finishReason":"STOP","index":0,"safetyRatings":"""
                + safety
                + "}]}"
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        Assert.Equal(
            [
                ("test-id", "https://example.com", "Example"),
                ("test-id", "https://unique.com", "Unique"),
                ("test-id", "https://another.com", "Another"),
            ],
            events.OfType<SourceStreamPart>().Select(s => (s.Id, s.Url, s.Title)).ToArray()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream document sources from File Search and RAG retrievedContext",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_document_sources_from_File_Search_and_RAG_retrievedContext()
    {
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{"parts":[{"text":"The total is $42."}],"role":"model"},"finishReason":"STOP","index":0,"safetyRatings":"""
                + DoStreamSupport.SafetyRatings
                + ""","groundingMetadata":{"groundingChunks":[{"retrievedContext":{"text":"Invoice total is $42.","fileSearchStore":"fileSearchStores/invoices-store","title":"invoice-2026.pdf"}},{"retrievedContext":{"uri":"gs://bucket/reports/annual.pdf","title":"Annual report","text":"Revenue grew."}}]}}]}"""
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        Assert.Equal(
            [
                ("test-id", "invoices-store", "application/octet-stream", "invoice-2026.pdf"),
                ("test-id", "annual.pdf", "application/pdf", "Annual report"),
            ],
            events
                .OfType<DocumentSourceStreamPart>()
                .Select(s => (s.Id, s.Filename, s.MediaType, s.Title))
                .ToArray()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should deduplicate document sources across chunks",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_deduplicate_document_sources_across_chunks()
    {
        const string grounding =
            """{"groundingChunks":[{"retrievedContext":{"text":"Invoice total is $42.","fileSearchStore":"fileSearchStores/invoices-store","title":"invoice-2026.pdf"}}]}""";
        var safety = DoStreamSupport.SafetyRatings;
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{"parts":[{"text":"first chunk"}],"role":"model"},"index":0,"safetyRatings":"""
                + safety
                + ",\"groundingMetadata\":"
                + grounding
                + "}]}",
            """{"candidates":[{"content":{"parts":[{"text":"final chunk"}],"role":"model"},"finishReason":"STOP","index":0,"safetyRatings":"""
                + safety
                + ",\"groundingMetadata\":"
                + grounding
                + "}]}"
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        Assert.Single(events.OfType<DocumentSourceStreamPart>());
    }

    [Theory]
    [InlineData(
        "different RAG paths with the same title and filename",
        """[{"uri":"gs://bucket/2025/annual.pdf","title":"Annual report"},{"uri":"gs://bucket/2026/annual.pdf","title":"Annual report"}]""",
        2
    )]
    [InlineData(
        "the same RAG URI with different titles",
        """[{"uri":"gs://bucket/annual.pdf","title":"Annual report"},{"uri":"gs://bucket/annual.pdf","title":"Updated report"}]""",
        1
    )]
    [InlineData(
        "different File Search stores with the same basename",
        """[{"fileSearchStore":"projects/a/fileSearchStores/invoices","title":"Invoice"},{"fileSearchStore":"projects/b/fileSearchStores/invoices","title":"Invoice"}]""",
        2
    )]
    [InlineData(
        "File Search store names and titles containing colons",
        """[{"fileSearchStore":"fileSearchStores/invoices","title":"Report:2026"},{"fileSearchStore":"fileSearchStores/2026:invoices","title":"Report"}]""",
        2
    )]
    [InlineData(
        "different document titles in the same File Search store",
        """[{"fileSearchStore":"fileSearchStores/invoices","title":"Invoice A"},{"fileSearchStore":"fileSearchStores/invoices","title":"Invoice B"}]""",
        2
    )]
    [InlineData(
        "RAG and File Search documents with the same title and filename",
        """[{"uri":"gs://bucket/annual.pdf","title":"Annual report"},{"fileSearchStore":"fileSearchStores/annual.pdf","title":"Annual report"}]""",
        2
    )]
    [UpstreamTest(
        Prefix + "should preserve document source identities: $name",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_document_source_identities(
        string name,
        string retrievedContexts,
        int expectedSourceCount
    )
    {
        Assert.NotEmpty(name);
        var chunks = new JsonArray(
            JsonNode
                .Parse(retrievedContexts)!
                .AsArray()
                .Select(context =>
                    (JsonNode)new JsonObject { ["retrievedContext"] = context!.DeepClone() }
                )
                .ToArray()
        );
        var handler = DoStreamSupport.PrepareStreamResponse(
            ["first chunk", "final chunk"],
            groundingMetadata: new JsonObject { ["groundingChunks"] = chunks }.ToJsonString()
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        Assert.Equal(expectedSourceCount, events.OfType<DocumentSourceStreamPart>().Count());
        Assert.Empty(events.OfType<SourceStreamPart>());
    }

    [Fact]
    [UpstreamTest(Prefix + "should stream files", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_stream_files()
    {
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{"parts":[{"inlineData":{"data":"test","mimeType":"text/plain"}}],"role":"model"},"finishReason":"STOP","index":0,"safetyRatings":"""
                + DoStreamSupport.SafetyRatings
                + "}]}",
            """{"usageMetadata":{"promptTokenCount":294,"candidatesTokenCount":233,"totalTokenCount":527}}"""
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        Assert.Equal(["stream-start", "file", "finish"], events.Select(e => e.Type).ToArray());
        Assert.Empty(Assert.IsType<StreamStartStreamPart>(events[0]).Warnings);
        // Upstream passes "test" through as an opaque string. The port decodes base64, and "test" is valid base64.
        var file = Assert.IsType<FileStreamPart>(events[1]);
        Assert.Equal("text/plain", file.MediaType);
        Assert.Equal(Convert.FromBase64String("test"), file.Data);
        Assert.Null(file.ProviderMetadata);
        var finish = Assert.IsType<FinishStreamPart>(events[2]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal("STOP", finish.RawFinishReason);
        GoogleTestSupport.JsonEqual(
            finish.ProviderMetadata!.Value,
            "{\"google\":{\"finishMessage\":null,\"groundingMetadata\":null,\"promptFeedback\":null,\"safetyRatings\":"
                + DoStreamSupport.SafetyRatings
                + ",\"serviceTier\":null,\"urlContextMetadata\":null,\"usageMetadata\":{\"candidatesTokenCount\":233,\"promptTokenCount\":294,\"totalTokenCount\":527}}}"
        );
        Assert.Equal(294, finish.Usage.InputTokens);
        Assert.Equal(294, finish.Usage.NoCacheInputTokens);
        Assert.Equal(0, finish.Usage.CacheReadTokens);
        Assert.Null(finish.Usage.CacheWriteTokens);
        Assert.Equal(233, finish.Usage.OutputTokens);
        Assert.Equal(233, finish.Usage.TextTokens);
        Assert.Equal(0, finish.Usage.ReasoningTokens);
        GoogleTestSupport.JsonEqual(
            finish.Usage.Raw!.Value,
            """{"candidatesTokenCount":233,"promptTokenCount":294,"totalTokenCount":527}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream text and files in correct order",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_text_and_files_in_correct_order()
    {
        // Upstream passes "image1" and "image2" through as opaque strings. The port decodes base64, so the data is their base64 encoding.
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{"parts":[{"text":"Step 1: "},{"inlineData":{"data":"aW1hZ2Ux","mimeType":"image/png"}},{"text":" Step 2: "},{"inlineData":{"data":"aW1hZ2Uy","mimeType":"image/jpeg"}},{"text":" Done"}],"role":"model"},"finishReason":"STOP","index":0,"safetyRatings":"""
                + DoStreamSupport.SafetyRatings
                + """}],"usageMetadata":{"promptTokenCount":10,"candidatesTokenCount":20,"totalTokenCount":30}}"""
        );

        var events = await DoStreamSupport.StreamAsync(handler);

        // Filter to content events only (excluding metadata)
        var contentEvents = events
            .Where(e => e.Type is "text-start" or "text-delta" or "text-end" or "file")
            .ToArray();
        Assert.Equal(
            [
                "text-start 0",
                "text-delta 0 Step 1: ",
                "text-end 0",
                "file image/png image1",
                "text-start 1",
                "text-delta 1  Step 2: ",
                "text-end 1",
                "file image/jpeg image2",
                "text-start 2",
                "text-delta 2  Done",
                "text-end 2",
            ],
            contentEvents.Select(e =>
                e switch
                {
                    TextStartStreamPart start => "text-start " + start.Id,
                    TextDeltaStreamPart delta => $"text-delta {delta.Id} {delta.Delta}",
                    TextEndStreamPart end => "text-end " + end.Id,
                    FileStreamPart file =>
                        $"file {file.MediaType} {System.Text.Encoding.UTF8.GetString(file.Data!)}",
                    _ => e.Type,
                }
            )
        );
        Assert.All(contentEvents, e =>
        {
            Assert.Null((e as TextStartStreamPart)?.ProviderMetadata);
            Assert.Null((e as TextDeltaStreamPart)?.ProviderMetadata);
            Assert.Null((e as FileStreamPart)?.ProviderMetadata);
        });
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should only pass valid provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_only_pass_valid_provider_options()
    {
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{"parts":[{"text":"Hello"}],"role":"model"},"finishReason":"STOP"}]}"""
        );
        var options = GoogleTestSupport.Hello();
        options.ProviderOptions = GoogleTestSupport.ProviderOptions(
            """{"google":{"foo":"bar","responseModalities":["TEXT","IMAGE"]}}"""
        );

        await DoStreamSupport.StreamAsync(handler, options: options);

        using var body = JsonDocument.Parse(handler.Body);
        GoogleTestSupport.JsonEqual(
            body.RootElement.GetProperty("contents"),
            """[{"role":"user","parts":[{"text":"Hello"}]}]"""
        );
        GoogleTestSupport.JsonEqual(
            body.RootElement.GetProperty("generationConfig"),
            """{"responseModalities":["TEXT","IMAGE"]}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream reasoning parts separately from text parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_reasoning_parts_separately_from_text_parts()
    {
        var handler = DoStreamSupport.Chunks(
            """{"candidates":[{"content":{"parts":[{"text":"I need to think about this carefully. The user wants a simple explanation.","thought":true}],"role":"model"},"index":0}],"usageMetadata":{"promptTokenCount":14,"totalTokenCount":84,"thoughtsTokenCount":70}}""",
            """{"candidates":[{"content":{"parts":[{"text":"Let me organize my thoughts and provide a clear answer.","thought":true}],"role":"model"},"index":0}],"usageMetadata":{"promptTokenCount":14,"totalTokenCount":156,"thoughtsTokenCount":142}}""",
            """{"candidates":[{"content":{"parts":[{"text":"Here is a simple explanation: "}],"role":"model"},"index":0}],"usageMetadata":{"promptTokenCount":14,"candidatesTokenCount":8,"totalTokenCount":164,"thoughtsTokenCount":142}}""",
            """{"candidates":[{"content":{"parts":[{"text":"The concept works because of basic principles."}],"role":"model"},"finishReason":"STOP","index":0}],"usageMetadata":{"promptTokenCount":14,"candidatesTokenCount":18,"totalTokenCount":174,"thoughtsTokenCount":142}}"""
        );

        var allEvents = await DoStreamSupport.StreamAsync(handler);

        Assert.Equal(
            [
                "stream-start",
                "reasoning-start",
                "reasoning-delta",
                "reasoning-delta",
                "reasoning-end",
                "text-start",
                "text-delta",
                "text-delta",
                "text-end",
                "finish",
            ],
            allEvents.Select(e => e.Type).ToArray()
        );
        Assert.Empty(Assert.IsType<StreamStartStreamPart>(allEvents[0]).Warnings);
        var reasoningStart = Assert.IsType<ReasoningStartStreamPart>(allEvents[1]);
        Assert.Equal("0", reasoningStart.Id);
        Assert.Null(reasoningStart.ProviderMetadata);
        Assert.Equal(
            "I need to think about this carefully. The user wants a simple explanation.",
            Assert.IsType<ReasoningDeltaStreamPart>(allEvents[2]).Delta
        );
        Assert.Equal(
            "Let me organize my thoughts and provide a clear answer.",
            Assert.IsType<ReasoningDeltaStreamPart>(allEvents[3]).Delta
        );
        Assert.Equal("0", Assert.IsType<ReasoningEndStreamPart>(allEvents[4]).Id);
        Assert.Equal("1", Assert.IsType<TextStartStreamPart>(allEvents[5]).Id);
        Assert.Equal(
            "Here is a simple explanation: ",
            Assert.IsType<TextDeltaStreamPart>(allEvents[6]).Delta
        );
        Assert.Equal(
            "The concept works because of basic principles.",
            Assert.IsType<TextDeltaStreamPart>(allEvents[7]).Delta
        );
        Assert.Equal("1", Assert.IsType<TextEndStreamPart>(allEvents[8]).Id);
        var finish = Assert.IsType<FinishStreamPart>(allEvents[9]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal("STOP", finish.RawFinishReason);
        GoogleTestSupport.JsonEqual(
            finish.ProviderMetadata!.Value,
            """{"google":{"finishMessage":null,"groundingMetadata":null,"promptFeedback":null,"safetyRatings":null,"serviceTier":null,"urlContextMetadata":null,"usageMetadata":{"candidatesTokenCount":18,"promptTokenCount":14,"thoughtsTokenCount":142,"totalTokenCount":174}}}"""
        );
        Assert.Equal(14, finish.Usage.InputTokens);
        Assert.Equal(14, finish.Usage.NoCacheInputTokens);
        Assert.Equal(0, finish.Usage.CacheReadTokens);
        Assert.Equal(142, finish.Usage.ReasoningTokens);
        Assert.Equal(18, finish.Usage.TextTokens);
        Assert.Equal(160, finish.Usage.OutputTokens);
        GoogleTestSupport.JsonEqual(
            finish.Usage.Raw!.Value,
            """{"candidatesTokenCount":18,"promptTokenCount":14,"thoughtsTokenCount":142,"totalTokenCount":174}"""
        );
    }
}
