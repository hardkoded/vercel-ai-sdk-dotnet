// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;
using static Vercel.AI.Tests.Upstream.KlingAI.KlingAIV4Video.KlingAIV4VideoSupport;

namespace Vercel.AI.Tests.Upstream.KlingAI.KlingAIV4Video;

/// <summary>Port of <c>klingai-v4-video.test.ts</c> &gt; <c>KlingAIVideoModel (Kling 4.0+)</c> &gt; <c>doStart</c>.</summary>
public sealed class DoStartTests
{
    private const string Prefix =
        "packages/klingai/src/klingai-v4-video.test.ts::KlingAIVideoModel (Kling 4.0+) > doStart::";

    [Fact]
    [UpstreamTest(
        Prefix
            + "routes text-only prompts to /text-to-video/kling-4.0 with integer duration and mapped resolution",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task routes_text_only_prompts_to_text_to_video_kling_4_0_with_integer_duration_and_mapped_resolution()
    {
        var server = new Server();
        var model = CreateModel(server.Handler);

        var result = await model
            .DoStartAsync(
                Start(
                    duration: 8,
                    resolution: "3840x2160",
                    aspectRatio: "16:9",
                    webhookUrl: "https://example.com/webhook",
                    providerOptions: "{\"klingai\":{\"externalTaskId\":\"ext-v4-1\",\"watermarkEnabled\":true}}"
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        Assert.Equal(TestBaseUrl + "/text-to-video/kling-4.0", server.Calls[0].Uri.ToString());
        StrictEqual(
            server.RequestBody(),
            "{\"prompt\":\""
                + TestPrompt
                + "\",\"settings\":{\"resolution\":\"4k\",\"duration\":8,\"aspect_ratio\":\"16:9\"},\"options\":{\"callback_url\":\"https://example.com/webhook\",\"external_task_id\":\"ext-v4-1\",\"watermark_info\":{\"enabled\":true}}}"
        );
        StrictEqual(
            Node((System.Text.Json.JsonElement)result.Operation!),
            "{\"taskId\":\"v4-task-987\",\"endpointPath\":\"/text-to-video/kling-4.0\",\"apiVersion\":\"v4\"}"
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "routes keyframes without aspectRatio to /image-to-video/kling-4.0",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task routes_keyframes_without_aspectRatio_to_image_to_video_kling_4_0()
    {
        var server = new Server();
        var model = CreateModel(server.Handler);

        await model
            .DoStartAsync(
                Start(
                    frameImages:
                    [
                        new VideoFrameFile(
                            VideoModelFile.FromUrl("https://example.com/first.png"),
                            "first_frame"
                        ),
                        new VideoFrameFile(
                            VideoModelFile.FromFile(new byte[] { 1, 2, 3 }, "image/png"),
                            "last_frame"
                        ),
                    ],
                    duration: 5
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        Assert.Equal(TestBaseUrl + "/image-to-video/kling-4.0", server.Calls[0].Uri.ToString());
        StrictEqual(
            server.RequestBody(),
            "{\"contents\":[{\"type\":\"prompt\",\"text\":\""
                + TestPrompt
                + "\"},{\"type\":\"first_frame\",\"url\":\"https://example.com/first.png\",\"id\":\"frame_1\"},{\"type\":\"last_frame\",\"url\":\"AQID\",\"id\":\"last_frame\"}],\"settings\":{\"duration\":5}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "routes keyframes paired with aspectRatio to /omni-video/kling-4.0",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task routes_keyframes_paired_with_aspectRatio_to_omni_video_kling_4_0()
    {
        var server = new Server();
        var model = CreateModel(server.Handler);

        await model
            .DoStartAsync(
                Start(
                    image: VideoModelFile.FromUrl("https://example.com/start.png"),
                    aspectRatio: "9:16",
                    duration: 5
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        Assert.Equal(TestBaseUrl + "/omni-video/kling-4.0", server.Calls[0].Uri.ToString());
        StrictEqual(
            server.RequestBody(),
            "{\"contents\":[{\"type\":\"prompt\",\"text\":\""
                + TestPrompt
                + "\"},{\"type\":\"first_frame\",\"url\":\"https://example.com/start.png\",\"id\":\"frame_1\"}],\"settings\":{\"duration\":5,\"aspect_ratio\":\"9:16\"}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "routes Omni inputs (reference images, videos, elements) to /omni-video/kling-4.0",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task routes_Omni_inputs_reference_images_videos_elements_to_omni_video_kling_4_0()
    {
        var server = new Server();
        var model = CreateModel(server.Handler);

        await model
            .DoStartAsync(
                Start(
                    inputReferences:
                    [
                        VideoModelFile.FromUrl("https://example.com/ref.png", "image/png"),
                        VideoModelFile.FromUrl("https://example.com/motion.mp4", "video/mp4"),
                    ],
                    providerOptions: "{\"klingai\":{\"resolution\":\"1080p\",\"aspectRatio\":\"adaptive\",\"audio\":\"original\",\"referenceVideoType\":\"base\",\"elements\":[{\"elementId\":\"el-1\",\"id\":\"char_1\"}]}}"
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        Assert.Equal(TestBaseUrl + "/omni-video/kling-4.0", server.Calls[0].Uri.ToString());
        StrictEqual(
            server.RequestBody(),
            "{\"contents\":[{\"type\":\"prompt\",\"text\":\""
                + TestPrompt
                + "\"},{\"type\":\"refer_image\",\"url\":\"https://example.com/ref.png\",\"id\":\"image_1\"},{\"type\":\"base_video\",\"url\":\"https://example.com/motion.mp4\",\"id\":\"video_1\"},{\"type\":\"element\",\"element_id\":\"el-1\",\"id\":\"char_1\"}],\"settings\":{\"resolution\":\"1080p\",\"audio\":\"original\",\"aspect_ratio\":\"adaptive\"}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "supports explicit contents with middle_frame and custom @ids",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task supports_explicit_contents_with_middle_frame_and_custom_ids()
    {
        var server = new Server();
        var model = CreateModel(server.Handler);

        await model
            .DoStartAsync(
                Start(
                    providerOptions: "{\"klingai\":{\"contents\":[{\"type\":\"first_frame\",\"url\":\"https://example.com/f1.png\",\"id\":\"f1\"},{\"type\":\"middle_frame\",\"url\":\"https://example.com/f2.png\",\"id\":\"f2\"},{\"type\":\"last_frame\",\"url\":\"https://example.com/f3.png\",\"id\":\"f3\"}]}}"
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        Assert.Equal(TestBaseUrl + "/image-to-video/kling-4.0", server.Calls[0].Uri.ToString());
        StrictEqual(
            server.RequestBody(),
            "{\"contents\":[{\"type\":\"prompt\",\"text\":\""
                + TestPrompt
                + "\"},{\"type\":\"first_frame\",\"url\":\"https://example.com/f1.png\",\"id\":\"f1\"},{\"type\":\"middle_frame\",\"url\":\"https://example.com/f2.png\",\"id\":\"f2\"},{\"type\":\"last_frame\",\"url\":\"https://example.com/f3.png\",\"id\":\"f3\"}]}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "routes kling-4.0-flash and warns on unsupported top-level 1080p resolution",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task routes_kling_4_0_flash_and_warns_on_unsupported_top_level_1080p_resolution()
    {
        var server = new Server();
        var model = CreateModel(server.Handler, modelId: "kling-4.0-flash");

        var result = await model
            .DoStartAsync(Start(resolution: "1920x1080", duration: 5), CancellationToken.None)
            .ConfigureAwait(false);

        Assert.Equal(
            TestBaseUrl + "/text-to-video/kling-4.0-flash",
            server.Calls[0].Uri.ToString()
        );
        StrictEqual(
            server.RequestBody(),
            "{\"prompt\":\"" + TestPrompt + "\",\"settings\":{\"duration\":5}}"
        );
        Assert.True(HasWarning(result.Warnings, "unsupported", "resolution"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "routes future v4+ model IDs through the v4 protocol",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task routes_future_v4_plus_model_IDs_through_the_v4_protocol()
    {
        var server = new Server();
        var model = CreateModel(server.Handler, modelId: "kling-4.5");

        var result = await model
            .DoStartAsync(Start(duration: 5), CancellationToken.None)
            .ConfigureAwait(false);

        Assert.Equal(TestBaseUrl + "/text-to-video/kling-4.5", server.Calls[0].Uri.ToString());
        Assert.Equal(
            "v4",
            Node((System.Text.Json.JsonElement)result.Operation!)["apiVersion"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "warns on generateAudio: false, legacy options, and does not forward unknown keys",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task warns_on_generateAudio_false_legacy_options_and_does_not_forward_unknown_keys()
    {
        var server = new Server();
        var model = CreateModel(server.Handler);

        var result = await model
            .DoStartAsync(
                Start(
                    generateAudio: false,
                    providerOptions: "{\"klingai\":{\"mode\":\"pro\",\"dynamicRange\":\"hdr\",\"settings\":{\"dynamic_range\":\"hdr\"}}}"
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        StrictEqual(server.RequestBody(), "{\"prompt\":\"" + TestPrompt + "\"}");
        Assert.True(HasWarning(result.Warnings, "unsupported", "generateAudio"));
        Assert.True(HasWarning(result.Warnings, "unsupported", "providerOptions.klingai.mode"));
    }
}
