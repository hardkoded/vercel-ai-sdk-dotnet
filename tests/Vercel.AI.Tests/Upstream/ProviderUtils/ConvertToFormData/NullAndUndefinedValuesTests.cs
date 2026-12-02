// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.Upstream.ProviderUtils.ConvertToFormData.ConvertToFormDataFixture;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.ConvertToFormData;

/// <summary>Port of <c>convert-to-form-data.test.ts</c> &gt; <c>convertToFormData() > null and undefined values</c>.</summary>
public sealed class NullAndUndefinedValuesTests
{
    private const string Prefix =
        "packages/provider-utils/src/convert-to-form-data.test.ts::convertToFormData() > null and undefined values::";

    [Fact]
    [UpstreamTest(Prefix + "should skip null values", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_skip_null_values()
    {
        using var formData = MultipartForm.ConvertToFormData(
            new[] { Entry("model", "gpt-image-1"), Entry("mask", null) }
        );

        Assert.Equal("gpt-image-1", await GetStringAsync(formData, "model"));
        Assert.False(Has(formData, "mask"));
    }

    [Fact]
    [UpstreamTest(Prefix + "should skip undefined values", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_skip_undefined_values()
    {
        // C# has no undefined; an unset value is null.
        using var formData = MultipartForm.ConvertToFormData(
            new[] { Entry("model", "gpt-image-1"), Entry("size", null) }
        );

        Assert.Equal("gpt-image-1", await GetStringAsync(formData, "model"));
        Assert.False(Has(formData, "size"));
    }
}
