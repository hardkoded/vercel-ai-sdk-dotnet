// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using static Vercel.AI.Tests.BlackForestLabsVideoModel.BlackForestLabsVideoModelFixture;

namespace Vercel.AI.Tests.BlackForestLabsVideoModel;

/// <summary>Port of <c>black-forest-labs-video-model.test.ts</c> &gt; <c>BlackForestLabsVideoModel</c> &gt; <c>FLUX 3.1 video</c>.</summary>
public sealed class Flux31VideoTests
{
    private const string Id =
        "packages/black-forest-labs/src/black-forest-labs-video-model.test.ts::BlackForestLabsVideoModel > FLUX 3.1 video::";

    private static Vercel.AI.BlackForestLabs.BlackForestLabsVideoModel CreateFlux31Model(
        Vercel.AI.Tests.BlackForestLabsImageModel.BlackForestLabsServer server
    ) => CreateModel(server, modelId: "flux-3.1-video");

    [Fact]
    [UpstreamTest(
        Id + "should submit text-to-video without the FLUX 3 task mode",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0e57b46f6bf7cad9c5dba46a81cc5cc6556f41ca"
    )]
    public async Task ShouldSubmitTextToVideoWithoutTheFlux3TaskMode()
    {
        var server = CreateServer();

        var result = await CreateFlux31Model(server)
            .DoGenerateAsync(Call(), CancellationToken.None);

        Assert.Equal(Flux31SubmitUrl, server.Calls[0].Url);
        AssertJson("{\"prompt\":\"" + PromptText + "\"}", RequestBody(server));
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Id + "should send mode, the uhd tier, and the 9:21 aspect ratio",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0e57b46f6bf7cad9c5dba46a81cc5cc6556f41ca"
    )]
    public async Task ShouldSendModeTheUhdTierAndThe921AspectRatio()
    {
        var server = CreateServer();

        var result = await CreateFlux31Model(server)
            .DoGenerateAsync(
                Call(
                    aspectRatio: "9:21",
                    duration: 6,
                    blackForestLabs: "{\"mode\":\"fast\",\"resolution\":\"uhd\",\"safetyTolerance\":6}"
                ),
                CancellationToken.None
            );

        AssertJson(
            "{\"prompt\":\""
                + PromptText
                + "\",\"mode\":\"fast\",\"aspect_ratio\":\"9:21\",\"duration\":6,\"resolution\":\"uhd\",\"safety_tolerance\":6}",
            RequestBody(server)
        );
        Assert.Empty(result.Warnings);
    }

    // Tiers keep their pixel count across aspect ratios, so the shorter side
    // alone would put 1:1 fhd (1440 x 1440) in qhd.
    [Theory]
    [InlineData("1440x1440", "fhd")]
    [InlineData("2560x1440", "qhd")]
    [UpstreamTest(
        Id + "should map %s onto %s by pixel count without warning",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0e57b46f6bf7cad9c5dba46a81cc5cc6556f41ca"
    )]
    public async Task ShouldMapSizeOntoTierByPixelCountWithoutWarning(string size, string tier)
    {
        var server = CreateServer();

        var result = await CreateFlux31Model(server)
            .DoGenerateAsync(Call(resolution: size), CancellationToken.None);

        AssertMatches("{\"resolution\":\"" + tier + "\"}", RequestBody(server));
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Id + "should snap a size to the tier nearest its pixel count and report it",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0e57b46f6bf7cad9c5dba46a81cc5cc6556f41ca"
    )]
    public async Task ShouldSnapASizeToTheTierNearestItsPixelCountAndReportIt()
    {
        var server = CreateServer();

        var result = await CreateFlux31Model(server)
            .DoGenerateAsync(Call(resolution: "1920x1088"), CancellationToken.None);

        AssertMatches("{\"resolution\":\"fhd\"}", RequestBody(server));
        Assert.Equal(
            [
                (
                    "compatibility",
                    "resolution",
                    "FLUX 3.1 video renders at \"hd\", \"fhd\", \"qhd\", or \"uhd\"; the requested resolution \"1920x1088\" was mapped to \"fhd\"."
                ),
            ],
            result.Warnings.Select(Warning)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should send an image as the start frame",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0e57b46f6bf7cad9c5dba46a81cc5cc6556f41ca"
    )]
    public async Task ShouldSendAnImageAsTheStartFrame()
    {
        var server = CreateServer();

        await CreateFlux31Model(server)
            .DoGenerateAsync(
                Call(image: VideoModelFile.FromBase64("YWJj", "image/png")),
                CancellationToken.None
            );

        AssertJson(
            "{\"prompt\":\"" + PromptText + "\",\"start_frame\":\"YWJj\"}",
            RequestBody(server)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should drop a last_frame and warn",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0e57b46f6bf7cad9c5dba46a81cc5cc6556f41ca"
    )]
    public async Task ShouldDropALastFrameAndWarn()
    {
        var server = CreateServer();

        var result = await CreateFlux31Model(server)
            .DoGenerateAsync(
                Call(
                    frameImages: new[]
                    {
                        new VideoFrameFile(ImageUrlFile, "first_frame"),
                        new VideoFrameFile(LastImageUrlFile, "last_frame"),
                    }
                ),
                CancellationToken.None
            );

        AssertJson(
            "{\"prompt\":\"" + PromptText + "\",\"start_frame\":\"" + ImageUrlFile.Url + "\"}",
            RequestBody(server)
        );
        Assert.Equal(
            [
                (
                    "unsupported",
                    "frameImages",
                    "FLUX 3.1 video does not support a last_frame. The last_frame was ignored."
                ),
            ],
            result.Warnings.Select(Warning)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should send typed references in order, with inline data as a data URI",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0e57b46f6bf7cad9c5dba46a81cc5cc6556f41ca"
    )]
    public async Task ShouldSendTypedReferencesInOrderWithInlineDataAsADataUri()
    {
        var server = CreateServer();

        var result = await CreateFlux31Model(server)
            .DoGenerateAsync(
                Call(
                    inputReferences: new[]
                    {
                        ImageUrlFile,
                        VideoUrlFile,
                        VideoModelFile.FromFile(new byte[] { 97, 98, 99 }, "audio/mpeg"),
                    }
                ),
                CancellationToken.None
            );

        AssertJson(
            "{\"prompt\":\""
                + PromptText
                + "\",\"references\":[{\"type\":\"image\",\"url\":\""
                + ImageUrlFile.Url
                + "\"},{\"type\":\"video\",\"url\":\""
                + VideoUrlFile.Url
                + "\"},{\"type\":\"audio\",\"base64\":\"data:audio/mpeg;base64,YWJj\"}]}",
            RequestBody(server)
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Id + "should send a reference without a mediaType as an image and warn",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0e57b46f6bf7cad9c5dba46a81cc5cc6556f41ca"
    )]
    public async Task ShouldSendAReferenceWithoutAMediaTypeAsAnImageAndWarn()
    {
        var server = CreateServer();

        var result = await CreateFlux31Model(server)
            .DoGenerateAsync(
                Call(
                    inputReferences: new[]
                    {
                        VideoModelFile.FromUrl("https://cdn.example.com/untyped"),
                    }
                ),
                CancellationToken.None
            );

        AssertJson(
            "{\"prompt\":\""
                + PromptText
                + "\",\"references\":[{\"type\":\"image\",\"url\":\"https://cdn.example.com/untyped\"}]}",
            RequestBody(server)
        );
        Assert.Equal(
            [
                (
                    "compatibility",
                    "inputReferences",
                    "FLUX 3.1 video needs the type of each reference, so the reference with no mediaType was sent as an image. "
                        + "Pass { url, mediaType } to send a video or audio reference."
                ),
            ],
            result.Warnings.Select(Warning)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should keep the start frame and drop references when both are given",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0e57b46f6bf7cad9c5dba46a81cc5cc6556f41ca"
    )]
    public async Task ShouldKeepTheStartFrameAndDropReferencesWhenBothAreGiven()
    {
        var server = CreateServer();

        var result = await CreateFlux31Model(server)
            .DoGenerateAsync(
                Call(image: ImageUrlFile, inputReferences: new[] { VideoUrlFile }),
                CancellationToken.None
            );

        AssertJson(
            "{\"prompt\":\"" + PromptText + "\",\"start_frame\":\"" + ImageUrlFile.Url + "\"}",
            RequestBody(server)
        );
        Assert.Equal(
            [
                (
                    "unsupported",
                    "inputReferences",
                    "FLUX 3.1 video cannot combine a start frame with references. The references were ignored."
                ),
            ],
            result.Warnings.Select(Warning)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should warn about FLUX 3 options and disabled audio without sending them",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0e57b46f6bf7cad9c5dba46a81cc5cc6556f41ca"
    )]
    public async Task ShouldWarnAboutFlux3OptionsAndDisabledAudioWithoutSendingThem()
    {
        var server = CreateServer();

        var result = await CreateFlux31Model(server)
            .DoGenerateAsync(
                Call(
                    generateAudio: false,
                    blackForestLabs: "{\"keyframes\":[\"https://cdn.example.com/a.png\"],\"draft\":true,\"draftCache\":\"YmluYXJ5\"}"
                ),
                CancellationToken.None
            );

        AssertJson("{\"prompt\":\"" + PromptText + "\"}", RequestBody(server));
        Assert.Equal(
            ["generateAudio", "keyframes", "draft", "draftCache"],
            result.Warnings.Select(warning => warning.Feature ?? warning.Type)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should use the FLUX 3.1 request format for unknown model IDs",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0e57b46f6bf7cad9c5dba46a81cc5cc6556f41ca"
    )]
    public async Task ShouldUseTheFlux31RequestFormatForUnknownModelIds()
    {
        var server = CreateServer();

        await CreateModel(server, modelId: "flux-3.2-video")
            .DoGenerateAsync(Call(blackForestLabs: "{\"mode\":\"fast\"}"), CancellationToken.None);

        Assert.Equal(FutureModelSubmitUrl, server.Calls[0].Url);
        AssertJson("{\"prompt\":\"" + PromptText + "\",\"mode\":\"fast\"}", RequestBody(server));
    }
}
