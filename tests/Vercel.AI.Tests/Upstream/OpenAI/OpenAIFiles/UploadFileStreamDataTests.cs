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

/// <summary>Port of <c>openai-files.test.ts</c> &gt; <c>OpenAI Files - uploadFile (stream data)</c>.</summary>
public sealed class UploadFileStreamDataTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - uploadFile (stream data)::should stream a multipart upload with fields preceding the file part",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task StreamsFileUploadAfterFields()
    {
        var capture = new OpenAICapture
        {
            ResponseJson = UploadResponse.Replace("file-abc123", "file-stream1"),
        };
        using var data = new MemoryStream(Encoding.UTF8.GetBytes("{\"a\":1}\n{\"b\":2}\n"));
        var metadata = await new OpenAIFileStore(
            OpenAITestSupport.Provider(capture)
        ).UploadFileAsync(StreamCall(data, "batch.jsonl", "batch", 172800), CancellationToken.None);
        Assert.Equal("file-stream1", metadata.ProviderReference["openai"]);
        Assert.StartsWith(
            "multipart/form-data; boundary=",
            OpenAITestSupport.Header(capture, "Content-Type"),
            StringComparison.Ordinal
        );
        Assert.Contains(
            "boundary=ai-sdk-multipart-",
            OpenAITestSupport.Header(capture, "Content-Type"),
            StringComparison.Ordinal
        );
        Assert.Equal(
            new[] { "purpose", "expires_after[anchor]", "expires_after[seconds]", "file" },
            capture.Parts.Select(part => part.Name)
        );
        Assert.Equal("batch", PartText(capture, "purpose"));
        Assert.Equal("created_at", PartText(capture, "expires_after[anchor]"));
        Assert.Equal("172800", PartText(capture, "expires_after[seconds]"));
        Assert.Equal("batch.jsonl", capture.Parts[3].FileName);
        Assert.Equal("{\"a\":1}\n{\"b\":2}\n", Encoding.UTF8.GetString(capture.Parts[3].Data));
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - uploadFile (stream data)::should default the filename to \"blob\" on filename-less stream uploads",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DefaultsStreamFileNameToBlob()
    {
        var capture = await UploadStream(null);
        Assert.Equal("blob", Assert.Single(capture.Parts, part => part.Name == "file").FileName);

        // a streamed body escapes a name with backslashes
        var quoted = await UploadStream("caf\u00e9 \"x\".jsonl");
        Assert.Contains(
            "filename=\"caf\u00e9 \\\"x\\\".jsonl\"",
            quoted.Body,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - uploadFile (stream data)::should omit expiry fields on stream uploads without expiresAfter",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task OmitsStreamFileExpiryFields()
    {
        var capture = await UploadStream("batch.jsonl");
        Assert.DoesNotContain(capture.Parts, part =>
            part.Name.StartsWith("expires_after", StringComparison.Ordinal)
        );
    }
}
