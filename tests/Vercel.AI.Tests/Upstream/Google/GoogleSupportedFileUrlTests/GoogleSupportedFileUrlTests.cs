// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GoogleSupportedFileUrlTests;

/// <summary>Port of <c>google-supported-file-url.test.ts</c>.</summary>
public sealed class GoogleSupportedFileUrlTests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/google-supported-file-url.test.ts::should return true for valid Google generative language file URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Accepts_generative_language_file_urls()
    {
        Assert.True(
            GoogleFileUrls.IsSupported(
                "https://generativelanguage.googleapis.com/v1beta/files/00000000-00000000-00000000-00000000"
            )
        );
        Assert.True(
            GoogleFileUrls.IsSupported(
                "https://generativelanguage.googleapis.com/v1beta/files/test123"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-supported-file-url.test.ts::should return true for valid YouTube URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Accepts_public_youtube_watch_urls()
    {
        Assert.True(GoogleFileUrls.IsSupported("https://www.youtube.com/watch?v=dQw4w9WgXcQ"));
        Assert.True(GoogleFileUrls.IsSupported("https://youtube.com/watch?v=dQw4w9WgXcQ"));
        Assert.True(GoogleFileUrls.IsSupported("https://youtu.be/dQw4w9WgXcQ"));
        Assert.True(
            GoogleFileUrls.IsSupported(
                "https://www.youtube.com/watch?v=dQw4w9WgXcQ&feature=youtu.be"
            )
        );
        Assert.True(GoogleFileUrls.IsSupported("https://youtu.be/dQw4w9WgXcQ?t=42"));
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-supported-file-url.test.ts::should return false for invalid YouTube URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Rejects_youtube_urls_that_are_not_watch_links()
    {
        Assert.False(GoogleFileUrls.IsSupported("https://youtube.com/channel/UCdQw4w9WgXcQ"));
        Assert.False(GoogleFileUrls.IsSupported("https://youtube.com/playlist?list=PLdQw4w9WgXcQ"));
        Assert.False(GoogleFileUrls.IsSupported("https://m.youtube.com/watch?v=dQw4w9WgXcQ"));
        Assert.False(GoogleFileUrls.IsSupported("http://youtube.com/watch?v=dQw4w9WgXcQ"));
        Assert.False(GoogleFileUrls.IsSupported("https://vimeo.com/123456789"));
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/google-supported-file-url.test.ts::should return false for non-Google generative language file URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Rejects_urls_outside_the_files_endpoint()
    {
        Assert.False(GoogleFileUrls.IsSupported("https://example.com"));
        Assert.False(GoogleFileUrls.IsSupported("https://example.com/foo/bar"));
        Assert.False(GoogleFileUrls.IsSupported("https://generativelanguage.googleapis.com"));
        Assert.False(
            GoogleFileUrls.IsSupported("https://generativelanguage.googleapis.com/v1/other")
        );
        Assert.False(
            GoogleFileUrls.IsSupported("http://generativelanguage.googleapis.com/v1beta/files/test")
        );
        Assert.False(GoogleFileUrls.IsSupported("https://api.googleapis.com/v1beta/files/test"));
    }
}
