// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using RealtimeModel = Vercel.AI.OpenAI.OpenAIRealtimeModel;

namespace Vercel.AI.Tests.Upstream.OpenAI.OpenAIRealtimeModel;

/// <summary>Port of <c>openai-realtime-model.test.ts</c> &gt; <c>OpenAIRealtimeModel</c> &gt; <c>doCreateClientSecret</c>.</summary>
public sealed class DoCreateClientSecretTests
{
    private const string Prefix =
        "packages/openai/src/realtime/openai-realtime-model.test.ts::OpenAIRealtimeModel > doCreateClientSecret::";

    [Fact]
    [UpstreamTest(
        Prefix + "omits expires_after when no ttl is requested",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Omits_expires_after_when_no_ttl_is_requested()
    {
        var capture = new OpenAICapture
        {
            ResponseJson = "{\"value\":\"ek_test\",\"expires_at\":1700000000}",
        };
        var secret = await new RealtimeModel(
            OpenAITestSupport.Provider(capture),
            "gpt-4o-realtime-preview"
        ).CreateClientSecretAsync(null, CancellationToken.None);
        OpenAITestSupport.Equal(
            JsonNode.Parse(capture.Body),
            "{\"session\":{\"type\":\"realtime\",\"model\":\"gpt-4o-realtime-preview\"}}"
        );
        Assert.Equal("ek_test", secret.Token);
        Assert.Equal("wss://api.openai.com/v1/realtime?model=gpt-4o-realtime-preview", secret.Url);
        Assert.DoesNotContain("expires_after", capture.Body, StringComparison.Ordinal);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "includes the required anchor with expires_after",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Includes_the_required_anchor_with_expires_after()
    {
        var capture = new OpenAICapture
        {
            ResponseJson = "{\"value\":\"ek_test\",\"expires_at\":1700000060}",
        };
        await new RealtimeModel(
            OpenAITestSupport.Provider(capture),
            "gpt-4o-realtime-preview"
        ).CreateClientSecretAsync(60, CancellationToken.None);
        // The client secrets endpoint 400s without `anchor`.
        OpenAITestSupport.Equal(
            JsonNode.Parse(capture.Body)!["expires_after"],
            "{\"anchor\":\"created_at\",\"seconds\":60}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects responses without a client secret",
        Coverage = UpstreamCoverage.Covered,
        Commit = "b6942d31674ba5c16e0fbb8a64e31c8234bed979"
    )]
    public async Task Rejects_responses_without_a_client_secret()
    {
        var capture = new OpenAICapture { ResponseJson = "{\"expires_at\":123}" };

        var error = await Assert.ThrowsAsync<ApiException>(() =>
            new RealtimeModel(
                OpenAITestSupport.Provider(capture),
                "gpt-4o-realtime-preview"
            ).CreateClientSecretAsync(null, CancellationToken.None)
        );

        Assert.Equal("Invalid JSON response", error.Message);

        // .NET only: ToString() prints the cause, so it must not repeat a token.
        foreach (
            var body in new[]
            {
                "{\"value\":\"ek_secret\",\"expires_at\":\"soon\"}",
                "{\"value\":\"ek_secret\"",
            }
        )
        {
            capture.ResponseJson = body;
            var rejected = await Assert.ThrowsAsync<ApiException>(() =>
                new RealtimeModel(
                    OpenAITestSupport.Provider(capture),
                    "gpt-4o-realtime-preview"
                ).CreateClientSecretAsync(null, CancellationToken.None)
            );
            Assert.DoesNotContain("ek_secret", rejected.ToString(), StringComparison.Ordinal);
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reports the API error message and status code",
        Coverage = UpstreamCoverage.Covered,
        Commit = "b6942d31674ba5c16e0fbb8a64e31c8234bed979"
    )]
    public async Task Reports_the_API_error_message_and_status_code()
    {
        var capture = new OpenAICapture
        {
            Status = HttpStatusCode.Unauthorized,
            ResponseJson = "{\"error\":{\"message\":\"Invalid key\"}}",
        };

        var error = await Assert.ThrowsAnyAsync<ApiException>(() =>
            new RealtimeModel(
                OpenAITestSupport.Provider(capture),
                "gpt-4o-realtime-preview"
            ).CreateClientSecretAsync(null, CancellationToken.None)
        );

        Assert.Equal("Invalid key", error.Message);
        Assert.Equal(401, error.StatusCode);
    }
}
