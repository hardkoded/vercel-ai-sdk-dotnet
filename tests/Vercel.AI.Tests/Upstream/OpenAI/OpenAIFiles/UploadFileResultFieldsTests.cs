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

/// <summary>Port of <c>openai-files.test.ts</c> &gt; <c>OpenAI Files - uploadFile (result fields)</c>.</summary>
public sealed class UploadFileResultFieldsTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - uploadFile (result fields)::should expose byteSize/createdAt/expiresAt from the upload response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ExposesUploadResultFields()
    {
        var capture = new OpenAICapture
        {
            ResponseJson =
                "{\"id\":\"file-exp1\",\"object\":\"file\",\"bytes\":2048,\"created_at\":1700000000,\"filename\":\"batch.jsonl\",\"purpose\":\"batch\",\"status\":\"processed\",\"expires_at\":1700172800}",
        };
        var metadata = await new OpenAIFileStore(OpenAIUpstream.Provider(capture)).UploadAsync(
            "batch.jsonl",
            new byte[] { 1, 2, 3 },
            "application/jsonl",
            "batch",
            172800,
            CancellationToken.None
        );
        Assert.Equal(2048, metadata.Bytes);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1700000000), metadata.CreatedAt);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1700172800), metadata.ExpiresAt);
    }
}
