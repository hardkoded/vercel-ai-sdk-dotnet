// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.GenerateText;
using Vercel.AI.Provider;
using Xunit;

namespace Vercel.AI.Tests.SmoothStream;

public sealed class ThrowsErrorsIfTheChunkingFunctionInvalidMatchesTests : SmoothStreamTestBase
{
    private static TextStartPart Start => new("1");

    private static TextEndPart End => new("1");

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/smooth-stream.test.ts::smoothStream > custom callback chunking > throws errors if the chunking function invalid matches::throws empty match error",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ThrowsEmptyMatchError()
    {
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            Run(
                [Start, D("Hello, world!"), End],
                new SmoothStreamOptions { ChunkDetector = _ => string.Empty }
            )
        );
        Assert.Equal("Chunking function must return a non-empty string.", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/smooth-stream.test.ts::smoothStream > custom callback chunking > throws errors if the chunking function invalid matches::throws match prefix error",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ThrowsMatchPrefixError()
    {
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            Run(
                [Start, D("Hello, world!"), End],
                new SmoothStreamOptions { ChunkDetector = _ => "world" }
            )
        );
        Assert.Equal(
            "Chunking function must return a match that is a prefix of the buffer. Received: \"world\" which is not a prefix of buffer \"Hello, world!\"",
            error.Message
        );
    }
}
