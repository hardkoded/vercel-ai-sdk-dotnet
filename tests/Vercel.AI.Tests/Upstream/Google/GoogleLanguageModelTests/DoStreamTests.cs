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
}
