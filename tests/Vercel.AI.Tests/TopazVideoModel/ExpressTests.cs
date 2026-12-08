// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.TopazVideoModel.TopazVideoModelFixture;

namespace Vercel.AI.Tests.TopazVideoModel;

/// <summary>Port of <c>topaz-video-model.test.ts</c> &gt; <c>TopazVideoModel</c> &gt; <c>doStart (express)</c>.</summary>
public sealed class ExpressTests
{
    private const string Id =
        "packages/topaz/src/topaz-video-model.test.ts::TopazVideoModel > doStart (express)::";

    private static VideoModelCall ExpressCall(string? topaz = "{\"sharpness\":3}")
    {
        return Call(resolution: "3840x2160", topaz: topaz);
    }

    [Fact]
    [UpstreamTest(
        Id + "creates an express request and uploads to its URL",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldCreateAnExpressRequestAndUploadToItsUrl()
    {
        var server = CreateServer();

        var result = await CreateModel(server).DoStartAsync(ExpressCall(), CancellationToken.None);

        Assert.Equal(new[] { "POST " + ExpressUrl, "PUT " + UploadUrl }, CallPairs(server));
        AssertJson(
            "{\"source\":{\"container\":\"mp4\",\"size\":8},\"output\":{\"resolution\":{\"width\":3840,\"height\":2160},\"audioTransfer\":\"Copy\",\"audioCodec\":\"AAC\",\"container\":\"mp4\"},\"filters\":[{\"model\":\"slp-2.6\",\"sharpness\":3}]}",
            RequestBody(server)
        );
        Assert.Equal(InputVideoBytes, server.Calls[1].Bytes);
        AssertJson(
            "{\"requestId\":\"" + RequestId + "\",\"outputContainer\":\"mp4\"}",
            Operation(result)
        );
        AssertJson("{\"requestId\":\"" + RequestId + "\"}", TopazMetadata(result));
    }

    [Fact]
    [UpstreamTest(
        Id + "lets Topaz fetch a URL input instead of downloading and uploading it",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldLetTopazFetchAUrlInputInsteadOfDownloadingAndUploadingIt()
    {
        var server = CreateServer();
        server.Json(ExpressUrl, "{\"requestId\":\"" + RequestId + "\"}");

        var result = await CreateModel(server)
            .DoStartAsync(
                Call(
                    resolution: "3840x2160",
                    topaz: "{\"sharpness\":3}",
                    inputReferences: new[] { VideoModelFile.FromUrl(SourceUrl) }
                ),
                CancellationToken.None
            );

        Assert.Equal(new[] { "POST " + ExpressUrl }, CallPairs(server));
        AssertJson(
            "{\"container\":\"mov\",\"external\":{\"provider\":\"s3\",\"presignedUrl\":\""
                + SourceUrl
                + "\"}}",
            RequestBody(server)["source"]
        );
        AssertJson(
            "{\"requestId\":\"" + RequestId + "\",\"outputContainer\":\"mov\"}",
            Operation(result)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "lets a declared container stand alone",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldLetADeclaredContainerStandAlone()
    {
        var server = CreateServer();

        await CreateModel(server)
            .DoStartAsync(
                ExpressCall(topaz: "{\"source\":{\"container\":\"mov\"}}"),
                CancellationToken.None
            );

        Assert.Equal(ExpressUrl, server.Calls[0].Url);
        AssertJson("{\"container\":\"mov\",\"size\":8}", RequestBody(server)["source"]);
    }

    [Fact]
    [UpstreamTest(
        Id + "omits the audio codec when audio is dropped",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldOmitTheAudioCodecWhenAudioIsDropped()
    {
        var server = CreateServer();

        await CreateModel(server)
            .DoStartAsync(
                ExpressCall(topaz: "{\"output\":{\"audioTransfer\":\"None\"}}"),
                CancellationToken.None
            );

        var output = RequestBody(server)["output"];
        Assert.Equal("None", output!["audioTransfer"]!.GetValue<string>());
        AssertNoProperty("audioCodec", output);
    }

    [Fact]
    [UpstreamTest(Id + "requires an output resolution", Coverage = UpstreamCoverage.Covered)]
    public async Task ShouldRequireAnOutputResolution()
    {
        var server = CreateServer();

        var exception = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            CreateModel(server)
                .DoStartAsync(Call(topaz: "{\"sharpness\":3}"), CancellationToken.None)
        );

        Assert.Contains("needs the output resolution", exception.Message);
        Assert.Empty(server.Calls);
    }

    [Fact]
    [UpstreamTest(
        Id + "reports an estimate when Topaz can compute one up front",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReportAnEstimateWhenTopazCanComputeOneUpFront()
    {
        var server = CreateServer();
        server.Json(
            ExpressUrl,
            "{\"requestId\":\""
                + RequestId
                + "\",\"uploadUrls\":[\""
                + UploadUrl
                + "\"],\"estimates\":{\"cost\":[3,4]}}"
        );

        var result = await CreateModel(server).DoStartAsync(ExpressCall(), CancellationToken.None);

        AssertJson(
            "{\"requestId\":\"" + RequestId + "\",\"estimatedCredits\":[3,4]}",
            TopazMetadata(result)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "cancels the request when the upload fails",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldCancelTheRequestWhenTheUploadFails()
    {
        var server = CreateServer();
        server.Respond(UploadUrl, 503, "upload unavailable");

        var exception = await Assert.ThrowsAsync<ApiException>(() =>
            CreateModel(server).DoStartAsync(ExpressCall(), CancellationToken.None)
        );

        Assert.True(ApiException.IsInstance(exception));
        Assert.Equal(503, exception.StatusCode);
        Assert.True(exception.IsRetryable);
        Assert.Equal(HttpMethod.Delete, server.Calls[^1].Method);
    }
}
