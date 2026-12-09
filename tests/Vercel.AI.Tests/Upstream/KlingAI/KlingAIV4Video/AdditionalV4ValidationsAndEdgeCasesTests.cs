// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.KlingAI.KlingAIV4Video.KlingAIV4VideoSupport;

namespace Vercel.AI.Tests.Upstream.KlingAI.KlingAIV4Video;

/// <summary>Port of <c>klingai-v4-video.test.ts</c> &gt; <c>KlingAIVideoModel (Kling 4.0+)</c> &gt; <c>additional v4 validations and edge cases</c>.</summary>
public sealed class AdditionalV4ValidationsAndEdgeCasesTests
{
    private const string Prefix =
        "packages/klingai/src/klingai-v4-video.test.ts::KlingAIVideoModel (Kling 4.0+) > additional v4 validations and edge cases::";

    [Fact]
    [UpstreamTest(
        Prefix + "omits id from first_frame on kling-4.0-flash image-to-video",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task omits_id_from_first_frame_on_kling_4_0_flash_image_to_video()
    {
        var server = new Server();
        var model = CreateModel(server.Handler, modelId: "kling-4.0-flash");

        var result = await model
            .DoStartAsync(
                Start(image: VideoModelFile.FromUrl("https://example.com/start.png", "image/png")),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        Assert.Equal(
            TestBaseUrl + "/image-to-video/kling-4.0-flash",
            server.Calls[0].Uri.ToString()
        );
        StrictEqual(
            server.RequestBody(),
            "{\"contents\":[{\"type\":\"prompt\",\"text\":\""
                + TestPrompt
                + "\"},{\"type\":\"first_frame\",\"url\":\"https://example.com/start.png\"}]}"
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "warns and omits last_frame, imageTail, and middle_frame on kling-4.0-flash",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task warns_and_omits_last_frame_imageTail_and_middle_frame_on_kling_4_0_flash()
    {
        var server = new Server();
        var model = CreateModel(server.Handler, modelId: "kling-4.0-flash");
        const string expected =
            "{\"contents\":[{\"type\":\"prompt\",\"text\":\"A golden retriever running through sunlit tall grass\"},{\"type\":\"first_frame\",\"url\":\"https://example.com/start.png\"}]}";

        var r1 = await model
            .DoStartAsync(
                Start(
                    frameImages:
                    [
                        new VideoFrameFile(
                            VideoModelFile.FromUrl("https://example.com/start.png", "image/png"),
                            "first_frame"
                        ),
                        new VideoFrameFile(
                            VideoModelFile.FromUrl("https://example.com/end.png", "image/png"),
                            "last_frame"
                        ),
                    ]
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        Assert.True(HasWarning(r1.Warnings, "unsupported", "frameImages"));
        StrictEqual(server.RequestBody(0), expected);

        var r2 = await model
            .DoStartAsync(
                Start(
                    providerOptions: "{\"klingai\":{\"contents\":[{\"type\":\"prompt\",\"text\":\"Flash prompt\"},{\"type\":\"first_frame\",\"url\":\"https://example.com/start.png\"},{\"type\":\"middle_frame\",\"url\":\"https://example.com/mid.png\"},{\"type\":\"last_frame\",\"url\":\"https://example.com/end.png\"}]}}"
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        Assert.Equal(2, r2.Warnings.Count);
        StrictEqual(
            server.RequestBody(1),
            "{\"contents\":[{\"type\":\"prompt\",\"text\":\"Flash prompt\"},{\"type\":\"first_frame\",\"url\":\"https://example.com/start.png\"}]}"
        );

        var r3 = await model
            .DoStartAsync(
                Start(
                    image: VideoModelFile.FromUrl("https://example.com/start.png", "image/png"),
                    providerOptions: "{\"klingai\":{\"imageTail\":\"https://example.com/end.png\"}}"
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        Assert.True(HasWarning(r3.Warnings, "unsupported", "providerOptions.klingai.imageTail"));
        StrictEqual(server.RequestBody(2), expected);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves explicit contents prompt on text-to-video over top-level prompt",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task preserves_explicit_contents_prompt_on_text_to_video_over_top_level_prompt()
    {
        var server = new Server();
        var model = CreateModel(server.Handler);

        await model
            .DoStartAsync(
                Start(
                    prompt: "top-level prompt",
                    providerOptions: "{\"klingai\":{\"endpoint\":\"text-to-video\",\"contents\":[{\"type\":\"prompt\",\"text\":\"explicit contents prompt\"}]}}"
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        StrictEqual(server.RequestBody(), "{\"prompt\":\"explicit contents prompt\"}");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "routes top-level aspectRatio \"adaptive\" to /omni-video without dropping it",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task routes_top_level_aspectRatio_adaptive_to_omni_video_without_dropping_it()
    {
        var server = new Server();
        var model = CreateModel(server.Handler);

        var result = await model
            .DoStartAsync(Start(aspectRatio: "adaptive"), CancellationToken.None)
            .ConfigureAwait(false);

        Assert.Equal(TestBaseUrl + "/omni-video/kling-4.0", server.Calls[0].Uri.ToString());
        StrictEqual(
            server.RequestBody(),
            "{\"contents\":[{\"type\":\"prompt\",\"text\":\""
                + TestPrompt
                + "\"}],\"settings\":{\"aspect_ratio\":\"adaptive\"}}"
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "warns and omits unsupported top-level video aspectRatio",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task warns_and_omits_unsupported_top_level_video_aspectRatio()
    {
        var server = new Server();
        var model = CreateModel(server.Handler);

        var result = await model
            .DoStartAsync(Start(aspectRatio: "3:2"), CancellationToken.None)
            .ConfigureAwait(false);

        Assert.True(HasWarning(result.Warnings, "unsupported", "aspectRatio"));
        StrictEqual(server.RequestBody(), "{\"prompt\":\"" + TestPrompt + "\"}");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "supports providerOptions.klingai.callbackUrl on v4 video",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task supports_providerOptions_klingai_callbackUrl_on_v4_video()
    {
        var server = new Server();
        var model = CreateModel(server.Handler);

        await model
            .DoStartAsync(
                Start(
                    webhookUrl: "https://example.com/top-level",
                    providerOptions: "{\"klingai\":{\"callbackUrl\":\"https://example.com/override\"}}"
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        StrictEqual(
            server.RequestBody(),
            "{\"prompt\":\""
                + TestPrompt
                + "\",\"options\":{\"callback_url\":\"https://example.com/override\"}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects kling-image-4.0 passed to video()",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task rejects_kling_image_4_0_passed_to_video()
    {
        var server = new Server();
        var model = CreateModel(server.Handler, modelId: "kling-image-4.0");

        var error = await Assert
            .ThrowsAsync<NoSuchModelError>(() =>
                model.DoStartAsync(Start(), CancellationToken.None)
            )
            .ConfigureAwait(false);
        Assert.Contains("No such videoModel", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps legacy passthrough options untouched for legacy v1-v3 models",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task keeps_legacy_passthrough_options_untouched_for_legacy_v1_v3_models()
    {
        var server = new Server();
        var model = CreateModel(server.Handler, modelId: "kling-v3.0-t2v");

        await model
            .DoStartAsync(
                Start(
                    providerOptions: "{\"klingai\":{\"resolution\":\"custom-legacy-value\",\"audio\":\"custom\"}}"
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        var body = server.RequestBody();
        Assert.Equal("kling-v3", body["model_name"]!.GetValue<string>());
        Assert.Equal(TestPrompt, body["prompt"]!.GetValue<string>());
        Assert.Equal("custom-legacy-value", body["resolution"]!.GetValue<string>());
        Assert.Equal("custom", body["audio"]!.GetValue<string>());
    }
}
