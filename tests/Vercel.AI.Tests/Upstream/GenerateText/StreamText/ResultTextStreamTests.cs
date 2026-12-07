// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Testing;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>Port of <c>stream-text.test.ts</c> &gt; <c>streamText &gt; result.textStream</c>. Only the tests below are ported.</summary>
public sealed class ResultTextStreamTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > result.textStream::";

    [Fact]
    [UpstreamTest(
        Prefix + "should filter out empty text deltas",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_filter_out_empty_text_deltas()
    {
        var result = ResultStreamTests.Run(ResultStreamTests.EmptyDeltaModel());

        var deltas = new List<string>();
        await foreach (var delta in result.TextStream())
        {
            deltas.Add(delta);
        }

        Assert.Equal(new[] { "Hello", ", ", "world!" }, deltas);
    }
}
