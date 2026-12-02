// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.Upstream.ProviderUtils.ConvertToFormData.ConvertToFormDataFixture;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.ConvertToFormData;

/// <summary>Port of <c>convert-to-form-data.test.ts</c> &gt; <c>convertToFormData() > array values</c>.</summary>
public sealed class ArrayValuesTests
{
    private const string Prefix =
        "packages/provider-utils/src/convert-to-form-data.test.ts::convertToFormData() > array values::";

    [Fact]
    [UpstreamTest(
        Prefix + "should add single-element arrays as single value without [] suffix",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_single_element_arrays_as_single_value_without_suffix()
    {
        using var blob = Blob("test", "image/png");
        using var formData = MultipartForm.ConvertToFormData(
            new[] { Entry("image", new[] { blob }) }
        );

        Assert.IsAssignableFrom<HttpContent>(Get(formData, "image"));
        Assert.False(Has(formData, "image[]"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should add multi-element arrays with [] suffix",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_multi_element_arrays_with_suffix()
    {
        using var blob1 = Blob("test1", "image/png");
        using var blob2 = Blob("test2", "image/jpeg");
        using var formData = MultipartForm.ConvertToFormData(
            new[] { Entry("image", new[] { blob1, blob2 }) }
        );

        Assert.False(Has(formData, "image"));
        var images = GetAll(formData, "image[]");
        Assert.Equal(2, images.Count);
        Assert.All(images, image => Assert.IsAssignableFrom<HttpContent>(image));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should add multi-element arrays without [] suffix when useArrayBrackets is false",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_multi_element_arrays_without_suffix_when_useArrayBrackets_is_false()
    {
        using var blob1 = Blob("test1", "image/png");
        using var blob2 = Blob("test2", "image/jpeg");
        using var formData = MultipartForm.ConvertToFormData(
            new[] { Entry("image", new[] { blob1, blob2 }) },
            useArrayBrackets: false
        );

        Assert.False(Has(formData, "image[]"));
        var images = GetAll(formData, "image");
        Assert.Equal(2, images.Count);
        Assert.All(images, image => Assert.IsAssignableFrom<HttpContent>(image));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle empty arrays by not adding any values",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_empty_arrays_by_not_adding_any_values()
    {
        using var formData = MultipartForm.ConvertToFormData(
            new[] { Entry("model", "test"), Entry("images", Array.Empty<HttpContent>()) }
        );

        Assert.Equal("test", await GetStringAsync(formData, "model"));
        Assert.False(Has(formData, "images"));
        Assert.False(Has(formData, "images[]"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should add string arrays with [] suffix",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_add_string_arrays_with_suffix()
    {
        using var formData = MultipartForm.ConvertToFormData(
            new[] { Entry("tags", new[] { "cat", "cute", "animal" }) }
        );

        var tags = GetAll(formData, "tags[]");
        Assert.Equal(3, tags.Count);
        var values = new List<string>();
        foreach (var tag in tags)
        {
            values.Add(await tag.ReadAsStringAsync());
        }

        Assert.Equal(new[] { "cat", "cute", "animal" }, values);
    }
}
