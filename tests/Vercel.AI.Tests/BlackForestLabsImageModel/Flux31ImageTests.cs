// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using static Vercel.AI.Tests.BlackForestLabsImageModel.BlackForestLabsImageModelFixture;

namespace Vercel.AI.Tests.BlackForestLabsImageModel;

/// <summary>Port of <c>black-forest-labs-image-model.test.ts</c> &gt; <c>BlackForestLabsImageModel</c> &gt; <c>FLUX 3.1 Image</c>.</summary>
public sealed class Flux31ImageTests
{
    private const string Id =
        "packages/black-forest-labs/src/black-forest-labs-image-model.test.ts::BlackForestLabsImageModel > FLUX 3.1 Image::";
    private const string Body = "{\"prompt\":\"" + PromptText + "\"";
    private const string ModelId = "flux-3.1-image";

    [Fact]
    [UpstreamTest(
        Id + "leaves mode, resolution and aspect ratio defaults to the endpoint",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a2044448fc281c32d8101083ed90d739652200b3"
    )]
    public async Task LeavesModeResolutionAndAspectRatioDefaultsToTheEndpoint()
    {
        var server = new BlackForestLabsServer();

        var result = await CreateBasicModel(server, ModelId)
            .DoGenerateAsync(Call(), CancellationToken.None);

        AssertJson(Body + "}", server.Calls[0].Body);
        Assert.Empty(result.Warnings);
    }

    [Theory]
    [InlineData("fast")]
    [InlineData("quality")]
    [UpstreamTest(
        Id + "sends mode %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a2044448fc281c32d8101083ed90d739652200b3"
    )]
    public async Task SendsMode(string mode)
    {
        var server = new BlackForestLabsServer();

        var result = await CreateBasicModel(server, ModelId)
            .DoGenerateAsync(
                Call(
                    aspectRatio: "16:9",
                    blackForestLabs: "{\"mode\":\""
                        + mode
                        + "\",\"resolution\":\"2MP\",\"outputFormat\":\"png\",\"safetyTolerance\":3}"
                ),
                CancellationToken.None
            );

        AssertJson(
            Body
                + ",\"aspect_ratio\":\"16:9\",\"resolution\":\"2MP\",\"mode\":\""
                + mode
                + "\",\"output_format\":\"png\",\"safety_tolerance\":3}",
            server.Calls[0].Body
        );
        Assert.Empty(result.Warnings);
    }

    [Theory]
    [InlineData("1MP")]
    [InlineData("2MP")]
    [InlineData("4MP")]
    [InlineData("8MP")]
    [InlineData("12MP")]
    [InlineData("16MP")]
    [InlineData("1k")]
    [InlineData("2k")]
    [InlineData("4k")]
    [InlineData("hd")]
    [InlineData("fhd")]
    [InlineData("qhd")]
    [InlineData("uhd")]
    [InlineData("match_first_image")]
    [InlineData("auto")]
    [UpstreamTest(
        Id + "sends resolution %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a2044448fc281c32d8101083ed90d739652200b3"
    )]
    public async Task SendsResolution(string resolution)
    {
        var server = new BlackForestLabsServer();

        await CreateBasicModel(server, ModelId)
            .DoGenerateAsync(
                Call(blackForestLabs: "{\"resolution\":\"" + resolution + "\"}"),
                CancellationToken.None
            );

        AssertJson(Body + ",\"resolution\":\"" + resolution + "\"}", server.Calls[0].Body);
    }

    [Fact]
    [UpstreamTest(
        Id + "sends exact dimensions for size and drops resolution and aspect ratio",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a2044448fc281c32d8101083ed90d739652200b3"
    )]
    public async Task SendsExactDimensionsForSizeAndDropsResolutionAndAspectRatio()
    {
        var server = new BlackForestLabsServer();

        var result = await CreateBasicModel(server, ModelId)
            .DoGenerateAsync(
                Call(
                    size: "2560x1080",
                    aspectRatio: "21:9",
                    blackForestLabs: "{\"resolution\":\"4k\"}"
                ),
                CancellationToken.None
            );

        AssertJson(Body + ",\"width\":2560,\"height\":1080}", server.Calls[0].Body);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Id + "sends reference images in the images array",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a2044448fc281c32d8101083ed90d739652200b3"
    )]
    public async Task SendsReferenceImagesInTheImagesArray()
    {
        var server = new BlackForestLabsServer();

        await CreateBasicModel(server, ModelId)
            .DoGenerateAsync(
                Call(
                    files: new[]
                    {
                        ImageModelFile.FromUrl("https://example.com/reference.png"),
                        ImageModelFile.FromFile(Convert.FromBase64String("dGVzdA=="), "image/png"),
                    }
                ),
                CancellationToken.None
            );

        AssertJson(
            Body + ",\"images\":[\"https://example.com/reference.png\",\"dGVzdA==\"]}",
            server.Calls[0].Body
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "omits seed and steps, which the endpoint rejects, with warnings",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a2044448fc281c32d8101083ed90d739652200b3"
    )]
    public async Task OmitsSeedAndStepsWhichTheEndpointRejectsWithWarnings()
    {
        var server = new BlackForestLabsServer();

        var result = await CreateBasicModel(server, ModelId)
            .DoGenerateAsync(
                Call(seed: 42, blackForestLabs: "{\"steps\":8,\"grounding\":true}"),
                CancellationToken.None
            );

        AssertJson(Body + "}", server.Calls[0].Body);
        Assert.Equal(
            new (string, string?, string?)[]
            {
                ("unsupported", "seed", null),
                ("unsupported", "blackForestLabs.grounding", null),
                ("unsupported", "blackForestLabs.steps", null),
            },
            result.Warnings.Select(Warning).ToArray()
        );
    }

    [Theory]
    [InlineData("{\"resolution\":\"1.5k\"}")]
    [InlineData("{\"resolution\":\"768sq\"}")]
    [InlineData("{\"mode\":\"turbo\"}")]
    [InlineData("{\"width\":256,\"height\":256}")]
    [InlineData("{\"width\":1024}")]
    [UpstreamTest(
        Id + "rejects invalid provider options %j before submission",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a2044448fc281c32d8101083ed90d739652200b3"
    )]
    public async Task RejectsInvalidProviderOptionsBeforeSubmission(string blackForestLabs)
    {
        var server = new BlackForestLabsServer();

        await Assert.ThrowsAnyAsync<Exception>(() =>
            CreateBasicModel(server, ModelId)
                .DoGenerateAsync(Call(blackForestLabs: blackForestLabs), CancellationToken.None)
        );

        Assert.Empty(server.Calls);
    }

    [Theory]
    [InlineData("flux-3.2-image")]
    [InlineData("flux-4")]
    [InlineData("flux-4-image")]
    [UpstreamTest(
        Id + "uses the FLUX 3.1 Image format for unknown model ID %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a2044448fc281c32d8101083ed90d739652200b3"
    )]
    public async Task UsesTheFlux31ImageFormatForUnknownModelId(string modelId)
    {
        var server = new BlackForestLabsServer();

        var result = await CreateBasicModel(server, modelId)
            .DoGenerateAsync(
                Call(seed: 42, blackForestLabs: "{\"mode\":\"fast\",\"resolution\":\"2MP\"}"),
                CancellationToken.None
            );

        Assert.Equal("https://api.example.com/v1/" + modelId, server.Calls[0].Url);
        AssertJson(Body + ",\"resolution\":\"2MP\",\"mode\":\"fast\"}", server.Calls[0].Body);
        Assert.Equal(
            new (string, string?, string?)[] { ("unsupported", "seed", null) },
            result.Warnings.Select(Warning).ToArray()
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "keeps the Klein format for flux-3-image-klein variants",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a2044448fc281c32d8101083ed90d739652200b3"
    )]
    public async Task KeepsTheKleinFormatForFlux3ImageKleinVariants()
    {
        var server = new BlackForestLabsServer();

        var result = await CreateBasicModel(server, "flux-3-image-klein-2")
            .DoGenerateAsync(
                Call(seed: 42, blackForestLabs: "{\"steps\":8,\"mode\":\"fast\"}"),
                CancellationToken.None
            );

        AssertJson(Body + ",\"seed\":42,\"steps\":8}", server.Calls[0].Body);
        Assert.Equal(
            new (string, string?, string?)[] { ("unsupported", "blackForestLabs.mode", null) },
            result.Warnings.Select(Warning).ToArray()
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "warns that mode is unsupported on flux-3-image",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a2044448fc281c32d8101083ed90d739652200b3"
    )]
    public async Task WarnsThatModeIsUnsupportedOnFlux3Image()
    {
        var server = new BlackForestLabsServer();

        var result = await CreateBasicModel(server, "flux-3-image")
            .DoGenerateAsync(Call(blackForestLabs: "{\"mode\":\"fast\"}"), CancellationToken.None);

        AssertJson(Body + "}", server.Calls[0].Body);
        Assert.Equal(
            new (string, string?, string?)[] { ("unsupported", "blackForestLabs.mode", null) },
            result.Warnings.Select(Warning).ToArray()
        );
    }
}
