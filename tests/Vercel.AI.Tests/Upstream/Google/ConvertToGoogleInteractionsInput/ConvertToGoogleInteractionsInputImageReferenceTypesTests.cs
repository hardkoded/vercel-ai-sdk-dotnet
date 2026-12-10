// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.Google.ConvertToGoogleInteractionsInput;

/// <summary>Port of <c>convert-to-google-interactions-input.test.ts</c> &gt; <c>convertToGoogleInteractionsInput</c> &gt; <c>image reference types</c>.</summary>
public sealed class ConvertToGoogleInteractionsInputImageReferenceTypesTests
{
    private const string Prefix =
        ConvertToGoogleInteractionsInputSupport.Id + "image reference types::";

    [Fact]
    [UpstreamTest(
        Prefix + "annotates base and mask images and warns on non-image parts",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a0e23c477efa60cc50f1c9e6fff1d92ea58b0b2d"
    )]
    public void annotates_base_and_mask_images_and_warns_on_non_image_parts()
    {
        var result = ConvertToGoogleInteractionsInputSupport.Convert(
            new UserModelMessage(
                new UserContentPart[]
                {
                    File("image/png", [1, 2, 3], "base_image"),
                    File("image/png", [4, 5, 6], "mask"),
                    File("application/pdf", [7, 8, 9], "mask"),
                }
            )
        );

        GoogleTestSupport.JsonEqual(
            result.Input,
            """
            [{"type":"user_input","content":[
              {"type":"image","data":"AQID","mime_type":"image/png","annotations":[{"type":"image_metadata","reference_type":"base_image"}]},
              {"type":"image","data":"BAUG","mime_type":"image/png","annotations":[{"type":"image_metadata","reference_type":"mask"}]},
              {"type":"document","data":"BwgJ","mime_type":"application/pdf"}
            ]}]
            """
        );
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("other", warning.Type);
        Assert.Equal(
            "google.interactions: referenceType applies to image parts only; ignored for \"application/pdf\".",
            warning.Message
        );
    }

    private static FileContentPart File(string mediaType, byte[] data, string referenceType) =>
        new(mediaType, null, data, null)
        {
            ProviderOptions = GoogleTestSupport.ProviderOptions(
                "{\"google\":{\"referenceType\":\"" + referenceType + "\"}}"
            ),
        };
}
