// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.KlingAI.KlingAIImageModel.KlingAIImageModelSupport;

namespace Vercel.AI.Tests.Upstream.KlingAI.KlingAIImageModel;

/// <summary>Port of <c>klingai-image-model.test.ts</c> &gt; <c>KlingAIImageModel</c>.</summary>
public sealed class KlingAIImageModelTests
{
    private const string Prefix =
        "packages/klingai/src/klingai-image-model.test.ts::KlingAIImageModel::";

    private static HttpResponseMessage FetchRoute(
        ParityCall call,
        Func<ParityCall, HttpResponseMessage> otherwise,
        Func<string>? tasks = null
    )
    {
        var url = call.Uri.ToString();
        if (url.Contains("/image-generation/kling-4.0", StringComparison.Ordinal))
        {
            return ParityHandler.Json(CreateTaskResponse);
        }

        if (url.Contains("/tasks", StringComparison.Ordinal))
        {
            return ParityHandler.Json((tasks ?? (() => SucceededTaskResponse))());
        }

        return otherwise(call);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "exposes expected model metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public void exposes_expected_model_metadata()
    {
        var model = CreateModel(new Server().Handler);

        Assert.Equal("v4", model.SpecificationVersion);
        Assert.Equal("klingai.image", model.Provider);
        Assert.Equal("kling-image-4.0", model.ModelId);
        Assert.Equal(9, model.MaxImagesPerCall);
        Assert.True(model.SupportsFileInputs);
        Assert.False(model.SupportsMaskInputs);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "generates a single image from a text prompt and returns bytes and metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task generates_a_single_image_from_a_text_prompt_and_returns_bytes_and_metadata()
    {
        var server = new Server();
        var model = CreateModel(server.Handler);

        var result = await model
            .DoGenerateAsync(
                Options(
                    "A minimalist ceramic vase on a sunlit oak table",
                    aspectRatio: "16:9",
                    klingai: "{\"resolution\":\"4k\",\"watermarkEnabled\":false,\"externalTaskId\":\"ext-1\"}"
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        Assert.Equal(3, server.Calls.Count);
        Assert.Equal(TestBaseUrl + "/image-generation/kling-4.0", server.Calls[0].Uri.ToString());
        StrictEqual(
            server.RequestBody(),
            "{\"contents\":[{\"type\":\"prompt\",\"text\":\"A minimalist ceramic vase on a sunlit oak table\"}],\"settings\":{\"n\":1,\"resolution\":\"4k\",\"aspect_ratio\":\"16:9\"},\"options\":{\"external_task_id\":\"ext-1\",\"watermark_info\":{\"enabled\":false}}}"
        );
        Assert.Equal(TestBaseUrl + "/tasks?task_ids=img-task-123", server.Calls[1].Uri.ToString());
        Assert.Equal(TestImageUrl1, server.Calls[2].Uri.ToString());
        Assert.Null(server.Calls[2].Header("authorization"));

        var image = Assert.Single(result.Images);
        SequenceEqual(TestImageBytes1, image.Data!);
        Assert.Empty(result.CallWarnings);
        Assert.Equal(
            new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero),
            result.Response!.Timestamp
        );
        Assert.Equal("kling-image-4.0", result.Response.ModelId);
        StrictEqual(
            JsonNodeOf(result),
            "{\"klingai\":{\"taskId\":\"img-task-123\",\"billing\":[{\"chargeType\":\"unit\",\"amount\":\"16\",\"packageType\":\"image\"}],\"images\":[{\"url\":\"https://cdn.klingai.example/output/image-1.png\",\"watermarkUrl\":\"https://cdn.klingai.example/output/image-1-wm.png\",\"taskId\":\"img-task-123\",\"billing\":[{\"chargeType\":\"unit\",\"amount\":\"16\",\"packageType\":\"image\"}]}]}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "also maps raw kling-4.0 model IDs to /image-generation/kling-4.0",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task also_maps_raw_kling_4_0_model_IDs_to_image_generation_kling_4_0()
    {
        var server = new Server();
        var model = CreateModel(server.Handler, "kling-4.0");

        await model
            .DoGenerateAsync(Options("A red apple"), CancellationToken.None)
            .ConfigureAwait(false);

        Assert.Equal(TestBaseUrl + "/image-generation/kling-4.0", server.Calls[0].Uri.ToString());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends reference images (URL and binary) and elements with custom IDs",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task sends_reference_images_URL_and_binary_and_elements_with_custom_IDs()
    {
        var server = new Server();
        var model = CreateModel(server.Handler);
        var binary = ImageModelFile.FromFile(new byte[] { 1, 2, 3 }, "image/png");
        binary.ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["klingai"] = OperationJson.Parse("{\"id\":\"scene\"}"),
        };

        var result = await model
            .DoGenerateAsync(
                Options(
                    "Combine @dog and @scene with @hero",
                    files: [ImageModelFile.FromUrl("https://example.com/dog.png"), binary],
                    klingai: "{\"fileIds\":[\"dog\"],\"elements\":[{\"elementId\":\"elem-42\",\"id\":\"hero\"}],\"aspectRatio\":\"auto\",\"resolution\":\"2k\"}"
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        StrictEqual(
            server.RequestBody(),
            "{\"contents\":[{\"type\":\"prompt\",\"text\":\"Combine @dog and @scene with @hero\"},{\"type\":\"refer_image\",\"url\":\"https://example.com/dog.png\",\"id\":\"dog\"},{\"type\":\"refer_image\",\"url\":\"AQID\",\"id\":\"scene\"},{\"type\":\"element\",\"element_id\":\"elem-42\",\"id\":\"hero\"}],\"settings\":{\"n\":1,\"resolution\":\"2k\",\"aspect_ratio\":\"auto\"}}"
        );

        var metadata = Metadata(result);
        Assert.Equal(3, metadata["inputReferenceCount"]!.GetValue<int>());
        Assert.Equal(3, metadata["images"]![0]!["inputReferenceCount"]!.GetValue<int>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "supports series mode with seriesAmount and warns when n > 1",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task supports_series_mode_with_seriesAmount_and_warns_when_n_gt_1()
    {
        var server = new Server
        {
            Tasks = () =>
                "{\"code\":0,\"message\":\"SUCCEED\",\"data\":[{\"id\":\"img-task-123\",\"status\":\"succeeded\",\"outputs\":[{\"type\":\"image\",\"url\":\"https://cdn.klingai.example/output/image-1.png\",\"group_id\":\"grp-1\"},{\"type\":\"image\",\"url\":\"https://cdn.klingai.example/output/image-2.png\",\"group_id\":\"grp-1\"}]}]}",
        };
        var model = CreateModel(server.Handler);

        var result = await model
            .DoGenerateAsync(
                Options(
                    "Two-frame storyboard",
                    n: 2,
                    aspectRatio: "7:3",
                    klingai: "{\"resultType\":\"series\",\"seriesAmount\":\"auto\"}"
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        StrictEqual(
            server.RequestBody(),
            "{\"contents\":[{\"type\":\"prompt\",\"text\":\"Two-frame storyboard\"}],\"settings\":{\"result_type\":\"series\",\"series_amount\":\"auto\",\"aspect_ratio\":\"21:9\"}}"
        );
        Assert.Equal(2, result.Images.Count);
        SequenceEqual(TestImageBytes1, result.Images[0].Data!);
        SequenceEqual(TestImageBytes2, result.Images[1].Data!);
        Assert.True(HasWarning(result, "unsupported", "n"));
        StrictEqual(
            Metadata(result)["images"],
            "[{\"url\":\"https://cdn.klingai.example/output/image-1.png\",\"groupId\":\"grp-1\",\"taskId\":\"img-task-123\"},{\"url\":\"https://cdn.klingai.example/output/image-2.png\",\"groupId\":\"grp-1\"}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "polls while status is submitted or processing",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task polls_while_status_is_submitted_or_processing()
    {
        var pollCount = 0;
        var server = new Server
        {
            Tasks = () => ++pollCount == 1 ? TasksResponse("processing") : SucceededTaskResponse,
        };
        var model = CreateModel(server.Handler);

        var result = await model
            .DoGenerateAsync(
                Options("A quiet forest", klingai: "{\"pollIntervalMs\":1}"),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        Assert.Equal(2, pollCount);
        SequenceEqual(TestImageBytes1, Assert.Single(result.Images).Data!);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "throws UnsupportedFunctionalityError when mask is provided",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task throws_UnsupportedFunctionalityError_when_mask_is_provided()
    {
        var model = CreateModel(new Server().Handler);

        await Assert
            .ThrowsAsync<UnsupportedFunctionalityException>(() =>
                model.DoGenerateAsync(
                    Options("Edit", mask: ImageModelFile.FromUrl("https://example.com/mask.png")),
                    CancellationToken.None
                )
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "emits warnings for unsupported size, seed, and aspectRatio",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task emits_warnings_for_unsupported_size_seed_and_aspectRatio()
    {
        var server = new Server();
        var model = CreateModel(server.Handler);

        var result = await model
            .DoGenerateAsync(
                Options("A mountain", size: "1024x1024", aspectRatio: "4:7", seed: 42),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        Assert.Equal(3, result.CallWarnings.Count);
        Assert.Equal(
            ["size", "seed", "aspectRatio"],
            result.CallWarnings.Select(warning => warning.Feature!).ToArray()
        );
        Assert.All(result.CallWarnings, warning => Assert.Equal("unsupported", warning.Type));
        StrictEqual(
            server.RequestBody(),
            "{\"contents\":[{\"type\":\"prompt\",\"text\":\"A mountain\"}],\"settings\":{\"n\":1}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "throws when the task status is failed",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task throws_when_the_task_status_is_failed()
    {
        var server = new Server
        {
            Tasks = () => TasksResponse("failed", "Content safety policy triggered"),
        };
        var model = CreateModel(server.Handler);

        var error = await Assert
            .ThrowsAsync<AiSdkException>(() =>
                model.DoGenerateAsync(Options("Blocked"), CancellationToken.None)
            )
            .ConfigureAwait(false);
        Assert.Contains("Content safety policy triggered", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects unsafe redirect targets when downloading output images",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task rejects_unsafe_redirect_targets_when_downloading_output_images()
    {
        var handler = new ParityHandler(call => FetchRoute(call, _ =>
            {
                var response = new HttpResponseMessage(HttpStatusCode.Found);
                response.Headers.Location = new Uri("http://169.254.169.254/latest/meta-data/");
                return response;
            }));
        var model = CreateModel(handler);

        await Assert
            .ThrowsAsync<DownloadError>(() =>
                model.DoGenerateAsync(Options("Test redirect guard"), CancellationToken.None)
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "throws locally when prompt is empty",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task throws_locally_when_prompt_is_empty()
    {
        var server = new Server();
        var model = CreateModel(server.Handler);

        var error = await Assert
            .ThrowsAsync<AiSdkException>(() =>
                model.DoGenerateAsync(Options("   "), CancellationToken.None)
            )
            .ConfigureAwait(false);
        Assert.Matches("non-empty prompt", error.Message);
        Assert.Empty(server.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "tolerates brief missing-task lag, then fails after consecutive misses or on unexpected status",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task tolerates_brief_missing_task_lag_then_fails_after_consecutive_misses_or_on_unexpected_status()
    {
        var pollCount = 0;
        var lagHandler = new ParityHandler(call =>
            FetchRoute(
                call,
                _ => ParityHandler.Bytes(TestImageBytes1, "image/png"),
                () => ++pollCount <= 2 ? EmptyTasksResponse : SucceededTaskResponse
            )
        );

        var lagModel = CreateModel(lagHandler);
        var lagResult = await lagModel
            .DoGenerateAsync(
                Options("A flower", klingai: "{\"pollIntervalMs\":1}"),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        Assert.Equal(3, pollCount);
        Assert.Single(lagResult.Images);

        var server = new Server { Tasks = () => EmptyTasksResponse };
        var model = CreateModel(server.Handler);
        var missing = await Assert
            .ThrowsAsync<AiSdkException>(() =>
                model.DoGenerateAsync(
                    Options("A flower", klingai: "{\"pollIntervalMs\":1}"),
                    CancellationToken.None
                )
            )
            .ConfigureAwait(false);
        Assert.Contains("img-task-123", missing.Message);

        server.Tasks = () => TasksResponse("cancelled");
        var cancelled = await Assert
            .ThrowsAsync<AiSdkException>(() =>
                model.DoGenerateAsync(
                    Options("Cancelled", klingai: "{\"pollIntervalMs\":1}"),
                    CancellationToken.None
                )
            )
            .ConfigureAwait(false);
        Assert.Contains("Unexpected status \"cancelled\"", cancelled.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not misreport a real task failure as a timeout when pollTimeoutMs elapses",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task does_not_misreport_a_real_task_failure_as_a_timeout_when_pollTimeoutMs_elapses()
    {
        var slowFailHandler = new ParityHandler
        {
            RespondAsync = async call =>
            {
                if (
                    call
                        .Uri.ToString()
                        .Contains("/image-generation/kling-4.0", StringComparison.Ordinal)
                )
                {
                    return ParityHandler.Json(CreateTaskResponse);
                }

                // Like the upstream mock, this response ignores the abort signal.
                await Task.Delay(25).ConfigureAwait(false);
                return ParityHandler.Json(TasksResponse("failed", "Provider rejected prompt"));
            },
        };

        var model = CreateModel(slowFailHandler);
        var error = await Assert
            .ThrowsAsync<AiSdkException>(() =>
                model.DoGenerateAsync(
                    Options("Slow fail", klingai: "{\"pollIntervalMs\":1,\"pollTimeoutMs\":5}"),
                    CancellationToken.None
                )
            )
            .ConfigureAwait(false);
        Assert.Contains("Provider rejected prompt", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "works with abortSignal even when AbortSignal.any is unavailable",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task works_with_abortSignal_even_when_AbortSignal_any_is_unavailable()
    {
        // The port links the caller's token with a timeout source. It never relies on a combined-signal API.
        using var cancellation = new CancellationTokenSource();
        var server = new Server();
        var model = CreateModel(server.Handler);

        var result = await model
            .DoGenerateAsync(Options("A quiet pond"), cancellation.Token)
            .ConfigureAwait(false);

        Assert.Single(result.Images);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects downloaded images that exceed the size limit",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task rejects_downloaded_images_that_exceed_the_size_limit()
    {
        var handler = new ParityHandler(call => FetchRoute(call, _ =>
            {
                var response = ParityHandler.Bytes(new byte[] { 1 }, "image/png");
                response.Content.Headers.ContentLength = 101L * 1024 * 1024;
                return response;
            }));
        var model = CreateModel(handler);

        await Assert
            .ThrowsAsync<DownloadError>(() =>
                model.DoGenerateAsync(Options("Oversized image"), CancellationToken.None)
            )
            .ConfigureAwait(false);
    }

    private static System.Text.Json.Nodes.JsonNode JsonNodeOf(ImageGenerationResult result) =>
        System.Text.Json.Nodes.JsonNode.Parse(result.ProviderMetadata!.Value.GetRawText())!;
}
