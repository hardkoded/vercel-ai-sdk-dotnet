// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.Upstream.ProviderUtils.ConvertToFormData.ConvertToFormDataFixture;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.ConvertToFormData;

/// <summary>Port of <c>convert-to-form-data.test.ts</c> &gt; <c>convertToFormData() > type validation</c>.</summary>
public sealed class TypeValidationTests
{
    private const string Prefix =
        "packages/provider-utils/src/convert-to-form-data.test.ts::convertToFormData() > type validation::";

    [Fact]
    [UpstreamTest(
        Prefix + "should accept typed input objects",
        Coverage = UpstreamCoverage.Partial,
        Note = "C# has no compile-time shape check for the typed input; only the runtime values are checked."
    )]
    public async Task Accepts_typed_input_objects_checks_values_only()
    {
        // The input is a typed key/value list in C#; there is no compile-time shape check to port.
        using var formData = MultipartForm.ConvertToFormData(
            new[]
            {
                Entry("model", "dall-e-3"),
                Entry("prompt", "A sunset"),
                Entry("n", 1),
                Entry("size", "1024x1024"),
            }
        );

        Assert.Equal("dall-e-3", await GetStringAsync(formData, "model"));
        Assert.Equal("A sunset", await GetStringAsync(formData, "prompt"));
        Assert.Equal("1", await GetStringAsync(formData, "n"));
        Assert.Equal("1024x1024", await GetStringAsync(formData, "size"));
    }
}
