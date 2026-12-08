// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.TopazVideoModel.TopazVideoModelFixture;

namespace Vercel.AI.Tests.TopazVideoModel;

/// <summary>Port of <c>topaz-video-model.test.ts</c> &gt; <c>TopazVideoModel</c> &gt; <c>doStatus</c>.</summary>
public sealed class DoStatusTests
{
    private const string Id =
        "packages/topaz/src/topaz-video-model.test.ts::TopazVideoModel > doStatus::";

    [Fact]
    [UpstreamTest(
        Id + "returns the download URL when the request completes",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnTheDownloadUrlWhenTheRequestCompletes()
    {
        var server = CreateServer();

        var result = await CreateModel(server)
            .DoStatusAsync(StatusCall(DefaultOperation), CancellationToken.None);

        Assert.Equal("completed", result.Status);
        var video = Assert.Single(result.Videos);
        Assert.Equal("url", video.Type);
        Assert.Equal(DownloadUrl, video.Url);
        Assert.Equal("video/mp4", video.MediaType);
        Assert.Equal(FixedNow.UtcDateTime, result.Response.Timestamp);
    }

    [Fact]
    [UpstreamTest(
        Id + "bills the lower bound of the post-upload cost estimate",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldBillTheLowerBoundOfThePostUploadCostEstimate()
    {
        var server = CreateServer();

        var result = await CreateModel(server)
            .DoStatusAsync(StatusCall(DefaultOperation), CancellationToken.None);

        AssertJson(
            "{\"requestId\":\""
                + RequestId
                + "\",\"credits\":14,\"estimatedCredits\":[14,18],\"outputSize\":\"12345\",\"expiresAt\":1767229200000}",
            TopazMetadata(result)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "uses the cheaper bound regardless of order",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldUseTheCheaperBoundRegardlessOfOrder()
    {
        var server = CreateServer();
        server.Json(
            StatusUrl,
            "{\"status\":\"complete\",\"estimates\":{\"cost\":[20,16]},\"download\":{\"url\":\""
                + DownloadUrl
                + "\"}}"
        );

        var result = await CreateModel(server)
            .DoStatusAsync(StatusCall(DefaultOperation), CancellationToken.None);

        AssertMatches("{\"credits\":16}", TopazMetadata(result));
    }

    [Fact]
    [UpstreamTest(
        Id + "omits credits when Topaz returns no cost estimate",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldOmitCreditsWhenTopazReturnsNoCostEstimate()
    {
        var server = CreateServer();
        server.Json(
            StatusUrl,
            "{\"status\":\"complete\",\"download\":{\"url\":\"" + DownloadUrl + "\"}}"
        );

        var result = await CreateModel(server)
            .DoStatusAsync(StatusCall(DefaultOperation), CancellationToken.None);

        AssertJson("{\"requestId\":\"" + RequestId + "\"}", TopazMetadata(result));
    }

    [Fact]
    [UpstreamTest(
        Id + "reports the media type of the output container",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReportTheMediaTypeOfTheOutputContainer()
    {
        var server = CreateServer();

        var result = await CreateModel(server)
            .DoStatusAsync(
                StatusCall("{\"requestId\":\"" + RequestId + "\",\"outputContainer\":\"mov\"}"),
                CancellationToken.None
            );

        Assert.Equal("video/quicktime", Assert.Single(result.Videos).MediaType);
    }

    [Theory]
    [InlineData("requested")]
    [InlineData("accepted")]
    [InlineData("initializing")]
    [InlineData("preprocessing")]
    [InlineData("processing")]
    [InlineData("postprocessing")]
    [InlineData("canceling")]
    [UpstreamTest(Id + "reports %s as pending", Coverage = UpstreamCoverage.Covered)]
    public async Task ShouldReportTheStatusAsPending(string status)
    {
        var server = CreateServer();
        server.Json(StatusUrl, "{\"status\":\"" + status + "\"}");

        var result = await CreateModel(server)
            .DoStatusAsync(StatusCall(DefaultOperation), CancellationToken.None);

        Assert.Equal("pending", result.Status);
    }

    [Fact]
    [UpstreamTest(Id + "reports a failed request as an error", Coverage = UpstreamCoverage.Covered)]
    public async Task ShouldReportAFailedRequestAsAnError()
    {
        var server = CreateServer();
        server.Json(StatusUrl, "{\"status\":\"failed\",\"message\":\"out of credits\"}");

        var result = await CreateModel(server)
            .DoStatusAsync(StatusCall(DefaultOperation), CancellationToken.None);

        Assert.Equal("error", result.Status);
        Assert.Equal("Topaz video request " + RequestId + " failed: out of credits", result.Error);
    }

    [Fact]
    [UpstreamTest(
        Id + "includes the Topaz error code on a failed request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldIncludeTheTopazErrorCodeOnAFailedRequest()
    {
        var server = CreateServer();
        server.Json(
            StatusUrl,
            "{\"status\":\"failed\",\"errorCode\":\"CREDIT_DIFFERENCE\",\"message\":\"Estimate changed after upload\"}"
        );

        var result = await CreateModel(server)
            .DoStatusAsync(StatusCall(DefaultOperation), CancellationToken.None);

        Assert.Equal("error", result.Status);
        Assert.Equal(
            "Topaz video request "
                + RequestId
                + " failed (CREDIT_DIFFERENCE): Estimate changed after upload",
            result.Error
        );
        AssertJson(
            "{\"requestId\":\"" + RequestId + "\",\"errorCode\":\"CREDIT_DIFFERENCE\"}",
            TopazMetadata(result)
        );
        Assert.NotNull(result.Response);
    }

    [Fact]
    [UpstreamTest(
        Id + "reports a canceled request as an error",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReportACanceledRequestAsAnError()
    {
        var server = CreateServer();
        server.Json(StatusUrl, "{\"status\":\"canceled\"}");

        var result = await CreateModel(server)
            .DoStatusAsync(StatusCall(DefaultOperation), CancellationToken.None);

        Assert.Equal("error", result.Status);
    }

    [Fact]
    [UpstreamTest(
        Id + "throws when a completed request has no download URL",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldThrowWhenACompletedRequestHasNoDownloadUrl()
    {
        var server = CreateServer();
        server.Json(StatusUrl, "{\"status\":\"complete\"}");

        var exception = await Assert.ThrowsAnyAsync<AiSdkException>(() =>
            CreateModel(server).DoStatusAsync(StatusCall(DefaultOperation), CancellationToken.None)
        );

        Assert.Contains("returned no download URL", exception.Message);
    }

    [Fact]
    [UpstreamTest(
        Id + "keeps polling on an unrecognized status",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldKeepPollingOnAnUnrecognizedStatus()
    {
        var server = CreateServer();
        server.Json(StatusUrl, "{\"status\":\"sideways\"}");

        var result = await CreateModel(server)
            .DoStatusAsync(StatusCall(DefaultOperation), CancellationToken.None);

        Assert.Equal("pending", result.Status);
    }
}
