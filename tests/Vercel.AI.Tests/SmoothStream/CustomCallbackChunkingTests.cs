// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.RegularExpressions;
using Vercel.AI.GenerateText;
using Vercel.AI.Provider;
using Xunit;

namespace Vercel.AI.Tests.SmoothStream;

public sealed class CustomCallbackChunkingTests : SmoothStreamTestBase
{
    private static TextStartPart Start => new("1");

    private static TextEndPart End => new("1");

    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/smooth-stream.test.ts::smoothStream > custom callback chunking::should support custom chunking callback",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSupportCustomChunkingCallback()
    {
        var pattern = new Regex("[^_]*_");
        await Run(
            [Start, D("He_llo, "), D("w_orld!"), End],
            new SmoothStreamOptions
            {
                ChunkDetector = buffer =>
                {
                    var match = pattern.Match(buffer);
                    return match.Success ? match.Value : null;
                },
            }
        );
        Expect(Start, D("He_"), Delay, D("llo, w_"), Delay, D("orld!"), End);
    }
}
