// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.KlingAI;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.KlingAI.KlingAIV4Video.KlingAIV4VideoSupport;

namespace Vercel.AI.Tests.Upstream.KlingAI.KlingAIV4Video;

/// <summary>Port of <c>klingai-v4-video.test.ts</c> &gt; <c>KlingAIVideoModel (Kling 4.0+)</c> &gt; <c>kling-4.5-preview</c>.</summary>
public sealed class Kling45PreviewTests
{
    private const string Prefix =
        "packages/klingai/src/klingai-v4-video.test.ts::KlingAIVideoModel (Kling 4.0+) > kling-4.5-preview::";
    private const string Commit = "0178cd7dbed510aabd39e0bcaa13865475fbdefa";
    private const string Model = "kling-4.5-preview";

    private static VideoModelFile Img(string name) =>
        VideoModelFile.FromUrl("https://example.com/" + name, "image/png");

    /// <summary>The upstream <c>warningFeatures</c>.</summary>
    private static string[] WarningFeatures(IReadOnlyList<OperationWarning> warnings) =>
        warnings.Select(w => w.Type == "unsupported" ? w.Feature! : w.Type).ToArray();

    private static string[] Split(string list) => list.Length == 0 ? [] : list.Split(',');

    public static IEnumerable<object?[]> T2VCases()
    {
        yield return
        [
            "848x480 + adaptive + duration 45 + promptMode precision",
            "848x480",
            "adaptive",
            45d,
            "{\"klingai\":{\"promptMode\":\"precision\"}}",
            "{\"resolution\":\"480p\",\"duration\":45,\"aspect_ratio\":\"adaptive\",\"prompt_mode\":\"precision\"}",
            "",
        ];
        yield return
        [
            "provider 480p tier",
            null,
            null,
            null,
            "{\"klingai\":{\"resolution\":\"480p\"}}",
            "{\"resolution\":\"480p\"}",
            "",
        ];
        yield return
        [
            "provider 1080p tier + promptMode director",
            null,
            null,
            null,
            "{\"klingai\":{\"resolution\":\"1080p\",\"promptMode\":\"director\"}}",
            "{\"resolution\":\"1080p\",\"prompt_mode\":\"director\"}",
            "",
        ];
        yield return
        [
            "unmapped top-level size warns and omits resolution",
            "1280x720",
            null,
            null,
            "{}",
            null,
            "resolution",
        ];
    }

    [Theory]
    [MemberData(nameof(T2VCases))]
    [UpstreamTest(
        Prefix + "routes 4.5 T2V: $label",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task routes_4_5_T2V(
        string label,
        string? resolution,
        string? aspectRatio,
        double? duration,
        string providerOptions,
        string? expectedSettings,
        string expectedWarnings
    )
    {
        Assert.NotNull(label);
        var server = new Server();
        var model = CreateModel(server.Handler, Model);

        var result = await model
            .DoStartAsync(
                Start(
                    resolution: resolution,
                    aspectRatio: aspectRatio,
                    duration: duration,
                    providerOptions: providerOptions
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        Assert.Equal(
            TestBaseUrl + "/text-to-video/kling-4.5-preview",
            server.Calls[^1].Uri.ToString()
        );
        var body = server.RequestBody(server.Calls.Count - 1);
        Assert.Equal(TestPrompt, (string?)body["prompt"]);
        if (expectedSettings == null)
        {
            Assert.Null(body["settings"]);
        }
        else
        {
            StrictEqual(body["settings"], expectedSettings);
        }

        Assert.Equal(Split(expectedWarnings), WarningFeatures(result.Warnings));
    }

    public static IEnumerable<object?[]> I2VCases()
    {
        yield return
        [
            "first_frame only",
            true,
            "{\"klingai\":{\"resolution\":\"1080p\"}}",
            null,
            "[{\"type\":\"first_frame\",\"url\":\"https://example.com/start.png\",\"id\":\"frame_1\"}]",
            "",
        ];
        yield return
        [
            "first_frame + last_frame + aspectRatio never routes to omni",
            false,
            "{}",
            "16:9",
            "[{\"type\":\"first_frame\",\"url\":\"https://example.com/first.png\",\"id\":\"frame_1\"},{\"type\":\"last_frame\",\"url\":\"https://example.com/last.png\",\"id\":\"last_frame\"}]",
            "aspectRatio",
        ];
    }

    [Theory]
    [MemberData(nameof(I2VCases))]
    [UpstreamTest(
        Prefix + "routes 4.5 I2V: $label",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task routes_4_5_I2V(
        string label,
        bool useImage,
        string providerOptions,
        string? aspectRatio,
        string expectedFrames,
        string expectedWarnings
    )
    {
        Assert.NotNull(label);
        var server = new Server();
        var model = CreateModel(server.Handler, Model);

        var result = await model
            .DoStartAsync(
                useImage
                    ? Start(image: Img("start.png"), providerOptions: providerOptions)
                    : Start(
                        aspectRatio: aspectRatio,
                        frameImages:
                        [
                            new VideoFrameFile(Img("first.png"), "first_frame"),
                            new VideoFrameFile(Img("last.png"), "last_frame"),
                        ],
                        providerOptions: providerOptions
                    ),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        Assert.Equal(
            TestBaseUrl + "/image-to-video/kling-4.5-preview",
            server.Calls[^1].Uri.ToString()
        );
        var body = server.RequestBody(server.Calls.Count - 1);
        var contents = body["contents"]!.AsArray();
        foreach (var expected in JsonNode.Parse(expectedFrames)!.AsArray())
        {
            Assert.Contains(contents, item => JsonNode.DeepEquals(item, expected));
        }

        Assert.Null(body["settings"]?["aspect_ratio"]);
        Assert.Equal(Split(expectedWarnings), WarningFeatures(result.Warnings));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "drops Omni-only inputs with warnings without routing to omni-video",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task drops_Omni_only_inputs_with_warnings_without_routing_to_omni_video()
    {
        var server = new Server();
        var model = CreateModel(server.Handler, Model);

        var topLevel = await model
            .DoStartAsync(
                Start(
                    inputReferences: [Img("ref.png")],
                    providerOptions: "{\"klingai\":{\"elements\":[{\"elementId\":\"el-1\",\"id\":\"char_1\"}],\"audio\":\"original\",\"referenceVideoType\":\"base\"}}"
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        Assert.Equal(
            TestBaseUrl + "/text-to-video/kling-4.5-preview",
            server.Calls[^1].Uri.ToString()
        );
        StrictEqual(
            server.RequestBody(server.Calls.Count - 1),
            "{\"prompt\":\"" + TestPrompt + "\"}"
        );
        Assert.Equal(
            [
                "inputReferences",
                "providerOptions.klingai.elements",
                "providerOptions.klingai.referenceVideoType",
                "providerOptions.klingai.audio",
            ],
            WarningFeatures(topLevel.Warnings)
        );

        var rawContents = await model
            .DoStartAsync(
                Start(
                    providerOptions: "{\"klingai\":{\"contents\":[{\"type\":\"first_frame\",\"url\":\"https://example.com/first.png\"},{\"type\":\"middle_frame\",\"url\":\"https://example.com/mid.png\"},{\"type\":\"refer_image\",\"url\":\"https://example.com/ref.png\"},{\"type\":\"feature_video\",\"url\":\"https://example.com/feat.mp4\"},{\"type\":\"base_video\",\"url\":\"https://example.com/base.mp4\"},{\"type\":\"element\",\"elementId\":\"el-1\",\"id\":\"char_1\"}]}}"
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        Assert.Equal(
            TestBaseUrl + "/image-to-video/kling-4.5-preview",
            server.Calls[^1].Uri.ToString()
        );
        StrictEqual(
            server.RequestBody(server.Calls.Count - 1)["contents"],
            "[{\"type\":\"prompt\",\"text\":\""
                + TestPrompt
                + "\"},{\"type\":\"first_frame\",\"url\":\"https://example.com/first.png\"}]"
        );
        Assert.Equal(
            [
                "providerOptions.klingai.contents.middle_frame",
                "providerOptions.klingai.contents.refer_image",
                "providerOptions.klingai.contents.feature_video",
                "providerOptions.klingai.contents.base_video",
                "providerOptions.klingai.contents.element",
            ],
            WarningFeatures(rawContents.Warnings)
        );
    }

    private const string LastFrameAlone =
        "Kling 4.5 Preview image-to-video requires a first frame; a last frame alone is not supported.";
    private const string DraftIdRequired =
        "Kling 4.5 Preview draft-to-video requires a non-empty draftId.";
    private const string ResolutionOnly =
        "Kling 4.5 Preview supports only 480p and 1080p resolutions.";

    [Theory]
    [InlineData(
        "last_frame alone",
        true,
        "{\"klingai\":{\"imageTail\":\"https://example.com/last.png\"}}",
        LastFrameAlone
    )]
    [InlineData(
        "explicit I2V without first_frame",
        true,
        "{\"klingai\":{\"endpoint\":\"image-to-video\"}}",
        "Kling 4.5 Preview image-to-video requires exactly one first frame."
    )]
    [InlineData(
        "invalid raw frame sequence",
        true,
        "{\"klingai\":{\"contents\":[{\"type\":\"last_frame\",\"url\":\"https://example.com/l1.png\"},{\"type\":\"first_frame\",\"url\":\"https://example.com/f1.png\"}]}}",
        "Kling 4.5 Preview image-to-video accepts one first_frame followed by at most one last_frame."
    )]
    [InlineData(
        "explicit omni-video",
        true,
        "{\"klingai\":{\"endpoint\":\"omni-video\"}}",
        "Kling 4.5 Preview does not support the omni-video endpoint."
    )]
    [InlineData("provider 720p", true, "{\"klingai\":{\"resolution\":\"720p\"}}", ResolutionOnly)]
    [InlineData("provider 4k", true, "{\"klingai\":{\"resolution\":\"4k\"}}", ResolutionOnly)]
    [InlineData(
        "missing draftId",
        false,
        "{\"klingai\":{\"endpoint\":\"draft-to-video\"}}",
        DraftIdRequired
    )]
    [InlineData("blank draftId", false, "{\"klingai\":{\"draftId\":\"   \"}}", DraftIdRequired)]
    [UpstreamTest(
        Prefix + "rejects invalid 4.5 request with zero HTTP calls: $label",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task rejects_invalid_4_5_request_with_zero_HTTP_calls(
        string label,
        bool withPrompt,
        string providerOptions,
        string message
    )
    {
        Assert.NotNull(label);
        var server = new Server();
        var model = CreateModel(server.Handler, Model);

        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            model.DoStartAsync(
                Start(prompt: withPrompt ? TestPrompt : null, providerOptions: providerOptions),
                CancellationToken.None
            )
        );

        Assert.Equal(message, error.Message);
        Assert.Empty(server.Calls);
    }

    [Theory]
    [InlineData(
        "trimmed draftId + options",
        "{\"klingai\":{\"draftId\":\" 123 \",\"externalTaskId\":\"ext-1\",\"watermarkEnabled\":true}}",
        null,
        "https://example.com/hook",
        "{\"draft_id\":\"123\",\"options\":{\"callback_url\":\"https://example.com/hook\",\"external_task_id\":\"ext-1\",\"watermark_info\":{\"enabled\":true}}}",
        ""
    )]
    [InlineData(
        "explicit provider 1080p",
        "{\"klingai\":{\"draftId\":\"draft-1\",\"resolution\":\"1080p\"}}",
        null,
        null,
        "{\"draft_id\":\"draft-1\",\"settings\":{\"resolution\":\"1080p\"}}",
        ""
    )]
    [InlineData(
        "top-level 1920x1080",
        "{\"klingai\":{\"draftId\":\"draft-1\"}}",
        "1920x1080",
        null,
        "{\"draft_id\":\"draft-1\",\"settings\":{\"resolution\":\"1080p\"}}",
        ""
    )]
    [InlineData(
        "provider 480p warns and omits settings",
        "{\"klingai\":{\"draftId\":\"draft-1\",\"resolution\":\"480p\"}}",
        null,
        null,
        "{\"draft_id\":\"draft-1\"}",
        "resolution"
    )]
    [InlineData(
        "top-level 848x480 warns and omits settings",
        "{\"klingai\":{\"draftId\":\"draft-1\"}}",
        "848x480",
        null,
        "{\"draft_id\":\"draft-1\"}",
        "resolution"
    )]
    [UpstreamTest(
        Prefix + "routes draft-to-video: $label",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task routes_draft_to_video(
        string label,
        string providerOptions,
        string? resolution,
        string? webhookUrl,
        string expectedBody,
        string expectedWarnings
    )
    {
        Assert.NotNull(label);
        var server = new Server();
        var model = CreateModel(server.Handler, Model);

        var result = await model
            .DoStartAsync(
                Start(
                    prompt: string.Empty,
                    resolution: resolution,
                    webhookUrl: webhookUrl,
                    providerOptions: providerOptions
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        Assert.Equal(
            TestBaseUrl + "/draft-to-video/kling-4.5-preview",
            server.Calls[^1].Uri.ToString()
        );
        StrictEqual(server.RequestBody(server.Calls.Count - 1), expectedBody);
        Assert.Equal(Split(expectedWarnings), WarningFeatures(result.Warnings));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "drops reused parameters on draft-to-video with warnings",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task drops_reused_parameters_on_draft_to_video_with_warnings()
    {
        var server = new Server();
        var model = CreateModel(server.Handler, Model);

        var result = await model
            .DoStartAsync(
                Start(
                    prompt: "Disallowed",
                    image: Img("start.png"),
                    frameImages: [new VideoFrameFile(Img("start.png"), "first_frame")],
                    inputReferences: [Img("ref.png")],
                    duration: 15,
                    aspectRatio: "16:9",
                    providerOptions: "{\"klingai\":{\"draftId\":\"draft-2\",\"promptMode\":\"precision\",\"audio\":\"native\",\"referenceVideoType\":\"base\",\"contents\":[{\"type\":\"prompt\",\"text\":\"Ignored\"}],\"elements\":[{\"elementId\":\"el-1\",\"id\":\"char_1\"}],\"imageTail\":\"https://example.com/end.png\"}}"
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        Assert.Equal(
            TestBaseUrl + "/draft-to-video/kling-4.5-preview",
            server.Calls[^1].Uri.ToString()
        );
        StrictEqual(server.RequestBody(server.Calls.Count - 1), "{\"draft_id\":\"draft-2\"}");
        Assert.Equal(
            [
                "prompt",
                "image",
                "frameImages",
                "inputReferences",
                "providerOptions.klingai.contents",
                "providerOptions.klingai.elements",
                "providerOptions.klingai.imageTail",
                "duration",
                "aspectRatio",
                "providerOptions.klingai.promptMode",
                "providerOptions.klingai.audio",
                "providerOptions.klingai.referenceVideoType",
            ],
            WarningFeatures(result.Warnings)
        );
    }

    [Theory]
    [InlineData(
        "kling-4.0 + empty draftId",
        "kling-4.0",
        null,
        "{\"klingai\":{\"draftId\":\"\"}}",
        null,
        "providerOptions.klingai.draftId"
    )]
    [InlineData(
        "kling-4.0 + promptMode",
        "kling-4.0",
        null,
        "{\"klingai\":{\"promptMode\":\"precision\"}}",
        null,
        "providerOptions.klingai.promptMode"
    )]
    [InlineData(
        "kling-4.0 + provider 480p",
        "kling-4.0",
        null,
        "{\"klingai\":{\"resolution\":\"480p\"}}",
        null,
        "providerOptions.klingai.resolution"
    )]
    [InlineData(
        "kling-4.0 + provider 480p falls back to top-level 720p",
        "kling-4.0",
        "1280x720",
        "{\"klingai\":{\"resolution\":\"480p\"}}",
        "{\"resolution\":\"720p\"}",
        "providerOptions.klingai.resolution"
    )]
    [InlineData(
        "kling-4.0-flash + provider 480p falls back to 720p-only tier and warns on 1080p",
        "kling-4.0-flash",
        "1920x1080",
        "{\"klingai\":{\"resolution\":\"480p\"}}",
        null,
        "providerOptions.klingai.resolution,resolution"
    )]
    [UpstreamTest(
        Prefix + "isolates 4.5-only options on non-4.5 models: $label",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task isolates_4_5_only_options_on_non_4_5_models(
        string label,
        string modelId,
        string? resolution,
        string providerOptions,
        string? expectedSettings,
        string expectedWarnings
    )
    {
        Assert.NotNull(label);
        var server = new Server();
        server.AddPost("/text-to-video/" + modelId);
        var model = CreateModel(server.Handler, modelId);

        var result = await model
            .DoStartAsync(
                Start(resolution: resolution, providerOptions: providerOptions),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        Assert.Equal(TestBaseUrl + "/text-to-video/" + modelId, server.Calls[^1].Uri.ToString());
        var body = server.RequestBody(server.Calls.Count - 1);
        Assert.Null(body["draft_id"]);
        if (expectedSettings == null)
        {
            Assert.Null(body["settings"]);
        }
        else
        {
            StrictEqual(body["settings"], expectedSettings);
        }

        Assert.Equal(Split(expectedWarnings), WarningFeatures(result.Warnings));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects explicit draft-to-video on non-4.5 models with zero HTTP calls",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task rejects_explicit_draft_to_video_on_non_4_5_models_with_zero_HTTP_calls()
    {
        var server = new Server();
        var model = CreateModel(server.Handler, "kling-4.0");

        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            model.DoStartAsync(
                Start(
                    providerOptions: "{\"klingai\":{\"endpoint\":\"draft-to-video\",\"draftId\":\"draft-1\"}}"
                ),
                CancellationToken.None
            )
        );

        Assert.Equal(
            "The draft-to-video endpoint is only supported by kling-4.5-preview.",
            error.Message
        );
        Assert.Empty(server.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves byte-identical legacy passthrough for Kling 4.5 options",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task preserves_byte_identical_legacy_passthrough_for_Kling_4_5_options()
    {
        var server = new Server();
        var model = CreateModel(server.Handler, "kling-v3.0-t2v");

        var result = await model
            .DoStartAsync(
                Start(
                    providerOptions: "{\"klingai\":{\"draftId\":\"draft-123\",\"promptMode\":\"precision\",\"resolution\":\"480p\",\"endpoint\":\"draft-to-video\"}}"
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);

        Assert.Equal(TestBaseUrl + "/v1/videos/text2video", server.Calls[^1].Uri.ToString());
        StrictEqual(
            server.RequestBody(server.Calls.Count - 1),
            "{\"model_name\":\"kling-v3\",\"prompt\":\""
                + TestPrompt
                + "\",\"draftId\":\"draft-123\",\"promptMode\":\"precision\",\"resolution\":\"480p\",\"endpoint\":\"draft-to-video\"}"
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "surfaces 480p draft metadata (outputDuration, id, expiresAt, listPriceOriginal) and omits expiresAt on 1080p final",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task surfaces_480p_draft_metadata_and_omits_expiresAt_on_1080p_final()
    {
        var server = new Server
        {
            Tasks =
                "{\"code\":0,\"message\":\"SUCCEED\",\"data\":[{\"id\":\"v4-task-987\",\"status\":\"succeeded\",\"outputs\":[{\"type\":\"video\",\"id\":\"draft-output-001\",\"url\":\"https://cdn.klingai.example/output/4.5-draft.mp4\",\"duration\":\"3.041\",\"expires_at\":1791209660000}],\"usage\":{\"output_duration\":\"3\"},\"billing\":[{\"charge_type\":\"unit\",\"amount\":\"0.93\",\"package_type\":\"video\",\"list_price_original\":\"1.26\"}]}]}",
        };
        var model = CreateModel(server.Handler, Model);

        var draftStatus = await model
            .DoStatusAsync(Status("/text-to-video/kling-4.5-preview"), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("completed", draftStatus.Status);
        var draft = Node(draftStatus.ProviderMetadata)["klingai"]!;
        Assert.Equal(3, (double)draft["usage"]!["outputDuration"]!);
        Assert.Equal("draft-output-001", (string?)draft["videos"]![0]!["id"]);
        Assert.Equal("3.041", (string?)draft["videos"]![0]!["duration"]);
        Assert.Equal(1791209660000d, (double)draft["videos"]![0]!["expiresAt"]!);
        Assert.Equal("unit", (string?)draft["billing"]![0]!["chargeType"]);
        Assert.Equal("0.93", (string?)draft["billing"]![0]!["amount"]);
        Assert.Equal("video", (string?)draft["billing"]![0]!["packageType"]);
        Assert.Equal("1.26", (string?)draft["billing"]![0]!["listPriceOriginal"]);

        server.Tasks =
            "{\"code\":0,\"message\":\"SUCCEED\",\"data\":[{\"id\":\"v4-task-987\",\"status\":\"succeeded\",\"outputs\":[{\"type\":\"video\",\"id\":\"final-output-001\",\"url\":\"https://cdn.klingai.example/output/4.5-final.mp4\",\"duration\":\"3.041\"}],\"usage\":{\"output_duration\":\"3\"},\"billing\":[{\"charge_type\":\"unit\",\"amount\":\"3.75\",\"package_type\":\"video\",\"list_price_original\":\"4.71\"}]}]}";

        var finalStatus = await model
            .DoStatusAsync(Status("/draft-to-video/kling-4.5-preview"), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("completed", finalStatus.Status);
        var meta = Node(finalStatus.ProviderMetadata)["klingai"]!;
        Assert.Equal(3, (double)meta["usage"]!["outputDuration"]!);
        Assert.Equal("final-output-001", (string?)meta["videos"]![0]!["id"]);
        Assert.Equal("3.041", (string?)meta["videos"]![0]!["duration"]);
        Assert.False(meta["videos"]![0]!.AsObject().ContainsKey("expiresAt"));
        Assert.Equal("3.75", (string?)meta["billing"]![0]!["amount"]);
        Assert.Equal("4.71", (string?)meta["billing"]![0]!["listPriceOriginal"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "declares kling-4.5-preview capabilities and isolates 4.5 options in catalog",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void declares_kling_4_5_preview_capabilities_and_isolates_4_5_options_in_catalog()
    {
        var v45 = KlingAIModelCapabilitiesLookup.Get(Model)?.Endpoints["video"];
        Assert.True(v45!.Capabilities.Video!.Inputs!.FirstFrame!.IsSupported);
        Assert.False(v45.Capabilities.Video.Inputs.ReferenceImage!.IsSupported);
        Assert.False(v45.Capabilities.Video.Inputs.ReferenceVideo!.IsSupported);
        Assert.True(v45.ProviderOptions!["promptMode"].Support.IsSupported);
        Assert.True(v45.ProviderOptions["draftId"].Support.IsSupported);
        Assert.False(v45.ProviderOptions["audio"].Support.IsSupported);
        Assert.False(v45.ProviderOptions["elements"].Support.IsSupported);
        Assert.False(v45.ProviderOptions["referenceVideoType"].Support.IsSupported);

        var v40 = KlingAIModelCapabilitiesLookup.Get("kling-4.0")?.Endpoints["video"];
        Assert.False(v40!.ProviderOptions!["promptMode"].Support.IsSupported);
        Assert.False(v40.ProviderOptions["draftId"].Support.IsSupported);
    }
}
