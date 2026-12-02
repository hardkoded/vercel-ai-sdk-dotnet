// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.Upstream.ProviderUtils.ConvertToFormData.ConvertToFormDataFixture;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.ConvertToFormData;

/// <summary>Port of <c>convert-to-form-data.test.ts</c> &gt; <c>convertToFormData() > basic values</c>.</summary>
public sealed class BasicValuesTests
{
    private const string Prefix =
        "packages/provider-utils/src/convert-to-form-data.test.ts::convertToFormData() > basic values::";

    [Fact]
    [UpstreamTest(
        Prefix + "should add string values to form data",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_add_string_values_to_form_data()
    {
        using var formData = MultipartForm.ConvertToFormData(
            new[] { Entry("model", "gpt-image-1"), Entry("prompt", "A cute cat") }
        );

        Assert.Equal("gpt-image-1", await GetStringAsync(formData, "model"));
        Assert.Equal("A cute cat", await GetStringAsync(formData, "prompt"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should add number values as strings",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_add_number_values_as_strings()
    {
        using var formData = MultipartForm.ConvertToFormData(
            new[] { Entry("n", 2), Entry("seed", 42) }
        );

        Assert.Equal("2", await GetStringAsync(formData, "n"));
        Assert.Equal("42", await GetStringAsync(formData, "seed"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should add Blob values to form data",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_Blob_values_to_form_data()
    {
        using var blob = Blob("test", "image/png");
        using var formData = MultipartForm.ConvertToFormData(new[] { Entry("image", blob) });

        Assert.IsAssignableFrom<HttpContent>(Get(formData, "image"));
    }
}
