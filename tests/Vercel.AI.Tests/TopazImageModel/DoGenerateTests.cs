// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;
using static Vercel.AI.Tests.TopazImageModel.TopazImageModelFixture;

namespace Vercel.AI.Tests.TopazImageModel;

/// <summary>Port of <c>topaz-image-model.test.ts</c> &gt; <c>TopazImageModel</c> &gt; <c>doGenerate</c>.</summary>
public sealed class DoGenerateTests
{
    private const string Id =
        "packages/topaz/src/topaz-image-model.test.ts::TopazImageModel > doGenerate::";

    [Fact]
    [UpstreamTest(
        Id + "submits, polls, downloads and returns the enhanced image",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SubmitsPollsDownloadsAndReturnsTheEnhancedImage()
    {
        var result = await CreateBasicModel(new TopazServer())
            .DoGenerateAsync(Call(), CancellationToken.None);

        Assert.Single(result.Images);
        Assert.Equal(OutputBytes, Assert.IsType<byte[]>(result.Images[0]));
        Assert.Empty(result.Warnings);
        Assert.Equal("wonder-3.5", result.Response.ModelId);
        Assert.Equal(new DateTime?(FixedDate.UtcDateTime), result.Response.Timestamp);
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "{\"processId\":\"proc-123\",\"credits\":2,\"width\":4000,\"height\":3000,\"format\":\"png\"}"
                ),
                Metadata(result)
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "maps the model id onto the Topaz model name and uploads the file",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task MapsTheModelIdOntoTheTopazModelNameAndUploadsTheFile()
    {
        var server = new TopazServer();

        await CreateBasicModel(server).DoGenerateAsync(Call(), CancellationToken.None);

        var body = server.Calls[0].FormFields();
        Assert.Equal("Wonder 3.5", body["model"].Value);
        Assert.Equal("image.png", body["image"].FileName);
    }

    [Fact]
    [UpstreamTest(
        Id + "sends the API key on the Topaz endpoints",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SendsTheApiKeyOnTheTopazEndpoints()
    {
        var server = new TopazServer();

        await CreateBasicModel(server).DoGenerateAsync(Call(), CancellationToken.None);

        Assert.Equal("test-key", server.Calls[0].Headers["x-api-key"]);
    }

    [Fact]
    [UpstreamTest(
        Id + "derives output dimensions from the size option",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DerivesOutputDimensionsFromTheSizeOption()
    {
        var server = new TopazServer();

        await CreateBasicModel(server)
            .DoGenerateAsync(Call(size: "4000x3000"), CancellationToken.None);

        var body = server.Calls[0].FormFields();
        Assert.Equal("4000", body["output_width"].Value);
        Assert.Equal("3000", body["output_height"].Value);
    }

    [Fact]
    [UpstreamTest(
        Id + "prefers explicit output dimensions over the size option",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PrefersExplicitOutputDimensionsOverTheSizeOption()
    {
        var server = new TopazServer();

        await CreateBasicModel(server)
            .DoGenerateAsync(
                Call(
                    topaz: "{\"pollIntervalMillis\":1,\"outputWidth\":8000,\"outputHeight\":6000}",
                    size: "4000x3000"
                ),
                CancellationToken.None
            );

        var body = server.Calls[0].FormFields();
        Assert.Equal("8000", body["output_width"].Value);
        Assert.Equal("6000", body["output_height"].Value);
    }

    [Fact]
    [UpstreamTest(
        Id + "sends schema fields in snake_case and model settings in camelCase",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SendsSchemaFieldsInSnakeCaseAndModelSettingsInCamelCase()
    {
        var server = new TopazServer();

        await CreateBasicModel(server)
            .DoGenerateAsync(
                Call(
                    topaz: "{\"pollIntervalMillis\":1,\"outputFormat\":\"jpeg\",\"cropToFill\":true,"
                        + "\"enhancementStrength\":\"medium\",\"grain\":true,\"grainDensity\":0.25,"
                        + "\"grainModel\":\"gaussian\",\"grainSize\":2,\"grainStrength\":0.75,"
                        + "\"inputWidth\":1000,\"inputHeight\":800}"
                ),
                CancellationToken.None
            );

        var body = server.Calls[0].FormFields();
        Assert.Equal("jpeg", body["output_format"].Value);
        Assert.Equal("true", body["crop_to_fill"].Value);
        Assert.Equal("medium", body["enhancementStrength"].Value);
        Assert.Equal("true", body["grain"].Value);
        Assert.Equal("0.25", body["grainDensity"].Value);
        Assert.Equal("gaussian", body["grainModel"].Value);
        Assert.Equal("2", body["grainSize"].Value);
        Assert.Equal("0.75", body["grainStrength"].Value);
        Assert.Equal("1000", body["inputWidth"].Value);
        Assert.Equal("800", body["inputHeight"].Value);
    }

    [Fact]
    [UpstreamTest(
        Id + "passes a URL input through as source_url instead of uploading bytes",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesAUrlInputThroughAsSourceUrlInsteadOfUploadingBytes()
    {
        var server = new TopazServer();

        await CreateBasicModel(server)
            .DoGenerateAsync(
                Call(files: new[] { ImageModelFile.FromUrl("https://example.com/input.png") }),
                CancellationToken.None
            );

        var body = server.Calls[0].FormFields();
        Assert.Equal("https://example.com/input.png", body["source_url"].Value);
        Assert.False(body.ContainsKey("image"));
    }

    [Fact]
    [UpstreamTest(Id + "polls until the job completes", Coverage = UpstreamCoverage.Covered)]
    public async Task PollsUntilTheJobCompletes()
    {
        var server = new TopazServer();
        var statuses = new[] { "Pending", "Processing", "Completed" };
        var statusCalls = 0;
        server.Urls[StatusUrl] = _ =>
        {
            var status = statusCalls < statuses.Length ? statuses[statusCalls++] : "Completed";
            var body =
                status == "Completed"
                    ? "{\"status\":\"Completed\",\"credits\":2,\"output_width\":4000,\"output_height\":3000,\"output_format\":\"png\"}"
                    : "{\"status\":\"" + status + "\"}";
            return Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/json"),
                }
            );
        };

        var result = await CreateBasicModel(server).DoGenerateAsync(Call(), CancellationToken.None);

        Assert.Single(result.Images);
        Assert.Equal(3, statusCalls);
    }

    [Fact]
    [UpstreamTest(
        Id + "warns about options Topaz does not support",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task WarnsAboutOptionsTopazDoesNotSupport()
    {
        var result = await CreateBasicModel(new TopazServer())
            .DoGenerateAsync(
                Call(
                    prompt: "make it pretty",
                    aspectRatio: "16:9",
                    seed: 42,
                    mask: InputImage(),
                    n: 2
                ),
                CancellationToken.None
            );

        Assert.Equal(
            new[] { "prompt", "aspectRatio", "seed", "mask", "n" },
            result
                .Warnings.Select(warning =>
                    warning.Type == "unsupported" ? warning.Feature! : warning.Type
                )
                .ToArray()
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "warns when more than one input file is passed",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task WarnsWhenMoreThanOneInputFileIsPassed()
    {
        var result = await CreateBasicModel(new TopazServer())
            .DoGenerateAsync(
                Call(files: new[] { InputImage(), InputImage() }),
                CancellationToken.None
            );

        Assert.Contains(result.Warnings, warning => warning.Feature == "files");
    }

    [Fact]
    [UpstreamTest(
        Id + "throws when no input image is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ThrowsWhenNoInputImageIsProvided()
    {
        var exception = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            CreateBasicModel(new TopazServer())
                .DoGenerateAsync(Call(files: Array.Empty<ImageModelFile>()), CancellationToken.None)
        );

        Assert.Contains("enhance an existing image", exception.Message);
    }

    [Fact]
    [UpstreamTest(Id + "throws when the job fails", Coverage = UpstreamCoverage.Covered)]
    public async Task ThrowsWhenTheJobFails()
    {
        var server = new TopazServer();
        server.Json(StatusUrl, "{\"status\":\"Failed\"}");

        var exception = await Assert.ThrowsAsync<AiSdkError>(() =>
            CreateBasicModel(server).DoGenerateAsync(Call(), CancellationToken.None)
        );

        Assert.Equal("TOPAZ_IMAGE_ENHANCEMENT_FAILED", exception.ErrorName);
        Assert.Contains("failed for process proc-123", exception.Message);
    }

    [Fact]
    [UpstreamTest(Id + "throws when the job is cancelled", Coverage = UpstreamCoverage.Covered)]
    public async Task ThrowsWhenTheJobIsCancelled()
    {
        var server = new TopazServer();
        server.Json(StatusUrl, "{\"status\":\"Cancelled\"}");

        var exception = await Assert.ThrowsAsync<AiSdkError>(() =>
            CreateBasicModel(server).DoGenerateAsync(Call(), CancellationToken.None)
        );

        Assert.Equal("TOPAZ_IMAGE_ENHANCEMENT_FAILED", exception.ErrorName);
        Assert.Contains("cancelled for process proc-123", exception.Message);
        Assert.DoesNotContain(server.Calls, call => call.Method == HttpMethod.Delete);
    }

    [Fact]
    [UpstreamTest(
        Id + "throws when polling exceeds the timeout",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ThrowsWhenPollingExceedsTheTimeout()
    {
        var server = new TopazServer();
        server.Json(StatusUrl, "{\"status\":\"Processing\"}");

        var exception = await Assert.ThrowsAsync<AiSdkError>(() =>
            CreateBasicModel(server)
                .DoGenerateAsync(
                    Call(topaz: "{\"pollIntervalMillis\":1,\"pollTimeoutMillis\":1}"),
                    CancellationToken.None
                )
        );

        Assert.Equal("TOPAZ_IMAGE_ENHANCEMENT_TIMEOUT", exception.ErrorName);
        Assert.Contains("did not finish within 1ms", exception.Message);

        // Topaz charges on completion, so the abandoned job is canceled.
        var cancel = server.Calls[^1];
        Assert.Equal(HttpMethod.Delete, cancel.Method);
        Assert.Equal(CancelUrl, cancel.Url);
        Assert.Equal("test-key", cancel.Headers["x-api-key"]);
    }

    [Fact]
    [UpstreamTest(
        Id + "cancels the job when the caller aborts while polling",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task CancelsTheJobWhenTheCallerAbortsWhilePolling()
    {
        var server = new TopazServer();
        using var abort = new CancellationTokenSource();
        server.Urls[StatusUrl] = _ =>
        {
            abort.Cancel();
            return Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "{\"status\":\"Processing\"}",
                        Encoding.UTF8,
                        "application/json"
                    ),
                }
            );
        };
        var call = Call(cancellationToken: abort.Token);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            CreateBasicModel(server).DoGenerateAsync(call, abort.Token)
        );

        Assert.Equal(CancelUrl, server.Calls[^1].Url);
    }

    [Fact]
    [UpstreamTest(
        Id + "throws when no download URL is returned",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ThrowsWhenNoDownloadUrlIsReturned()
    {
        var server = new TopazServer();
        server.Json(DownloadInfoUrl, "{}");

        var exception = await Assert.ThrowsAsync<InvalidResponseDataException>(() =>
            CreateBasicModel(server).DoGenerateAsync(Call(), CancellationToken.None)
        );

        Assert.Contains("did not return a download URL", exception.Message);
    }

    [Fact]
    [UpstreamTest(Id + "surfaces Topaz error details", Coverage = UpstreamCoverage.Covered)]
    public async Task SurfacesTopazErrorDetails()
    {
        var server = new TopazServer();
        server.Respond(SubmitUrl, 422, "{\"detail\":[{\"msg\":\"model is required\"}]}");

        var exception = await Assert.ThrowsAsync<ApiException>(() =>
            CreateBasicModel(server).DoGenerateAsync(Call(), CancellationToken.None)
        );

        Assert.Contains("model is required", exception.Message);
    }

    [Fact]
    [UpstreamTest(
        Id + "surfaces the documented image error shape",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SurfacesTheDocumentedImageErrorShape()
    {
        var server = new TopazServer();
        server.Respond(SubmitUrl, 402, "{\"code\":402,\"message\":\"Insufficient credits\"}");

        var exception = await Assert.ThrowsAsync<ApiException>(() =>
            CreateBasicModel(server).DoGenerateAsync(Call(), CancellationToken.None)
        );

        Assert.Equal("Insufficient credits", exception.Message);
    }
}
