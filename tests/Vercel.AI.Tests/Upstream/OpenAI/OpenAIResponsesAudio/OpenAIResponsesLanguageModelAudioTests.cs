// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesAudio;

/// <summary>Port of <c>openai-responses-audio.test.ts</c> &gt; <c>OpenAI Responses audio understanding &gt; OpenAIResponsesLanguageModel</c>.</summary>
public sealed class OpenAIResponsesLanguageModelAudioTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-audio.test.ts::OpenAI Responses audio understanding > OpenAIResponsesLanguageModel::";

    // `createResponsesPayload`
    private static string ResponsesPayload(string text, string id = "resp_audio_1") =>
        new JsonObject
        {
            ["id"] = id,
            ["object"] = "response",
            ["created_at"] = 1741000000,
            ["status"] = "completed",
            ["model"] = "gpt-6.3-astra",
            ["output"] = new JsonArray
            {
                new JsonObject
                {
                    ["type"] = "message",
                    ["role"] = "assistant",
                    ["id"] = "msg_" + id,
                    ["content"] = new JsonArray
                    {
                        new JsonObject
                        {
                            ["type"] = "output_text",
                            ["text"] = text,
                            ["annotations"] = new JsonArray(),
                        },
                    },
                },
            },
            ["usage"] = new JsonObject
            {
                ["input_tokens"] = 600,
                ["input_tokens_details"] = new JsonObject { ["cached_tokens"] = 0 },
                ["output_tokens"] = 25,
                ["output_tokens_details"] = new JsonObject { ["reasoning_tokens"] = 5 },
                ["total_tokens"] = 625,
            },
        }.ToJsonString();

    private static LanguageModelCallOptions Call(params UserContentPart[] parts) =>
        new() { Prompt = new ModelMessage[] { new UserModelMessage(parts) } };

    private static void AssertBody(OpenAICapture capture, string expectedJson)
    {
        var body = JsonNode.Parse(capture.Body)!;
        var expected = JsonNode.Parse(expectedJson)!;
        foreach (var property in expected.AsObject())
        {
            Assert.True(JsonNode.DeepEquals(property.Value, body[property.Key]), capture.Body);
        }
    }

    [Fact]
    [UpstreamTest(
        Id + "sends uploaded and inline audio inputs on gpt-6.3-astra (doGenerate & doStream)",
        Coverage = UpstreamCoverage.Covered,
        Commit = "ae3beec5c511d4a5be799058f9eb0bad28d02e86"
    )]
    public async Task Sends_uploaded_and_inline_audio_inputs_on_gpt_6_3_astra()
    {
        var generateCapture = new OpenAICapture
        {
            ResponseJson = ResponsesPayload("A doorbell rang at 0:04."),
        };
        var generateResult = await OpenAITestSupport
            .Provider(generateCapture)
            .ResponsesModel("gpt-6.3-astra")
            .DoGenerateAsync(
                Call(
                    FileContentPart.FromProviderReference(
                        "audio/mpeg",
                        new Dictionary<string, string> { ["openai"] = "file-audio123" }
                    ),
                    new TextContentPart("What interrupted the speaker?")
                ),
                CancellationToken.None
            );

        AssertBody(
            generateCapture,
            """{"model":"gpt-6.3-astra","input":[{"role":"user","content":[{"type":"input_audio","file_id":"file-audio123"},{"type":"input_text","text":"What interrupted the speaker?"}]}]}"""
        );
        Assert.Contains(generateResult.Content, content =>
            content is GeneratedText { Text: "A doorbell rang at 0:04." }
        );

        var chunks = new[]
        {
            """{"type":"response.created","response":{"id":"resp_audio_stream","created_at":1741000000,"model":"gpt-6.3-astra"}}""",
            """{"type":"response.output_item.added","output_index":0,"item":{"type":"message","id":"msg_stream_1"}}""",
            """{"type":"response.output_text.delta","item_id":"msg_stream_1","output_index":0,"delta":"A doorbell rang."}""",
            """{"type":"response.output_item.done","output_index":0,"item":{"type":"message","id":"msg_stream_1"}}""",
            """{"type":"response.completed","response":{"usage":{"input_tokens":600,"output_tokens":10,"total_tokens":610}}}""",
        };
        var streamCapture = new OpenAICapture
        {
            ServerSentEvents = string.Concat(chunks.Select(chunk => "data: " + chunk + "\n\n")),
        };
        var stream = await OpenAITestSupport
            .Provider(streamCapture)
            .ResponsesModel("gpt-6.3-astra")
            .DoStreamAsync(
                Call(
                    new FileContentPart("audio/mpeg", null, new byte[] { 1, 2, 3 }, null),
                    new TextContentPart("Summarize the audio.")
                ),
                CancellationToken.None
            );
        var parts = await OpenAITestSupport.Read(stream);

        AssertBody(
            streamCapture,
            """{"model":"gpt-6.3-astra","stream":true,"input":[{"role":"user","content":[{"type":"input_audio","audio_url":"data:audio/mpeg;base64,AQID"},{"type":"input_text","text":"Summarize the audio."}]}]}"""
        );
        Assert.Contains(parts, part => part is TextDeltaStreamPart { Delta: "A doorbell rang." });
    }

    [Theory]
    [InlineData("gpt-6.3-astra-2026-12-01")]
    [InlineData("gpt-6.2-astra")]
    [InlineData("gpt-6-astra")]
    [InlineData("gpt-5.6")]
    [InlineData("gpt-4o")]
    [InlineData("gpt-99")]
    [InlineData("custom-model")]
    [UpstreamTest(
        Id + "rejects Responses API audio understanding on %s at runtime",
        Coverage = UpstreamCoverage.Covered,
        Commit = "ae3beec5c511d4a5be799058f9eb0bad28d02e86"
    )]
    public async Task Rejects_Responses_API_audio_understanding_at_runtime(string modelId)
    {
        var model = OpenAITestSupport.Provider(new OpenAICapture()).ResponsesModel(modelId);

        await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            model.DoGenerateAsync(
                Call(
                    FileContentPart.FromProviderReference(
                        "audio/mpeg",
                        new Dictionary<string, string> { ["openai"] = "file-audio123" }
                    ),
                    new TextContentPart("What is in this recording?")
                ),
                CancellationToken.None
            )
        );

        await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            model.DoGenerateAsync(
                Call(
                    new FileContentPart("audio/wav", null, new byte[] { 1, 2, 3 }, null),
                    new TextContentPart("What is in this recording?")
                ),
                CancellationToken.None
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Id
            + "preserves opt-in passThroughUnsupportedFiles for audio inputs on non-gpt-6.3-astra models",
        Coverage = UpstreamCoverage.Covered,
        Commit = "ae3beec5c511d4a5be799058f9eb0bad28d02e86"
    )]
    public async Task Preserves_opt_in_passThroughUnsupportedFiles_for_audio_inputs_on_non_gpt_6_3_astra_models()
    {
        var capture = new OpenAICapture { ResponseJson = ResponsesPayload("Received file.") };
        var options = Call(
            new FileContentPart("audio/wav", null, new byte[] { 1, 2, 3 }, "clip.wav"),
            new TextContentPart("Inspect this file.")
        );
        options.ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(
            """{"passThroughUnsupportedFiles":true}"""
        );
        await OpenAITestSupport
            .Provider(capture)
            .ResponsesModel("gpt-4o")
            .DoGenerateAsync(options, CancellationToken.None);

        AssertBody(
            capture,
            """{"model":"gpt-4o","input":[{"role":"user","content":[{"type":"input_file","filename":"clip.wav","file_data":"data:audio/wav;base64,AQID"},{"type":"input_text","text":"Inspect this file."}]}]}"""
        );
    }
}
