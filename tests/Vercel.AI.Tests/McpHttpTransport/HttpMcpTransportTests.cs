// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Vercel.AI.Mcp;
using Vercel.AI.Tests.Upstream.Mcp.McpSseTransport;
using Vercel.AI.Tests.Upstream.Mcp.Oauth;

namespace Vercel.AI.Tests.McpHttpTransport;

public sealed class HttpMcpTransportTests
{
    private const string Prefix =
        "packages/mcp/src/tool/mcp-http-transport.test.ts::HttpMCPTransport::";

    [Fact]
    [UpstreamTest(
        Prefix
            + "should expose HTTP status and JSON-RPC error details on a JSON-RPC error from POST",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d55f3cfc456d1b7bc7db3a4b70fbf602ddc8647d",
        Note = "The cause is the JSON-RPC error object wrapped in an exception, because .NET causes are exceptions."
    )]
    public async Task Should_expose_HTTP_status_and_JSON_RPC_error_details_on_a_JSON_RPC_error_from_POST()
    {
        var body =
            "{\"jsonrpc\":\"2.0\",\"id\":1,\"error\":{\"code\":-32000,\"message\":\"Unauthorized: token expired\",\"data\":{\"reason\":\"expired\"}}}";
        using var transport = new HttpMcpTransport(
            new HttpClient(new ScriptedHandler(HttpStatusCode.Unauthorized, body)),
            new Uri("http://localhost:4000/mcp")
        );
        var messages = new List<JsonElement>();
        var errors = new List<Exception>();
        transport.OnMessage = messages.Add;
        transport.OnError = errors.Add;

        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            SendAsync(transport, RequestJson("tools/list"))
        );

        Assert.Equal("Unauthorized: token expired", error.Message);
        Assert.Equal(-32000, error.Code);
        Assert.Equal("{\"reason\":\"expired\"}", error.Data!.Value.GetRawText());
        Assert.Equal(401, error.StatusCode);
        Assert.Equal("http://localhost:4000/mcp", error.Url);
        Assert.Equal(body, error.ResponseBody);
        var cause = Assert.IsType<JsonRpcErrorCause>(error.InnerException);
        Assert.Equal(
            "{\"code\":-32000,\"message\":\"Unauthorized: token expired\",\"data\":{\"reason\":\"expired\"}}",
            cause.Error.GetRawText()
        );
        Assert.Empty(messages);
        Assert.DoesNotContain(error, errors);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should explain legacy discovery incompatibility from an HTTP 400 without falling back",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d55f3cfc456d1b7bc7db3a4b70fbf602ddc8647d"
    )]
    public async Task Should_explain_legacy_discovery_incompatibility_from_an_HTTP_400_without_falling_back()
    {
        var methods = new List<string>();
        var data =
            "{\"requested\":\""
            + Vercel.AI.Mcp.McpClient.LatestProtocolVersion
            + "\",\"supported\":[\"2025-06-18\"]}";
        var handler = new RecordingHandler(methods, HttpStatusCode.BadRequest, data);

        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            Vercel.AI.Mcp.McpClient.ConnectAsync(
                new HttpMcpTransport(new HttpClient(handler), new Uri("http://localhost:4000/mcp"))
            )
        );

        Assert.Contains("ProtocolVersionDiscovery to false", error.Message);
        Assert.Equal(-32022, error.Code);
        Assert.Equal(data, error.Data!.Value.GetRawText());
        Assert.Equal(400, error.StatusCode);
        Assert.Equal("http://localhost:4000/mcp", error.Url);
        Assert.IsType<MCPClientError>(error.InnerException);
        Assert.Equal(["server/discover"], methods);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should wait for a slow protocol discovery response instead of falling back to initialize",
        Coverage = UpstreamCoverage.Covered,
        Commit = "fac1d6a5882903594278edef0d58859d25c80ae8"
    )]
    public async Task Should_wait_for_a_slow_protocol_discovery_response_instead_of_falling_back_to_initialize()
    {
        var methods = new List<string>();
        var handler = new DelegateHandler(
            async (message, _) =>
            {
                var method = message.RootElement.GetProperty("method").GetString()!;
                methods.Add(method);
                var id = message.RootElement.GetProperty("id").GetRawText();
                if (method != "server/discover")
                {
                    return Json(
                        "{\"jsonrpc\":\"2.0\",\"id\":"
                            + id
                            + ",\"error\":{\"code\":-32022,\"message\":\"Unsupported protocol version: "
                            + Vercel.AI.Mcp.McpClient.LatestLegacyProtocolVersion
                            + "\"}}"
                    );
                }

                await Task.Delay(2000).ConfigureAwait(false);
                return Json(
                    "{\"jsonrpc\":\"2.0\",\"id\":"
                        + id
                        + ",\"result\":{\"resultType\":\"complete\",\"supportedVersions\":[\""
                        + Vercel.AI.Mcp.McpClient.LatestProtocolVersion
                        + "\"],\"capabilities\":{\"tools\":{}}}}"
                );
            }
        );

        await Vercel.AI.Mcp.McpClient.CreateAsync(
            new HttpMcpTransport(new HttpClient(handler), new Uri("http://localhost:4000/mcp"))
        );

        Assert.Equal(["server/discover"], methods);
    }

    // No upstream wire-level it covers the client-to-transport header wiring (mcp-http-headers.test.ts covers the
    // McpToolHeaders helpers, ported in McpProtocolTests); this checks the wiring end to end.
    [Fact]
    public async Task Sends_McpParamHeaders_ForModernToolsCall_AndDropsInvalidTools()
    {
        var handler = new ToolParameterHeaderHandler();
        var errors = new List<Exception>();
        var client = await Vercel.AI.Mcp.McpClient.CreateAsync(
            new HttpMcpTransport(new HttpClient(handler), new Uri("http://localhost:4000/mcp")),
            new McpClientOptions { OnUncaughtError = errors.Add }
        );

        var tools = await client.ListToolsAsync();
        var tool = Assert.Single(tools);
        Assert.Equal("get-region", tool.Name);
        Assert.Contains(errors, error => error.Message.Contains("Ignoring MCP tool \"bad-count\""));

        using var arguments = JsonDocument.Parse("{\"region\":\"west\"}");
        await client.CallToolAsync("get-region", arguments.RootElement);

        var call = handler.Calls.Last(candidate => candidate.Method == "tools/call");
        Assert.Equal("west", call.Headers["Mcp-Param-Region"]);

        using var badArguments = JsonDocument.Parse("{\"region\":42}");
        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.CallToolAsync("get-region", badArguments.RootElement)
        );
        Assert.Contains("Failed to create MCP headers for tool \"get-region\"", error.Message);
    }

    private sealed class ToolParameterHeaderHandler : HttpMessageHandler
    {
        public List<(string Method, Dictionary<string, string> Headers)> Calls { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            var body = await request.Content!.ReadAsStringAsync(cancellationToken);
            using var document = JsonDocument.Parse(body);
            var method = document.RootElement.GetProperty("method").GetString()!;
            var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var header in request.Headers)
            {
                headers[header.Key] = string.Join(", ", header.Value);
            }

            Calls.Add((method, headers));
            if (!document.RootElement.TryGetProperty("id", out var id))
            {
                return new HttpResponseMessage(HttpStatusCode.Accepted);
            }

            var result = method switch
            {
                "server/discover" => "{\"resultType\":\"complete\",\"supportedVersions\":[\""
                    + Vercel.AI.Mcp.McpClient.LatestProtocolVersion
                    + "\"],\"capabilities\":{\"tools\":{}}}",
                "tools/list" => "{\"resultType\":\"complete\",\"tools\":["
                    + "{\"name\":\"get-region\",\"inputSchema\":{\"type\":\"object\",\"properties\":{\"region\":{\"type\":\"string\",\"x-mcp-header\":\"Region\"}}}},"
                    + "{\"name\":\"bad-count\",\"inputSchema\":{\"type\":\"object\",\"properties\":{\"count\":{\"type\":\"number\",\"x-mcp-header\":\"Count\"}}}}"
                    + "]}",
                "tools/call" =>
                    "{\"resultType\":\"complete\",\"content\":[{\"type\":\"text\",\"text\":\"ok\"}]}",
                _ => "{\"resultType\":\"complete\"}",
            };
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    "{\"jsonrpc\":\"2.0\",\"id\":"
                        + id.GetRawText()
                        + ",\"result\":"
                        + result
                        + "}",
                    Encoding.UTF8,
                    "application/json"
                ),
            };
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should reject with a network error from protocol discovery without falling back to initialize",
        Coverage = UpstreamCoverage.Covered,
        Commit = "fac1d6a5882903594278edef0d58859d25c80ae8"
    )]
    public async Task Should_reject_with_a_network_error_from_protocol_discovery_without_falling_back_to_initialize()
    {
        var methods = new List<string>();
        var networkError = new HttpRequestException("fetch failed");
        var handler = new DelegateHandler(
            async (message, _) =>
            {
                methods.Add(message.RootElement.GetProperty("method").GetString()!);
                await Task.Yield();
                throw networkError;
            }
        );

        var error = await Assert.ThrowsAsync<HttpRequestException>(() =>
            Vercel.AI.Mcp.McpClient.ConnectAsync(
                new HttpMcpTransport(new HttpClient(handler), new Uri("http://localhost:4000/mcp"))
            )
        );

        Assert.Same(networkError, error);
        Assert.Equal(["server/discover"], methods);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-http-transport.test.ts::HttpMCPTransport > protocol version downgrade::should use LATEST_LEGACY_PROTOCOL_VERSION by default",
        Coverage = UpstreamCoverage.Covered,
        Commit = "fac1d6a5882903594278edef0d58859d25c80ae8"
    )]
    public async Task Should_use_LATEST_LEGACY_PROTOCOL_VERSION_by_default()
    {
        var headers = new List<string?>();
        var handler = new RecordingHeaderHandler(headers);
        var transport = new HttpMcpTransport(
            new HttpClient(handler),
            new Uri("http://localhost:4000/mcp")
        );
        using var parameters = JsonDocument.Parse("{}");

        await transport.CallAsync("initialize", parameters.RootElement, CancellationToken.None);

        Assert.Equal([Vercel.AI.Mcp.McpClient.LatestLegacyProtocolVersion], headers);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-http-transport.test.ts::HttpMCPTransport > protocol version downgrade::should use negotiated protocolVersion in headers after it is set",
        Coverage = UpstreamCoverage.Covered,
        Commit = "fac1d6a5882903594278edef0d58859d25c80ae8"
    )]
    public async Task Should_use_negotiated_protocolVersion_in_headers_after_it_is_set()
    {
        var headers = new List<string?>();
        var transport = new HttpMcpTransport(
            new HttpClient(new RecordingHeaderHandler(headers)),
            new Uri("http://localhost:4000/mcp")
        )
        {
            ProtocolVersion = "2025-06-18",
        };
        using var parameters = JsonDocument.Parse("{}");

        await transport.CallAsync("tools/list", parameters.RootElement, CancellationToken.None);

        Assert.Equal(["2025-06-18"], headers);
    }

    private static HttpMcpTransport Legacy(
        HttpTestServer server,
        IReadOnlyDictionary<string, string>? headers = null,
        string? initialSessionId = null,
        string? initialProtocolVersion = null,
        Action<string?>? onSessionIdChange = null,
        Action<string>? onSessionExpired = null,
        bool terminateSessionOnClose = true,
        McpRedirectMode redirect = McpRedirectMode.Error
    ) =>
        new(
            new HttpClient(server),
            new Uri(HttpTestServer.Url),
            headers: headers,
            redirect: redirect,
            initialSessionId: initialSessionId,
            initialProtocolVersion: initialProtocolVersion
                ?? Vercel.AI.Mcp.McpClient.LatestLegacyProtocolVersion,
            onSessionIdChange: onSessionIdChange,
            onSessionExpired: onSessionExpired,
            terminateSessionOnClose: terminateSessionOnClose
        );

    private static async Task SendAsync(HttpMcpTransport transport, string json)
    {
        using var document = JsonDocument.Parse(json);
        await transport.SendAsync(document.RootElement);
    }

    private static string RequestJson(string method, string id = "1", string parameters = "{}") =>
        "{\"jsonrpc\":\"2.0\",\"method\":\""
        + method
        + "\",\"id\":"
        + id
        + ",\"params\":"
        + parameters
        + "}";

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        for (var attempt = 0; attempt < 500 && !condition(); attempt++)
        {
            await Task.Delay(10);
        }

        Assert.True(condition());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should (re)open inbound SSE after 202 Accepted",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reopen_inbound_SSE_after_202_Accepted()
    {
        var controller = new TestResponseController();
        var server = new HttpTestServer();
        server.Respond(callNumber =>
            callNumber switch
            {
                0 => HttpTestServer.Error(HttpStatusCode.MethodNotAllowed, string.Empty),
                1 => HttpTestServer.Empty(HttpStatusCode.Accepted),
                2 => HttpTestServer.Controlled(controller),
                _ => HttpTestServer.Empty(HttpStatusCode.OK),
            }
        );
        using var transport = Legacy(server);

        await transport.StartAsync();
        await SendAsync(transport, RequestJson("initialize"));

        await server.WaitForCallAsync(2);
        Assert.Equal("GET", server.Calls[2].Method);
        Assert.Equal("text/event-stream", server.Calls[2].Headers["accept"]);
        controller.Close();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should DELETE to terminate session on close when session exists",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_DELETE_to_terminate_session_on_close_when_session_exists()
    {
        var server = new HttpTestServer();
        server.Respond(callNumber =>
            callNumber switch
            {
                0 => HttpTestServer.Error(HttpStatusCode.MethodNotAllowed, string.Empty),
                1 => HttpTestServer.Json(
                    "{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"ok\":true}}",
                    ("mcp-session-id", "xyz-session")
                ),
                _ => HttpTestServer.Empty(HttpStatusCode.OK),
            }
        );
        using var transport = Legacy(server);

        await transport.StartAsync();
        await SendAsync(transport, RequestJson("initialize"));
        await transport.CloseAsync();

        Assert.Equal("DELETE", server.Calls[2].Method);
        Assert.Equal("xyz-session", server.Calls[2].Headers["mcp-session-id"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not DELETE to terminate session on close when disabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_DELETE_to_terminate_session_on_close_when_disabled()
    {
        var server = new HttpTestServer();
        server.Respond(callNumber =>
            callNumber switch
            {
                0 => HttpTestServer.Error(HttpStatusCode.MethodNotAllowed, string.Empty),
                1 => HttpTestServer.Json(
                    "{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"ok\":true}}",
                    ("mcp-session-id", "xyz-session")
                ),
                _ => HttpTestServer.Empty(HttpStatusCode.OK),
            }
        );
        using var transport = Legacy(server, terminateSessionOnClose: false);

        await transport.StartAsync();
        await SendAsync(transport, RequestJson("initialize"));
        await transport.CloseAsync();

        Assert.Equal(2, server.Calls.Count);
        Assert.Equal("GET", server.Calls[0].Method);
        Assert.Equal("POST", server.Calls[1].Method);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send initial session id on resumed HTTP requests",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_initial_session_id_on_resumed_HTTP_requests()
    {
        const string initialSessionId = "saved-session";
        const string initialProtocolVersion = "2025-06-18";
        var server = new HttpTestServer();
        server.Respond(callNumber =>
            callNumber switch
            {
                0 => HttpTestServer.Error(HttpStatusCode.MethodNotAllowed, string.Empty),
                1 => HttpTestServer.Json("{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"ok\":true}}"),
                2 => HttpTestServer.Json("{\"jsonrpc\":\"2.0\",\"id\":2,\"result\":{\"ok\":true}}"),
                _ => HttpTestServer.Empty(HttpStatusCode.OK),
            }
        );
        using var transport = Legacy(
            server,
            initialSessionId: initialSessionId,
            initialProtocolVersion: initialProtocolVersion
        );

        await transport.StartAsync();
        await SendAsync(transport, RequestJson("initialize", "1"));
        await SendAsync(transport, RequestJson("tools/list", "2"));

        Assert.Equal("GET", server.Calls[0].Method);
        Assert.Equal(initialSessionId, server.Calls[0].Headers["mcp-session-id"]);
        Assert.Equal(initialProtocolVersion, server.Calls[0].Headers["mcp-protocol-version"]);

        Assert.Equal("POST", server.Calls[1].Method);
        Assert.False(server.Calls[1].Headers.ContainsKey("mcp-session-id"));
        Assert.Equal(initialProtocolVersion, server.Calls[1].Headers["mcp-protocol-version"]);

        Assert.Equal("POST", server.Calls[2].Method);
        Assert.Equal(initialSessionId, server.Calls[2].Headers["mcp-session-id"]);
        Assert.Equal(initialProtocolVersion, server.Calls[2].Headers["mcp-protocol-version"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should notify when the server changes the session id",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_notify_when_the_server_changes_the_session_id()
    {
        var changes = new List<string?>();
        var server = new HttpTestServer();
        server.Respond(callNumber =>
            callNumber == 0
                ? HttpTestServer.Error(HttpStatusCode.MethodNotAllowed, string.Empty)
                : HttpTestServer.Json(
                    "{\"jsonrpc\":\"2.0\",\"id\":" + callNumber + ",\"result\":{\"ok\":true}}",
                    ("mcp-session-id", "new-session")
                )
        );
        using var transport = Legacy(server, onSessionIdChange: changes.Add);

        await transport.StartAsync();
        await SendAsync(transport, RequestJson("initialize", "1"));
        await SendAsync(transport, RequestJson("tools/list", "2"));

        Assert.Equal(["new-session"], changes);
        Assert.Equal("new-session", server.Calls[2].Headers["mcp-session-id"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should notify and clear the session id when POST returns 404",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_notify_and_clear_the_session_id_when_POST_returns_404()
    {
        var changes = new List<string?>();
        var expired = new List<string>();
        var server = new HttpTestServer();
        server.Respond(callNumber =>
            callNumber switch
            {
                0 => HttpTestServer.Error(HttpStatusCode.MethodNotAllowed, string.Empty),
                1 => HttpTestServer.Error(HttpStatusCode.NotFound, "Not Found"),
                2 => HttpTestServer.Json("{\"jsonrpc\":\"2.0\",\"id\":2,\"result\":{\"ok\":true}}"),
                _ => HttpTestServer.Empty(HttpStatusCode.OK),
            }
        );
        using var transport = Legacy(
            server,
            initialSessionId: "expired-session",
            onSessionIdChange: changes.Add,
            onSessionExpired: expired.Add
        );

        await transport.StartAsync();
        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            SendAsync(transport, RequestJson("tools/list", "1"))
        );
        Assert.Contains("The MCP session expired", error.Message);

        Assert.Equal(["expired-session"], expired);
        Assert.Equal([null], changes);

        await SendAsync(transport, RequestJson("tools/list", "2"));

        Assert.False(server.Calls[2].Headers.ContainsKey("mcp-session-id"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should notify and clear the session id when inbound SSE returns 404",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_notify_and_clear_the_session_id_when_inbound_SSE_returns_404()
    {
        var changes = new List<string?>();
        var expired = new List<string>();
        var server = new HttpTestServer();
        server.Respond(_ => HttpTestServer.Error(HttpStatusCode.NotFound, "Not Found"));
        using var transport = Legacy(
            server,
            initialSessionId: "expired-session",
            onSessionIdChange: changes.Add,
            onSessionExpired: expired.Add
        );

        await transport.StartAsync();
        await WaitUntilAsync(() => expired.Contains("expired-session"));

        Assert.Equal("GET", server.Calls[0].Method);
        Assert.Equal("expired-session", server.Calls[0].Headers["mcp-session-id"]);
        Assert.Contains(null, changes);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should report HTTP errors from POST",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_report_HTTP_errors_from_POST()
    {
        var controller = new TestResponseController();
        var server = new HttpTestServer();
        server.Respond(callNumber =>
            callNumber == 0
                ? HttpTestServer.Controlled(controller)
                : HttpTestServer.Error(HttpStatusCode.InternalServerError, "Internal Server Error")
        );
        using var transport = Legacy(server);
        Exception? reported = null;
        transport.OnError = error => reported = error;

        await transport.StartAsync();
        await server.WaitForCallAsync(0);

        var thrown = await Assert.ThrowsAsync<MCPClientError>(() =>
            SendAsync(transport, RequestJson("test", "3"))
        );
        Assert.Contains("POSTing to endpoint", thrown.Message);

        var error = Assert.IsType<MCPClientError>(reported);
        Assert.Contains("POSTing to endpoint", error.Message);
        Assert.Equal(500, error.StatusCode);
        Assert.Equal("http://localhost:4000/mcp", error.Url);
        Assert.Equal("Internal Server Error", error.ResponseBody);
        controller.Close();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose HTTP status, URL, and response body on 404 from POST",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_HTTP_status_URL_and_response_body_on_404_from_POST()
    {
        var server = new HttpTestServer();
        server.Respond(_ => HttpTestServer.Error(HttpStatusCode.NotFound, "Not Found"));
        using var transport = Legacy(server);

        await transport.StartAsync();
        Exception? captured = null;
        transport.OnError = error => captured = error;

        var thrown = await Assert.ThrowsAsync<MCPClientError>(() =>
            SendAsync(transport, RequestJson("initialize"))
        );
        Assert.Contains("POSTing to endpoint", thrown.Message);

        var error = Assert.IsType<MCPClientError>(captured);
        Assert.Equal(404, error.StatusCode);
        Assert.Equal("http://localhost:4000/mcp", error.Url);
        Assert.Equal("Not Found", error.ResponseBody);
        Assert.Contains("does not support HTTP transport", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose HTTP status and URL on GET SSE failure",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_HTTP_status_and_URL_on_GET_SSE_failure()
    {
        var server = new HttpTestServer();
        server.Respond(_ =>
            HttpTestServer.Error(HttpStatusCode.ServiceUnavailable, "Service Unavailable")
        );
        using var transport = Legacy(server);
        Exception? captured = null;
        transport.OnError = error => captured = error;

        await transport.StartAsync();
        await WaitUntilAsync(() => captured != null);

        var error = Assert.IsType<MCPClientError>(captured);
        Assert.Equal(503, error.StatusCode);
        Assert.Equal("http://localhost:4000/mcp", error.Url);
        Assert.Contains("GET SSE failed", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle inbound SSE messages without explicit event field",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_inbound_SSE_messages_without_explicit_event_field()
    {
        var controller = new TestResponseController();
        var server = new HttpTestServer();
        server.Respond(_ => HttpTestServer.Controlled(controller));
        using var transport = Legacy(server);
        var received = new TaskCompletionSource<string>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        transport.OnMessage = message => received.TrySetResult(message.GetRawText());

        await transport.StartAsync();
        await server.WaitForCallAsync(0);
        Assert.Equal("GET", server.Calls[0].Method);

        const string message = "{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"ok\":true}}";
        controller.Write("data: " + message + "\n\n");

        Assert.Equal(message, await received.Task.WaitAsync(TimeSpan.FromSeconds(5)));
        controller.Close();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle invalid JSON-RPC messages from inbound SSE",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_invalid_JSON_RPC_messages_from_inbound_SSE()
    {
        var controller = new TestResponseController();
        var server = new HttpTestServer();
        server.Respond(_ => HttpTestServer.Controlled(controller));
        using var transport = Legacy(server);
        var received = new TaskCompletionSource<Exception>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        transport.OnError = error => received.TrySetResult(error);

        await transport.StartAsync();

        controller.Write("event: message\ndata: {\"foo\":\"bar\"}\n\n");

        var error = await received.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.IsType<MCPClientError>(error);
        Assert.Contains("Failed to parse message", error.Message);
        controller.Close();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle non-JSON-RPC response for notifications",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_non_JSON_RPC_response_for_notifications()
    {
        var server = new HttpTestServer();
        server.Respond(callNumber =>
            callNumber switch
            {
                0 => HttpTestServer.Error(HttpStatusCode.MethodNotAllowed, string.Empty),
                1 => HttpTestServer.Json("{\"ok\":true}"),
                _ => HttpTestServer.Empty(HttpStatusCode.OK),
            }
        );
        using var transport = Legacy(server);

        await transport.StartAsync();

        // Should not throw even though the server returned a non-JSON-RPC response.
        await SendAsync(
            transport,
            "{\"jsonrpc\":\"2.0\",\"method\":\"notifications/initialized\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send custom headers with all requests",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_custom_headers_with_all_requests()
    {
        var customHeaders = new Dictionary<string, string>
        {
            ["authorization"] = "Bearer test-token",
            ["x-custom-header"] = "test-value",
        };
        var server = new HttpTestServer();
        server.Respond(callNumber =>
            callNumber switch
            {
                0 => HttpTestServer.Error(HttpStatusCode.MethodNotAllowed, string.Empty),
                1 => HttpTestServer.Json("{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"ok\":true}}"),
                _ => HttpTestServer.Empty(HttpStatusCode.OK),
            }
        );
        using var transport = Legacy(server, headers: customHeaders);

        await transport.StartAsync();
        await SendAsync(
            transport,
            "{\"jsonrpc\":\"2.0\",\"method\":\"test\",\"params\":{\"foo\":\"bar\"},\"id\":\"1\"}"
        );

        static Dictionary<string, string> WithoutUserAgent(RecordedCall call) =>
            call
                .Headers.Where(header => header.Key.ToLowerInvariant() != "user-agent")
                .ToDictionary(header => header.Key.ToLowerInvariant(), header => header.Value);

        Assert.Equal(
            new Dictionary<string, string>
            {
                ["mcp-protocol-version"] = Vercel.AI.Mcp.McpClient.LatestLegacyProtocolVersion,
                ["accept"] = "text/event-stream",
                ["authorization"] = "Bearer test-token",
                ["x-custom-header"] = "test-value",
            },
            WithoutUserAgent(server.Calls[0])
        );
        Assert.Contains("ai-sdk/", server.Calls[0].Headers["user-agent"]);

        Assert.Equal(
            new Dictionary<string, string>
            {
                ["content-type"] = "application/json",
                ["mcp-protocol-version"] = Vercel.AI.Mcp.McpClient.LatestLegacyProtocolVersion,
                ["accept"] = "application/json, text/event-stream",
                ["authorization"] = "Bearer test-token",
                ["x-custom-header"] = "test-value",
            },
            WithoutUserAgent(server.Calls[1])
        );
        Assert.Contains("ai-sdk/", server.Calls[1].Headers["user-agent"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send Mcp-Name on events requests that carry a name",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_Mcp_Name_on_events_requests_that_carry_a_name()
    {
        var mcpNames = new Dictionary<string, string?>();
        var server = new HttpTestServer();
        server.Response = async (_, request, _) =>
        {
            using var message = JsonDocument.Parse(await request.Content!.ReadAsStringAsync());
            mcpNames[message.RootElement.GetProperty("method").GetString()!] =
                request.Headers.TryGetValues("mcp-name", out var values) ? values.Single() : null;
            return HttpTestServer.Json(
                "{\"jsonrpc\":\"2.0\",\"id\":"
                    + message.RootElement.GetProperty("id").GetRawText()
                    + ",\"result\":{}}"
            );
        };
        using var transport = Legacy(
            server,
            initialProtocolVersion: Vercel.AI.Mcp.McpClient.LatestProtocolVersion
        );
        await transport.StartAsync();

        var id = 0;
        foreach (var method in new[] { "events/list", "events/subscribe", "events/unsubscribe" })
        {
            await SendAsync(
                transport,
                RequestJson(
                    method,
                    (id++).ToString(),
                    method == "events/list" ? "{}" : "{\"name\":\"incident.created\"}"
                )
            );
        }

        Assert.Equal(
            new Dictionary<string, string?>
            {
                ["events/list"] = null,
                ["events/subscribe"] = "incident.created",
                ["events/unsubscribe"] = "incident.created",
            },
            mcpNames
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle rejected inbound SSE cancel after stream errors",
        Coverage = UpstreamCoverage.Partial,
        Note = "A .NET stream read has no separate cancel promise, so the second report of the stream error after close() is not checked. The stream error is reported once and close() does not throw."
    )]
    public async Task Should_report_an_inbound_SSE_stream_error_and_close_cleanly()
    {
        var streamError = new IOException("terminated");
        var server = new HttpTestServer();
        server.Respond(_ =>
        {
            var content = new StreamContent(new FailingStream(streamError));
            content.Headers.ContentType = new MediaTypeHeaderValue("text/event-stream");
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = content };
        });
        using var transport = Legacy(server);
        var errors = new List<Exception>();
        transport.OnError = error =>
        {
            lock (errors)
            {
                errors.Add(error);
            }
        };

        await transport.StartAsync();
        await WaitUntilAsync(() =>
        {
            lock (errors)
            {
                return errors.Contains(streamError);
            }
        });

        await transport.CloseAsync();
    }

    private sealed class FailingStream(Exception error) : Stream
    {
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

        public override int Read(byte[] buffer, int offset, int count) => throw error;

        public override Task<int> ReadAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken
        ) => throw error;

        public override ValueTask<int> ReadAsync(
            Memory<byte> buffer,
            CancellationToken cancellationToken = default
        ) => throw error;

        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should POST JSON and receive JSON response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_POST_JSON_and_receive_JSON_response()
    {
        var server = new HttpTestServer();
        server.Respond(callNumber =>
            callNumber == 0
                ? HttpTestServer.Error(HttpStatusCode.MethodNotAllowed, string.Empty)
                : HttpTestServer.Json(
                    "{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"ok\":true}}",
                    ("mcp-session-id", "abc123")
                )
        );
        using var transport = Legacy(server);
        var received = new TaskCompletionSource<string>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        transport.OnMessage = message => received.TrySetResult(message.GetRawText());

        await transport.StartAsync();
        await SendAsync(transport, RequestJson("initialize"));

        Assert.Equal(
            "{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"ok\":true}}",
            await received.Task.WaitAsync(TimeSpan.FromSeconds(5))
        );

        Assert.Equal("POST", server.Calls[1].Method);
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["mcp-protocol-version"] = Vercel.AI.Mcp.McpClient.LatestLegacyProtocolVersion,
                ["accept"] = "application/json, text/event-stream",
                ["content-type"] = "application/json",
            },
            server
                .Calls[1]
                .Headers.Where(header => header.Key.ToLowerInvariant() != "user-agent")
                .ToDictionary(header => header.Key.ToLowerInvariant(), header => header.Value)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should initialize MCP client from SSE response without explicit event field",
        Coverage = UpstreamCoverage.Covered,
        Note = "The request id is 1, not 0: the port numbers requests from 1."
    )]
    public async Task Should_initialize_MCP_client_from_SSE_response_without_explicit_event_field()
    {
        var controller = new TestResponseController();
        var server = new HttpTestServer();
        server.Respond(callNumber =>
            callNumber switch
            {
                0 => HttpTestServer.Error(HttpStatusCode.MethodNotAllowed, string.Empty),
                1 => HttpTestServer.Controlled(controller),
                2 => HttpTestServer.Empty(HttpStatusCode.Accepted),
                _ => HttpTestServer.Empty(HttpStatusCode.OK),
            }
        );
        using var transport = Legacy(server);

        var clientTask = Vercel.AI.Mcp.McpClient.CreateAsync(
            transport,
            new McpClientOptions { ProtocolVersionDiscovery = false }
        );
        await server.WaitForCallAsync(1);
        Assert.Equal("POST", server.Calls[1].Method);

        controller.Write(
            "data: {\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"protocolVersion\":\""
                + Vercel.AI.Mcp.McpClient.LatestLegacyProtocolVersion
                + "\",\"capabilities\":{},\"serverInfo\":{\"name\":\"test-server\",\"version\":\"1.0.0\"}}}\n\n"
        );

        var client = await clientTask.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal("test-server", client.ServerInfo.Name);
        Assert.Equal("1.0.0", client.ServerInfo.Version);
        controller.Close();
    }

    [Theory]
    [InlineData("ends cleanly")]
    [InlineData("breaks off")]
    [UpstreamTest(
        Prefix + "should reject a tool call when its SSE response %s before a JSON-RPC response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_a_tool_call_when_its_SSE_response_ends_before_a_JSON_RPC_response(
        string mode
    )
    {
        var release = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        var streamRequested = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        var server = new HttpTestServer();
        server.Response = async (callNumber, request, _) =>
        {
            if (request.Method != HttpMethod.Post)
            {
                return HttpTestServer.Error(HttpStatusCode.MethodNotAllowed, string.Empty);
            }

            using var message = JsonDocument.Parse(await request.Content!.ReadAsStringAsync());
            var method = message.RootElement.GetProperty("method").GetString();
            if (method == "initialize")
            {
                return HttpTestServer.Json(
                    "{\"jsonrpc\":\"2.0\",\"id\":"
                        + message.RootElement.GetProperty("id").GetRawText()
                        + ",\"result\":{\"protocolVersion\":\""
                        + Vercel.AI.Mcp.McpClient.LatestLegacyProtocolVersion
                        + "\",\"capabilities\":{\"tools\":{}},\"serverInfo\":{\"name\":\"test-server\",\"version\":\"1.0.0\"}}}"
                );
            }

            if (method == "notifications/initialized")
            {
                return HttpTestServer.Empty(HttpStatusCode.Accepted);
            }

            streamRequested.TrySetResult(true);
            var content = new StreamContent(
                new BreakableStream(release.Task, breakOff: mode == "breaks off")
            );
            content.Headers.ContentType = new MediaTypeHeaderValue("text/event-stream");
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = content };
        };
        using var transport = Legacy(server);
        var client = await Vercel.AI.Mcp.McpClient.CreateAsync(
            transport,
            new McpClientOptions { ProtocolVersionDiscovery = false }
        );

        var call = client.CallToolAsync("echo");
        await streamRequested.Task.WaitAsync(TimeSpan.FromSeconds(5));
        release.TrySetResult(true);

        await Assert.ThrowsAsync<MCPClientError>(() => call.WaitAsync(TimeSpan.FromSeconds(5)));
        await transport.CloseAsync();
    }

    /// <summary>Yields a keep-alive comment, then ends or fails once released.</summary>
    private sealed class BreakableStream(Task release, bool breakOff) : Stream
    {
        private bool _sentKeepAlive;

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
            ReadAsync(buffer, offset, count, CancellationToken.None).GetAwaiter().GetResult();

        public override async Task<int> ReadAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken
        )
        {
            if (!_sentKeepAlive)
            {
                _sentKeepAlive = true;
                var bytes = Encoding.UTF8.GetBytes(": keep-alive\n\n");
                Array.Copy(bytes, 0, buffer, offset, bytes.Length);
                return bytes.Length;
            }

            await release.WaitAsync(cancellationToken);
            return breakOff ? throw new IOException("terminated") : 0;
        }

        public override async ValueTask<int> ReadAsync(
            Memory<byte> buffer,
            CancellationToken cancellationToken = default
        )
        {
            var temp = new byte[buffer.Length];
            var count = await ReadAsync(temp, 0, temp.Length, cancellationToken);
            temp.AsMemory(0, count).CopyTo(buffer);
            return count;
        }

        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-http-transport.test.ts::HttpMCPTransport > custom fetch::should use provided fetch function instead of globalThis.fetch",
        Coverage = UpstreamCoverage.Covered,
        Note = "The fetch option is the HttpClient handler."
    )]
    public async Task Should_use_provided_fetch_function_instead_of_globalThis_fetch()
    {
        var server = new HttpTestServer();
        using var transport = Legacy(server);

        await transport.StartAsync();
        await server.WaitForCallAsync(0);

        Assert.Equal("http://localhost:4000/mcp", server.Calls[0].Url);
        Assert.Equal("GET", server.Calls[0].Method);
    }

    [Fact]
    [UpstreamTest(
        "packages/mcp/src/tool/mcp-http-transport.test.ts::HttpMCPTransport > custom fetch::should use provided fetch function for POST send()",
        Coverage = UpstreamCoverage.Covered,
        Note = "The fetch option is the HttpClient handler."
    )]
    public async Task Should_use_provided_fetch_function_for_POST_send()
    {
        var server = new HttpTestServer();
        server.Respond(_ =>
            HttpTestServer.Json(
                "{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"ok\":true}}",
                ("mcp-session-id", "abc123")
            )
        );
        using var transport = Legacy(server);

        await transport.StartAsync();
        await SendAsync(transport, RequestJson("initialize"));

        Assert.Contains(server.Calls, call =>
            call.Method == "POST" && call.Url == "http://localhost:4000/mcp"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should cancel an open SSE response stream reader when options.signal aborts",
        Coverage = UpstreamCoverage.Covered,
        Commit = "92d5878fd74f2f236e1710398b41b6439227ce9c"
    )]
    public async Task Should_cancel_an_open_SSE_response_stream_reader_when_options_signal_aborts()
    {
        var stream = new DisposeTrackingStream();
        var handler = new DelegateHandler(
            (_, _) =>
            {
                var content = new StreamContent(stream);
                content.Headers.ContentType = MediaTypeHeaderValue.Parse("text/event-stream");
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = content };
            }
        );
        var messages = new List<JsonElement>();
        var errors = new List<Exception>();
        using var transport = new HttpMcpTransport(
            new HttpClient(handler),
            new Uri(HttpTestServer.Url),
            initialProtocolVersion: Vercel.AI.Mcp.McpClient.LatestProtocolVersion
        )
        {
            OnMessage = messages.Add,
            OnError = errors.Add,
        };

        using var abort = new CancellationTokenSource();
        using var parameters = JsonDocument.Parse("{\"name\":\"slow-tool\",\"arguments\":{}}");
        var call = transport.CallAsync("tools/call", parameters.RootElement, abort.Token);

        abort.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call);

        for (var attempt = 0; attempt < 200 && !stream.Disposed; attempt++)
        {
            await Task.Delay(10);
        }

        Assert.True(stream.Disposed);
        Assert.Empty(messages);
        Assert.Empty(errors);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should drop JSON responses resolved after options.signal aborts and expose dropsAbortedResponses",
        Coverage = UpstreamCoverage.Covered,
        Commit = "92d5878fd74f2f236e1710398b41b6439227ce9c"
    )]
    public async Task Should_drop_JSON_responses_resolved_after_options_signal_aborts_and_expose_dropsAbortedResponses()
    {
        var body = new GatedBodyStream(
            "{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"resultType\":\"complete\",\"content\":[]}}"
        );
        var handler = new DelegateHandler(
            (_, _) =>
            {
                // Headers arrive at once. The body read is what stays pending.
                var content = new StreamContent(body);
                content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = content };
            }
        );
        var messages = new List<JsonElement>();
        using var transport = new HttpMcpTransport(
            new HttpClient(handler),
            new Uri(HttpTestServer.Url),
            initialProtocolVersion: Vercel.AI.Mcp.McpClient.LatestProtocolVersion
        )
        {
            OnMessage = messages.Add,
        };
        Assert.True(transport.DropsAbortedResponses);

        using var abort = new CancellationTokenSource();
        using var parameters = JsonDocument.Parse("{\"name\":\"slow-tool\",\"arguments\":{}}");
        var call = transport.CallAsync("tools/call", parameters.RootElement, abort.Token);
        await body.ReadStarted.WaitAsync(TimeSpan.FromSeconds(10));

        abort.Cancel();
        body.Release();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call);
        Assert.Empty(messages);

        using var legacy = new HttpMcpTransport(
            new HttpClient(handler),
            new Uri(HttpTestServer.Url),
            initialProtocolVersion: Vercel.AI.Mcp.McpClient.LatestLegacyProtocolVersion
        );
        Assert.False(legacy.DropsAbortedResponses);
    }

    private sealed class GatedBodyStream(string json) : Stream
    {
        private readonly TaskCompletionSource<bool> _release = new(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        private readonly TaskCompletionSource<bool> _started = new(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        private readonly MemoryStream _inner = new(Encoding.UTF8.GetBytes(json));

        public Task ReadStarted => _started.Task;

        public void Release() => _release.TrySetResult(true);

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override async Task<int> ReadAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken
        )
        {
            _started.TrySetResult(true);
            // Like upstream's json() promise, the body ignores the abort and resolves when released.
            await _release.Task.ConfigureAwait(false);
            return await _inner.ReadAsync(buffer, offset, count, CancellationToken.None);
        }

        public override int Read(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();

        public override void Flush() { }

        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();
    }

    private sealed class DisposeTrackingStream : Stream
    {
        public bool Disposed { get; private set; }

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override async Task<int> ReadAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken
        )
        {
            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            return 0;
        }

        public override int Read(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();

        public override void Flush() { }

        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            Disposed = true;
            base.Dispose(disposing);
        }
    }

    private static HttpResponseMessage Json(string body) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };

    private sealed class DelegateHandler(
        Func<JsonDocument, CancellationToken, Task<HttpResponseMessage>> respond
    ) : HttpMessageHandler
    {
        public DelegateHandler(Func<JsonDocument, CancellationToken, HttpResponseMessage> respond)
            : this((m, c) => Task.FromResult(respond(m, c))) { }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            using var message = JsonDocument.Parse(
                await request.Content!.ReadAsStringAsync().ConfigureAwait(false)
            );
            return await respond(message, cancellationToken).ConfigureAwait(false);
        }
    }

    private sealed class RecordingHeaderHandler(List<string?> headers) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            headers.Add(
                request.Headers.TryGetValues("mcp-protocol-version", out var values)
                    ? values.Single()
                    : null
            );
            return Task.FromResult(Json("{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"ok\":true}}"));
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should abort an unterminated initialization response on timeout",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_abort_an_unterminated_initialization_response_on_timeout()
    {
        var responseAborted = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        var server = new HttpTestServer();
        server.Response = (_, request, _) =>
            Task.FromResult(
                request.Method == HttpMethod.Post
                    ? AbortableSseResponse(() => responseAborted.TrySetResult(true))
                    : HttpTestServer.Error(HttpStatusCode.MethodNotAllowed, string.Empty)
            );
        using var transport = Legacy(server);

        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            Vercel.AI.Mcp.McpClient.CreateAsync(
                transport,
                new McpClientOptions
                {
                    ProtocolVersionDiscovery = false,
                    InitializationOptions = new McpRequestOptions { Timeout = 100 },
                }
            )
        );

        Assert.Equal("MCP client initialization timed out after 100ms", error.Message);
        Assert.True(await responseAborted.Task.WaitAsync(TimeSpan.FromSeconds(5)));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should bound session cleanup after failed initialization",
        Coverage = UpstreamCoverage.Covered,
        Note = "The timeout is 1000ms, not 100ms: the port runs on a real clock, and the initialize and initialized requests must finish before it."
    )]
    public async Task Should_bound_session_cleanup_after_failed_initialization()
    {
        var deleteStarted = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        var deleteAborted = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        var server = new HttpTestServer();
        server.Response = async (_, request, cancellationToken) =>
        {
            if (request.Method == HttpMethod.Get)
            {
                return HttpTestServer.Error(HttpStatusCode.MethodNotAllowed, string.Empty);
            }

            if (request.Method == HttpMethod.Delete)
            {
                deleteStarted.TrySetResult(true);
                try
                {
                    await Task.Delay(Timeout.Infinite, cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    deleteAborted.TrySetResult(true);
                    throw;
                }
            }

            using var message = JsonDocument.Parse(await request.Content!.ReadAsStringAsync());
            if (message.RootElement.GetProperty("method").GetString() == "initialize")
            {
                return HttpTestServer.Json(
                    "{\"jsonrpc\":\"2.0\",\"id\":"
                        + message.RootElement.GetProperty("id").GetRawText()
                        + ",\"result\":{\"protocolVersion\":\""
                        + Vercel.AI.Mcp.McpClient.LatestLegacyProtocolVersion
                        + "\",\"capabilities\":{},\"serverInfo\":{\"name\":\"test-server\",\"version\":\"1.0.0\"}}}",
                    ("mcp-session-id", "cleanup-session")
                );
            }

            return HttpTestServer.Error(
                HttpStatusCode.InternalServerError,
                "failed initialized notification"
            );
        };
        using var transport = Legacy(server);

        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            Vercel.AI.Mcp.McpClient.CreateAsync(
                transport,
                new McpClientOptions
                {
                    ProtocolVersionDiscovery = false,
                    InitializationOptions = new McpRequestOptions { Timeout = 1000 },
                }
            )
        );

        Assert.Equal("MCP client initialization timed out after 1000ms", error.Message);
        Assert.True(deleteStarted.Task.IsCompleted);
        Assert.True(await deleteAborted.Task.WaitAsync(TimeSpan.FromSeconds(5)));
    }

    [Theory]
    [InlineData("timeout")]
    [InlineData("maximum total timeout")]
    [UpstreamTest(
        Prefix + "should abort an unterminated request response at its %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_abort_an_unterminated_request_response_at_its_option(string option)
    {
        var responseAborted = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        var server = new HttpTestServer();
        server.Response = async (_, request, _) =>
        {
            if (request.Method != HttpMethod.Post)
            {
                return HttpTestServer.Error(HttpStatusCode.MethodNotAllowed, string.Empty);
            }

            using var message = JsonDocument.Parse(await request.Content!.ReadAsStringAsync());
            var method = message.RootElement.GetProperty("method").GetString();
            if (method == "initialize")
            {
                return HttpTestServer.Json(
                    "{\"jsonrpc\":\"2.0\",\"id\":"
                        + message.RootElement.GetProperty("id").GetRawText()
                        + ",\"result\":{\"protocolVersion\":\""
                        + Vercel.AI.Mcp.McpClient.LatestLegacyProtocolVersion
                        + "\",\"capabilities\":{\"tools\":{}},\"serverInfo\":{\"name\":\"test-server\",\"version\":\"1.0.0\"}}}"
                );
            }

            return method == "notifications/initialized"
                ? HttpTestServer.Empty(HttpStatusCode.Accepted)
                : AbortableSseResponse(() => responseAborted.TrySetResult(true));
        };
        using var transport = Legacy(server);
        var client = await Vercel.AI.Mcp.McpClient.CreateAsync(
            transport,
            new McpClientOptions { ProtocolVersionDiscovery = false }
        );

        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.ListToolsAsync(
                schemas: null,
                options: option == "timeout"
                    ? new McpRequestOptions { Timeout = 100 }
                    : new McpRequestOptions { MaxTotalTimeout = 100 }
            )
        );

        Assert.Equal("Request timed out after 100ms", error.Message);
        Assert.True(await responseAborted.Task.WaitAsync(TimeSpan.FromSeconds(5)));
        await client.CloseAsync();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should deduplicate OAuth refresh when inbound SSE and initialize both get 401",
        Coverage = UpstreamCoverage.Covered,
        Note = "The test uses a started legacy transport, so the inbound GET is opened by the client's start, as upstream."
    )]
    public async Task Should_deduplicate_OAuth_refresh_when_inbound_SSE_and_initialize_both_get_401()
    {
        var trace = new List<string>();
        var storedTokens = new OAuthTokens
        {
            AccessToken = "expired-access-token",
            TokenType = "Bearer",
            RefreshToken = "rotating-refresh-token",
            AuthorizationServer = "http://localhost:4000/",
            TokenEndpoint = "http://localhost:4000/token",
        };
        var releaseRefresh = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        var refreshRequests = new List<string>();
        var authProvider = new TestOAuthProvider
        {
            RedirectUrl = "http://localhost:4000/callback",
            ClientMetadata = new OAuthClientMetadata
            {
                RedirectUris = ["http://localhost:4000/callback"],
            },
            OnTokens = () => Task.FromResult<OAuthTokens?>(storedTokens),
            OnSaveTokens = tokens =>
            {
                storedTokens = tokens;
                return Task.CompletedTask;
            },
            OnClientInformation = () =>
                Task.FromResult<OAuthClientInformation?>(
                    new OAuthClientInformation { ClientId = "test-client" }
                ),
        };

        using var client = new HttpClient(
            new FuncHttpHandler(
                async (request, _) =>
                {
                    var url = request.RequestUri!.AbsoluteUri;
                    var method = request.Method.Method;
                    lock (trace)
                    {
                        trace.Add(method + " " + request.RequestUri.AbsolutePath);
                    }

                    if (url == "http://localhost:4000/mcp")
                    {
                        if (request.Headers.Authorization?.Parameter == "expired-access-token")
                        {
                            lock (trace)
                            {
                                trace.Add(method + " " + request.RequestUri.AbsolutePath + " 401");
                            }

                            var unauthorized = new HttpResponseMessage(HttpStatusCode.Unauthorized);
                            unauthorized.Headers.TryAddWithoutValidation(
                                "www-authenticate",
                                "Bearer resource_metadata=\"http://localhost:4000/.well-known/oauth-protected-resource\""
                            );
                            return unauthorized;
                        }

                        if (request.Method == HttpMethod.Get)
                        {
                            return HttpTestServer.Empty(HttpStatusCode.MethodNotAllowed);
                        }

                        var body = await request.Content!.ReadAsStringAsync();
                        return body.Contains("notifications/initialized", StringComparison.Ordinal)
                            ? HttpTestServer.Empty(HttpStatusCode.Accepted)
                            : JsonResponse(
                                "{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"protocolVersion\":\""
                                    + Vercel.AI.Mcp.McpClient.LatestLegacyProtocolVersion
                                    + "\",\"capabilities\":{},\"serverInfo\":{\"name\":\"test-server\",\"version\":\"1.0.0\"}}}"
                            );
                    }

                    if (url == "http://localhost:4000/.well-known/oauth-protected-resource")
                    {
                        return JsonResponse(
                            "{\"resource\":\"http://localhost:4000\",\"authorization_servers\":[\"http://localhost:4000\"]}"
                        );
                    }

                    if (url == "http://localhost:4000/.well-known/oauth-authorization-server")
                    {
                        return JsonResponse(
                            "{\"issuer\":\"http://localhost:4000\",\"authorization_endpoint\":\"http://localhost:4000/authorize\",\"token_endpoint\":\"http://localhost:4000/token\",\"response_types_supported\":[\"code\"],\"code_challenge_methods_supported\":[\"S256\"],\"grant_types_supported\":[\"refresh_token\"],\"token_endpoint_auth_methods_supported\":[\"none\"]}"
                        );
                    }

                    if (url == "http://localhost:4000/token")
                    {
                        var tokenBody = await request.Content!.ReadAsStringAsync();
                        int count;
                        lock (refreshRequests)
                        {
                            refreshRequests.Add(tokenBody);
                            count = refreshRequests.Count;
                        }

                        await releaseRefresh.Task;
                        return JsonResponse(
                            "{\"access_token\":\"refreshed-access-token-"
                                + count
                                + "\",\"token_type\":\"Bearer\",\"refresh_token\":\"rotating-refresh-token-"
                                + count
                                + "\"}"
                        );
                    }

                    return HttpTestServer.Empty(HttpStatusCode.NotFound);
                }
            )
        );
        using var transport = new HttpMcpTransport(
            client,
            new Uri("http://localhost:4000/mcp"),
            authProvider,
            initialProtocolVersion: Vercel.AI.Mcp.McpClient.LatestLegacyProtocolVersion
        );

        var clientTask = Vercel.AI.Mcp.McpClient.CreateAsync(
            transport,
            new McpClientOptions { ProtocolVersionDiscovery = false }
        );

        for (var attempt = 0; attempt < 500; attempt++)
        {
            lock (trace)
            {
                if (trace.Contains("GET /mcp 401") && trace.Contains("POST /mcp 401"))
                {
                    break;
                }
            }

            await Task.Delay(10);
        }

        lock (trace)
        {
            Assert.Contains("GET /mcp 401", trace);
            Assert.Contains("POST /mcp 401", trace);
        }

        lock (refreshRequests)
        {
            Assert.Single(refreshRequests);
        }

        releaseRefresh.TrySetResult(true);
        var mcpClient = await clientTask.WaitAsync(TimeSpan.FromSeconds(5));
        await mcpClient.CloseAsync();

        lock (refreshRequests)
        {
            Assert.Single(refreshRequests);
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should ignore SSE keep-alive comment lines on long-lived streams and deliver notifications cleanly",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5a21b583684150034ef4b8c649cab2ecce1433ee"
    )]
    public async Task Should_ignore_SSE_keep_alive_comment_lines_on_long_lived_streams_and_deliver_notifications_cleanly()
    {
        var controller = new TestResponseController();
        var server = new HttpTestServer();
        server.Response = (_, request, _) =>
            Task.FromResult(
                request.Method == HttpMethod.Post
                    ? HttpTestServer.Controlled(controller)
                    : HttpTestServer.Error(HttpStatusCode.MethodNotAllowed, string.Empty)
            );
        using var transport = Legacy(
            server,
            initialProtocolVersion: Vercel.AI.Mcp.McpClient.LatestProtocolVersion
        );
        var received = new List<string>();
        var errors = new List<Exception>();
        transport.OnMessage = message =>
        {
            lock (received)
            {
                received.Add(message.GetRawText());
            }
        };
        transport.OnError = errors.Add;
        await transport.StartAsync();

        controller.Write(":\r\n");
        controller.Write(
            "event: message\ndata: {\"jsonrpc\":\"2.0\",\"method\":\"notifications/subscriptions/acknowledged\",\"params\":{\"notifications\":{\"toolsListChanged\":true},\"_meta\":{\"io.modelcontextprotocol/subscriptionId\":1}}}\n\n"
        );
        controller.Write(": keep-alive\n\n:\n\n");
        controller.Write(
            "event: message\ndata: {\"jsonrpc\":\"2.0\",\"method\":\"notifications/tools/list_changed\",\"params\":{\"_meta\":{\"io.modelcontextprotocol/subscriptionId\":1}}}\n\n"
        );
        controller.Write(
            "event: message\ndata: {\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"resultType\":\"complete\"}}\n\n"
        );
        controller.Close();

        await SendAsync(
            transport,
            RequestJson(
                "subscriptions/listen",
                parameters: "{\"notifications\":{\"toolsListChanged\":true}}"
            )
        );

        await WaitUntilAsync(() =>
        {
            lock (received)
            {
                return received.Count == 3;
            }
        });
        lock (received)
        {
            Assert.Equal(
                [
                    "{\"jsonrpc\":\"2.0\",\"method\":\"notifications/subscriptions/acknowledged\",\"params\":{\"notifications\":{\"toolsListChanged\":true},\"_meta\":{\"io.modelcontextprotocol/subscriptionId\":1}}}",
                    "{\"jsonrpc\":\"2.0\",\"method\":\"notifications/tools/list_changed\",\"params\":{\"_meta\":{\"io.modelcontextprotocol/subscriptionId\":1}}}",
                    "{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"resultType\":\"complete\"}}",
                ],
                received
            );
        }

        Assert.Empty(errors);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should cancel the SSE stream reader once the terminal JSON-RPC response is received even if the server keeps the stream open",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5a21b583684150034ef4b8c649cab2ecce1433ee"
    )]
    public async Task Should_cancel_the_SSE_stream_reader_once_the_terminal_JSON_RPC_response_is_received_even_if_the_server_keeps_the_stream_open()
    {
        var cancelled = false;
        var server = new HttpTestServer();
        server.Response = (_, request, _) =>
        {
            if (request.Method != HttpMethod.Post)
            {
                return Task.FromResult(
                    HttpTestServer.Error(HttpStatusCode.MethodNotAllowed, string.Empty)
                );
            }

            var content = new StreamContent(
                new OpenStream(
                    "event: message\ndata: {\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"resultType\":\"complete\"}}\n\n",
                    () => cancelled = true
                )
            );
            content.Headers.ContentType = new MediaTypeHeaderValue("text/event-stream");
            return Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK) { Content = content }
            );
        };
        using var transport = Legacy(
            server,
            initialProtocolVersion: Vercel.AI.Mcp.McpClient.LatestProtocolVersion
        );
        var received = new List<string>();
        var errors = new List<Exception>();
        transport.OnMessage = message =>
        {
            lock (received)
            {
                received.Add(message.GetRawText());
            }
        };
        transport.OnError = errors.Add;
        await transport.StartAsync();

        await SendAsync(
            transport,
            RequestJson(
                "subscriptions/listen",
                parameters: "{\"notifications\":{\"toolsListChanged\":true}}"
            )
        );

        await WaitUntilAsync(() => Volatile.Read(ref cancelled));
        lock (received)
        {
            Assert.Equal(
                ["{\"jsonrpc\":\"2.0\",\"id\":1,\"result\":{\"resultType\":\"complete\"}}"],
                received
            );
        }

        Assert.Empty(errors);
    }

    /// <summary>Yields its text, then stays open until the read is cancelled. Maps to the open <c>ReadableStream</c> of upstream's test.</summary>
    private sealed class OpenStream(string text, Action onCancel) : Stream
    {
        private readonly byte[] _bytes = Encoding.UTF8.GetBytes(text);
        private int _offset;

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

        public override async Task<int> ReadAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken
        )
        {
            if (_offset < _bytes.Length)
            {
                var length = Math.Min(count, _bytes.Length - _offset);
                Array.Copy(_bytes, _offset, buffer, offset, length);
                _offset += length;
                return length;
            }

            try
            {
                await Task.Delay(Timeout.Infinite, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                onCancel();
                throw;
            }

            return 0;
        }

        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();
    }

    private static HttpResponseMessage AbortableSseResponse(Action onAbort)
    {
        var content = new StreamContent(new AbortableStream(onAbort));
        content.Headers.ContentType = new MediaTypeHeaderValue("text/event-stream");
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = content };
    }

    /// <summary>Never yields data. It reports when the read is cancelled. Maps to upstream's <c>createAbortableSseResponse</c>.</summary>
    private sealed class AbortableStream(Action onAbort) : Stream
    {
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
            try
            {
                await Task.Delay(Timeout.Infinite, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                onAbort();
                throw;
            }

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

    [Fact]
    [UpstreamTest(
        Prefix + "should use the scope from an OAuth challenge for authorization",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_the_scope_from_an_OAuth_challenge_for_authorization()
    {
        Uri? authorizationUrl = null;
        var authProvider = new TestOAuthProvider
        {
            RedirectUrl = "http://localhost:4000/callback",
            ClientMetadata = new OAuthClientMetadata
            {
                RedirectUris = ["http://localhost:4000/callback"],
            },
            OnRedirectToAuthorization = url =>
            {
                authorizationUrl = url;
                return Task.CompletedTask;
            },
            OnClientInformation = () =>
                Task.FromResult<OAuthClientInformation?>(
                    new OAuthClientInformation { ClientId = "test-client" }
                ),
            SaveAuthorizationServerInformation = _ => Task.CompletedTask,
        };

        using var client = new HttpClient(
            new FuncHttpHandler(
                (request, _) =>
                {
                    var url = request.RequestUri!.AbsoluteUri;
                    if (url == "http://localhost:4000/mcp")
                    {
                        var response = new HttpResponseMessage(
                            request.Method == HttpMethod.Post
                                ? HttpStatusCode.Unauthorized
                                : HttpStatusCode.MethodNotAllowed
                        );
                        if (request.Method == HttpMethod.Post)
                        {
                            response.Headers.TryAddWithoutValidation(
                                "www-authenticate",
                                "Bearer resource_metadata=\"http://localhost:4000/.well-known/oauth-protected-resource\", scope=\"mcp.challenge\""
                            );
                        }

                        return Task.FromResult(response);
                    }

                    if (url == "http://localhost:4000/.well-known/oauth-protected-resource")
                    {
                        return Task.FromResult(
                            JsonResponse(
                                "{\"resource\":\"http://localhost:4000/mcp\",\"authorization_servers\":[\"http://localhost:4000\"],\"scopes_supported\":[\"mcp.read\",\"mcp.write\"]}"
                            )
                        );
                    }

                    if (url == "http://localhost:4000/.well-known/oauth-authorization-server")
                    {
                        return Task.FromResult(
                            JsonResponse(
                                "{\"issuer\":\"http://localhost:4000\",\"authorization_endpoint\":\"http://localhost:4000/authorize\",\"token_endpoint\":\"http://localhost:4000/token\",\"response_types_supported\":[\"code\"],\"code_challenge_methods_supported\":[\"S256\"]}"
                            )
                        );
                    }

                    throw new InvalidOperationException("Unexpected request: " + url);
                }
            )
        );
        Vercel.AI.Util.GuardedFetch.MarkValidating(client); // stands in for the custom fetch upstream passes
        var transport = new HttpMcpTransport(
            client,
            new Uri("http://localhost:4000/mcp"),
            authProvider
        );
        using var parameters = JsonDocument.Parse("{}");

        await Assert.ThrowsAsync<UnauthorizedError>(() =>
            transport.CallAsync("initialize", parameters.RootElement, CancellationToken.None)
        );

        Assert.Equal("mcp.challenge", UrlSearchParams.Parse(authorizationUrl?.Query).Get("scope"));
    }

    private static HttpResponseMessage JsonResponse(string body) =>
        new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };

    private sealed class RecordingHandler(List<string> methods, HttpStatusCode status, string data)
        : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            using var message = JsonDocument.Parse(
                await request.Content!.ReadAsStringAsync().ConfigureAwait(false)
            );
            methods.Add(message.RootElement.GetProperty("method").GetString()!);
            var body =
                "{\"jsonrpc\":\"2.0\",\"id\":"
                + message.RootElement.GetProperty("id").GetRawText()
                + ",\"error\":{\"code\":-32022,\"message\":\"Unsupported protocol version\",\"data\":"
                + data
                + "}}";
            return new HttpResponseMessage(status)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json"),
            };
        }
    }

    private sealed class ScriptedHandler(HttpStatusCode status, string body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        ) =>
            Task.FromResult(
                new HttpResponseMessage(status)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/json"),
                }
            );
    }
}
