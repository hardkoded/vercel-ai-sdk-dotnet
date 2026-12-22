// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using Vercel.AI.ByteDance;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceFixture;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceVideoModel.ByteDanceVideoModelFixture;
using ByteDanceVideoModelType = Vercel.AI.ByteDance.ByteDanceVideoModel;

namespace Vercel.AI.Tests.Upstream.ByteDance.ByteDanceVideoModel;

/// <summary>Port of <c>bytedance-video-model.test.ts</c> &gt; <c>ByteDanceVideoModel</c> &gt; <c>doStatus</c>.</summary>
public sealed class DoStatusTests
{
    private const string Prefix =
        "packages/bytedance/src/bytedance-video-model.test.ts::ByteDanceVideoModel > doStatus::";
    private const string TasksUrl =
        "https://ark.ap-southeast.bytepluses.com/api/v3/contents/generations/tasks";
    private const string Succeeded =
        "{\"id\":\"test-task-id-123\",\"model\":\"seedance-1-0-pro-250528\",\"status\":\"succeeded\",\"content\":{\"video_url\":\"https://bytedance.cdn/files/video-output.mp4\",\"last_frame_url\":\"https://bytedance.cdn/files/video-output-last-frame.png\"},\"usage\":{\"completion_tokens\":100}}";

    [Fact]
    [UpstreamTest(
        Prefix + "should encode the task ID as a single URL path segment",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_encode_the_task_ID_as_a_single_URL_path_segment()
    {
        var handler = new ParityHandler(_ => ParityHandler.Json(Succeeded));
        var taskId = "abc/../../internal";

        await CreateModel(handler)
            .DoStatusAsync(Status(taskId), CancellationToken.None)
            .ConfigureAwait(false);

        Assert.Equal(
            TasksUrl + "/" + Uri.EscapeDataString(taskId),
            handler.Calls[0].Uri.AbsoluteUri
        );
    }

    [Theory]
    [InlineData(".", "%252E")]
    [InlineData("..", "%252E%252E")]
    [UpstreamTest(
        Prefix + "should preserve the $taskId task ID as a URL path segment",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_the_taskId_task_ID_as_a_URL_path_segment(
        string taskId,
        string encodedTaskId
    )
    {
        var handler = new ParityHandler(_ => ParityHandler.Json(Succeeded));

        await CreateModel(handler)
            .DoStatusAsync(Status(taskId), CancellationToken.None)
            .ConfigureAwait(false);

        Assert.Equal(TasksUrl + "/" + encodedTaskId, handler.Calls[0].Uri.AbsoluteUri);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return completed with video data when succeeded",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_completed_with_video_data_when_succeeded()
    {
        var handler = VideoHandler();
        var result = await VideoModel(handler)
            .DoStatusAsync(ByteDanceVideoModelFixture.Status(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("completed", result.Status);
        var video = Assert.Single(result.Videos);
        Assert.Equal("url", video.Type);
        Assert.Equal("https://bytedance.cdn/files/video-output.mp4", video.Url);
        Assert.Equal("video/mp4", video.MediaType);
        Assert.Empty(result.Warnings);
        Assert.Equal(HttpMethod.Get, handler.Calls[0].Method);
        Assert.Equal(TasksUrl + "/" + TaskId, handler.Calls[0].Uri.AbsoluteUri);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should report video/quicktime for mov output",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_report_video_quicktime_for_mov_output()
    {
        var result = await VideoModel(
                VideoHandler(
                    status: "{\"id\":\"test-task-id-123\",\"status\":\"succeeded\",\"output_format\":\"mov\",\"content\":{\"video_url\":\"https://bytedance.cdn/files/video-output.mov\"}}"
                )
            )
            .DoStatusAsync(ByteDanceVideoModelFixture.Status(), CancellationToken.None)
            .ConfigureAwait(false);
        var video = Assert.Single(result.Videos);
        Assert.Equal("url", video.Type);
        Assert.Equal("https://bytedance.cdn/files/video-output.mov", video.Url);
        Assert.Equal("video/quicktime", video.MediaType);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return pending when queued",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_pending_when_queued()
    {
        var result = await VideoModel(
                VideoHandler(status: "{\"id\":\"test-task-id-123\",\"status\":\"queued\"}")
            )
            .DoStatusAsync(ByteDanceVideoModelFixture.Status(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("pending", result.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return pending when running",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_pending_when_running()
    {
        var result = await VideoModel(
                VideoHandler(status: "{\"id\":\"test-task-id-123\",\"status\":\"running\"}")
            )
            .DoStatusAsync(ByteDanceVideoModelFixture.Status(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("pending", result.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include timestamp, modelId and headers in response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_timestamp__modelId_and_headers_in_response()
    {
        var result = await VideoModel(VideoHandler(), clock: () => TestDate)
            .DoStatusAsync(ByteDanceVideoModelFixture.Status(), CancellationToken.None)
            .ConfigureAwait(false);
        AssertResponse(result.Response);
    }

    [Fact]
    [UpstreamTest(Prefix + "should pass headers", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_headers()
    {
        var handler = VideoHandler();
        var model = VideoModel(handler, configure: options =>
            options.Headers["Custom-Provider-Header"] = "provider-header-value"
        );
        await model
            .DoStatusAsync(
                ByteDanceVideoModelFixture.Status(
                    new Dictionary<string, string>
                    {
                        ["Custom-Request-Header"] = "request-header-value",
                    }
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        Assert.Equal("provider-header-value", handler.Calls[0].Header("Custom-Provider-Header"));
        Assert.Equal("request-header-value", handler.Calls[0].Header("Custom-Request-Header"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should validate redirects after trusting the configured origin",
        Coverage = UpstreamCoverage.Covered,
        Note = "Upstream asserts redirect: 'manual' on the request init. A .NET handler cannot see that flag. The port follows redirects by hand, so a single recorded call to the trusted URL and the DownloadError show the redirect was not followed."
    )]
    public async Task Should_validate_redirects_after_trusting_the_configured_origin()
    {
        var handler = new ParityHandler(_ =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.Found);
            response.Headers.TryAddWithoutValidation(
                "Location",
                "http://169.254.169.254/latest/meta-data/"
            );
            return response;
        });
        var options = new OpenAICompatibleOptions
        {
            ApiKey = "test-key",
            BaseUrl = "http://localhost:3000/api/v3",
        };
        var model = new ByteDanceVideoModelType(
            ByteDanceProvider.Create(options, handler),
            "seedance-1-0-pro-250528",
            null
        );

        await Assert
            .ThrowsAsync<DownloadError>(() =>
                model.DoStatusAsync(Status("test-task-id-123"), CancellationToken.None)
            )
            .ConfigureAwait(false);

        var call = Assert.Single(handler.Calls);
        Assert.Equal(
            "http://localhost:3000/api/v3/contents/generations/tasks/test-task-id-123",
            call.Uri.AbsoluteUri
        );
    }

    private static ByteDanceVideoModelType CreateModel(ParityHandler handler)
    {
        var options = new OpenAICompatibleOptions { ApiKey = "test-key" };
        return new ByteDanceVideoModelType(
            ByteDanceProvider.Create(options, handler),
            "seedance-1-0-pro-250528",
            null
        );
    }

    private static VideoModelCall Status(string taskId)
    {
        return new VideoModelCall(
            null,
            0,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            OperationJson.ToDictionary(OperationJson.Parse("{}")),
            new Dictionary<string, string>(),
            CancellationToken.None,
            operation: OperationJson.Parse("{\"taskId\":\"" + taskId + "\"}")
        );
    }
}
