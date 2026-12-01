// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json;
using Vercel.AI.Mcp;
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
        Coverage = UpstreamCoverage.Partial,
        Commit = "d55f3cfc456d1b7bc7db3a4b70fbf602ddc8647d",
        Note = "The port has no onmessage/onerror callbacks on HttpMcpTransport and the exception has no object cause, so those assertions and the cause are not checked."
    )]
    public async Task Should_expose_HTTP_status_and_JSON_RPC_error_details_on_a_JSON_RPC_error_from_POST()
    {
        var body =
            "{\"jsonrpc\":\"2.0\",\"id\":1,\"error\":{\"code\":-32000,\"message\":\"Unauthorized: token expired\",\"data\":{\"reason\":\"expired\"}}}";
        var transport = new HttpMcpTransport(
            new HttpClient(new ScriptedHandler(HttpStatusCode.Unauthorized, body)),
            new Uri("http://localhost:4000/mcp")
        );
        using var parameters = JsonDocument.Parse("{}");

        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            transport.CallAsync("tools/list", parameters.RootElement, CancellationToken.None)
        );

        Assert.Equal("Unauthorized: token expired", error.Message);
        Assert.Equal(-32000, error.Code);
        Assert.Equal("{\"reason\":\"expired\"}", error.Data!.Value.GetRawText());
        Assert.Equal(401, error.StatusCode);
        Assert.Equal("http://localhost:4000/mcp", error.Url);
        Assert.Equal(body, error.ResponseBody);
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

    [Fact]
    [UpstreamTest(
        Prefix + "should send Mcp-Name on events requests that carry a name",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_Mcp_Name_on_events_requests_that_carry_a_name()
    {
        var names = new Dictionary<string, string?>();
        var transport = new HttpMcpTransport(
            new HttpClient(new McpNameHandler(names)),
            new Uri("http://localhost:4000/mcp")
        )
        {
            ProtocolVersion = Vercel.AI.Mcp.McpClient.LatestProtocolVersion,
        };

        foreach (var method in new[] { "events/list", "events/subscribe", "events/unsubscribe" })
        {
            using var parameters = JsonDocument.Parse(
                method == "events/list" ? "{}" : "{\"name\":\"incident.created\"}"
            );
            await transport.CallAsync(method, parameters.RootElement, CancellationToken.None);
        }

        Assert.Equal(3, names.Count);
        Assert.Null(names["events/list"]);
        Assert.Equal("incident.created", names["events/subscribe"]);
        Assert.Equal("incident.created", names["events/unsubscribe"]);
    }

    private sealed class McpNameHandler(Dictionary<string, string?> names) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            using var message = JsonDocument.Parse(
                await request.Content!.ReadAsStringAsync().ConfigureAwait(false)
            );
            names[message.RootElement.GetProperty("method").GetString()!] =
                request.Headers.TryGetValues("Mcp-Name", out var values) ? values.Single() : null;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    "{\"jsonrpc\":\"2.0\",\"id\":"
                        + message.RootElement.GetProperty("id").GetRawText()
                        + ",\"result\":{}}",
                    Encoding.UTF8,
                    "application/json"
                ),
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
