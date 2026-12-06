// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using Vercel.AI.Provider;
using Vercel.AI.Ui;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.HttpChatTransport.ChatTransportTestHelpers;

namespace Vercel.AI.Tests.Upstream.HttpChatTransport;

public sealed class HttpChatTransportReconnectToStreamTests
{
    private const string Prefix =
        "packages/ai/src/ui/http-chat-transport.test.ts::HttpChatTransport > reconnectToStream::";

    private static HttpResponseMessage NoContent() => new(HttpStatusCode.NoContent);

    [Theory]
    [InlineData("a/b", "a%2Fb")]
    [InlineData("../other-route", "..%2Fother-route")]
    [InlineData("a?mode=other#fragment", "a%3Fmode%3Dother%23fragment")]
    [InlineData("a b/日本語", "a%20b%2F%E6%97%A5%E6%9C%AC%E8%AA%9E")]
    [InlineData("%2F", "%252F")]
    [InlineData("a\\b", "a%5Cb")]
    [UpstreamTest(
        Prefix + "encodes chat ID $chatId as one path segment",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Encodes_chat_ID_as_one_path_segment(string chatId, string encodedId)
    {
        var (calls, fetch) = Recording(NoContent);
        var transport = new MockHttpChatTransport(
            new HttpChatTransportInitOptions { Api = "/api/chat?mode=demo#section", Fetch = fetch }
        );

        await transport.ReconnectToStreamAsync(
            new ChatTransportReconnectToStreamOptions { ChatId = chatId }
        );

        Assert.Equal("/api/chat/" + encodedId + "/stream?mode=demo#section", calls[0].Url);
        Assert.Equal("GET", calls[0].Init.Method);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps a leading slash in a chat ID from changing the origin with an empty API",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Keeps_a_leading_slash_in_a_chat_ID_from_changing_the_origin_with_an_empty_API()
    {
        var (calls, fetch) = Recording(NoContent);
        var transport = new MockHttpChatTransport(
            new HttpChatTransportInitOptions { Api = "", Fetch = fetch }
        );

        await transport.ReconnectToStreamAsync(
            new ChatTransportReconnectToStreamOptions { ChatId = "/other.example/chat" }
        );

        Assert.Equal("/%2Fother.example%2Fchat/stream", calls[0].Url);
    }

    [Theory]
    [InlineData(".")]
    [InlineData("..")]
    [UpstreamTest(
        Prefix + "rejects the dot-segment chat ID %s before fetching",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_the_dot_segment_chat_ID_before_fetching(string chatId)
    {
        var (calls, fetch) = Recording();
        var transport = new MockHttpChatTransport(
            new HttpChatTransportInitOptions { Fetch = fetch }
        );

        await Assert.ThrowsAsync<InvalidArgumentError>(() =>
            transport.ReconnectToStreamAsync(
                new ChatTransportReconnectToStreamOptions { ChatId = chatId }
            )
        );
        Assert.Empty(calls);
    }

    [Theory]
    [InlineData("a/b?c#d")]
    [InlineData("..")]
    [UpstreamTest(
        Prefix + "preserves a prepared reconnect URL and passes the original ID %s to the callback",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_a_prepared_reconnect_URL_and_passes_the_original_ID_to_the_callback(
        string chatId
    )
    {
        var (calls, fetch) = Recording(NoContent);
        var api = "/custom-stream?token=a%2Fb";
        var preparedIds = new List<string>();
        var transport = new MockHttpChatTransport(
            new HttpChatTransportInitOptions
            {
                Fetch = fetch,
                PrepareReconnectToStreamRequest = options =>
                {
                    preparedIds.Add(options.Id);
                    return Task.FromResult(new PreparedReconnectToStreamRequest { Api = api });
                },
            }
        );

        await transport.ReconnectToStreamAsync(
            new ChatTransportReconnectToStreamOptions { ChatId = chatId }
        );

        Assert.Equal([chatId], preparedIds);
        Assert.Equal(api, calls[0].Url);
    }

    [Theory]
    [InlineData("/api/chat?mode=demo", "/api/chat/c123/stream?mode=demo")]
    [InlineData(
        "https://example.com/api/chat?mode=demo&locale=en",
        "https://example.com/api/chat/c123/stream?mode=demo&locale=en"
    )]
    [InlineData("/api/chat?mode=a%2Fb", "/api/chat/c123/stream?mode=a%2Fb")]
    [InlineData("/api/chat?mode=demo#section", "/api/chat/c123/stream?mode=demo#section")]
    [InlineData("/api/chat#section", "/api/chat/c123/stream#section")]
    [InlineData("/api/chat/", "/api/chat/c123/stream")]
    [InlineData("/api/chat/?mode=demo#section", "/api/chat/c123/stream?mode=demo#section")]
    [UpstreamTest(
        Prefix + "should append the reconnect path to $api without duplicate slashes",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_append_the_reconnect_path_to_api_without_duplicate_slashes(
        string api,
        string expectedApi
    )
    {
        var (calls, fetch) = Recording(NoContent);
        var transport = new MockHttpChatTransport(
            new HttpChatTransportInitOptions { Api = api, Fetch = fetch }
        );

        await transport.ReconnectToStreamAsync(
            new ChatTransportReconnectToStreamOptions { ChatId = "c123" }
        );

        Assert.Equal(expectedApi, calls[0].Url);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass the abort signal to fetch",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_the_abort_signal_to_fetch()
    {
        var abortController = new AbortController();
        var (calls, fetch) = Recording(NoContent);
        var transport = new MockHttpChatTransport(
            new HttpChatTransportInitOptions { Api = "http://localhost/api/chat", Fetch = fetch }
        );

        await transport.ReconnectToStreamAsync(
            new ChatTransportReconnectToStreamOptions
            {
                ChatId = "c123",
                AbortSignal = abortController.Signal,
            }
        );

        Assert.Same(abortController.Signal, calls[0].Init.Signal);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw APICallError for a non-OK response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_APICallError_for_a_non_OK_response()
    {
        var transport = new MockHttpChatTransport(
            new HttpChatTransportInitOptions
            {
                Fetch = (_, _) =>
                    Task.FromResult(
                        new HttpResponseMessage(HttpStatusCode.Conflict)
                        {
                            Content = new StringContent("Reconnect failed"),
                        }
                    ),
            }
        );

        var error = await Assert.ThrowsAsync<ApiException>(() =>
            transport.ReconnectToStreamAsync(
                new ChatTransportReconnectToStreamOptions
                {
                    ChatId = "c123",
                    AbortSignal = new AbortController().Signal,
                }
            )
        );

        Assert.Equal("AI_APICallError", error.ErrorName);
        Assert.Equal("Reconnect failed", error.Message);
        Assert.Equal("/api/chat/c123/stream", error.Url);
        Assert.Null(error.RequestBodyValues);
        Assert.Equal(409, error.StatusCode);
        Assert.Equal("Reconnect failed", error.ResponseBody);
        Assert.True(error.IsRetryable);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw EmptyResponseBodyError when reconnecting returns no body",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_EmptyResponseBodyError_when_reconnecting_returns_no_body()
    {
        var transport = new MockHttpChatTransport(
            new HttpChatTransportInitOptions
            {
                Fetch = (_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)),
            }
        );

        var error = await Assert.ThrowsAsync<EmptyResponseBodyError>(() =>
            transport.ReconnectToStreamAsync(
                new ChatTransportReconnectToStreamOptions
                {
                    ChatId = "c123",
                    AbortSignal = new AbortController().Signal,
                }
            )
        );

        Assert.Equal("AI_EmptyResponseBodyError", error.ErrorName);
        Assert.Equal("The response body is empty.", error.Message);
    }
}
