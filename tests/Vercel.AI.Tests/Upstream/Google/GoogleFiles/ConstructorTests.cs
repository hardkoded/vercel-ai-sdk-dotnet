// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;

namespace Vercel.AI.Tests.Upstream.Google.GoogleFiles;

/// <summary>Port of <c>google-files.test.ts</c> &gt; <c>GoogleFiles &gt; constructor</c>.</summary>
public sealed class ConstructorTests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/google-files.test.ts::GoogleFiles > constructor::should expose correct provider and specification version",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ShouldExposeCorrectProviderAndSpecificationVersion()
    {
        var (_, provider) = GoogleFilesMock.Create();
        var files = provider.Files();
        Assert.Equal("google.generative-ai", files.Provider);
        Assert.Equal("v4", files.SpecificationVersion);
    }
}
