// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.HttpChatTransport.ChatTransportTestHelpers;

namespace Vercel.AI.Tests.Upstream.HttpChatTransport;

public sealed class HttpChatTransportBodyTests
{
    private const string Prefix =
        "packages/ai/src/ui/http-chat-transport.test.ts::HttpChatTransport > body::";

    private const string ExpectedBody =
        "{\"id\":\"c123\",\"messageId\":\"m123\",\"messages\":[{\"id\":\"m123\",\"role\":\"user\",\"parts\":[{\"type\":\"text\",\"text\":\"Hello, world!\"}]}],\"someData\":true,\"trigger\":\"submit-message\"}";

    [Fact]
    [UpstreamTest(
        Prefix + "should include the body in the request by default",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_the_body_in_the_request_by_default()
    {
        var (calls, fetch) = Recording();
        var transport = new MockHttpChatTransport(
            new HttpChatTransportInitOptions
            {
                Api = "http://localhost/api/chat",
                Body = Resolvable<JsonObject>.From(new JsonObject { ["someData"] = true }),
                Fetch = fetch,
            }
        );

        await transport.SendMessagesAsync(SendOptions(HelloMessages()));

        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(ExpectedBody), JsonNode.Parse(calls[0].Init.Body!))
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include the body in the request when a function is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_the_body_in_the_request_when_a_function_is_provided()
    {
        var (calls, fetch) = Recording();
        var transport = new MockHttpChatTransport(
            new HttpChatTransportInitOptions
            {
                Api = "http://localhost/api/chat",
                Body = Resolvable<JsonObject>.From(
                    (Func<JsonObject>)(() => new JsonObject { ["someData"] = true })
                ),
                Fetch = fetch,
            }
        );

        await transport.SendMessagesAsync(SendOptions(HelloMessages()));

        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(ExpectedBody), JsonNode.Parse(calls[0].Init.Body!))
        );
    }
}
