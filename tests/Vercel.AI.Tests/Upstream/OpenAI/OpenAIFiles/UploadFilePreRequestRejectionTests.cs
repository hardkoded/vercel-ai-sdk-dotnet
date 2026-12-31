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

/// <summary>Port of <c>openai-files.test.ts</c> &gt; <c>OpenAI Files - uploadFile (pre-request rejection)</c>.</summary>
public sealed class UploadFilePreRequestRejectionTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/files/openai-files.test.ts::OpenAI Files - uploadFile (pre-request rejection)::should cancel stream data when provider options are invalid",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task CancelsStreamDataWhenProviderOptionsAreInvalid()
    {
        var capture = new OpenAICapture { ResponseJson = UploadResponse };
        var stream = new Vercel.AI.Operations.UploadStream();
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            new OpenAIFileStore(OpenAITestSupport.Provider(capture)).UploadFileAsync(
                new Vercel.AI.Operations.UploadFileCall(
                    new Vercel.AI.Operations.UploadData("stream", stream),
                    "application/jsonl",
                    null,
                    CancellationToken.None,
                    null,
                    OperationJson.ToDictionary(
                        System
                            .Text.Json.JsonDocument.Parse(
                                "{\"openai\":{\"expiresAfter\":\"not-a-number\"}}"
                            )
                            .RootElement.Clone()
                    )
                ),
                CancellationToken.None
            )
        );
        Assert.Equal("providerOptions", error.Parameter);
        Assert.True(stream.Cancelled);
        Assert.Empty(capture.Uri);
    }
}
