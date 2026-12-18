// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.GeneratedFileText;

/// <summary>Port of <c>generated-file.test.ts</c> &gt; <c>DefaultGeneratedFile</c>.</summary>
public sealed class DefaultGeneratedFileTests
{
    private const string Id =
        "packages/ai/src/generate-text/generated-file.test.ts::DefaultGeneratedFile::";

    [Fact]
    [UpstreamTest(
        Id + "handles standard Uint8Array data",
        Coverage = UpstreamCoverage.Covered,
        Commit = "96916f57c4a17e375a883420fcce49e360eb8899"
    )]
    public void Handles_standard_Uint8Array_data()
    {
        var file = new Provider.GeneratedFile([72, 101, 108, 108, 111], "text/plain");

        Assert.Equal("SGVsbG8=", file.Base64);
        Assert.Equal(new byte[] { 72, 101, 108, 108, 111 }, file.Data);
        Assert.Equal("Hello", file.Text);
    }

    [Fact]
    [UpstreamTest(
        Id + "handles base64 string data",
        Coverage = UpstreamCoverage.Covered,
        Commit = "96916f57c4a17e375a883420fcce49e360eb8899"
    )]
    public void Handles_base64_string_data()
    {
        var file = new Provider.GeneratedFile("SGVsbG8=", "text/plain");

        Assert.Equal("SGVsbG8=", file.Base64);
        Assert.Equal(new byte[] { 72, 101, 108, 108, 111 }, file.Data);
        Assert.Equal("Hello", file.Text);
    }

    [Fact]
    [UpstreamTest(
        Id + "decodes multi-byte UTF-8 text from base64 and Uint8Array",
        Coverage = UpstreamCoverage.Covered,
        Commit = "96916f57c4a17e375a883420fcce49e360eb8899"
    )]
    public void Decodes_multi_byte_UTF_8_text_from_base64_and_Uint8Array()
    {
        const string svg =
            "<svg xmlns=\"http://www.w3.org/2000/svg\"><text>Field &amp; Flour — 世界</text></svg>";
        var bytes = Encoding.UTF8.GetBytes(svg);

        var fromBase64 = new Provider.GeneratedFile(Convert.ToBase64String(bytes), "image/svg+xml");
        Assert.Equal(svg, fromBase64.Text);
        // Repeated reads return the cached value
        Assert.Same(fromBase64.Text, fromBase64.Text);

        var fromBytes = new Provider.GeneratedFile(bytes, "image/svg+xml");
        Assert.Equal(svg, fromBytes.Text);

        var image = new global::Vercel.AI.Operations.GeneratedImage(bytes, "image/svg+xml");
        Assert.Equal(svg, image.Text);
    }
}
