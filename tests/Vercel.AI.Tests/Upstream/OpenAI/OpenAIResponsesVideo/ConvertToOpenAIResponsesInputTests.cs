// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.ConvertToOpenAIResponsesInput.ConvertToOpenAIResponsesInputSupport;

namespace Vercel.AI.Tests.OpenAIResponsesVideo;

/// <summary>Port of <c>openai-responses-video.test.ts</c> &gt; <c>OpenAI Responses video understanding &gt; convertToOpenAIResponsesInput</c>.</summary>
public sealed class ConvertToOpenAIResponsesInputTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-video.test.ts::OpenAI Responses video understanding > convertToOpenAIResponsesInput::";

    private static OpenAIResponsesLanguageModel.ResponsesInput Convert(
        IReadOnlyList<ModelMessage> prompt,
        bool store,
        bool supportsVideoUnderstanding = false,
        string? videoReadToolName = null,
        string? videoReadExecution = null,
        IReadOnlyList<string>? fileIdPrefixes = null
    ) =>
        OpenAIResponsesLanguageModel.ConvertInput(
            prompt,
            "developer",
            false,
            null,
            "openai",
            false,
            store,
            toolNameMapping: TestToolNameMapping,
            videoReadToolName: videoReadToolName,
            videoReadExecution: videoReadExecution,
            supportsVideoUnderstanding: supportsVideoUnderstanding,
            fileIdPrefixes: fileIdPrefixes
        );

    private static FileContentPart VideoReference(
        string reference,
        string mediaType = "video/mp4",
        string? optionsJson = null
    ) =>
        FileContentPart.FromProviderReference(
            mediaType,
            new Dictionary<string, string> { ["openai"] = reference },
            providerOptions: optionsJson == null ? null : Options("openai", optionsJson)
        );

    private static ModelMessage[] OneUserMessage(params UserContentPart[] parts) =>
        [new UserModelMessage(parts)];

    private static ToolModelMessage Json(string id, string json, string? outputType = null) =>
        new(id, "video_read", json, false, outputType ?? "json");

    public static TheoryData<string, string> InvalidClientMetadata =>
        new()
        {
            {
                "json",
                """{"type":"metadata","output":{"durationSeconds":2,"width":100,"height":100,"hasAudio":false}}"""
            },
            { "json", """{"type":"metadata","execution":"server","output":"Unknown video."}""" },
            { "error-text", "Error: private decoder detail" },
        };

    [Theory]
    [MemberData(nameof(InvalidClientMetadata))]
    [UpstreamTest(
        Id + "rejects invalid client metadata before sending it",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public void Rejects_invalid_client_metadata_before_sending_it(string outputType, string value)
    {
        Assert.ThrowsAny<Exception>(() =>
            Convert(
                [
                    Assistant(
                        ToolCall(
                            "call_meta",
                            "video_read",
                            """{"type":"metadata","execution":"client"}"""
                        )
                    ),
                    Json("call_meta", value, outputType),
                ],
                false,
                videoReadToolName: "video_read"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "converts hosted video provider references to server input_video_reference",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public void Converts_hosted_video_provider_references_to_server_input_video_reference()
    {
        var result = Convert(
            OneUserMessage(
                VideoReference("file-abc123"),
                new TextContentPart("Where did each shot land?")
            ),
            true,
            supportsVideoUnderstanding: true,
            videoReadExecution: "server"
        );

        AssertInput(
            """
            [{
              "role": "user",
              "content": [
                { "type": "input_video_reference", "execution": "server", "file_id": "file-abc123" },
                { "type": "input_text", "text": "Where did each shot land?" }
              ]
            }]
            """,
            result.Input
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Id + "converts legacy file-id strings to server input_video_reference",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public void Converts_legacy_file_id_strings_to_server_input_video_reference()
    {
        var result = Convert(
            OneUserMessage(FileContentPart.FromBase64("video/mp4", "file-legacy123")),
            true,
            supportsVideoUnderstanding: true,
            fileIdPrefixes: ["file-"]
        );

        AssertInput(
            """
            [{
              "role": "user",
              "content": [
                { "type": "input_video_reference", "execution": "server", "file_id": "file-legacy123" }
              ]
            }]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "converts client video references with explicit or inherited client execution",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public void Converts_client_video_references_with_explicit_or_inherited_client_execution()
    {
        var explicitResult = Convert(
            OneUserMessage(
                VideoReference("checkout", "video", """{"execution":"client"}"""),
                new TextContentPart("What happens at 0:02?")
            ),
            false,
            supportsVideoUnderstanding: true,
            videoReadExecution: "client"
        );

        AssertInput(
            """
            [{
              "role": "user",
              "content": [
                { "type": "input_video_reference", "execution": "client", "video_id": "checkout" },
                { "type": "input_text", "text": "What happens at 0:02?" }
              ]
            }]
            """,
            explicitResult.Input
        );

        var inherited = Convert(
            OneUserMessage(VideoReference("checkout")),
            false,
            supportsVideoUnderstanding: true,
            videoReadExecution: "client"
        );

        AssertInput(
            """
            [{
              "role": "user",
              "content": [
                { "type": "input_video_reference", "execution": "client", "video_id": "checkout" }
              ]
            }]
            """,
            inherited.Input
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "preserves part order in mixed user messages containing text, image, and video",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public void Preserves_part_order_in_mixed_user_messages_containing_text_image_and_video()
    {
        var result = Convert(
            OneUserMessage(
                new TextContentPart("Compare the clip with this frame:"),
                VideoReference("file-vid1"),
                new FileContentPart("image/png", "https://example.com/frame.png", null, null),
                new TextContentPart("And check this second clip:"),
                VideoReference("file-vid2")
            ),
            true,
            supportsVideoUnderstanding: true
        );

        AssertInput(
            """
            [{
              "role": "user",
              "content": [
                { "type": "input_text", "text": "Compare the clip with this frame:" },
                { "type": "input_video_reference", "execution": "server", "file_id": "file-vid1" },
                { "type": "input_image", "image_url": "https://example.com/frame.png" },
                { "type": "input_text", "text": "And check this second clip:" },
                { "type": "input_video_reference", "execution": "server", "file_id": "file-vid2" }
              ]
            }]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "rejects unsupported video input forms and execution mismatches",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public void Rejects_unsupported_video_input_forms_and_execution_mismatches()
    {
        Assert.Throws<UnsupportedFunctionalityException>(() =>
            Convert(
                OneUserMessage(new FileContentPart("video/mp4", null, [0, 1, 2, 3], null)),
                true,
                supportsVideoUnderstanding: true
            )
        );

        Assert.Throws<UnsupportedFunctionalityException>(() =>
            Convert(
                OneUserMessage(
                    new FileContentPart("video/mp4", "https://example.com/clip.mp4", null, null)
                ),
                true,
                supportsVideoUnderstanding: true
            )
        );

        Assert.Throws<UnsupportedFunctionalityException>(() =>
            Convert(
                OneUserMessage(
                    VideoReference("file-abc123", optionsJson: """{"execution":"server"}""")
                ),
                true,
                supportsVideoUnderstanding: true,
                videoReadExecution: "client"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "warns and omits promptCacheBreakpoint on video references",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public void Warns_and_omits_promptCacheBreakpoint_on_video_references()
    {
        var result = Convert(
            OneUserMessage(
                VideoReference(
                    "file-abc123",
                    optionsJson: """{"promptCacheBreakpoint":{"mode":"explicit"}}"""
                )
            ),
            true,
            supportsVideoUnderstanding: true
        );

        AssertInput(
            """
            [{
              "role": "user",
              "content": [
                { "type": "input_video_reference", "execution": "server", "file_id": "file-abc123" }
              ]
            }]
            """,
            result.Input
        );
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("promptCacheBreakpoint on video inputs", warning.Feature);
        Assert.Equal(
            "OpenAI input_video_reference items do not support prompt_cache_breakpoint.",
            warning.Details
        );
    }

    [Fact]
    [UpstreamTest(
        Id
            + "replays stateless hosted video calls and outputs preserving compression and media URLs",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public void Replays_stateless_hosted_video_calls_and_outputs_preserving_compression_and_media_URLs()
    {
        static AssistantToolResultPart Result(string callId, string itemId, string json) =>
            new(
                callId,
                "video_read",
                Json(callId, json),
                Options("openai", $$"""{"itemId":"{{itemId}}"}""")
            );

        var result = Convert(
            [
                new UserModelMessage([
                    VideoReference("file-abc123"),
                    new TextContentPart("Where did each shot land?"),
                ]),
                Assistant(
                    ToolCall(
                        "call_meta",
                        "video_read",
                        """{"type":"metadata","execution":"server","fileId":"file-abc123"}""",
                        """{"itemId":"vmc_1"}""",
                        providerExecuted: true
                    ),
                    Result(
                        "call_meta",
                        "vmco_1",
                        """{"type":"metadata","execution":"server","output":{"durationSeconds":12,"width":1920,"height":1080,"sourceFps":30,"hasAudio":true}}"""
                    ),
                    ToolCall(
                        "call_read",
                        "video_read",
                        """{"type":"read","execution":"server","status":"completed","fileId":"file-abc123","startSeconds":1,"endSeconds":3,"modalities":["frames","audio"],"frames":{"fps":2,"crop":{"x":10,"y":20,"width":1000,"height":600},"size":{"width":768,"height":432}},"compression":0.05}""",
                        """{"itemId":"vrc_1"}""",
                        providerExecuted: true
                    ),
                    Result(
                        "call_read",
                        "vrco_1",
                        """{"type":"read","execution":"server","status":"completed","output":{"frames":[{"timestampSeconds":1,"imageUrl":"data:image/jpeg;base64,frame1"}],"audio":{"startSeconds":1,"audioUrl":"data:audio/pcm;base64,pcm1"}}}"""
                    ),
                    new AssistantTextPart("The first shot landed near the baseline.")
                ),
                new UserModelMessage("What happened right after that?"),
            ],
            false,
            supportsVideoUnderstanding: true,
            videoReadToolName: "video_read",
            videoReadExecution: "server"
        );

        AssertInput(
            """
            [
              {
                "role": "user",
                "content": [
                  { "type": "input_video_reference", "execution": "server", "file_id": "file-abc123" },
                  { "type": "input_text", "text": "Where did each shot land?" }
                ]
              },
              { "type": "video_metadata_call", "id": "vmc_1", "call_id": "call_meta", "execution": "server", "file_id": "file-abc123" },
              {
                "type": "video_metadata_call_output", "id": "vmco_1", "call_id": "call_meta", "execution": "server",
                "output": { "duration_seconds": 12, "width": 1920, "height": 1080, "source_fps": 30, "has_audio": true }
              },
              {
                "type": "video_read_call", "id": "vrc_1", "call_id": "call_read", "execution": "server", "status": "completed",
                "file_id": "file-abc123", "start_seconds": 1, "end_seconds": 3, "modalities": ["frames", "audio"],
                "frames": { "fps": 2, "crop": { "x": 10, "y": 20, "width": 1000, "height": 600 }, "size": { "width": 768, "height": 432 } },
                "compression": 0.05
              },
              {
                "type": "video_read_call_output", "id": "vrco_1", "call_id": "call_read", "execution": "server", "status": "completed",
                "output": {
                  "frames": [{ "timestamp_seconds": 1, "image_url": "data:image/jpeg;base64,frame1" }],
                  "audio": { "start_seconds": 1, "audio_url": "data:audio/pcm;base64,pcm1" }
                }
              },
              { "role": "assistant", "content": "The first shot landed near the baseline." },
              { "role": "user", "content": [{ "type": "input_text", "text": "What happened right after that?" }] }
            ]
            """,
            result.Input
        );
    }

    [Theory]
    [InlineData("text", "Request a shorter clip.", "Request a shorter clip.")]
    [InlineData(
        "error-text",
        "Error: private decoder detail",
        "The requested video segment is unavailable."
    )]
    [UpstreamTest(
        Id + "converts client video $outputType results",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public void Converts_client_video_results(string outputType, string value, string expected)
    {
        var result = Convert(
            [
                new UserModelMessage([
                    VideoReference("checkout"),
                    new TextContentPart("Inspect checkout"),
                ]),
                Assistant(
                    ToolCall(
                        "call_meta",
                        "video_read",
                        """{"type":"metadata","execution":"client","videoId":"checkout"}""",
                        """{"itemId":"vmc_1"}"""
                    ),
                    ToolCall(
                        "call_read",
                        "video_read",
                        """{"type":"read","execution":"client","status":"completed","videoId":"checkout","startSeconds":1,"endSeconds":3,"modalities":["frames","audio"],"frames":{"fps":2,"size":{"width":768,"height":432}},"compression":0.05}""",
                        """{"itemId":"vrc_1"}"""
                    ),
                    ToolCall(
                        "call_err",
                        "video_read",
                        """{"type":"read","execution":"client","status":"completed","videoId":"checkout","startSeconds":3,"endSeconds":100,"modalities":["frames"]}""",
                        """{"itemId":"vrc_2"}"""
                    )
                ),
                Json(
                    "call_meta",
                    """{"type":"metadata","output":{"durationSeconds":12,"width":1920,"height":1080,"sourceFps":30,"hasAudio":true}}"""
                ),
                Json(
                    "call_read",
                    """{"type":"read","output":{"frames":[{"timestampSeconds":1,"imageUrl":"data:image/jpeg;base64,abc"}],"audio":{"startSeconds":1,"audioUrl":"data:audio/wav;base64,def"}}}"""
                ),
                new ToolModelMessage("call_err", "video_read", value, false, outputType),
            ],
            false,
            supportsVideoUnderstanding: true,
            videoReadToolName: "video_read",
            videoReadExecution: "client"
        );

        var lastThree = new System.Text.Json.Nodes.JsonArray([
            .. result.Input.TakeLast(3).Select(item => item!.DeepClone()),
        ]);
        AssertInput(
            $$"""
            [
              {
                "type": "video_metadata_call_output", "call_id": "call_meta", "execution": "client",
                "output": { "duration_seconds": 12, "width": 1920, "height": 1080, "source_fps": 30, "has_audio": true }
              },
              {
                "type": "video_read_call_output", "call_id": "call_read", "execution": "client", "status": "completed",
                "output": {
                  "frames": [{ "timestamp_seconds": 1, "image_url": "data:image/jpeg;base64,abc" }],
                  "audio": { "start_seconds": 1, "audio_url": "data:audio/wav;base64,def" }
                }
              },
              {
                "type": "video_read_call_output", "call_id": "call_err", "execution": "client", "status": "completed",
                "output": {{JsonSerializer.Serialize(expected)}}
              }
            ]
            """,
            lastThree
        );
    }
}
