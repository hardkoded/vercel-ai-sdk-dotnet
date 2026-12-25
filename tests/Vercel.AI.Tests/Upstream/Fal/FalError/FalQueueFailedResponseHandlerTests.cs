// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Handler = Vercel.AI.Fal.FalError;

namespace Vercel.AI.Tests.Upstream.Fal.FalError;

/// <summary>Port of <c>fal-error.test.ts</c> &gt; <c>falQueueFailedResponseHandler</c>.</summary>
public sealed class FalQueueFailedResponseHandlerTests
{
    private const string Prefix =
        "packages/fal/src/fal-error.test.ts::falQueueFailedResponseHandler::";

    [Fact]
    [UpstreamTest(
        Prefix + "should report requests that are still in progress",
        Coverage = UpstreamCoverage.Covered,
        Commit = "b6942d31674ba5c16e0fbb8a64e31c8234bed979"
    )]
    public void Should_report_requests_that_are_still_in_progress()
    {
        var error = Handler.QueueFailedResponseHandler(
            400,
            "{\"detail\":\"Request is still in progress\"}"
        );

        Assert.Equal("Request is still in progress", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep the status and body of non-JSON errors",
        Coverage = UpstreamCoverage.Covered,
        Commit = "b6942d31674ba5c16e0fbb8a64e31c8234bed979"
    )]
    public void Should_keep_the_status_and_body_of_non_JSON_errors()
    {
        var error = Handler.QueueFailedResponseHandler(502, "<html>Bad Gateway</html>");

        Assert.Equal("Bad Gateway", error.Message);
        Assert.Equal(502, error.StatusCode);
        Assert.Equal("<html>Bad Gateway</html>", error.ResponseBody);
    }
}
