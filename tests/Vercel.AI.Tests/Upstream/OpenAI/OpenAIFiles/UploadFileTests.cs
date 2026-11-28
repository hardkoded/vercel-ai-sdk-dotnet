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

/// <summary>Port of <c>openai-files.test.ts</c> &gt; <c>OpenAI Files - uploadFile</c>.</summary>
public sealed class UploadFileTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - uploadFile::should default purpose to assistants when not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DefaultsFilePurpose()
    {
        var capture = await Upload(null, null);
        Assert.Equal(
            "assistants",
            Encoding.UTF8.GetString(
                Assert.Single(capture.Parts, part => part.Name == "purpose").Data
            )
        );
        Assert.DoesNotContain("expires_after", capture.Body, StringComparison.Ordinal);
        Assert.EndsWith("/files", capture.Uri, StringComparison.Ordinal);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - uploadFile::should pass expires_after as bracketed multipart fields",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesFileExpiry()
    {
        var capture = await Upload("assistants", 3600);
        Assert.Contains("name=\"expires_after[anchor]\"", capture.Body, StringComparison.Ordinal);
        Assert.Contains("created_at", capture.Body, StringComparison.Ordinal);
        Assert.Contains("name=\"expires_after[seconds]\"", capture.Body, StringComparison.Ordinal);
        Assert.Contains("3600", capture.Body, StringComparison.Ordinal);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - uploadFile::should set specificationVersion and provider",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SetsFileProviderIdentity()
    {
        var store = new OpenAIFileStore(OpenAIUpstream.Provider(new OpenAICapture()));
        Assert.Equal("openai.files", store.Provider);
        Assert.Equal("v4", store.SpecificationVersion);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - uploadFile::should return providerReference with openai key",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReturnsUploadedFileId()
    {
        var capture = new OpenAICapture
        {
            ResponseBytes = System.Text.Encoding.UTF8.GetBytes(
                "{\"id\":\"file-abc\",\"filename\":\"notes.txt\",\"purpose\":\"assistants\"}"
            ),
            ResponseMediaType = "application/json",
        };
        var file = await new OpenAIFileStore(OpenAIUpstream.Provider(capture)).UploadFileAsync(
            "notes.txt",
            new byte[] { 1 },
            "text/plain",
            CancellationToken.None
        );
        Assert.Equal("file-abc", file.Id);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - uploadFile::should send correct multipart request with purpose",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SendsFileMultipart()
    {
        var capture = await UploadBytes("assistants", null);
        Assert.Equal("assistants", PartText(capture, "purpose"));
        var file = Assert.Single(capture.Parts, part => part.Name == "file");
        Assert.Equal(new byte[] { 1, 2, 3 }, file.Data);
        Assert.Equal("application/octet-stream", file.MediaType);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - uploadFile::should return providerMetadata from response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReturnsUploadMetadata()
    {
        var capture = new OpenAICapture { ResponseJson = UploadResponse };
        var metadata = await new OpenAIFileStore(OpenAIUpstream.Provider(capture)).UploadAsync(
            "data.bin",
            new byte[] { 1, 2, 3 },
            "application/octet-stream",
            "assistants",
            null,
            CancellationToken.None
        );
        Assert.Equal("file-abc123", metadata.Id);
        Assert.Equal("test.csv", metadata.Filename);
        Assert.Equal("assistants", metadata.Purpose);
        Assert.Equal(1024, metadata.Bytes);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1700000000), metadata.CreatedAt);
        Assert.Equal("processed", metadata.Status);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - uploadFile::should omit expires_after fields when no expiry is requested",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task OmitsFileExpiryFields()
    {
        var capture = await UploadBytes("assistants", null);
        Assert.DoesNotContain(capture.Parts, part =>
            part.Name.StartsWith("expires_after", StringComparison.Ordinal)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - uploadFile::should pass auth headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesFileAuthHeaders()
    {
        var capture = new OpenAICapture { ResponseJson = UploadResponse };
        var provider = OpenAIUpstream.Provider(capture, options =>
        {
            options.Organization = "test-org";
            options.Project = "test-project";
            options.Headers["Custom-Header"] = "custom-value";
        });
        await new OpenAIFileStore(provider).UploadAsync(
            "data.bin",
            new byte[] { 1, 2, 3 },
            "application/octet-stream",
            "assistants",
            null,
            CancellationToken.None
        );
        Assert.Equal("Bearer test-api-key", OpenAIUpstream.Header(capture, "Authorization"));
        Assert.Equal("test-org", OpenAIUpstream.Header(capture, "OpenAI-Organization"));
        Assert.Equal("test-project", OpenAIUpstream.Header(capture, "OpenAI-Project"));
        Assert.Equal("custom-value", OpenAIUpstream.Header(capture, "Custom-Header"));
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - uploadFile::should handle base64 string data",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task HandlesBase64StringData()
    {
        var capture = new OpenAICapture { ResponseJson = UploadResponse };
        var result = await new OpenAIFileStore(OpenAIUpstream.Provider(capture)).UploadFileAsync(
            new Vercel.AI.Operations.UploadFileCall(
                new Vercel.AI.Operations.UploadData(
                    "data",
                    Convert.ToBase64String(Encoding.UTF8.GetBytes("hello world"))
                ),
                "application/octet-stream",
                null,
                CancellationToken.None,
                null,
                System
                    .Text.Json.JsonDocument.Parse("{\"openai\":{\"purpose\":\"assistants\"}}")
                    .RootElement.Clone()
            ),
            CancellationToken.None
        );
        Assert.Equal("file-abc123", result.ProviderReference.Id);
        Assert.Equal("openai", result.ProviderReference.Provider);
        Assert.Equal(
            "hello world",
            Encoding.UTF8.GetString(Assert.Single(capture.Parts, part => part.Name == "file").Data)
        );
    }
}
