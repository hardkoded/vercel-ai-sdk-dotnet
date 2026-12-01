// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using static Vercel.AI.Tests.ConvertToGoogleMessages.ConvertSupport;

namespace Vercel.AI.Tests.ConvertToGoogleMessages;

/// <summary>Port of <c>convert-to-google-messages.test.ts</c> &gt; <c>top-level-only media type resolution</c>.</summary>
public sealed class TopLevelOnlyMediaTypeResolutionTests
{
    private const string Suite = TestFile + "top-level-only media type resolution::";
    private const string PngBase64 = "iVBORw0KGgo=";

    private static GooglePrompt Run(GoogleFileUserPart file) =>
        Convert(new GoogleMessageOptions(), new GoogleUserTurn([file]));

    private static GoogleFileUserPart Inline(string mediaType) =>
        new(mediaType, "data") { Base64 = PngBase64 };

    private const string Png =
        "{\"inlineData\":{\"mimeType\":\"image/png\",\"data\":\"iVBORw0KGgo=\"}}";

    [Fact]
    [UpstreamTest(
        Suite + "passes full image/png through unchanged for inline data",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Passes_full_image_png_through_unchanged_for_inline_data()
    {
        GoogleTestSupport.JsonEqual(Run(Inline("image/png")).Contents[0]!["parts"]![0]!, Png);
    }

    [Fact]
    [UpstreamTest(
        Suite + "detects image subtype from inline bytes for top-level \"image\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Detects_image_subtype_from_inline_bytes_for_top_level_image()
    {
        GoogleTestSupport.JsonEqual(Run(Inline("image")).Contents[0]!["parts"]![0]!, Png);
    }

    [Fact]
    [UpstreamTest(
        Suite + "throws for top-level-only image with URL source (no bytes to detect)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Throws_for_top_level_only_image_with_URL_source_no_bytes_to_detect()
    {
        var error = Assert.ThrowsAny<Exception>(() =>
            Run(new GoogleFileUserPart("image", "url") { Url = "https://example.com/x.png" })
        );

        Assert.Matches("media type \"image\".*not passed as inline bytes", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Suite + "normalizes image/* wildcard via detection",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Normalizes_image_wildcard_via_detection()
    {
        GoogleTestSupport.JsonEqual(Run(Inline("image/*")).Contents[0]!["parts"]![0]!, Png);
    }
}
