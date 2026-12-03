// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;
using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.HttpChatTransport.ChatTransportTestHelpers;

namespace Vercel.AI.Tests.Upstream.HttpChatTransport;

public sealed class HttpChatTransportHeadersTests
{
    private const string Prefix =
        "packages/ai/src/ui/http-chat-transport.test.ts::HttpChatTransport > headers::";

    private static readonly Dictionary<string, string> JsonUtf8 = new()
    {
        ["Content-Type"] = "application/json; charset=utf-8",
    };

    [Fact]
    [UpstreamTest(
        Prefix + "should include headers in the request by default",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_headers_in_the_request_by_default()
    {
        var (calls, fetch) = Recording();
        var transport = new MockHttpChatTransport(
            new HttpChatTransportInitOptions
            {
                Api = "http://localhost/api/chat",
                Headers = Resolvable<IReadOnlyDictionary<string, string>>.From(
                    new Dictionary<string, string> { ["X-Test-Header"] = "test-value" }
                ),
                Fetch = fetch,
            }
        );

        await transport.SendMessagesAsync(SendOptions(HelloMessages()));

        Assert.Equal("test-value", calls[0].Init.Headers["x-test-header"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include headers in the request when a function is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_headers_in_the_request_when_a_function_is_provided()
    {
        var (calls, fetch) = Recording();
        var transport = new MockHttpChatTransport(
            new HttpChatTransportInitOptions
            {
                Api = "http://localhost/api/chat",
                Headers = Resolvable<IReadOnlyDictionary<string, string>>.From(
                    (Func<IReadOnlyDictionary<string, string>>)(
                        () => new Dictionary<string, string> { ["X-Test-Header"] = "test-value-fn" }
                    )
                ),
                Fetch = fetch,
            }
        );

        await transport.SendMessagesAsync(SendOptions(HelloMessages()));

        Assert.Equal("test-value-fn", calls[0].Init.Headers["x-test-header"]);
    }

    [Theory]
    [InlineData("constructor headers")]
    [InlineData("per-request headers")]
    [InlineData("prepared request headers")]
    [UpstreamTest(
        Prefix + "should use custom content type from $name once",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_custom_content_type_from_name_once(string name)
    {
        var (calls, fetch) = Recording();
        var options = new HttpChatTransportInitOptions
        {
            Api = "http://localhost/api/chat",
            Fetch = fetch,
        };
        IReadOnlyDictionary<string, string>? requestHeaders = null;
        if (name == "constructor headers")
        {
            options = new HttpChatTransportInitOptions
            {
                Api = "http://localhost/api/chat",
                Fetch = fetch,
                Headers = Resolvable<IReadOnlyDictionary<string, string>>.From(JsonUtf8),
            };
        }
        else if (name == "per-request headers")
        {
            requestHeaders = JsonUtf8;
        }
        else
        {
            options = new HttpChatTransportInitOptions
            {
                Api = "http://localhost/api/chat",
                Fetch = fetch,
                PrepareSendMessagesRequest = _ =>
                    Task.FromResult(
                        new PreparedSendMessagesRequest
                        {
                            Body = new System.Text.Json.Nodes.JsonObject(),
                            Headers = JsonUtf8,
                        }
                    ),
            };
        }

        await new MockHttpChatTransport(options).SendMessagesAsync(
            SendOptions(headers: requestHeaders)
        );

        Assert.Equal("application/json; charset=utf-8", calls[0].Init.Headers["content-type"]);
        Assert.Single(calls[0].Init.Headers, header => header.Key == "content-type");
    }
}
