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

/// <summary>Port of <c>openai-files.test.ts</c> &gt; <c>OpenAI Files - getFileMetadata</c>.</summary>
public sealed class GetFileMetadataTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - getFileMetadata::should reject a blank openai file id (%j)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsBlankFileIds()
    {
        foreach (var id in new[] { string.Empty, "   " })
        {
            var capture = new OpenAICapture { ResponseJson = "{\"id\":\"file\"}" };
            var exception = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
                new OpenAIFileStore(OpenAITestSupport.Provider(capture)).GetMetadataAsync(
                    new OpenAIFileReference(id),
                    CancellationToken.None
                )
            );
            Assert.EndsWith(
                "file reference is missing an 'openai' file id.",
                exception.Message,
                StringComparison.Ordinal
            );
            Assert.Equal("file", exception.Parameter);
            Assert.Empty(capture.Uri);
        }
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - getFileMetadata::should reject a reference without an openai file id",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsMissingFileId()
    {
        var capture = new OpenAICapture { ResponseJson = "{\"id\":\"file\"}" };
        var exception = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            new OpenAIFileStore(OpenAITestSupport.Provider(capture)).GetMetadataAsync(
                new OpenAIFileReference(null),
                CancellationToken.None
            )
        );
        Assert.EndsWith(
            "file reference is missing an 'openai' file id.",
            exception.Message,
            StringComparison.Ordinal
        );
        Assert.Equal("file", exception.Parameter);
        Assert.Empty(capture.Uri);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - getFileMetadata::should preserve dot-segment file id $fileId as a URL path segment",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PreservesDotSegmentFileIds()
    {
        foreach (var pair in new[] { (".", "%252E"), ("..", "%252E%252E") })
        {
            var capture = new OpenAICapture { ResponseJson = "{\"id\":\"file\"}" };
            await new OpenAIFileStore(OpenAITestSupport.Provider(capture)).GetMetadataAsync(
                new OpenAIFileReference(pair.Item1),
                CancellationToken.None
            );
            Assert.Equal("https://api.openai.com/v1/files/" + pair.Item2, capture.Uri);
        }
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - getFileMetadata::should omit expiresAt when the provider reports none",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task OmitsMissingExpiry()
    {
        var capture = new OpenAICapture
        {
            ResponseJson =
                "{\"id\":\"file-abc\",\"filename\":\"notes.txt\",\"bytes\":4,\"created_at\":1700000000,\"status\":\"processed\",\"expires_at\":null}",
        };
        var metadata = await new OpenAIFileStore(
            OpenAITestSupport.Provider(capture)
        ).GetMetadataAsync(new OpenAIFileReference("file-abc"), CancellationToken.None);
        Assert.Null(metadata.ExpiresAt);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1700000000), metadata.CreatedAt);
        Assert.Equal(4, metadata.Bytes);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - getFileMetadata::should retrieve file metadata via GET",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RetrievesFileMetadata()
    {
        var capture = new OpenAICapture
        {
            ResponseJson =
                "{\"id\":\"file-abc123\",\"bytes\":1024,\"created_at\":1700000000,\"filename\":\"test.jsonl\",\"purpose\":\"batch\",\"status\":\"processed\",\"expires_at\":1700172800}",
        };
        var metadata = await new OpenAIFileStore(
            OpenAITestSupport.Provider(capture)
        ).GetMetadataAsync(new OpenAIFileReference("file-abc123"), CancellationToken.None);
        Assert.Equal("GET", capture.Method);
        Assert.EndsWith("/files/file-abc123", capture.Uri, StringComparison.Ordinal);
        Assert.Equal("file-abc123", metadata.ProviderReference["openai"]);
        Assert.True(
            System.Text.Json.Nodes.JsonNode.DeepEquals(
                System.Text.Json.Nodes.JsonNode.Parse(
                    "{\"openai\":{\"filename\":\"test.jsonl\",\"purpose\":\"batch\",\"bytes\":1024,\"createdAt\":1700000000,\"status\":\"processed\",\"expiresAt\":1700172800}}"
                ),
                System.Text.Json.Nodes.JsonNode.Parse(metadata.ProviderMetadata.GetRawText())
            )
        );
        Assert.Equal("file-abc123", metadata.Id);
        Assert.Equal("test.jsonl", metadata.Filename);
        Assert.Equal(1024, metadata.Bytes);
        Assert.Equal("batch", metadata.Purpose);
        Assert.Equal("processed", metadata.Status);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1700000000), metadata.CreatedAt);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1700172800), metadata.ExpiresAt);
    }
}
