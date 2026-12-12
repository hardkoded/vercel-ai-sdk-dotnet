// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.Upstream.OpenAI.OpenAIResponsesPrepareTools.OpenAIResponsesPrepareToolsSupport;

namespace Vercel.AI.Tests.OpenAIResponsesVideo;

/// <summary>Port of <c>openai-responses-video.test.ts</c> &gt; <c>OpenAI Responses video understanding &gt; OpenAIResponsesLanguageModel</c>.</summary>
public sealed class OpenAIResponsesLanguageModelTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-video.test.ts::OpenAI Responses video understanding > OpenAIResponsesLanguageModel::";

    private static string CreateResponsesPayload(string outputJson) =>
        $$"""
            {
              "id": "resp_video_1",
              "object": "response",
              "created_at": 1741000000,
              "status": "completed",
              "model": "gpt-6.3-astra",
              "output": {{outputJson}},
              "usage": {
                "input_tokens": 120,
                "input_tokens_details": { "cached_tokens": 0 },
                "output_tokens": 45,
                "output_tokens_details": { "reasoning_tokens": 10 },
                "total_tokens": 165
              }
            }
            """;

    private static OpenAIResponsesLanguageModel Model(OpenAICapture capture, string modelId) =>
        OpenAITestSupport.Provider(capture).ResponsesModel(modelId);

    private static LanguageModelCallOptions Call(
        IReadOnlyList<ModelMessage> prompt,
        IReadOnlyList<LanguageModelTool>? tools = null,
        string? openai = null
    ) =>
        new()
        {
            Prompt = prompt,
            Tools = tools,
            ProviderOptions = openai == null ? null : OpenAITestSupport.OpenAIOptionsJson(openai),
        };

    private static FileContentPart VideoReference(string reference) =>
        FileContentPart.FromProviderReference(
            "video/mp4",
            new Dictionary<string, string> { ["openai"] = reference }
        );

    private static ModelMessage[] VideoQuestion(string reference, string text) =>
        [new UserModelMessage([VideoReference(reference), new TextContentPart(text)])];

    private static LanguageModelTool VideoReadTool(string name, string execution) =>
        ProviderTool("openai.video_read", name, $$"""{"execution":"{{execution}}"}""");

    [Fact]
    [UpstreamTest(
        Id + "rejects previousResponseId with client video reads before sending a request",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public async Task Rejects_previousResponseId_with_client_video_reads_before_sending_a_request()
    {
        var capture = new OpenAICapture();

        var error = await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            Model(capture, "gpt-6.3-astra")
                .DoGenerateAsync(
                    Call(
                        [],
                        [VideoReadTool("video_read", "client")],
                        """{"previousResponseId":"resp_previous"}"""
                    ),
                    CancellationToken.None
                )
        );

        Assert.Contains("Omit previousResponseId", error.Message);
        Assert.Equal(0, capture.Calls);
    }

    [Theory]
    [InlineData("video_read_call", "client", "incomplete")]
    [InlineData("video_read_call", "server", "completed")] // missing range and modalities
    [InlineData("video_read_call_output", "server", "incomplete")]
    [UpstreamTest(
        Id + "rejects an unfinished $type in generate and stream",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public async Task Rejects_an_unfinished_item_in_generate_and_stream(
        string type,
        string execution,
        string status
    )
    {
        var item =
            $$"""{"type":"{{type}}","execution":"{{execution}}","status":"{{status}}","id":"vrc_1","call_id":"call_read"}""";

        var generateCapture = new OpenAICapture
        {
            ResponseJson = CreateResponsesPayload("[" + item + "]"),
        };
        await Assert.ThrowsAsync<InvalidResponseDataException>(() =>
            Model(generateCapture, "gpt-6.3-astra")
                .DoGenerateAsync(Call([new UserModelMessage("Hi")]), CancellationToken.None)
        );

        var streamCapture = new OpenAICapture
        {
            ServerSentEvents =
                $$"""data: {"type":"response.output_item.done","output_index":0,"item":{{item}}}"""
                + "\n\n",
        };
        await Assert.ThrowsAsync<InvalidResponseDataException>(async () =>
        {
            var result = await Model(streamCapture, "gpt-6.3-astra")
                .DoStreamAsync(Call([new UserModelMessage("Hi")]), CancellationToken.None);
            await OpenAITestSupport.Read(result);
        });
    }

    [Fact]
    [UpstreamTest(
        Id + "supports hosted video understanding on gpt-6.3-astra (doGenerate)",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public async Task Supports_hosted_video_understanding_on_gpt_6_3_astra_doGenerate()
    {
        var capture = new OpenAICapture
        {
            ResponseJson = CreateResponsesPayload(
                """
                [
                  { "type": "video_metadata_call", "id": "vmc_1", "call_id": "call_meta", "execution": "server", "file_id": "file-abc123" },
                  {
                    "type": "video_metadata_call_output", "id": "vmco_1", "call_id": "call_meta", "execution": "server",
                    "output": { "duration_seconds": 8.5, "width": 1280, "height": 720, "source_fps": 30, "has_audio": true }
                  },
                  {
                    "type": "video_read_call", "id": "vrc_1", "call_id": "call_read", "execution": "server", "status": "completed",
                    "file_id": "file-abc123", "start_seconds": 0, "end_seconds": 4, "modalities": ["frames", "audio"],
                    "frames": { "fps": 1, "size": { "width": 640, "height": 360 } }, "compression": 0.05
                  },
                  {
                    "type": "video_read_call_output", "id": "vrco_1", "call_id": "call_read", "execution": "server", "status": "completed",
                    "output": {
                      "frames": [{ "timestamp_seconds": 0, "image_url": "data:image/jpeg;base64,frame0" }],
                      "audio": { "start_seconds": 0, "audio_url": "data:audio/pcm;base64,pcm0" }
                    }
                  },
                  {
                    "type": "message", "role": "assistant", "id": "msg_1",
                    "content": [{ "type": "output_text", "text": "The ball bounced on the right sideline at 0:02.", "annotations": [] }]
                  }
                ]
                """
            ),
        };

        var result = await Model(capture, "gpt-6.3-astra")
            .DoGenerateAsync(
                Call(
                    VideoQuestion("file-abc123", "Where did each shot land?"),
                    [VideoReadTool("inspect_video", "server")]
                ),
                CancellationToken.None
            );

        var body = JsonNode.Parse(capture.Body)!;
        Assert.Equal("gpt-6.3-astra", body["model"]!.GetValue<string>());
        JsonAssert.Equal(body["tools"], """[{"type":"video_read","execution":"server"}]""");
        JsonAssert.Equal(
            body["input"],
            """
            [{
              "role": "user",
              "content": [
                { "type": "input_video_reference", "execution": "server", "file_id": "file-abc123" },
                { "type": "input_text", "text": "Where did each shot land?" }
              ]
            }]
            """
        );

        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal(5, result.Content.Count);

        var metaCall = Assert.IsType<GeneratedToolCall>(result.Content[0]);
        Assert.Equal("call_meta", metaCall.ToolCallId);
        Assert.Equal("inspect_video", metaCall.ToolName);
        JsonAssert.Equal(
            JsonNode.Parse(metaCall.ArgumentsJson),
            """{"type":"metadata","execution":"server","fileId":"file-abc123"}"""
        );
        Assert.True(metaCall.ProviderExecuted);
        JsonAssert.Equal(
            JsonNode.Parse(metaCall.ProviderMetadata!.Value.GetRawText()),
            """{"openai":{"itemId":"vmc_1"}}"""
        );

        var metaResult = Assert.IsType<GeneratedToolResult>(result.Content[1]);
        Assert.Equal("call_meta", metaResult.ToolCallId);
        Assert.Equal("inspect_video", metaResult.ToolName);
        JsonAssert.Equal(
            JsonNode.Parse(metaResult.ResultJson),
            """
            {
              "type": "metadata", "execution": "server",
              "output": { "durationSeconds": 8.5, "width": 1280, "height": 720, "hasAudio": true, "sourceFps": 30 }
            }
            """
        );
        JsonAssert.Equal(
            JsonNode.Parse(metaResult.ProviderMetadata!.Value.GetRawText()),
            """{"openai":{"itemId":"vmco_1"}}"""
        );

        var readCall = Assert.IsType<GeneratedToolCall>(result.Content[2]);
        Assert.Equal("call_read", readCall.ToolCallId);
        Assert.Equal("inspect_video", readCall.ToolName);
        JsonAssert.Equal(
            JsonNode.Parse(readCall.ArgumentsJson),
            """
            {
              "type": "read", "execution": "server", "status": "completed", "fileId": "file-abc123",
              "startSeconds": 0, "endSeconds": 4, "modalities": ["frames", "audio"],
              "frames": { "fps": 1, "size": { "width": 640, "height": 360 } }, "compression": 0.05
            }
            """
        );
        Assert.True(readCall.ProviderExecuted);
        JsonAssert.Equal(
            JsonNode.Parse(readCall.ProviderMetadata!.Value.GetRawText()),
            """{"openai":{"itemId":"vrc_1"}}"""
        );

        var readResult = Assert.IsType<GeneratedToolResult>(result.Content[3]);
        Assert.Equal("call_read", readResult.ToolCallId);
        JsonAssert.Equal(
            JsonNode.Parse(readResult.ResultJson),
            """
            {
              "type": "read", "execution": "server", "status": "completed",
              "output": {
                "frames": [{ "timestampSeconds": 0, "imageUrl": "data:image/jpeg;base64,frame0" }],
                "audio": { "startSeconds": 0, "audioUrl": "data:audio/pcm;base64,pcm0" }
              }
            }
            """
        );
        JsonAssert.Equal(
            JsonNode.Parse(readResult.ProviderMetadata!.Value.GetRawText()),
            """{"openai":{"itemId":"vrco_1"}}"""
        );

        var text = Assert.IsType<OpenAIText>(result.Content[4]);
        Assert.Equal("The ball bounced on the right sideline at 0:02.", text.Text);
        JsonAssert.Equal(
            JsonNode.Parse(text.ProviderMetadata.GetRawText()),
            """{"openai":{"itemId":"msg_1"}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "streams hosted and client video tool items on gpt-6.3-astra (doStream)",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public async Task Streams_hosted_and_client_video_tool_items_on_gpt_6_3_astra_doStream()
    {
        var capture = new OpenAICapture
        {
            ServerSentEvents = string.Concat(
                new[]
                {
                    """{"type":"response.created","response":{"id":"resp_stream_1","created_at":1741000000,"model":"gpt-6.3-astra"}}""",
                    """{"type":"response.output_item.added","output_index":0,"item":{"type":"video_read_call","id":"vrc_client_1","call_id":"call_client_1","execution":"client","status":"in_progress","video_id":"checkout"}}""",
                    """{"type":"response.output_item.done","output_index":0,"item":{"type":"video_read_call","id":"vrc_client_1","call_id":"call_client_1","execution":"client","status":"completed","video_id":"checkout","start_seconds":1,"end_seconds":3,"modalities":["frames"],"frames":{"fps":2},"compression":0.05}}""",
                    """{"type":"response.completed","response":{"usage":{"input_tokens":50,"output_tokens":15,"total_tokens":65}}}""",
                }.Select(line => "data: " + line + "\n\n")
            ),
        };

        var result = await Model(capture, "gpt-6.3-astra")
            .DoStreamAsync(
                Call(
                    VideoQuestion("checkout", "Inspect checkout"),
                    [VideoReadTool("video_read", "client")]
                ),
                CancellationToken.None
            );
        var parts = await OpenAITestSupport.Read(result);

        var body = JsonNode.Parse(capture.Body)!;
        Assert.False(body["store"]!.GetValue<bool>());
        Assert.Contains(
            body["include"]!.AsArray().Select(value => value!.GetValue<string>()),
            value => value == "reasoning.encrypted_content"
        );

        var toolCall = parts.OfType<ToolCallStreamPart>().Single();
        Assert.Equal("call_client_1", toolCall.ToolCallId);
        Assert.Equal("video_read", toolCall.ToolName);
        Assert.False(toolCall.ProviderExecuted);
        JsonAssert.Equal(
            JsonNode.Parse(toolCall.ArgumentsJson),
            """
            {
              "type": "read", "execution": "client", "status": "completed", "videoId": "checkout",
              "startSeconds": 1, "endSeconds": 3, "modalities": ["frames"], "frames": { "fps": 2 }, "compression": 0.05
            }
            """
        );
        JsonAssert.Equal(
            JsonNode.Parse(toolCall.ProviderMetadata!.Value.GetRawText()),
            """{"openai":{"itemId":"vrc_client_1"}}"""
        );
        var finish = parts.OfType<FinishStreamPart>().Single();
        Assert.Equal(FinishReason.ToolCalls, finish.FinishReason);
    }

    [Fact]
    [UpstreamTest(
        Id + "carries earlier video references and stored item references across turns",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public async Task Carries_earlier_video_references_and_stored_item_references_across_turns()
    {
        var capture = new OpenAICapture
        {
            ResponseJson = CreateResponsesPayload(
                """
                [{
                  "type": "message", "role": "assistant", "id": "msg_2",
                  "content": [{ "type": "output_text", "text": "It lasted 4 shots.", "annotations": [] }]
                }]
                """
            ),
        };

        static IReadOnlyDictionary<string, System.Text.Json.JsonElement> ItemId(string id) =>
            OpenAITestSupport.OpenAIOptionsJson($$"""{"itemId":"{{id}}"}""");

        await Model(capture, "gpt-6.3-astra")
            .DoGenerateAsync(
                Call(
                    [
                        new UserModelMessage([
                            VideoReference("file-abc123"),
                            new TextContentPart("Summarize the rally."),
                        ]),
                        new AssistantModelMessage([
                            new AssistantReasoningPart("Checking video.", ItemId("rs_1")),
                            new AssistantToolCallPart(
                                new GeneratedToolCall(
                                    "call_read",
                                    "video_read",
                                    """{"type":"read","execution":"server","fileId":"file-abc123","startSeconds":0,"endSeconds":4,"modalities":["frames"]}"""
                                )
                                {
                                    ProviderExecuted = true,
                                },
                                ItemId("vrc_1")
                            ),
                            new AssistantToolResultPart(
                                "call_read",
                                "video_read",
                                new ToolModelMessage(
                                    "call_read",
                                    "video_read",
                                    """{"type":"read","execution":"server","status":"completed","output":{"frames":[]}}""",
                                    false,
                                    "json"
                                ),
                                ItemId("vrco_1")
                            ),
                            new AssistantTextPart(
                                "Two players traded baseline shots.",
                                ItemId("msg_1")
                            ),
                        ]),
                        new UserModelMessage("How many shots were in the rally?"),
                    ],
                    [VideoReadTool("video_read", "server")]
                ),
                CancellationToken.None
            );

        var body = JsonNode.Parse(capture.Body)!;
        Assert.Equal("gpt-6.3-astra", body["model"]!.GetValue<string>());
        JsonAssert.Equal(
            body["input"],
            """
            [
              {
                "role": "user",
                "content": [
                  { "type": "input_video_reference", "execution": "server", "file_id": "file-abc123" },
                  { "type": "input_text", "text": "Summarize the rally." }
                ]
              },
              { "type": "item_reference", "id": "rs_1" },
              { "type": "item_reference", "id": "vrc_1" },
              { "type": "item_reference", "id": "vrco_1" },
              { "type": "item_reference", "id": "msg_1" },
              { "role": "user", "content": [{ "type": "input_text", "text": "How many shots were in the rally?" }] }
            ]
            """
        );
    }

    [Theory]
    [InlineData("gpt-6.3-astra-2026-12-01")]
    [InlineData("gpt-6.2-astra")]
    [InlineData("gpt-6-astra")]
    [InlineData("gpt-5.6")]
    [InlineData("gpt-99")]
    [InlineData("custom-model")]
    [UpstreamTest(
        Id + "rejects video understanding on %s at runtime",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public async Task Rejects_video_understanding_at_runtime(string modelId)
    {
        await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            Model(new OpenAICapture(), modelId)
                .DoGenerateAsync(
                    Call(VideoQuestion("file-abc123", "Describe this video.")),
                    CancellationToken.None
                )
        );

        await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            Model(new OpenAICapture(), modelId)
                .DoGenerateAsync(
                    Call(
                        [new UserModelMessage("Describe this video.")],
                        [VideoReadTool("video_read", "server")]
                    ),
                    CancellationToken.None
                )
        );
    }
}
