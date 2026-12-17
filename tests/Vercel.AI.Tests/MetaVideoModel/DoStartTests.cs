// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.MetaVideoModel.MetaVideoModelTestSupport;

namespace Vercel.AI.Tests.MetaVideoModel;

/// <summary>Port of <c>meta-video-model.test.ts</c> &gt; <c>MetaVideoModel</c> &gt; <c>doStart</c>.</summary>
public sealed class DoStartTests
{
    private const string Id = Prefix + " > doStart::";

    [Fact]
    [UpstreamTest(
        Id + "creates a video job and returns operation and initial metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Creates_a_video_job_and_returns_operation_and_initial_metadata()
    {
        var server = new Server();
        server.Json(VideosUrl, QueuedJob, ("x-request-id", "req_create_1"));
        var testDate = new DateTime(2026, 12, 16, 0, 0, 0, DateTimeKind.Utc);

        var result = await CreateTimedModel(server.Handler, testDate)
            .DoStartAsync(
                Call(
                    duration: 4,
                    aspectRatio: "16:9",
                    headers: Headers("x-custom-header", "custom")
                ),
                CancellationToken.None
            );

        var call = server.Calls[0];
        Assert.Equal(VideosUrl, call.Uri.AbsoluteUri);
        Assert.Equal("Bearer test-api-key", call.Header("authorization"));
        Assert.StartsWith("application/json", call.Header("content-type"));
        Assert.Equal("custom", call.Header("x-custom-header"));
        Assert.Contains("ai-sdk-meta/0.0.0-test", call.Header("user-agent"));
        AssertJson(
            "{\"model\":\"muse-video-2.0\",\"prompt\":\""
                + PromptText
                + "\",\"duration\":4,\"ratio\":\"16:9\"}",
            call.Text
        );
        AssertJson(BaseOperation, Assert.IsType<JsonElement>(result.Operation));
        Assert.Empty(result.Warnings);
        AssertJson(
            "{\"meta\":{\"id\":\"video_abc123\",\"status\":\"queued\",\"seconds\":10,\"size\":\"1280x720\",\"createdAt\":1797465600,\"referenceVideoCount\":0,\"hasPreviousVideo\":false}}",
            result.ProviderMetadata!.Value
        );
        Assert.Equal(testDate, result.Response.Timestamp);
        Assert.Equal("muse-video-2.0", result.Response.ModelId);
        Assert.NotNull(result.Response.Headers!["content-length"]);
        Assert.Equal("application/json", result.Response.Headers["content-type"]);
        Assert.Equal("req_create_1", result.Response.Headers["x-request-id"]);
    }

    [Theory]
    [InlineData("1280x720", "16:9")]
    [InlineData("720x1280", "9:16")]
    [InlineData("960x720", "4:3")]
    [InlineData("720x960", "3:4")]
    [InlineData("720x720", "1:1")]
    [InlineData("1680x720", "21:9")]
    [UpstreamTest(
        Id + "maps documented 720p resolution %s to resolution 720p and ratio %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Maps_documented_720p_resolution_to_resolution_720p_and_ratio(
        string resolution,
        string expectedRatio
    )
    {
        var server = new Server();
        server.RespondWithQueuedJob();

        var result = await CreateModel(server.Handler)
            .DoStartAsync(Call(resolution: resolution), CancellationToken.None);

        Assert.Empty(result.Warnings);
        AssertJson(
            "{\"model\":\"muse-video-2.0\",\"prompt\":\""
                + PromptText
                + "\",\"resolution\":\"720p\",\"ratio\":\""
                + expectedRatio
                + "\"}",
            server.Calls[0].Text
        );
    }

    [Fact]
    [UpstreamTest(
        Id
            + "maps camelCase Meta provider options to snake_case wire fields, overriding standard options",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Maps_camelCase_Meta_provider_options_to_snake_case_wire_fields_overriding_standard_options()
    {
        var server = new Server();
        server.RespondWithQueuedJob();

        var result = await CreateModel(server.Handler)
            .DoStartAsync(
                Call(
                    duration: 6,
                    aspectRatio: "16:9",
                    resolution: "1280x720",
                    meta: """
                    {
                      "ratio": "9:16",
                      "resolution": "720p",
                      "safetyIdentifier": "user-hash-123",
                      "referenceImages": [
                        { "fileId": "file-img-1" },
                        { "imageUrl": "https://example.com/cat.png" }
                      ],
                      "referenceVideos": [
                        { "videoId": "video_prev_1" },
                        { "fileId": "file-vid-2" },
                        { "videoUrl": "https://example.com/clip.mp4" }
                      ],
                      "referenceAudios": [
                        { "fileId": "file-aud-1" },
                        { "audioUrl": "https://example.com/voice.wav" }
                      ],
                      "previousVideo": { "videoId": "video_shot_1" }
                    }
                    """
                ),
                CancellationToken.None
            );

        Assert.Empty(result.Warnings);
        AssertJson(
            """
            {
              "model": "muse-video-2.0",
              "prompt": "A lighthouse keeper climbs the spiral stairs at dawn.",
              "duration": 6,
              "ratio": "9:16",
              "resolution": "720p",
              "safety_identifier": "user-hash-123",
              "reference_images": [
                { "file_id": "file-img-1" },
                { "image_url": "https://example.com/cat.png" }
              ],
              "reference_videos": [
                { "video_id": "video_prev_1" },
                { "file_id": "file-vid-2" },
                { "video_url": "https://example.com/clip.mp4" }
              ],
              "reference_audios": [
                { "file_id": "file-aud-1" },
                { "audio_url": "https://example.com/voice.wav" }
              ],
              "previous_video": { "video_id": "video_shot_1" }
            }
            """,
            server.Calls[0].Text
        );
        AssertJson(
            "{\"videoId\":\"video_abc123\",\"referenceVideoCount\":3,\"hasPreviousVideo\":true}",
            Assert.IsType<JsonElement>(result.Operation)
        );
        var meta = result.ProviderMetadata!.Value.GetProperty("meta");
        Assert.Equal(3, meta.GetProperty("referenceVideoCount").GetInt32());
        Assert.True(meta.GetProperty("hasPreviousVideo").GetBoolean());
    }

    [Fact]
    [UpstreamTest(
        Id
            + "maps standard image, frameImages, and inputReferences before provider options and warns on unusable inputs",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Maps_standard_image_frameImages_and_inputReferences_before_provider_options_and_warns_on_unusable_inputs()
    {
        var server = new Server();
        server.RespondWithQueuedJob();
        var png = VideoModelFile.FromFile([137, 80, 78, 71], "image/png");

        var result = await CreateModel(server.Handler)
            .DoStartAsync(
                Call(
                    image: png,
                    frameImages:
                    [
                        new VideoFrameFile(png, "first_frame"),
                        new VideoFrameFile(
                            VideoModelFile.FromUrl("https://example.com/last.png", "image/png"),
                            "last_frame"
                        ),
                    ],
                    inputReferences:
                    [
                        VideoModelFile.FromUrl("https://example.com/ref-img.png", "image/png"),
                        VideoModelFile.FromUrl("https://example.com/ref-vid.mp4", "video/mp4"),
                        VideoModelFile.FromUrl("https://example.com/ref-aud.wav", "audio/wav"),
                        VideoModelFile.FromUrl("https://example.com/untyped-ref.png"),
                        VideoModelFile.FromUrl("https://example.com/doc.pdf", "application/pdf"),
                    ],
                    meta: """
                    {
                      "referenceImages": [{ "fileId": "file-img-extra" }],
                      "referenceVideos": [{ "videoId": "video_extra" }],
                      "referenceAudios": [{ "fileId": "file-aud-extra" }]
                    }
                    """
                ),
                CancellationToken.None
            );

        AssertJson(
            """
            {
              "model": "muse-video-2.0",
              "prompt": "A lighthouse keeper climbs the spiral stairs at dawn.",
              "reference_images": [
                { "image_url": "data:image/png;base64,iVBORw==" },
                { "image_url": "https://example.com/ref-img.png" },
                { "image_url": "https://example.com/untyped-ref.png" },
                { "file_id": "file-img-extra" }
              ],
              "reference_videos": [
                { "video_url": "https://example.com/ref-vid.mp4" },
                { "video_id": "video_extra" }
              ],
              "reference_audios": [
                { "audio_url": "https://example.com/ref-aud.wav" },
                { "file_id": "file-aud-extra" }
              ]
            }
            """,
            server.Calls[0].Text
        );
        AssertJson(
            "{\"videoId\":\"video_abc123\",\"referenceVideoCount\":2,\"hasPreviousVideo\":false}",
            Assert.IsType<JsonElement>(result.Operation)
        );
        Assert.Equal(
            [
                ("unsupported", "frameImages"),
                ("compatibility", "inputReferences"),
                ("unsupported", "inputReferences"),
            ],
            result.Warnings.Select(warning => (warning.Type, warning.Feature!)).ToArray()
        );
    }

    [Fact]
    [UpstreamTest(
        Id
            + "warns on unsupported standard options and accepts fixed fps 24 and generateAudio true",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Warns_on_unsupported_standard_options_and_accepts_fixed_fps_24_and_generateAudio_true()
    {
        var server = new Server();
        server.RespondWithQueuedJob();
        var model = CreateModel(server.Handler);

        var fixedResult = await model.DoStartAsync(
            Call(fps: 24, generateAudio: true),
            CancellationToken.None
        );
        Assert.Empty(fixedResult.Warnings);

        var unsupportedResult = await model.DoStartAsync(
            Call(
                n: 2,
                fps: 30,
                seed: 42,
                generateAudio: false,
                aspectRatio: "adaptive",
                resolution: "1920x1080"
            ),
            CancellationToken.None
        );

        Assert.Equal(
            ["n", "fps", "seed", "generateAudio", "resolution", "aspectRatio"],
            unsupportedResult
                .Warnings.Where(warning => warning.Type == "unsupported")
                .Select(warning => warning.Feature!)
                .ToArray()
        );
        AssertJson(
            "{\"model\":\"muse-video-2.0\",\"prompt\":\"" + PromptText + "\"}",
            server.Calls[1].Text
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "propagates create-time 400 content_policy_violation errors as non-retryable",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Propagates_create_time_400_content_policy_violation_errors_as_non_retryable()
    {
        var server = new Server();
        server.Error(
            VideosUrl,
            400,
            """
            {
              "error": {
                "message": "Reference image rejected by content policy.",
                "type": "invalid_request_error",
                "param": "reference_images",
                "code": "content_policy_violation"
              }
            }
            """
        );

        var error = await Assert.ThrowsAnyAsync<ApiException>(() =>
            CreateModel(server.Handler).DoStartAsync(Call(), CancellationToken.None)
        );

        Assert.Equal(400, error.StatusCode);
        Assert.False(error.IsRetryable);
        Assert.Equal("Reference image rejected by content policy.", error.Message);
        var data = Assert.IsType<JsonElement>(error.ErrorData).GetProperty("error");
        Assert.Equal("content_policy_violation", data.GetProperty("code").GetString());
        Assert.Equal("reference_images", data.GetProperty("param").GetString());
    }

    [Fact]
    [UpstreamTest(
        Id + "rejects create responses without an id",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_create_responses_without_an_id()
    {
        var server = new Server();
        server.Json(VideosUrl, "{\"status\":\"queued\"}");

        await Assert.ThrowsAsync<InvalidResponseDataException>(() =>
            CreateModel(server.Handler).DoStartAsync(Call(), CancellationToken.None)
        );
    }
}
