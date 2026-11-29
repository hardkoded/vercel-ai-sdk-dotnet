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

/// <summary>Port of <c>openai-files.test.ts</c> &gt; <c>OpenAI Files - deleteFile</c>.</summary>
public sealed class DeleteFileTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - deleteFile::should delete a file via DELETE",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DeletesFile()
    {
        var capture = new OpenAICapture { ResponseJson = "{\"id\":\"file-abc\",\"deleted\":true}" };
        var result = await new OpenAIFileStore(OpenAITestSupport.Provider(capture)).DeleteAsync(
            new OpenAIFileReference("file-abc"),
            CancellationToken.None
        );
        Assert.Equal("DELETE", capture.Method);
        Assert.EndsWith("/files/file-abc", capture.Uri, StringComparison.Ordinal);
        Assert.True(result.Deleted);
        Assert.Equal("file-abc", result.ProviderReference["openai"]);
    }
}
