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
        var capture = await UploadBytes(null, null);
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
        var capture = await UploadBytes("assistants", 3600);
        Assert.Equal("created_at", PartText(capture, "expires_after[anchor]"));
        Assert.Equal("3600", PartText(capture, "expires_after[seconds]"));
        Assert.DoesNotContain(capture.Parts, part => part.Name == "expires_after");
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - uploadFile::should set specificationVersion and provider",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SetsFileProviderIdentity()
    {
        var store = new OpenAIFileStore(OpenAITestSupport.Provider(new OpenAICapture()));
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
            ResponseJson = UploadResponse.Replace("file-abc123", "file-xyz789"),
        };
        var result = await CallUpload(
            capture,
            new byte[] { 1, 2, 3 },
            "application/octet-stream",
            "assistants",
            null
        );
        Assert.Equal(
            new Dictionary<string, string> { ["openai"] = "file-xyz789" },
            result.ProviderReference
        );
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

        // a quote and non-ASCII text in the name are written as FormData writes them
        var named = new OpenAICapture { ResponseJson = UploadResponse };
        await new OpenAIFileStore(OpenAITestSupport.Provider(named)).UploadFileAsync(
            new Vercel.AI.Operations.UploadFileCall(
                new Vercel.AI.Operations.UploadData("data", new byte[] { 1 }),
                "application/octet-stream",
                "caf\u00e9 \"x\".csv",
                CancellationToken.None,
                null,
                null
            ),
            CancellationToken.None
        );
        Assert.Contains("filename=\"caf\u00e9 %22x%22.csv\"", named.Body, StringComparison.Ordinal);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - uploadFile::should return providerMetadata from response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReturnsUploadMetadata()
    {
        var capture = new OpenAICapture { ResponseJson = UploadResponse };
        var result = await CallUpload(
            capture,
            new byte[] { 1, 2, 3 },
            "application/octet-stream",
            "assistants",
            null
        );
        Assert.True(
            System.Text.Json.Nodes.JsonNode.DeepEquals(
                System.Text.Json.Nodes.JsonNode.Parse(
                    "{\"openai\":{\"filename\":\"test.csv\",\"purpose\":\"assistants\",\"bytes\":1024,\"createdAt\":1700000000,\"status\":\"processed\"}}"
                ),
                System.Text.Json.Nodes.JsonNode.Parse(result.ProviderMetadata!.Value.GetRawText())
            )
        );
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
        await CallUpload(
            capture,
            new byte[] { 1, 2, 3 },
            "application/octet-stream",
            "assistants",
            null,
            options =>
            {
                options.Organization = "test-org";
                options.Project = "test-project";
                options.Headers["Custom-Header"] = "custom-value";
            }
        );
        Assert.Equal("Bearer test-api-key", OpenAITestSupport.Header(capture, "Authorization"));
        Assert.Equal("test-org", OpenAITestSupport.Header(capture, "OpenAI-Organization"));
        Assert.Equal("test-project", OpenAITestSupport.Header(capture, "OpenAI-Project"));
        Assert.Equal("custom-value", OpenAITestSupport.Header(capture, "Custom-Header"));
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - uploadFile::should handle base64 string data",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task HandlesBase64StringData()
    {
        var capture = new OpenAICapture { ResponseJson = UploadResponse };
        var result = await new OpenAIFileStore(OpenAITestSupport.Provider(capture)).UploadFileAsync(
            new Vercel.AI.Operations.UploadFileCall(
                new Vercel.AI.Operations.UploadData(
                    "data",
                    Convert.ToBase64String(Encoding.UTF8.GetBytes("hello world"))
                ),
                "application/octet-stream",
                null,
                CancellationToken.None,
                null,
                OperationJson.ToDictionary(
                    System
                        .Text.Json.JsonDocument.Parse("{\"openai\":{\"purpose\":\"assistants\"}}")
                        .RootElement.Clone()
                )
            ),
            CancellationToken.None
        );
        Assert.Equal(
            new Dictionary<string, string> { ["openai"] = "file-abc123" },
            result.ProviderReference
        );
        Assert.Equal(
            "hello world",
            Encoding.UTF8.GetString(Assert.Single(capture.Parts, part => part.Name == "file").Data)
        );

        // an empty name is sent as it is, and an empty result name is left out
        var empty = new OpenAICapture { ResponseJson = "{\"id\":\"file-abc123\"}" };
        var unnamed = await new OpenAIFileStore(OpenAITestSupport.Provider(empty)).UploadFileAsync(
            new Vercel.AI.Operations.UploadFileCall(
                new Vercel.AI.Operations.UploadData("data", new byte[] { 1 }),
                "application/octet-stream",
                string.Empty,
                CancellationToken.None,
                null,
                null
            ),
            CancellationToken.None
        );
        Assert.Null(unnamed.Filename);
        Assert.Contains("filename=\"\"", empty.Body, StringComparison.Ordinal);
    }
}
