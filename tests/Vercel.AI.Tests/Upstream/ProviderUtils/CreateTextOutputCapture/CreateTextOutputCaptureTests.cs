// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.CreateTextOutputCapture;

/// <summary>Port of <c>create-text-output-capture.test.ts</c> &gt; <c>createTextOutputCapture</c>.</summary>
public sealed class CreateTextOutputCaptureTests
{
    private const string Prefix =
        "packages/provider-utils/src/create-text-output-capture.test.ts::createTextOutputCapture::";

    [Fact]
    [UpstreamTest(
        Prefix + "counts discarded output while retaining only the prefix across chunks",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Counts_discarded_output_while_retaining_only_the_prefix_across_chunks()
    {
        var capture = new TextOutputCapture(4);
        capture.Append("ab");
        capture.Append("cdef");
        capture.Append("gh");
        Assert.Equal("abcd", capture.Text);
        Assert.Equal(8, capture.Length);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves empty output and output exactly at the limit",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Preserves_empty_output_and_output_exactly_at_the_limit()
    {
        var capture = new TextOutputCapture(4);
        capture.Append("");
        Assert.Equal("", capture.Text);
        Assert.Equal(0, capture.Length);
        capture.Append("abcd");
        Assert.Equal("abcd", capture.Text);
        Assert.Equal(4, capture.Length);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "uses String.length and preserves a surrogate cut at the limit",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Uses_String_length_and_preserves_a_surrogate_cut_at_the_limit()
    {
        var capture = new TextOutputCapture(2);
        capture.Append("a\U0001F600b\ud800");
        Assert.Equal("a\ud83d", capture.Text);
        Assert.Equal(5, capture.Length);
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-1L)]
    [InlineData(9007199254740992L)]
    [UpstreamTest(
        Prefix + "rejects invalid limits: %s",
        Coverage = UpstreamCoverage.Partial,
        Note = "The limit is a long, so 1.5, NaN, and Infinity cannot be passed. Zero, negative, and above-safe-integer limits are checked."
    )]
    public void Rejects_invalid_limits(long maxLength)
    {
        Assert.Throws<InvalidArgumentError>(() => new TextOutputCapture(maxLength));
    }
}
