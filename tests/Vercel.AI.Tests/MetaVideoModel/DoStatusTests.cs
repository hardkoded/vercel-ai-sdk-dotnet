// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Meta;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using static Vercel.AI.Tests.MetaVideoModel.MetaVideoModelTestSupport;

namespace Vercel.AI.Tests.MetaVideoModel;

/// <summary>Port of <c>meta-video-model.test.ts</c> &gt; <c>MetaVideoModel</c> &gt; <c>doStatus</c>.</summary>
public sealed class DoStatusTests
{
    private const string Id = Prefix + " > doStatus::";

    [Theory]
    [InlineData("queued")]
    [InlineData("in_progress")]
    [UpstreamTest(
        Id + "maps %s status to pending without downloading",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Maps_status_to_pending_without_downloading(string status)
    {
        var server = new Server();
        server.Json(StatusUrl, Merge(QueuedJob, "{\"status\":\"" + status + "\"}"));

        var result = await CreateModel(server.Handler)
            .DoStatusAsync(StatusCall(BaseOperation), CancellationToken.None);

        Assert.Equal("pending", result.Status);
        AssertJson(
            "{\"meta\":{\"id\":\"video_abc123\",\"status\":\""
                + status
                + "\",\"seconds\":10,\"size\":\"1280x720\",\"createdAt\":1797465600,\"referenceVideoCount\":0,\"hasPreviousVideo\":false}}",
            result.ProviderMetadata!.Value
        );
        Assert.Single(server.Calls);
    }

    [Fact]
    [UpstreamTest(
        Id + "downloads MP4 bytes with auth headers and reports zero-input usage and videos array",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Downloads_MP4_bytes_with_auth_headers_and_reports_zero_input_usage_and_videos_array()
    {
        var server = new Server();
        server.RespondWithCompletedJob(CompletedTextOnlyJob());
        server.Json(StatusUrl, CompletedTextOnlyJob(), ("x-request-id", "req_status_1"));
        var testDate = new DateTime(2026, 12, 16, 0, 1, 0, DateTimeKind.Utc);

        var result = await CreateTimedModel(server.Handler, testDate)
            .DoStatusAsync(StatusCall(BaseOperation), CancellationToken.None);

        Assert.Equal(ContentUrl, server.Calls[1].Uri.AbsoluteUri);
        Assert.Equal("Bearer test-api-key", server.Calls[1].Header("authorization"));
        const string expectedJobMeta =
            "{\"id\":\"video_abc123\",\"status\":\"completed\",\"seconds\":4,\"size\":\"1280x720\",\"createdAt\":1797465600,\"completedAt\":1797465655,\"referenceVideoCount\":0,\"hasPreviousVideo\":false,\"usage\":{\"outputVideoSeconds\":4,\"inputVideoSeconds\":0,\"inputImages\":0}}";
        Assert.Equal("completed", result.Status);
        var video = Assert.Single(result.Videos);
        Assert.Equal("binary", video.Type);
        Assert.Equal(Mp4Bytes, Assert.IsType<byte[]>(video.Data));
        Assert.Equal("video/mp4", video.MediaType);
        Assert.Empty(result.Warnings);
        var expectedMeta = (JsonObject)JsonNode.Parse(expectedJobMeta)!;
        expectedMeta["videos"] = new JsonArray(JsonNode.Parse(expectedJobMeta));
        AssertJson(
            new JsonObject { ["meta"] = expectedMeta }.ToJsonString(),
            result.ProviderMetadata!.Value
        );
        Assert.Equal(testDate, result.Response.Timestamp);
        Assert.Equal("muse-video-2.0", result.Response.ModelId);
        Assert.NotNull(result.Response.Headers!["content-length"]);
        Assert.Equal("application/json", result.Response.Headers["content-type"]);
        Assert.Equal("req_status_1", result.Response.Headers["x-request-id"]);
    }

    // `null` is Meta's published docs example, which has no usage field.
    [Theory]
    [InlineData(null)]
    [InlineData("\"malformed-string\"")]
    [InlineData("42")]
    [InlineData("[]")]
    [InlineData("{\"output_video_seconds\":\"4\",\"input_video_seconds\":0}")]
    [InlineData("{\"output_video_seconds\":-1,\"input_video_seconds\":0}")]
    [InlineData("{\"input_images\":\"1\"}")]
    [UpstreamTest(
        Id + "omits missing or malformed usage (%j) without failing a completed job",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Omits_missing_or_malformed_usage_without_failing_a_completed_job(
        string? usage
    )
    {
        var server = new Server();
        var job = CompletedJobWithoutUsage();
        if (usage != null)
        {
            job["usage"] = JsonNode.Parse(usage);
        }

        server.RespondWithCompletedJob(job);

        var result = await CreateModel(server.Handler)
            .DoStatusAsync(StatusCall(BaseOperation), CancellationToken.None);

        Assert.Equal("completed", result.Status);
        var meta = result.ProviderMetadata!.Value.GetProperty("meta");
        Assert.Equal("video_abc123", meta.GetProperty("id").GetString());
        Assert.Equal(4, meta.GetProperty("seconds").GetInt32());
        Assert.False(meta.TryGetProperty("usage", out _));
    }

    [Theory]
    [InlineData("\"0\"")]
    [InlineData("\"-4\"")]
    [InlineData("\"4.5\"")]
    [InlineData("\"0x10\"")]
    [InlineData("\"1e2\"")]
    [InlineData("\"04\"")]
    [InlineData("\" 4 \"")]
    [InlineData("\"\"")]
    [InlineData("\"abc\"")]
    [InlineData("0")]
    [InlineData("-4")]
    [InlineData("4.5")]
    [UpstreamTest(
        Id + "rejects invalid seconds value (%j) with InvalidResponseDataError before downloading",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_invalid_seconds_value_with_InvalidResponseDataError_before_downloading(
        string seconds
    )
    {
        var server = new Server();
        var job = CompletedJobWithoutUsage();
        job["seconds"] = JsonNode.Parse(seconds);
        server.Json(StatusUrl, job);

        await Assert.ThrowsAsync<InvalidResponseDataException>(() =>
            CreateModel(server.Handler)
                .DoStatusAsync(StatusCall(BaseOperation), CancellationToken.None)
        );
        Assert.Single(server.Calls);
    }

    [Fact]
    [UpstreamTest(
        Id
            + "follows a multi-hop cross-origin redirect chain on /content without leaking auth or custom headers",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Follows_a_multi_hop_cross_origin_redirect_chain_on_content_without_leaking_auth_or_custom_headers()
    {
        var server = new Server();
        server.RespondWithCompletedJob(CompletedTextOnlyJob());
        server.Error(ContentUrl, 302, "", ("location", CdnUrl));
        server.Error(CdnUrl, 302, "", ("location", StorageUrl));
        server.Binary(StorageUrl, Mp4Bytes, "video/mp4");

        var result = await CreateModel(server.Handler)
            .DoStatusAsync(
                StatusCall(BaseOperation, Headers("x-custom-header", "secret-header")),
                CancellationToken.None
            );

        Assert.Equal("completed", result.Status);
        var video = Assert.Single(result.Videos);
        Assert.Equal("binary", video.Type);
        Assert.Equal(Mp4Bytes, Assert.IsType<byte[]>(video.Data));
        Assert.Equal("video/mp4", video.MediaType);
        Assert.Equal(
            [
                (ContentUrl, "Bearer test-api-key", "secret-header"),
                (CdnUrl, null, null),
                (StorageUrl, null, null),
            ],
            server
                .Calls.Skip(1)
                .Select(call =>
                    (
                        call.Uri.AbsoluteUri,
                        call.Header("authorization"),
                        call.Header("x-custom-header")
                    )
                )
                .ToArray()
        );
    }

    [Theory]
    [InlineData(
        "{\"code\":\"content_policy_violation\",\"message\":\"The generated video was blocked by content policy.\",\"retryable\":false,\"block_reasons\":[{\"rule\":\"known_entity\",\"content_type\":\"known_character\"}]}",
        "Meta video generation failed (code: content_policy_violation, retryable: false): The generated video was blocked by content policy. [block reasons: known_entity/known_character]",
        "{\"code\":\"content_policy_violation\",\"message\":\"The generated video was blocked by content policy.\",\"retryable\":false,\"blockReasons\":[{\"rule\":\"known_entity\",\"contentType\":\"known_character\"}]}"
    )]
    [InlineData(
        "{\"code\":\"service_overloaded\",\"message\":\"The service is too busy to start the render.\",\"retryable\":true}",
        "Meta video generation failed (code: service_overloaded, retryable: true): The service is too busy to start the render.",
        "{\"code\":\"service_overloaded\",\"message\":\"The service is too busy to start the render.\",\"retryable\":true}"
    )]
    [UpstreamTest(
        Id + "maps a failed job ($name) to an error result with job error metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Maps_a_failed_job_to_an_error_result_with_job_error_metadata(
        string error,
        string expectedMessage,
        string expectedError
    )
    {
        await AssertFailedJob(error, expectedMessage, expectedError);
    }

    private static async Task AssertFailedJob(
        string error,
        string expectedMessage,
        string expectedError
    )
    {
        var server = new Server();
        server.Json(StatusUrl, Merge(QueuedJob, "{\"status\":\"failed\",\"error\":" + error + "}"));

        var result = await CreateModel(server.Handler)
            .DoStatusAsync(StatusCall(BaseOperation), CancellationToken.None);

        Assert.Equal("error", result.Status);
        Assert.Equal(expectedMessage, result.Error);
        var meta = result.ProviderMetadata!.Value.GetProperty("meta");
        Assert.Equal("video_abc123", meta.GetProperty("id").GetString());
        Assert.Equal("failed", meta.GetProperty("status").GetString());
        Assert.Equal(0, meta.GetProperty("referenceVideoCount").GetInt32());
        Assert.False(meta.GetProperty("hasPreviousVideo").GetBoolean());
        AssertJson(expectedError, meta.GetProperty("error"));
    }

    [Fact]
    [UpstreamTest(
        Id + "throws InvalidResponseDataError on unexpected job status",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Throws_InvalidResponseDataError_on_unexpected_job_status()
    {
        var server = new Server();
        server.Json(StatusUrl, Merge(QueuedJob, "{\"status\":\"cancelled\"}"));

        await Assert.ThrowsAsync<InvalidResponseDataException>(() =>
            CreateModel(server.Handler)
                .DoStatusAsync(StatusCall(BaseOperation), CancellationToken.None)
        );
    }

    [Theory]
    [InlineData(404, false, "Video content expired.")]
    [InlineData(503, true, "Storage outage.")]
    [UpstreamTest(
        Id
            + "throws MetaVideoContentDeliveryError with completed job metadata when /content returns $statusCode",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Throws_MetaVideoContentDeliveryError_with_completed_job_metadata_when_content_returns_an_error(
        int statusCode,
        bool isRetryable,
        string message
    )
    {
        var server = new Server();
        server.Json(StatusUrl, CompletedMultiVideoInputJob());
        server.Error(
            ContentUrl,
            statusCode,
            "{\"error\":{\"message\":\"" + message + "\",\"type\":\"invalid_request_error\"}}"
        );

        var error = await Assert.ThrowsAsync<MetaVideoContentDeliveryError>(() =>
            CreateModel(server.Handler)
                .DoStatusAsync(
                    StatusCall(
                        "{\"videoId\":\"video_abc123\",\"referenceVideoCount\":2,\"hasPreviousVideo\":true}"
                    ),
                    CancellationToken.None
                )
        );

        const string videoMetadata =
            "{\"id\":\"video_abc123\",\"status\":\"completed\",\"seconds\":4,\"size\":\"1280x720\",\"createdAt\":1797465600,\"completedAt\":1797465655,\"referenceVideoCount\":2,\"hasPreviousVideo\":true,\"usage\":{\"outputVideoSeconds\":4,\"inputVideoSeconds\":12,\"inputImages\":1}}";
        Assert.IsAssignableFrom<ApiException>(error);
        Assert.Equal("AI_MetaVideoContentDeliveryError", error.ErrorName);
        Assert.Equal("content_unavailable", error.Code);
        Assert.Equal("video_abc123", error.VideoId);
        Assert.Equal(statusCode, error.StatusCode);
        Assert.Equal(isRetryable, error.IsRetryable);
        AssertJson(videoMetadata, error.VideoMetadata.ToJsonObject().ToJsonString());
        var expectedMeta = (JsonObject)JsonNode.Parse(videoMetadata)!;
        expectedMeta["videos"] = new JsonArray(JsonNode.Parse(videoMetadata));
        AssertJson(
            expectedMeta.ToJsonString(),
            error.ProviderMetadata.ToJsonObject().ToJsonString()
        );
        Assert.Contains("video_abc123", error.Message);
        Assert.Contains(message, error.Message);
    }

    [Fact]
    [UpstreamTest(
        Id + "propagates the caller AbortError when aborted while the MP4 body is downloading",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Propagates_the_caller_AbortError_when_aborted_while_the_MP4_body_is_downloading()
    {
        using var callerSource = new CancellationTokenSource();
        var handler = new ParityHandler
        {
            RespondAsync = call =>
            {
                var url = call.Uri.AbsoluteUri;
                if (url is VideosUrl or StatusUrl)
                {
                    return Task.FromResult(
                        ParityHandler.Json(
                            (url == VideosUrl ? QueuedJob : CompletedTextOnlyJob()).ToJsonString()
                        )
                    );
                }

                // Headers arrive, then the body stalls until the caller aborts.
                callerSource.CancelAfter(10);
                var content = new StreamContent(new StallingStream(Mp4Bytes));
                content.Headers.ContentType = new("video/mp4");
                return Task.FromResult(
                    new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = content }
                );
            },
        };
        var model = CreateModel(handler);

        var started = await model.DoStartAsync(Call(), CancellationToken.None);
        var error = await Record.ExceptionAsync(() =>
            model.DoStatusAsync(
                StatusCall(started.Operation!.ToString(), cancellationToken: callerSource.Token),
                callerSource.Token
            )
        );

        var canceled = Assert.IsAssignableFrom<OperationCanceledException>(error);
        Assert.True(callerSource.IsCancellationRequested);
        Assert.True(canceled.CancellationToken.IsCancellationRequested);
        Assert.IsNotType<MetaVideoContentDeliveryError>(error);
        Assert.False(error is ApiException { StatusCode: > 0 });
        Assert.Equal(
            [VideosUrl, StatusUrl, ContentUrl],
            handler.Calls.Select(call => call.Uri.AbsoluteUri).ToArray()
        );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("{}")]
    [InlineData("{\"videoId\":\"\"}")]
    [UpstreamTest(
        Id + "rejects invalid operation %j before making requests",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_invalid_operation_before_making_requests(string? invalidOperation)
    {
        var server = new Server();

        await Assert.ThrowsAnyAsync<Exception>(() =>
            CreateModel(server.Handler)
                .DoStatusAsync(StatusCall(invalidOperation), CancellationToken.None)
        );
        Assert.Empty(server.Calls);
    }

    /// <summary>A body that yields the bytes and then never completes, until its read is cancelled.</summary>
    private sealed class StallingStream(byte[] first) : Stream
    {
        private bool _sent;

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Flush() { }

        public override int Read(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();

        public override async ValueTask<int> ReadAsync(
            Memory<byte> buffer,
            CancellationToken cancellationToken = default
        )
        {
            if (!_sent)
            {
                _sent = true;
                first.CopyTo(buffer);
                return first.Length;
            }

            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            return 0;
        }

        public override Task<int> ReadAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken
        ) => ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();

        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();
    }
}
