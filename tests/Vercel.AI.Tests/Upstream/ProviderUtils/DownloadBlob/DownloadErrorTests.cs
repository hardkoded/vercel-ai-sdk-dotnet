// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.DownloadBlob;

/// <summary>Port of <c>download-blob.test.ts</c> &gt; <c>DownloadError</c>. Upstream also checks <c>isInstance(undefined)</c>, which has no separate C# value.</summary>
public sealed class DownloadErrorTests
{
    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::DownloadError::should create error with status code and text",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_error_with_status_code_and_text()
    {
        var error = DownloadError.FromStatus("https://example.com/test.png", 403, "Forbidden");

        Assert.Equal("AI_DownloadError", error.ErrorName);
        Assert.Equal("https://example.com/test.png", error.Url);
        Assert.Equal(403, error.StatusCode);
        Assert.Equal("Forbidden", error.StatusText);
        Assert.Equal(
            "Failed to download https://example.com/test.png: 403 Forbidden",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::DownloadError::should create error with cause",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_error_with_cause()
    {
        var cause = new InvalidOperationException("Connection refused");
        var error = DownloadError.FromCause("https://example.com/test.png", cause);

        Assert.Equal("https://example.com/test.png", error.Url);
        Assert.Same(cause, error.InnerException);
        Assert.Contains("Connection refused", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::DownloadError::should create error with custom message",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_error_with_custom_message()
    {
        var error = new DownloadError("https://example.com/test.png", "Custom error message");

        Assert.Equal("Custom error message", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/download-blob.test.ts::DownloadError::should identify DownloadError instances correctly",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_identify_DownloadError_instances_correctly()
    {
        var downloadError = new DownloadError("https://example.com/test.png", "failed");
        var regularError = new Exception("Not a download error");

        Assert.True(DownloadError.IsInstance(downloadError));
        Assert.False(DownloadError.IsInstance(regularError));
        Assert.False(DownloadError.IsInstance(null));
    }
}
