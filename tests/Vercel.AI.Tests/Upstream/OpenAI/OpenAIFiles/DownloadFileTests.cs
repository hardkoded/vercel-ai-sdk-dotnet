// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.Upstream.OpenAI.OpenAIFiles.OpenAIFilesTestSupport;

namespace Vercel.AI.Tests.Upstream.OpenAI.OpenAIFiles;

/// <summary>Port of <c>openai-files.test.ts</c> &gt; <c>OpenAI Files - downloadFile</c>.</summary>
public sealed class DownloadFileTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - downloadFile::should expose the response content type as mediaType (parameters stripped)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task StripsContentTypeParameters()
    {
        var capture = new OpenAICapture
        {
            ResponseBytes = new byte[] { 9 },
            ResponseMediaType = "application/octet-stream; charset=utf-8",
        };
        var download = await new OpenAIFileStore(OpenAIUpstream.Provider(capture)).DownloadAsync(
            new OpenAIFileReference("file-abc"),
            CancellationToken.None
        );
        Assert.Equal("application/octet-stream", download.MediaType);
        Assert.Equal(new byte[] { 9 }, download.Data!);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - downloadFile::should download file content as a stream",
        Coverage = UpstreamCoverage.Partial,
        Note = "The GET request and the content match. DownloadAsync returns the bytes, not a stream (#1969)."
    )]
    public async Task DownloadsFileContent()
    {
        var capture = new OpenAICapture
        {
            ResponseBytes = Encoding.UTF8.GetBytes("{\"result\":\"ok\"}\n"),
            ResponseMediaType = "application/octet-stream",
        };
        var download = await new OpenAIFileStore(OpenAIUpstream.Provider(capture)).DownloadAsync(
            new OpenAIFileReference("file-abc123"),
            CancellationToken.None
        );
        Assert.Equal("GET", capture.Method);
        Assert.EndsWith("/files/file-abc123/content", capture.Uri, StringComparison.Ordinal);
        Assert.Equal("{\"result\":\"ok\"}\n", Encoding.UTF8.GetString(download.Data));
    }
}
