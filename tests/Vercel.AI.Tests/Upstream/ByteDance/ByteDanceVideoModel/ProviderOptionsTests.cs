// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceFixture;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceVideoModel.ByteDanceVideoModelFixture;

namespace Vercel.AI.Tests.Upstream.ByteDance.ByteDanceVideoModel;

/// <summary>Port of <c>bytedance-video-model.test.ts</c> &gt; <c>ByteDanceVideoModel</c> &gt; <c>Provider Options</c>.</summary>
public sealed class ProviderOptionsTests
{
    private const string Prefix =
        "packages/bytedance/src/bytedance-video-model.test.ts::ByteDanceVideoModel > Provider Options::";

    [Fact]
    [UpstreamTest(Prefix + "should pass watermark option", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_watermark_option()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(Start(options: "{\"watermark\":true}"), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"watermark\":true"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass generateAudio as generate_audio",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_generateAudio_as_generate_audio()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(Start(options: "{\"generateAudio\":true}"), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"generate_audio\":true"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map the top-level generateAudio option",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_the_top_level_generateAudio_option()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(Start(generateAudio: true), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"generate_audio\":true"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should let the top-level generateAudio override the legacy provider option",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_let_the_top_level_generateAudio_override_the_legacy_provider_option()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(
                Start(generateAudio: false, options: "{\"generateAudio\":true}"),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"generate_audio\":false"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass cameraFixed as camera_fixed",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_cameraFixed_as_camera_fixed()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(Start(options: "{\"cameraFixed\":true}"), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"camera_fixed\":true"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass returnLastFrame as return_last_frame",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_returnLastFrame_as_return_last_frame()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(Start(options: "{\"returnLastFrame\":true}"), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"return_last_frame\":true"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass serviceTier as service_tier",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_serviceTier_as_service_tier()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(Start(options: "{\"serviceTier\":\"flex\"}"), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"service_tier\":\"flex\""));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass omniReferenceTaskType and outputFormat in snake_case",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_omniReferenceTaskType_and_outputFormat_in_snake_case()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(
                Start(options: "{\"omniReferenceTaskType\":\"edit\",\"outputFormat\":\"mov\"}"),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            Body(handler),
            StartBody(",\"omni_reference_task_type\":\"edit\",\"output_format\":\"mov\"")
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should pass draft option", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_draft_option()
    {
        var handler = VideoHandler();
        await VideoModel(handler, "seedance-1-5-pro-251215")
            .DoStartAsync(Start(options: "{\"draft\":true}"), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"draft\":true", "seedance-1-5-pro-251215"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should add last frame image with role",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_add_last_frame_image_with_role()
    {
        var content = await StartContent(
                Start(
                    image: VideoModelFile.FromUrl("https://example.com/first-frame.png"),
                    options: "{\"lastFrameImage\":\"https://example.com/last-frame.png\"}"
                )
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("image_url", "https://example.com/first-frame.png", "first_frame")
                + ","
                + Part("image_url", "https://example.com/last-frame.png", "last_frame")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should add last frame image from frameImages last_frame with role",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_add_last_frame_image_from_frameImages_last_frame_with_role()
    {
        var content = await StartContent(
                Start(
                    image: VideoModelFile.FromUrl("https://example.com/first-frame.png"),
                    frames: Frames(("https://example.com/last-frame.png", "last_frame"))
                )
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("image_url", "https://example.com/first-frame.png", "first_frame")
                + ","
                + Part("image_url", "https://example.com/last-frame.png", "last_frame")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should prefer frameImages last_frame over providerOptions.bytedance.lastFrameImage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_prefer_frameImages_last_frame_over_providerOptions_bytedance_lastFrameImage()
    {
        var content = await StartContent(
                Start(
                    image: VideoModelFile.FromUrl("https://example.com/first-frame.png"),
                    frames: Frames(("https://example.com/new-last.png", "last_frame")),
                    options: "{\"lastFrameImage\":\"https://example.com/legacy-last.png\"}"
                )
            )
            .ConfigureAwait(false);
        Assert.Contains(content.AsArray(), part =>
            JsonNode.DeepEquals(
                part,
                JsonNode.Parse(Part("image_url", "https://example.com/new-last.png", "last_frame"))
            )
        );
        Assert.DoesNotContain("legacy-last.png", content.ToJsonString(), StringComparison.Ordinal);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use frameImages first_frame as the starting image",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_frameImages_first_frame_as_the_starting_image()
    {
        var content = await StartContent(
                Start(frames: Frames(("https://example.com/first-frame.png", "first_frame")))
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("image_url", "https://example.com/first-frame.png", null)
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should prefer frameImages first_frame over the legacy image option",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_prefer_frameImages_first_frame_over_the_legacy_image_option()
    {
        var content = await StartContent(
                Start(
                    image: VideoModelFile.FromUrl("https://example.com/legacy-image.png"),
                    frames: Frames(
                        ("https://example.com/first-frame.png", "first_frame"),
                        ("https://example.com/last-frame.png", "last_frame")
                    )
                )
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("image_url", "https://example.com/first-frame.png", "first_frame")
                + ","
                + Part("image_url", "https://example.com/last-frame.png", "last_frame")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should send only last_frame when only last_frame is provided without a legacy image",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_only_last_frame_when_only_last_frame_is_provided_without_a_legacy_image()
    {
        var content = await StartContent(
                Start(frames: Frames(("https://example.com/last-frame.png", "last_frame")))
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("image_url", "https://example.com/last-frame.png", "last_frame")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should add reference images from inputReferences with role",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_add_reference_images_from_inputReferences_with_role()
    {
        var content = await StartContent(
                Start(
                    references: new[]
                    {
                        VideoModelFile.FromUrl("https://example.com/ref1.png", "image/png"),
                        VideoModelFile.FromUrl("https://example.com/ref2.png", "image/png"),
                    }
                ),
                "seedance-1-0-lite-i2v-250428"
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("image_url", "https://example.com/ref1.png", "reference_image")
                + ","
                + Part("image_url", "https://example.com/ref2.png", "reference_image")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should treat a start image as a reference image when combining it with inputReferences",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_treat_a_start_image_as_a_reference_image_when_combining_it_with_inputReferences()
    {
        var content = await StartContent(
                Start(
                    image: VideoModelFile.FromUrl("https://example.com/start.png", "image/png"),
                    references: new[]
                    {
                        VideoModelFile.FromUrl("https://example.com/reference.png", "image/png"),
                    }
                )
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("image_url", "https://example.com/start.png", "reference_image")
                + ","
                + Part("image_url", "https://example.com/reference.png", "reference_image")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should add a reference video from inputReferences with video media type",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_add_a_reference_video_from_inputReferences_with_video_media_type()
    {
        var content = await StartContent(
                Start(
                    references: new[]
                    {
                        VideoModelFile.FromUrl("https://example.com/a.mp4", "video/mp4"),
                    }
                )
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("video_url", "https://example.com/a.mp4", "reference_video")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should add a reference audio from inputReferences with audio media type",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_add_a_reference_audio_from_inputReferences_with_audio_media_type()
    {
        var content = await StartContent(
                Start(
                    references: new[]
                    {
                        VideoModelFile.FromUrl("https://example.com/a.mp3", "audio/mpeg"),
                    }
                ),
                "dreamina-seedance-2-6-261215"
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("audio_url", "https://example.com/a.mp3", "reference_audio")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should add a reference image from inputReferences with image media type",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_add_a_reference_image_from_inputReferences_with_image_media_type()
    {
        var content = await StartContent(
                Start(
                    references: new[]
                    {
                        VideoModelFile.FromUrl("https://example.com/a.png", "image/png"),
                    }
                )
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("image_url", "https://example.com/a.png", "reference_image")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should route a mix of video and image inputReferences by media type",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_route_a_mix_of_video_and_image_inputReferences_by_media_type()
    {
        var content = await StartContent(
                Start(
                    references: new[]
                    {
                        VideoModelFile.FromUrl("https://example.com/a.mp4", "video/mp4"),
                        VideoModelFile.FromUrl("https://example.com/b.png", "image/png"),
                    }
                )
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("video_url", "https://example.com/a.mp4", "reference_video")
                + ","
                + Part("image_url", "https://example.com/b.png", "reference_image")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should warn when a URL inputReference has no mediaType and treat it as an image reference",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_warn_when_a_URL_inputReference_has_no_mediaType_and_treat_it_as_an_image_reference()
    {
        var handler = VideoHandler();
        var result = await VideoModel(handler)
            .DoStartAsync(
                Start(references: new[] { VideoModelFile.FromUrl("https://example.com/a.mp4") }),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "unsupported"
            && warning.Feature == "inputReferences"
            && warning.Details
                == "ByteDance requires an explicit mediaType to route URL references as video, audio or image. Pass { data: url, mediaType: \"video/mp4\" } for video references. The reference was treated as an image."
        );
        JsonAssert.Equal(
            Body(handler)["content"],
            "["
                + TextPart
                + ","
                + Part("image_url", "https://example.com/a.mp4", "reference_image")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should prefer inputReferences over providerOptions.bytedance.referenceImages",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_prefer_inputReferences_over_providerOptions_bytedance_referenceImages()
    {
        var content = await StartContent(
                Start(
                    references: new[] { VideoModelFile.FromUrl("https://example.com/new-ref.png") },
                    options: "{\"referenceImages\":[\"https://example.com/legacy-ref.png\"]}"
                ),
                "seedance-1-0-lite-i2v-250428"
            )
            .ConfigureAwait(false);
        Assert.Contains(content.AsArray(), part =>
            JsonNode.DeepEquals(
                part,
                JsonNode.Parse(
                    Part("image_url", "https://example.com/new-ref.png", "reference_image")
                )
            )
        );
        Assert.DoesNotContain("legacy-ref.png", content.ToJsonString(), StringComparison.Ordinal);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should add reference images with role",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_add_reference_images_with_role()
    {
        var content = await StartContent(
                Start(
                    options: "{\"referenceImages\":[\"https://example.com/ref1.png\",\"https://example.com/ref2.png\",\"https://example.com/ref3.png\"]}"
                ),
                "seedance-1-0-lite-i2v-250428"
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("image_url", "https://example.com/ref1.png", "reference_image")
                + ","
                + Part("image_url", "https://example.com/ref2.png", "reference_image")
                + ","
                + Part("image_url", "https://example.com/ref3.png", "reference_image")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should treat a start image as a reference image when combining it with referenceImages",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_treat_a_start_image_as_a_reference_image_when_combining_it_with_referenceImages()
    {
        var content = await StartContent(
                Start(
                    image: VideoModelFile.FromUrl("https://example.com/start.png", "image/png"),
                    options: "{\"referenceImages\":[\"https://example.com/reference.png\"]}"
                )
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("image_url", "https://example.com/start.png", "reference_image")
                + ","
                + Part("image_url", "https://example.com/reference.png", "reference_image")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should add reference videos with role",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_add_reference_videos_with_role()
    {
        var content = await StartContent(
                Start(
                    options: "{\"referenceVideos\":[\"https://example.com/ref1.mp4\",\"https://example.com/ref2.mp4\"]}"
                )
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("video_url", "https://example.com/ref1.mp4", "reference_video")
                + ","
                + Part("video_url", "https://example.com/ref2.mp4", "reference_video")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should add reference audio with role",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_add_reference_audio_with_role()
    {
        var content = await StartContent(
                Start(options: "{\"referenceAudio\":[\"https://example.com/audio.mp3\"]}")
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("audio_url", "https://example.com/audio.mp3", "reference_audio")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should add multiple reference audios",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_add_multiple_reference_audios()
    {
        var content = await StartContent(
                Start(
                    options: "{\"referenceAudio\":[\"https://example.com/audio1.mp3\",\"https://example.com/audio2.mp3\",\"https://example.com/audio3.mp3\"]}"
                )
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("audio_url", "https://example.com/audio1.mp3", "reference_audio")
                + ","
                + Part("audio_url", "https://example.com/audio2.mp3", "reference_audio")
                + ","
                + Part("audio_url", "https://example.com/audio3.mp3", "reference_audio")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should support data URI for reference audio",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_support_data_URI_for_reference_audio()
    {
        var content = await StartContent(
                Start(options: "{\"referenceAudio\":[\"data:audio/mp3;base64,SGVsbG8=\"]}")
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("audio_url", "data:audio/mp3;base64,SGVsbG8=", "reference_audio")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should support reference videos and audio together",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_support_reference_videos_and_audio_together()
    {
        var content = await StartContent(
                Start(
                    options: "{\"referenceVideos\":[\"https://example.com/ref.mp4\"],\"referenceAudio\":[\"https://example.com/audio.mp3\"]}"
                )
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            content,
            "["
                + TextPart
                + ","
                + Part("video_url", "https://example.com/ref.mp4", "reference_video")
                + ","
                + Part("audio_url", "https://example.com/audio.mp3", "reference_audio")
                + "]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass through additional options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_through_additional_options()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(
                Start(options: "{\"custom_param\":\"custom_value\",\"another_param\":123}"),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            Body(handler),
            StartBody(",\"custom_param\":\"custom_value\",\"another_param\":123")
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not pass legacy poll options through to the request body",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_pass_legacy_poll_options_through_to_the_request_body()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(
                Start(options: "{\"pollIntervalMs\":1000,\"pollTimeoutMs\":600000}"),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(""));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should warn that legacy poll options are ignored",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_warn_that_legacy_poll_options_are_ignored()
    {
        var result = await VideoModel(VideoHandler())
            .DoStartAsync(
                Start(options: "{\"pollIntervalMs\":1000,\"pollTimeoutMs\":600000}"),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        Assert.Collection(
            result.Warnings,
            warning => AssertDeprecated(warning, "pollIntervalMs"),
            warning => AssertDeprecated(warning, "pollTimeoutMs")
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not warn when no legacy poll options are provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_warn_when_no_legacy_poll_options_are_provided()
    {
        Assert.Empty(
            (
                await VideoModel(VideoHandler())
                    .DoStartAsync(Start(), CancellationToken.None)
                    .ConfigureAwait(false)
            ).Warnings
        );
    }
}
