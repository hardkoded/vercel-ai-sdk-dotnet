// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceFixture;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceVideoModel.ByteDanceVideoModelFixture;

namespace Vercel.AI.Tests.Upstream.ByteDance.ByteDanceVideoModel;

/// <summary>Port of <c>bytedance-video-model.test.ts</c> &gt; <c>ByteDanceVideoModel</c> &gt; <c>Error Handling</c>.</summary>
public sealed class ErrorHandlingTests
{
    private const string Prefix =
        "packages/bytedance/src/bytedance-video-model.test.ts::ByteDanceVideoModel > Error Handling::";

    [Fact]
    [UpstreamTest(
        Prefix + "should throw error when no task ID is returned",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_error_when_no_task_ID_is_returned()
    {
        var error = await Assert
            .ThrowsAsync<AiSdkException>(() =>
                VideoModel(VideoHandler(start: "{}")).DoStartAsync(Start(), CancellationToken.None)
            )
            .ConfigureAwait(false);
        Assert.Equal("No task ID returned from API", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return error status when task fails",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_error_status_when_task_fails()
    {
        await AssertTaskEndsInError("failed");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should surface the failure reason reported by the task",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_surface_the_failure_reason_reported_by_the_task()
    {
        await AssertFailureReason(
            "{\"code\":\"SensitiveContentDetected\",\"message\":\"The prompt was rejected by the content filter.\"}",
            "The prompt was rejected by the content filter."
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should fall back to the error code when the task reports no message",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_fall_back_to_the_error_code_when_the_task_reports_no_message()
    {
        await AssertFailureReason("{\"code\":\"InternalServiceError\"}", "InternalServiceError");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return error status when task is cancelled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_error_status_when_task_is_cancelled()
    {
        await AssertTaskEndsInError("cancelled");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return error status when task is canceled (single-l spelling)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_error_status_when_task_is_canceled_single_l_spelling()
    {
        await AssertTaskEndsInError("canceled");
    }

    [Theory]
    [InlineData(
        ",\"error\":{\"code\":\"TaskExpired\",\"message\":\"The task has expired.\"}",
        "The task has expired."
    )]
    [InlineData("", "{\"id\":\"test-task-id-123\",\"status\":\"expired\"}")]
    // The fallback is JSON.stringify of the response: no escapes for these characters.
    [InlineData(
        ",\"model\":\"\\u00e9 \\u0026 <\\ud83d\\ude00> \\u007f\"",
        "{\"id\":\"test-task-id-123\",\"model\":\"\u00e9 & <\U0001F600> \u007f\",\"status\":\"expired\"}"
    )]
    // It writes a number as JavaScript prints the parsed value, not as the response spells it.
    [InlineData(
        ",\"duration\":5.0,\"usage\":{\"completion_tokens\":5e0}",
        "{\"id\":\"test-task-id-123\",\"status\":\"expired\",\"duration\":5,\"usage\":{\"completion_tokens\":5}}"
    )]
    [InlineData(
        ",\"duration\":-0,\"usage\":{\"completion_tokens\":-1.50E1}",
        "{\"id\":\"test-task-id-123\",\"status\":\"expired\",\"duration\":0,\"usage\":{\"completion_tokens\":-15}}"
    )]
    [InlineData(
        ",\"duration\":1E-7,\"usage\":{\"completion_tokens\":1.0e-6}",
        "{\"id\":\"test-task-id-123\",\"status\":\"expired\",\"duration\":1e-7,\"usage\":{\"completion_tokens\":0.000001}}"
    )]
    [InlineData(
        ",\"duration\":1e21,\"usage\":{\"completion_tokens\":1e400}",
        "{\"id\":\"test-task-id-123\",\"status\":\"expired\",\"duration\":1e+21,\"usage\":{\"completion_tokens\":null}}"
    )]
    [InlineData(
        ",\"duration\":12345678901234567890,\"usage\":{\"completion_tokens\":9007199254740991}",
        "{\"id\":\"test-task-id-123\",\"status\":\"expired\",\"duration\":12345678901234567000,\"usage\":{\"completion_tokens\":9007199254740991}}"
    )]
    // It writes the escape of a control character in lowercase hex.
    [InlineData(
        ",\"model\":\"\\u000B\\u001B\\u001F\\n\\\\u001B\"",
        "{\"id\":\"test-task-id-123\",\"model\":\"\\u000b\\u001b\\u001f\\n\\\\u001B\",\"status\":\"expired\"}"
    )]
    [UpstreamTest(
        Prefix + "should return an expired error with $name",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_an_expired_error_with_name(string error, string expected)
    {
        var result = await VideoModel(
                VideoHandler(
                    status: "{\"id\":\"test-task-id-123\",\"status\":\"expired\"" + error + "}"
                )
            )
            .DoStatusAsync(Status(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("error", result.Status);
        Assert.Equal(
            "Video generation expired. Task ID: test-task-id-123. " + expected,
            result.Error
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw error when no video URL in response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_error_when_no_video_URL_in_response()
    {
        var handler = VideoHandler(
            status: "{\"id\":\"test-task-id-123\",\"status\":\"succeeded\",\"content\":{}}"
        );
        var error = await Assert
            .ThrowsAsync<AiSdkException>(() =>
                VideoModel(handler).DoStatusAsync(Status(), CancellationToken.None)
            )
            .ConfigureAwait(false);
        Assert.Equal("No video URL in response. Task ID: test-task-id-123", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle API errors from task creation",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_API_errors_from_task_creation()
    {
        var handler = new ParityHandler(_ =>
            Error(HttpStatusCode.BadRequest, "{\"error\":{\"message\":\"Invalid prompt\"}}")
        );
        var error = await Assert
            .ThrowsAsync<BadRequestException>(() =>
                VideoModel(handler).DoStartAsync(Start(), CancellationToken.None)
            )
            .ConfigureAwait(false);
        Assert.Equal(400, error.StatusCode);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle API errors from the status endpoint",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_API_errors_from_the_status_endpoint()
    {
        var handler = new ParityHandler(_ =>
            Error(HttpStatusCode.NotFound, "{\"error\":{\"message\":\"Task not found\"}}")
        );
        var error = await Assert
            .ThrowsAsync<NotFoundException>(() =>
                VideoModel(handler).DoStatusAsync(Status(), CancellationToken.None)
            )
            .ConfigureAwait(false);
        Assert.Equal(404, error.StatusCode);
        Assert.Equal("Task not found", error.Message);
    }

    private static async Task AssertTaskEndsInError(string status)
    {
        var result = await VideoModel(
                VideoHandler(status: "{\"id\":\"test-task-id-123\",\"status\":\"" + status + "\"}")
            )
            .DoStatusAsync(Status(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("error", result.Status);
        Assert.StartsWith(
            "Video generation " + status + ". Task ID: test-task-id-123.",
            result.Error,
            StringComparison.Ordinal
        );
    }

    private static async Task AssertFailureReason(string error, string expected)
    {
        var result = await VideoModel(
                VideoHandler(
                    status: "{\"id\":\"test-task-id-123\",\"status\":\"failed\",\"error\":"
                        + error
                        + "}"
                )
            )
            .DoStatusAsync(Status(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal(
            "Video generation failed. Task ID: test-task-id-123. " + expected,
            result.Error
        );
    }
}
