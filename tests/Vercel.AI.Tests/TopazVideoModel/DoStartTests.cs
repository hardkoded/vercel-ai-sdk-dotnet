// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.TopazVideoModel.TopazVideoModelFixture;

namespace Vercel.AI.Tests.TopazVideoModel;

/// <summary>Port of <c>topaz-video-model.test.ts</c> &gt; <c>TopazVideoModel</c> &gt; <c>doStart</c>.</summary>
public sealed class DoStartTests
{
    private const string Id =
        "packages/topaz/src/topaz-video-model.test.ts::TopazVideoModel > doStart::";

    [Fact]
    [UpstreamTest(
        Id + "creates an express request with the source metadata and uploads the file",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldCreateAnExpressRequestWithTheSourceMetadataAndUploadTheFile()
    {
        var server = CreateServer();

        var result = await CreateModel(server).DoStartAsync(Call(), CancellationToken.None);

        Assert.Equal(new[] { "POST " + ExpressUrl, "PUT " + UploadUrl }, CallPairs(server));
        AssertJson(
            "{\"container\":\"mp4\",\"duration\":10,\"frameCount\":300,\"frameRate\":30,\"resolution\":{\"width\":1920,\"height\":1080},\"size\":8}",
            RequestBody(server)["source"]
        );
        AssertJson(
            "{\"requestId\":\"" + RequestId + "\",\"outputContainer\":\"mp4\"}",
            Operation(result)
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Id + "reports the initial cost estimate without a billed amount",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReportTheInitialCostEstimateWithoutABilledAmount()
    {
        var server = CreateServer();
        server.Json(
            ExpressUrl,
            "{\"requestId\":\""
                + RequestId
                + "\",\"uploadUrls\":[\""
                + UploadUrl
                + "\"],\"estimates\":{\"cost\":[12,15],\"time\":[60,90]}}"
        );

        var result = await CreateModel(server).DoStartAsync(Call(), CancellationToken.None);

        AssertJson(
            "{\"requestId\":\"" + RequestId + "\",\"estimatedCredits\":[12,15]}",
            TopazMetadata(result)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "sends the API key from a deserialized headers object",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSendTheApiKeyFromADeserializedHeadersObject()
    {
        var server = CreateServer();
        var serialized = new SerializedModelOptions(
            DefaultModelId,
            new Dictionary<string, object?>
            {
                ["provider"] = "topaz.video",
                ["baseURL"] = TestBaseUrl,
                ["headers"] = new Dictionary<string, object?> { ["X-API-Key"] = "restored-key" },
            }
        );
        var model = Vercel.AI.Topaz.TopazVideoModel.Deserialize(serialized, handler: server);

        await model.DoStartAsync(Call(), CancellationToken.None);

        Assert.Equal("restored-key", server.Calls[0].Headers["x-api-key"]);
        Assert.False(server.Calls[1].Headers.ContainsKey("x-api-key"));
    }

    [Fact]
    [UpstreamTest(
        Id + "maps the model id onto the Topaz filter model name",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldMapTheModelIdOntoTheTopazFilterModelName()
    {
        var server = CreateServer();

        await CreateModel(server).DoStartAsync(Call(), CancellationToken.None);

        AssertJson("[{\"model\":\"slp-2.6\"}]", RequestBody(server)["filters"]);
    }

    [Fact]
    [UpstreamTest(
        Id + "maps proteus onto its Topaz model name",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldMapProteusOntoItsTopazModelName()
    {
        var server = CreateServer();

        await CreateModel(server, "proteus").DoStartAsync(Call(), CancellationToken.None);

        Assert.Equal("prob-4", RequestBody(server)["filters"]![0]!["model"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Id + "forwards a raw Topaz model name unchanged",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldForwardARawTopazModelNameUnchanged()
    {
        var server = CreateServer();

        await CreateModel(server, "slp-2.5").DoStartAsync(Call(), CancellationToken.None);

        Assert.Equal("slp-2.5", RequestBody(server)["filters"]![0]!["model"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Id + "derives the source size from the input bytes and the container from the media type",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldDeriveTheSourceSizeFromTheInputBytesAndTheContainerFromTheMediaType()
    {
        var server = CreateServer();

        await CreateModel(server).DoStartAsync(Call(), CancellationToken.None);

        AssertJson(
            "{\"container\":\"mp4\",\"size\":8,\"duration\":10,\"frameCount\":300,\"frameRate\":30,\"resolution\":{\"width\":1920,\"height\":1080}}",
            RequestBody(server)["source"]
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "derives frameCount from duration and frameRate",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldDeriveFrameCountFromDurationAndFrameRate()
    {
        var server = CreateServer();

        await CreateModel(server)
            .DoStartAsync(
                Call(
                    topaz: "{\"source\":{\"width\":1280,\"height\":720,\"duration\":4,\"frameRate\":25}}"
                ),
                CancellationToken.None
            );

        Assert.Equal(100, RequestBody(server)["source"]!["frameCount"]!.GetValue<int>());
    }

    [Fact]
    [UpstreamTest(
        Id + "maps the resolution and fps call options onto the output",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldMapTheResolutionAndFpsCallOptionsOntoTheOutput()
    {
        var server = CreateServer();

        await CreateModel(server)
            .DoStartAsync(Call(resolution: "3840x2160", fps: 60), CancellationToken.None);

        var body = RequestBody(server);
        AssertJson("{\"width\":1920,\"height\":1080}", body["source"]!["resolution"]);
        AssertJson("{\"width\":3840,\"height\":2160}", body["output"]!["resolution"]);
        Assert.Equal(60, body["output"]!["frameRate"]!.GetValue<int>());
    }

    [Fact]
    [UpstreamTest(
        Id + "defaults the output to the source, with AAC/Copy audio",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldDefaultTheOutputToTheSourceWithAacCopyAudio()
    {
        var server = CreateServer();

        await CreateModel(server).DoStartAsync(Call(), CancellationToken.None);

        AssertJson(
            "{\"resolution\":{\"width\":1920,\"height\":1080},\"frameRate\":30,\"audioCodec\":\"AAC\",\"audioTransfer\":\"Copy\",\"container\":\"mp4\"}",
            RequestBody(server)["output"]
        );
    }

    [Fact]
    [UpstreamTest(Id + "applies output provider options", Coverage = UpstreamCoverage.Covered)]
    public async Task ShouldApplyOutputProviderOptions()
    {
        var server = CreateServer();

        await CreateModel(server)
            .DoStartAsync(
                Call(
                    topaz: "{\"source\":{\"width\":1920,\"height\":1080,\"duration\":10,\"frameRate\":30,\"frameCount\":300},\"output\":{\"width\":3840,\"height\":2160,\"frameRate\":60,\"audioCodec\":\"PCM\",\"audioTransfer\":\"None\",\"container\":\"mov\"}}"
                ),
                CancellationToken.None
            );

        AssertJson(
            "{\"resolution\":{\"width\":3840,\"height\":2160},\"frameRate\":60,\"audioCodec\":\"PCM\",\"audioTransfer\":\"None\",\"container\":\"mov\"}",
            RequestBody(server)["output"]
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "sends model settings as filter fields",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSendModelSettingsAsFilterFields()
    {
        var server = CreateServer();

        await CreateModel(server)
            .DoStartAsync(
                Call(
                    topaz: "{\"source\":{\"width\":1920,\"height\":1080,\"duration\":10,\"frameRate\":30,\"frameCount\":300},\"sharpness\":3.5,\"videoCodec\":\"prores\",\"watermark\":false}"
                ),
                CancellationToken.None
            );

        AssertJson(
            "{\"model\":\"slp-2.6\",\"sharpness\":3.5,\"videoCodec\":\"prores\",\"watermark\":false}",
            RequestBody(server)["filters"]![0]
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "lets the filter escape hatch override typed options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldLetTheFilterEscapeHatchOverrideTypedOptions()
    {
        var server = CreateServer();

        await CreateModel(server)
            .DoStartAsync(
                Call(
                    topaz: "{\"source\":{\"width\":1920,\"height\":1080,\"duration\":10,\"frameRate\":30,\"frameCount\":300},\"sharpness\":3.5,\"filter\":{\"sharpness\":1,\"experimentalSetting\":\"on\"}}"
                ),
                CancellationToken.None
            );

        AssertJson(
            "{\"model\":\"slp-2.6\",\"sharpness\":1,\"experimentalSetting\":\"on\"}",
            RequestBody(server)["filters"]![0]
        );
    }

    [Fact]
    [UpstreamTest(Id + "appends additional filters", Coverage = UpstreamCoverage.Covered)]
    public async Task ShouldAppendAdditionalFilters()
    {
        var server = CreateServer();

        await CreateModel(server)
            .DoStartAsync(
                Call(
                    topaz: "{\"source\":{\"width\":1920,\"height\":1080,\"duration\":10,\"frameRate\":30,\"frameCount\":300},\"additionalFilters\":[{\"model\":\"apo-8\",\"fps\":60}]}"
                ),
                CancellationToken.None
            );

        AssertJson(
            "[{\"model\":\"slp-2.6\"},{\"model\":\"apo-8\",\"fps\":60}]",
            RequestBody(server)["filters"]
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "uploads the bytes with the container content type",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldUploadTheBytesWithTheContainerContentType()
    {
        var server = CreateServer();

        await CreateModel(server).DoStartAsync(Call(), CancellationToken.None);

        Assert.Equal("video/mp4", server.Calls[1].Headers["content-type"]);
        Assert.Equal(InputVideoBytes, server.Calls[1].Bytes);
    }

    [Fact]
    [UpstreamTest(
        Id + "does not send the API key to the upload URL",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldNotSendTheApiKeyToTheUploadUrl()
    {
        var server = CreateServer();

        await CreateModel(server).DoStartAsync(Call(), CancellationToken.None);

        Assert.False(server.Calls[1].Headers.ContainsKey("x-api-key"));
    }

    [Theory]
    [InlineData(307)]
    [InlineData(308)]
    [UpstreamTest(
        Id + "rejects a %i upload redirect and cancels the request",
        Coverage = UpstreamCoverage.Partial,
        Note = "The fetch init redirect:'error' assertion has no .NET equivalent; the redirect is rejected because the provider handler does not follow redirects and the response is not successful."
    )]
    public async Task ShouldRejectAnUploadRedirectAndCancelTheRequest(int status)
    {
        var server = CreateServer();
        server.Respond(UploadUrl, (HttpStatusCode)status, string.Empty, RedirectedUploadUrl);

        await Assert.ThrowsAnyAsync<AiSdkException>(() =>
            CreateModel(server).DoStartAsync(Call(), CancellationToken.None)
        );

        Assert.Equal(
            new[] { "POST " + ExpressUrl, "PUT " + UploadUrl, "DELETE " + CancelUrl },
            CallPairs(server)
        );
        Assert.DoesNotContain(server.Calls, call => call.Url == RedirectedUploadUrl);
    }

    [Fact]
    [UpstreamTest(
        Id + "preserves upload options and disables redirects with a custom fetch",
        Coverage = UpstreamCoverage.Partial,
        Note = "A custom fetch init (body/signal/redirect) has no .NET equivalent; the equivalent PUT request, bytes, content type, user agent, and missing API key are asserted on the handler."
    )]
    public async Task ShouldPreserveUploadOptionsAndDisableRedirectsWithACustomFetch()
    {
        var server = CreateServer();

        await CreateModel(server).DoStartAsync(Call(), CancellationToken.None);

        var upload = server.Calls[1];
        Assert.Equal(HttpMethod.Put, upload.Method);
        Assert.Equal(InputVideoBytes, upload.Bytes);
        Assert.Equal("video/mp4", upload.Headers["content-type"]);
        Assert.Contains("ai-sdk-topaz/", upload.Headers["user-agent"]);
        Assert.False(upload.Headers.ContainsKey("x-api-key"));
    }

    [Fact]
    [UpstreamTest(
        Id + "rejects an untrusted private upload URL before sending the video",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldRejectAnUntrustedPrivateUploadUrlBeforeSendingTheVideo()
    {
        var server = CreateServer();
        server.Json(
            ExpressUrl,
            "{\"requestId\":\"" + RequestId + "\",\"uploadUrls\":[\"http://127.0.0.1/upload\"]}"
        );

        await Assert.ThrowsAnyAsync<AiSdkException>(() =>
            CreateModel(server).DoStartAsync(Call(), CancellationToken.None)
        );

        Assert.Equal(
            new[] { "POST", "DELETE" },
            server.Calls.Select(call => call.Method.Method).ToArray()
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "allows uploads to a configured private origin while disabling redirects",
        Coverage = UpstreamCoverage.Partial,
        Note = "The fetch init redirect:'error' assertion has no .NET equivalent; the same-origin upload proceeding without the API key is asserted."
    )]
    public async Task ShouldAllowUploadsToAConfiguredPrivateOriginWhileDisablingRedirects()
    {
        var server = CreateServer();
        const string baseUrl = "http://127.0.0.1:8000";
        server.Json(
            baseUrl + "/video/express",
            "{\"requestId\":\"" + RequestId + "\",\"uploadUrls\":[\"" + baseUrl + "/upload\"]}"
        );
        server.Empty(baseUrl + "/upload", HttpStatusCode.NoContent);

        var result = await CreateModel(server, baseUrl: baseUrl)
            .DoStartAsync(Call(), CancellationToken.None);

        var upload = Assert.Single(server.Calls, call => call.Method == HttpMethod.Put);
        Assert.False(upload.Headers.ContainsKey("x-api-key"));
        AssertJson(
            "{\"requestId\":\"" + RequestId + "\",\"outputContainer\":\"mp4\"}",
            Operation(result)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "sends the API key to the Topaz endpoints",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSendTheApiKeyToTheTopazEndpoints()
    {
        var server = CreateServer();

        await CreateModel(server).DoStartAsync(Call(), CancellationToken.None);

        Assert.Equal("test-key", server.Calls[0].Headers["x-api-key"]);
    }

    [Fact]
    [UpstreamTest(Id + "does not warn about an empty prompt", Coverage = UpstreamCoverage.Covered)]
    public async Task ShouldNotWarnAboutAnEmptyPrompt()
    {
        var server = CreateServer();

        var result = await CreateModel(server)
            .DoStartAsync(Call(prompt: string.Empty), CancellationToken.None);

        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Id + "warns about options Topaz does not support",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldWarnAboutOptionsTopazDoesNotSupport()
    {
        var server = CreateServer();
        var frames = new[]
        {
            new VideoFrameFile(
                VideoModelFile.FromUrl("https://example.com/first.png"),
                "first_frame"
            ),
        };

        var result = await CreateModel(server)
            .DoStartAsync(
                Call(
                    prompt: "make it sharp",
                    aspectRatio: "16:9",
                    seed: 7,
                    generateAudio: true,
                    frameImages: frames,
                    duration: 5,
                    n: 2
                ),
                CancellationToken.None
            );

        Assert.Equal(
            "prompt,aspectRatio,seed,duration,generateAudio,frameImages,n",
            string.Join(
                ",",
                result.Warnings.Select(warning =>
                    warning.Type == "unsupported" ? warning.Feature : warning.Type
                )
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "throws and names the missing metadata when source metadata is partial",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldThrowAndNameTheMissingMetadataWhenSourceMetadataIsPartial()
    {
        var server = CreateServer();

        var exception = await Assert.ThrowsAnyAsync<AiSdkException>(() =>
            CreateModel(server)
                .DoStartAsync(Call(topaz: "{\"source\":{\"width\":1920}}"), CancellationToken.None)
        );

        Assert.Matches(
            "must be complete\\. Missing: source\\.height, source\\.duration, source\\.frameRate\\.",
            exception.Message
        );
        Assert.Empty(server.Calls);
    }

    [Fact]
    [UpstreamTest(
        Id + "throws when no video reference is passed",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldThrowWhenNoVideoReferenceIsPassed()
    {
        var server = CreateServer();

        var exception = await Assert.ThrowsAnyAsync<AiSdkException>(() =>
            CreateModel(server)
                .DoStartAsync(
                    Call(inputReferences: Array.Empty<VideoModelFile>()),
                    CancellationToken.None
                )
        );

        Assert.Contains("require an input video", exception.Message);
    }

    [Fact]
    [UpstreamTest(
        Id + "throws a targeted error when only a still image is passed",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldThrowATargetedErrorWhenOnlyAStillImageIsPassed()
    {
        var server = CreateServer();

        var exception = await Assert.ThrowsAnyAsync<AiSdkException>(() =>
            CreateModel(server)
                .DoStartAsync(
                    Call(
                        image: VideoModelFile.FromUrl("https://example.com/frame.png"),
                        inputReferences: Array.Empty<VideoModelFile>()
                    ),
                    CancellationToken.None
                )
        );

        Assert.Contains("not a still image", exception.Message);
    }

    [Fact]
    [UpstreamTest(Id + "throws for an unsupported container", Coverage = UpstreamCoverage.Covered)]
    public async Task ShouldThrowForAnUnsupportedContainer()
    {
        var server = CreateServer();

        var exception = await Assert.ThrowsAnyAsync<AiSdkException>(() =>
            CreateModel(server)
                .DoStartAsync(
                    Call(
                        inputReferences: new[]
                        {
                            VideoModelFile.FromFile(InputVideoBytes, "video/ogg"),
                        }
                    ),
                    CancellationToken.None
                )
        );

        Assert.Contains("Could not map the media type \"video/ogg\"", exception.Message);
    }

    [Fact]
    [UpstreamTest(
        Id + "warns when more than one reference is passed",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldWarnWhenMoreThanOneReferenceIsPassed()
    {
        var server = CreateServer();

        var result = await CreateModel(server)
            .DoStartAsync(
                Call(inputReferences: new[] { InputVideo, InputVideo }),
                CancellationToken.None
            );

        Assert.Contains(result.Warnings, warning => warning.Feature == "inputReferences");
    }

    [Fact]
    [UpstreamTest(
        Id + "surfaces Topaz error details from the create call",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldSurfaceTopazErrorDetailsFromTheCreateCall()
    {
        var server = CreateServer();
        server.Respond(ExpressUrl, 400, "{\"detail\":\"frameCount must be positive\"}");

        var exception = await Assert.ThrowsAnyAsync<AiSdkException>(() =>
            CreateModel(server).DoStartAsync(Call(), CancellationToken.None)
        );

        Assert.Contains("frameCount must be positive", exception.Message);
    }

    [Fact]
    [UpstreamTest(
        Id + "throws when no upload URL is returned",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldThrowWhenNoUploadUrlIsReturned()
    {
        var server = CreateServer();
        server.Json(ExpressUrl, "{\"requestId\":\"" + RequestId + "\"}");

        var exception = await Assert.ThrowsAnyAsync<AiSdkException>(() =>
            CreateModel(server).DoStartAsync(Call(), CancellationToken.None)
        );

        Assert.Contains("returned no upload URL", exception.Message);
    }

    [Fact]
    [UpstreamTest(
        Id + "lets Topaz fetch a URL input when source metadata is set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldLetTopazFetchAUrlInputWhenSourceMetadataIsSet()
    {
        var server = CreateServer();
        server.Json(ExpressUrl, "{\"requestId\":\"" + RequestId + "\"}");

        var result = await CreateModel(server)
            .DoStartAsync(
                Call(
                    inputReferences: new[] { VideoModelFile.FromUrl(SourceUrl, "video/quicktime") }
                ),
                CancellationToken.None
            );

        Assert.Equal(new[] { "POST " + ExpressUrl }, CallPairs(server));
        AssertJson(
            "{\"container\":\"mov\",\"duration\":10,\"frameCount\":300,\"frameRate\":30,\"resolution\":{\"width\":1920,\"height\":1080},\"external\":{\"provider\":\"s3\",\"presignedUrl\":\""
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
        Id + "cancels the request when a step after create fails",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldCancelTheRequestWhenAStepAfterCreateFails()
    {
        var server = CreateServer();
        server.Respond(UploadUrl, 500, "upload failed");

        var exception = await Assert.ThrowsAnyAsync<AiSdkException>(() =>
            CreateModel(server).DoStartAsync(Call(), CancellationToken.None)
        );

        Assert.Contains("failed with status 500", exception.Message);
        var cancel = server.Calls[^1];
        Assert.Equal(HttpMethod.Delete, cancel.Method);
        Assert.Equal(CancelUrl, cancel.Url);
        Assert.Equal("test-key", cancel.Headers["x-api-key"]);
    }

    [Fact]
    [UpstreamTest(
        Id + "includes field validation errors in API errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldIncludeFieldValidationErrorsInApiErrors()
    {
        var server = CreateServer();
        server.Respond(
            ExpressUrl,
            400,
            "{\"message\":\"Invalid input\",\"errorCode\":\"INVALID_INPUT\",\"errors\":[{\"type\":\"field\",\"msg\":\"frameCount is required\"},{\"type\":\"field\",\"msg\":\"resolution is required\"}]}"
        );

        var exception = await Assert.ThrowsAnyAsync<AiSdkException>(() =>
            CreateModel(server).DoStartAsync(Call(), CancellationToken.None)
        );

        Assert.Equal(
            "Invalid input (INVALID_INPUT): frameCount is required; resolution is required",
            exception.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "includes the Topaz error code in API errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldIncludeTheTopazErrorCodeInApiErrors()
    {
        var server = CreateServer();
        server.Respond(
            ExpressUrl,
            402,
            "{\"message\":\"Not enough credits\",\"errorCode\":\"INSUFFICIENT_CREDITS\"}"
        );

        var exception = await Assert.ThrowsAnyAsync<AiSdkException>(() =>
            CreateModel(server).DoStartAsync(Call(), CancellationToken.None)
        );

        Assert.Equal("Not enough credits (INSUFFICIENT_CREDITS)", exception.Message);
    }

    [Fact]
    [UpstreamTest(
        Id + "reports the container Topaz forces for the chosen encoder",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReportTheContainerTopazForcesForTheChosenEncoder()
    {
        var server = CreateServer();

        var result = await CreateModel(server)
            .DoStartAsync(
                Call(
                    topaz: "{\"source\":{\"width\":1920,\"height\":1080,\"duration\":10,\"frameRate\":30,\"frameCount\":300},\"output\":{\"videoEncoder\":\"ProRes\",\"container\":\"mp4\"}}"
                ),
                CancellationToken.None
            );

        AssertJson(
            "{\"requestId\":\"" + RequestId + "\",\"outputContainer\":\"mov\"}",
            Operation(result)
        );
    }
}
