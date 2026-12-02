// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.Upstream.ProviderUtils.ConvertToFormData.ConvertToFormDataFixture;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.ConvertToFormData;

/// <summary>Port of <c>convert-to-form-data.test.ts</c> &gt; <c>convertToFormData() > mixed values</c>.</summary>
public sealed class MixedValuesTests
{
    private const string Prefix =
        "packages/provider-utils/src/convert-to-form-data.test.ts::convertToFormData() > mixed values::";

    [Fact]
    [UpstreamTest(
        Prefix + "should handle a complex input with various types",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_a_complex_input_with_various_types()
    {
        using var blob = Blob("image data", "image/png");
        using var formData = MultipartForm.ConvertToFormData(
            new[]
            {
                Entry("model", "gpt-image-1"),
                Entry("prompt", "Edit this image"),
                Entry("image", new[] { blob }),
                Entry("mask", null),
                Entry("n", 1),
                Entry("size", "1024x1024"),
                Entry("quality", "high"),
            }
        );

        Assert.Equal("gpt-image-1", await GetStringAsync(formData, "model"));
        Assert.Equal("Edit this image", await GetStringAsync(formData, "prompt"));
        Assert.IsAssignableFrom<HttpContent>(Get(formData, "image"));
        Assert.False(Has(formData, "mask"));
        Assert.Equal("1", await GetStringAsync(formData, "n"));
        Assert.Equal("1024x1024", await GetStringAsync(formData, "size"));
        Assert.Equal("high", await GetStringAsync(formData, "quality"));
    }
}
