// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using static Vercel.AI.Tests.BlackForestLabsVideoModel.BlackForestLabsVideoModelFixture;

namespace Vercel.AI.Tests.BlackForestLabsVideoModel;

/// <summary>Port of <c>black-forest-labs-video-model.test.ts</c> &gt; <c>BlackForestLabsVideoModel</c> &gt; <c>provider options</c>.</summary>
public sealed class ProviderOptionsTests
{
    private const string Id =
        "packages/black-forest-labs/src/black-forest-labs-video-model.test.ts::BlackForestLabsVideoModel > provider options::";

    [Fact]
    [UpstreamTest(
        Id + "should map safetyTolerance and version into the request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldMapSafetyToleranceAndVersionIntoTheRequest()
    {
        var server = CreateServer();

        await CreateModel(server)
            .DoGenerateAsync(
                Call(blackForestLabs: "{\"safetyTolerance\":0,\"version\":\"latest\"}"),
                CancellationToken.None
            );

        AssertMatches("{\"safety_tolerance\":0,\"version\":\"latest\"}", RequestBody(server));
    }

    [Fact]
    [UpstreamTest(Id + "should reject an unavailable version", Coverage = UpstreamCoverage.Covered)]
    public async Task ShouldRejectAnUnavailableVersion()
    {
        var server = CreateServer();

        var exception = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            CreateModel(server)
                .DoGenerateAsync(
                    Call(blackForestLabs: "{\"version\":\"2026-08-01\"}"),
                    CancellationToken.None
                )
        );

        Assert.Contains("invalid blackForestLabs provider options", exception.Message);
        Assert.Empty(server.Calls);
    }

    [Fact]
    [UpstreamTest(
        Id + "should warn and omit mode, which FLUX 3 does not support",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0e57b46f6bf7cad9c5dba46a81cc5cc6556f41ca"
    )]
    public async Task ShouldWarnAndOmitModeWhichFlux3DoesNotSupport()
    {
        var server = CreateServer();

        var result = await CreateModel(server)
            .DoGenerateAsync(Call(blackForestLabs: "{\"mode\":\"fast\"}"), CancellationToken.None);

        AssertJson("{\"mode\":\"t2v\",\"prompt\":\"" + PromptText + "\"}", RequestBody(server));
        Assert.Equal(
            [
                (
                    "unsupported",
                    "mode",
                    "FLUX 3 video does not support mode. Use providerOptions.blackForestLabs.draft for a fast preview. "
                        + "The mode option was ignored."
                ),
            ],
            result.Warnings.Select(Warning)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should reject a resolution tier only FLUX 3.1 supports",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0e57b46f6bf7cad9c5dba46a81cc5cc6556f41ca"
    )]
    public async Task ShouldRejectAResolutionTierOnlyFlux31Supports()
    {
        var server = CreateServer();

        var exception = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            CreateModel(server)
                .DoGenerateAsync(
                    Call(blackForestLabs: "{\"resolution\":\"uhd\"}"),
                    CancellationToken.None
                )
        );

        Assert.Contains("invalid blackForestLabs provider options", exception.Message);
        Assert.Empty(server.Calls);
    }
}
