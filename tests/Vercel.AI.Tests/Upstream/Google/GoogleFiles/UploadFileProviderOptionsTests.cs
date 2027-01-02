// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using static Vercel.AI.Tests.Upstream.Google.GoogleFiles.GoogleFilesMock;

namespace Vercel.AI.Tests.Upstream.Google.GoogleFiles;

/// <summary>Port of <c>google-files.test.ts</c> &gt; <c>GoogleFiles &gt; uploadFile &gt; provider options</c>.</summary>
public sealed class UploadFileProviderOptionsTests
{
    private const string Prefix =
        "packages/google/src/google-files.test.ts::GoogleFiles > uploadFile > provider options::";

    [Fact]
    [UpstreamTest(
        Prefix + "should accept valid provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldAcceptValidProviderOptions()
    {
        var (_, provider) = Create();

        var result = await provider
            .Files()
            .UploadFileAsync(
                Call(
                    new byte[] { 1 },
                    "text/plain",
                    providerOptions: "{\"google\":{\"displayName\":\"test\",\"pollIntervalMs\":5000,\"pollTimeoutMs\":60000}}"
                ),
                CancellationToken.None
            );

        Assert.False(string.IsNullOrEmpty(result.ProviderReference["google"]));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should work without provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldWorkWithoutProviderOptions()
    {
        var (_, provider) = Create();

        var result = await provider
            .Files()
            .UploadFileAsync(
                Call(new byte[] { 1 }, "application/octet-stream", providerOptions: "{}"),
                CancellationToken.None
            );

        Assert.False(string.IsNullOrEmpty(result.ProviderReference["google"]));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass through unknown properties via passthrough",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldPassThroughUnknownPropertiesViaPassthrough()
    {
        var (_, provider) = Create();

        var result = await provider
            .Files()
            .UploadFileAsync(
                Call(
                    new byte[] { 1 },
                    "text/plain",
                    providerOptions: "{\"google\":{\"customField\":\"custom-value\"}}"
                ),
                CancellationToken.None
            );

        Assert.False(string.IsNullOrEmpty(result.ProviderReference["google"]));
    }
}
