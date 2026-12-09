// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.KlingAI.KlingAIV4Video.KlingAIV4VideoSupport;

namespace Vercel.AI.Tests.Upstream.KlingAI.KlingAIV4Video;

/// <summary>Port of <c>klingai-v4-video.test.ts</c> &gt; <c>KlingAIVideoModel (Kling 4.0+)</c> &gt; <c>doStatus</c>.</summary>
public sealed class DoStatusTests
{
    private const string Prefix =
        "packages/klingai/src/klingai-v4-video.test.ts::KlingAIVideoModel (Kling 4.0+) > doStatus::";

    [Fact]
    [UpstreamTest(
        Prefix + "queries /tasks?task_ids=... and surfaces videos, usage, and billing metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task queries_tasks_task_ids_and_surfaces_videos_usage_and_billing_metadata()
    {
        var server = new Server();
        var model = CreateModel(server.Handler);

        var result = await model
            .DoStatusAsync(Status("/omni-video/kling-4.0"), CancellationToken.None)
            .ConfigureAwait(false);

        Assert.Equal(TestBaseUrl + "/tasks?task_ids=v4-task-987", server.Calls[0].Uri.ToString());
        Assert.Equal("completed", result.Status);
        var video = Assert.Single(result.Videos);
        Assert.Equal("url", video.Type);
        Assert.Equal("https://cdn.klingai.example/output/video-4.0.mp4", video.Url);
        Assert.Equal("video/mp4", video.MediaType);
        StrictEqual(
            Node(result.ProviderMetadata),
            "{\"klingai\":{\"taskId\":\"v4-task-987\",\"videos\":[{\"id\":\"vid-001\",\"url\":\"https://cdn.klingai.example/output/video-4.0.mp4\",\"watermarkUrl\":\"https://cdn.klingai.example/output/video-4.0-wm.mp4\",\"duration\":\"5.04\"}],\"usage\":{\"inputDuration\":6.25,\"outputDuration\":5},\"billing\":[{\"chargeType\":\"unit\",\"amount\":\"10.125\",\"packageType\":\"video\"}]}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns pending for submitted and processing tasks",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task returns_pending_for_submitted_and_processing_tasks()
    {
        var server = new Server { Tasks = TasksResponse("processing") };
        var model = CreateModel(server.Handler);

        var result = await model
            .DoStatusAsync(Status(), CancellationToken.None)
            .ConfigureAwait(false);

        Assert.Equal("pending", result.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns error when task status is failed",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task returns_error_when_task_status_is_failed()
    {
        var server = new Server { Tasks = TasksResponse("failed", "Content moderation failed") };
        var model = CreateModel(server.Handler);

        var result = await model
            .DoStatusAsync(Status(), CancellationToken.None)
            .ConfigureAwait(false);

        Assert.Equal("error", result.Status);
        Assert.Contains("Content moderation failed", result.Error);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates redirects on v4 task status requests",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task validates_redirects_on_v4_task_status_requests()
    {
        var handler = new ParityHandler(_ =>
        {
            var response = new HttpResponseMessage(System.Net.HttpStatusCode.Found);
            response.Headers.Location = new Uri("http://169.254.169.254/latest/meta-data/");
            return response;
        });
        var model = CreateModel(handler, baseUrl: "http://localhost:3000");

        await Assert
            .ThrowsAsync<DownloadError>(() => model.DoStatusAsync(Status(), CancellationToken.None))
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns error when /tasks returns empty data or a mismatched task id",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task returns_error_when_tasks_returns_empty_data_or_a_mismatched_task_id()
    {
        var server = new Server { Tasks = EmptyTasksResponse };
        var model = CreateModel(server.Handler);

        var emptyResult = await model
            .DoStatusAsync(Status(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("error", emptyResult.Status);
        Assert.Contains("v4-task-987", emptyResult.Error);

        server.Tasks = TasksResponse("succeeded", id: "other-task-id");

        var mismatchResult = await model
            .DoStatusAsync(Status(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("error", mismatchResult.Status);
        Assert.Contains("v4-task-987", mismatchResult.Error);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns error when /tasks returns an unexpected status",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public async Task returns_error_when_tasks_returns_an_unexpected_status()
    {
        var server = new Server { Tasks = TasksResponse("cancelled") };
        var model = CreateModel(server.Handler);

        var result = await model
            .DoStatusAsync(Status(), CancellationToken.None)
            .ConfigureAwait(false);

        Assert.Equal("error", result.Status);
        Assert.Contains("cancelled", result.Error);
        Assert.Contains("v4-task-987", result.Error);
    }
}
