// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using Vercel.AI.Provider;
using Vercel.AI.Ui;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.HttpChatTransport.ChatTransportTestHelpers;

namespace Vercel.AI.Tests.Upstream.HttpChatTransport;

public sealed class HttpChatTransportErrorResponseTests
{
    private const string Prefix =
        "packages/ai/src/ui/http-chat-transport.test.ts::HttpChatTransport > error response::";

    [Fact]
    [UpstreamTest(
        Prefix + "should throw APICallError when sending messages returns a non-OK response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_APICallError_when_sending_messages_returns_a_non_OK_response()
    {
        var transport = new MockHttpChatTransport(
            new HttpChatTransportInitOptions
            {
                Fetch = (_, _) =>
                    Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadGateway)),
            }
        );

        var error = await Assert.ThrowsAsync<ApiException>(() =>
            transport.SendMessagesAsync(SendOptions())
        );

        Assert.Equal("AI_APICallError", error.ErrorName);
        Assert.Equal("Failed to fetch the chat response.", error.Message);
        Assert.Equal("/api/chat", error.Url);
        Assert.Null(error.RequestBodyValues);
        Assert.Equal(502, error.StatusCode);
        Assert.Equal(string.Empty, error.ResponseBody);
        Assert.True(error.IsRetryable);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw EmptyResponseBodyError when sending messages returns no body",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_EmptyResponseBodyError_when_sending_messages_returns_no_body()
    {
        var transport = new MockHttpChatTransport(
            new HttpChatTransportInitOptions
            {
                Fetch = (_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)),
            }
        );

        var error = await Assert.ThrowsAsync<EmptyResponseBodyError>(() =>
            transport.SendMessagesAsync(SendOptions())
        );

        Assert.Equal("AI_EmptyResponseBodyError", error.ErrorName);
        Assert.Equal("The response body is empty.", error.Message);
    }
}
