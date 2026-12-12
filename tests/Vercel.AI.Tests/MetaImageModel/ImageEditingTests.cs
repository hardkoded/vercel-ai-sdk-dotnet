// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using static Vercel.AI.Tests.MetaImageModel.MetaImageModelTestSupport;

namespace Vercel.AI.Tests.MetaImageModel;

public sealed class ImageEditingTests
{
    private const string Id = Prefix + " > image editing::";

    [Fact]
    [UpstreamTest(
        Id + "sends the input images in a JSON body",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_the_input_images_in_a_JSON_body()
    {
        var (_, model, handler) = Create(Fixture("meta-image-edit.1"));

        await model.DoGenerateAsync(
            Call(
                prompt: "Add a red wool hat",
                files:
                [
                    ImageModelFile.FromFile([137, 80, 78, 71], "image/png"),
                    ImageModelFile.FromBase64("UklGRg==", "image/webp"),
                    ImageModelFile.FromUrl("https://example.com/mug.webp"),
                ],
                providerOptions: "{\"meta\":{\"reasoningStrength\":\"low\"}}"
            ),
            CancellationToken.None
        );

        var call = handler.Calls[0];
        Assert.Equal(EditsUrl, call.Uri.AbsoluteUri);
        Assert.StartsWith(
            "application/json",
            call.Header("Content-Type"),
            StringComparison.Ordinal
        );
        AssertJsonEqual(
            "{\"model\":\"muse-image-1.0\",\"prompt\":\"Add a red wool hat\",\"images\":[{\"image_url\":\"data:image/png;base64,iVBORw==\"},{\"image_url\":\"data:image/webp;base64,UklGRg==\"},{\"image_url\":\"https://example.com/mug.webp\"}],\"n\":1,\"response_format\":\"b64_json\",\"reasoning_strength\":\"low\"}",
            call.Text
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "warns that masks are not supported",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Warns_that_masks_are_not_supported()
    {
        var (_, model, handler) = Create(Fixture("meta-image-edit.1"));

        var result = await model.DoGenerateAsync(
            Call(
                files: [ImageModelFile.FromUrl("https://example.com/fox.png")],
                mask: ImageModelFile.FromUrl("https://example.com/mask.png")
            ),
            CancellationToken.None
        );

        AssertUnsupported(
            Assert.Single(result.Warnings),
            "mask",
            "Meta image edits do not support masks. The mask is not sent, so the edit applies to the whole image."
        );
        Assert.False(Json(handler.Calls[0].Text).TryGetProperty("mask", out _));
    }
}
